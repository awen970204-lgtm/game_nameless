using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public static class EffectExecutor
{
    public static IEnumerator ApplyEffects(CharacterHealth user, List<CharacterHealth> targets, List<Effect> effects,
        EffectEntry effectEntry)
    {
        // 建立副本避免被修改
        var targetsCopy = new List<CharacterHealth>(targets);
        var effectsCopy = new List<Effect>(effects);
        if (effectEntry.randomEffects)
        {
            effectsCopy = effectsCopy
            .OrderBy(_ => Random.value)
            .Take(GetValue(effectEntry.randomCountsEntry, user, user) + effectEntry.randomCounts)
            .ToList();
        }

        int activeTime = effectEntry.BaseActivationTimes
            + GetValue(effectEntry.ActivationTimeEntry, user, user);
        if (activeTime <= 0)
        {
            Debug.Log("總計發動次數不足");
        }

        for (int i = 0; i < activeTime; i++)
        {
            Debug.Log($"發動第{i+1}/{activeTime}次");
            foreach (var target in targetsCopy)
            {
                yield return null;
                foreach (var effect in effectsCopy)
                {
                    yield return null;
                    int triggerCount = effect.BaseActivationTimes
                        + GetValue(effect.ActivationTimeEntry, user, target);
                    for (int j = 0; j < triggerCount; j++)
                    {
                        if (!LimitChecker.Limited(effect.targetNeeds, user, target))
                        {
                            yield return ExecuteEffectCoroutine(user, target, effect);
                            yield return target.SpecialDisplay(effect.special, targetsCopy);
                        }
                    }
                }
            }
        }
    }

    private static IEnumerator ExecuteEffectCoroutine(CharacterHealth user, CharacterHealth target, Effect effect)
    {
        foreach(var need in effect.targetNeeds)
        {
            if (!LimitChecker.CheckLimit(need, user, target)) yield break;
        }
        switch(effect.effectTarget)
        {
            case EffectiveTarget.Initiator:
                target = user;
                break;
        }
        float changeValue = effect.value * effect.multiplier;
        float targetvalue = GetValue(effect.targetValueEntry, user, target);
        int value = Mathf.RoundToInt(changeValue + targetvalue);
        switch (effect.effectType)
        {
            // 血量相關
            case EffectType.ChangeMaxHP:
                target.ChangeMaxHP(value);
                break;
            case EffectType.ConsumeHP:
                target.ConsumeHP(value);
                break;
            case EffectType.Damage:
                float finalDamage = value + user.currentAttackPower - target.currentDefense;
                    finalDamage *= user.currentDamageMultiplier;
                    finalDamage -= target.currentDamageReduction;
                int damage = Mathf.Max(0, Mathf.RoundToInt(finalDamage));
                yield return user.ReadyToAttact(damage, target);
                break;
            case EffectType.Heal:
                int heal = Mathf.Max(0, Mathf.RoundToInt(value + user.currentHealPower));
                target.Heal(heal);
                break;
            
            // 手牌相關
            case EffectType.DrawCard:
                target.ownerPlayer?.DrawCard(Mathf.Max(0, Mathf.RoundToInt(value)));
                break;
            case EffectType.Discard_Range:
                target.ownerPlayer?.DiscardRandomCards(value);
                break;
            case EffectType.Discard_Specific:
                yield return target.ownerPlayer?.DiscardSpecificCard(user.ownerPlayer, value);
                break;
            case EffectType.StealCards_Range:
                user.ownerPlayer?.StealCardsFrom(target.ownerPlayer, value);
                break;
            case EffectType.StealCards_Specific:
                yield return target.ownerPlayer?.StartBeStealCards(user.ownerPlayer, value);
                break;

            // 技能相關
            case EffectType.GetSkill:
                if (effect.skill != null)
                    target.GetSkill(effect.skill);
                break;
            case EffectType.LoseSkill:
                if (effect.skill != null)
                    target.LoseSkill(effect.skill);
                break;
            case EffectType.GetPassiveSkill:
                if (effect.passiveSkill != null)
                    target.GetPassiveSkill(effect.passiveSkill);
                break;
            case EffectType.LosePassiveSkill:
                if (effect.passiveSkill != null)
                    target.LosePassiveSkill(effect.passiveSkill);
                break;
            // case EffectType.InvalidPassiveSkill:
            //     if (effect.passiveSkill != null)
            //         target.InvalidPassiveSkill(effect.passiveSkill);
            //     break;
            // case EffectType.ReplyPassiveSkill:
            //     if (effect.passiveSkill != null)
            //         target.ReplyPassiveSkill(effect.passiveSkill);
            //     break;
            // 角色數值
            case EffectType.ChangeAttackPower:
                target.ChangeAttackPower(value);
                target.AttackPowerText.text = $"{target.currentAttackPower}";
                break;
            case EffectType.ChangeHealPower:
                target.ChangeHealPower(value);
                break;
            case EffectType.ChangeDefense:
                target.ChangeDefense(value);
                target.DefenseText.text = $"{target.currentDefense}";
                break;
            case EffectType.ChangeDamageMultiplier:
                target.ChangeDamageMultiplier(value);
                break;
            case EffectType.ChangeDamageReduction:
                target.ChangeDamageReduction(value);
                break;

            // 持續效果
            case EffectType.GetContinuedEffect:
                if (effect.continuedEffect != null)
                {
                    for(int i = 0 ; i < value; i++)
                    {
                        yield return target.ReadyToAddContinueEffect(effect.continuedEffect);
                    }
                }
                break;
            case EffectType.LoseContinuedEffect:
                if (effect.continuedEffect != null)
                {
                    for(int i = 0 ; i < value; i++)
                    {
                        yield return target.effectCtrl.LoseContinueEffect(effect.continuedEffect);
                    }
                }
                break;
            case EffectType.ClearBenefitContinuedEffect:
                for(int i = 0 ; i < value; i++)
                {
                    var targetEffect = target.effectCtrl.activeEffects
                        .Find(e => e.effectData.tendency == EffectTendency.Beneficial);
                    if (targetEffect != null)
                        yield return target.effectCtrl.LoseContinueEffect(targetEffect.effectData);
                }
                break;
            case EffectType.ClearHarmfulContinuedEffect:
                for(int i = 0 ; i < value; i++)
                {
                    var targetEffect = target.effectCtrl.activeEffects
                        .Find(e => e.effectData.tendency == EffectTendency.harmful);
                    if (targetEffect != null)
                        yield return target.effectCtrl.LoseContinueEffect(targetEffect.effectData);
                }
                break;
            // 角色召喚
            case EffectType.SummonTeammate:
                yield return CharacterSelectionManager.Instance
                    .CreateCharacter(effect.character, target.ownerPlayer, user);
                break;
            case EffectType.SummonEnemy:
                yield return CharacterSelectionManager.Instance.CreateCharacter(effect.character, 
                (target.ownerPlayer == CharacterSelectionManager.Instance.player1) ? 
                    CharacterSelectionManager.Instance.player2 : 
                    CharacterSelectionManager.Instance.player1,
                    user);
                break;
            // 即死
            case EffectType.ImmediateDeath:
                target.ImmediateDeath(user);
                break;
        }
    }
    
    public static int GetValue(ValueEntry targetEntry, CharacterHealth user, CharacterHealth target)
    {
        CharacterHealth ch = null;
        switch (targetEntry.valueTarget)
        {
            case EffectiveTarget.Initiator:
                ch = user;
                break;
            case EffectiveTarget.target:
                ch = target;
                break;
        }
        if (ch == null) return 0;

        float targetValue = 0;
        switch (targetEntry.targetValue)
        {
            case TargetValue.InputValue:
                targetValue = ch.EnterValue;
                break;
            case TargetValue.MaxHealth:
                targetValue = ch.currentMaxHP;
                break;
            case TargetValue.Health:
                targetValue = ch.currentHealth;
                break;
            case TargetValue.LossesHealth:
                targetValue = ch.currentMaxHP - ch.currentHealth;
                break;
            case TargetValue.HoldCards:
                targetValue = ch.ownerPlayer.hand.Count;
                break;
            case TargetValue.HoldContinuedEffect:
                targetValue = ch.effectCtrl.activeEffects
                    .Where(e => e.effectData.EffectName == targetEntry.continuedEffect.EffectName)
                    .ToList().Count;
                break;
            case TargetValue.Attact:
                targetValue = ch.currentAttackPower;
                break;
            case TargetValue.Defense:
                targetValue = ch.currentDefense;
                break;
        }
        return Mathf.FloorToInt(targetValue * targetEntry.multiplier);
    }
}

