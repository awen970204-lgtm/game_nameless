using UnityEngine;
using System.Collections.Generic;

public enum EffectType
{
    None,
    // 血量相關
    ChangeMaxHP,
    ConsumeHP,
    Damage,
    Heal,
    // 卡牌相關
    DrawCard,
    Discard_Range,
    Discard_Specific,
    // 技能相關
    GetSkill,
    LoseSkill,
    GetPassiveSkill,
    LosePassiveSkill,
    // 角色數值
    ChangeAttackPower,
    ChangeHealPower,
    ChangeDefense,
    ChangeDamageMultiplier,
    ChangeDamageReduction,
    // 取得狀態
    GetContinuedEffect,
    LoseContinuedEffect,
    ClearBenefitContinuedEffect,
    ClearHarmfulContinuedEffect,
    // 偷手牌
    StealCards_Range,
    StealCards_Specific,
    // 召喚
    SummonTeammate,
    SummonEnemy,
    // 即死
    ImmediateDeath,
}
public enum TargetValue
{
    None,
    InputValue,
    MaxHealth,
    Health,
    LossesHealth,
    HoldCards,
    HoldContinuedEffect,
    Attact,
    Defense,
}
public enum EffectiveTarget
{
    target, 
    Initiator,
}
[System.Serializable]
public class ValueEntry
{
    public EffectiveTarget valueTarget;
    public TargetValue targetValue;
    public float multiplier = 1f;
    public ContinuedEffect continuedEffect;
}

public enum SpecialEffects
{
    None,
    OnDamage_Normal,
    OnHeal_Normal,
    buff,
    debuff,
}

[System.Serializable]
public class EffectEntry
{
    public TargetType targetType;       // 效果對象
    public List<NeedState> targetsNeeds;
    public int BaseActivationTimes = 1; // 基礎發動次數
    public ValueEntry ActivationTimeEntry;

    public bool NeedChoose = false;     // 是否需要玩家手動選擇
    public bool randomTarget = false;
    public bool canInputValue = false;
    public int MaxInputValue = 1;
    public bool canCancle = true;       // 是否能取消
    public int maxTargets = 1;          // 目標數上限
    public int minTargets = 0;          // 目標數下限

    public List<Effect> effects;        // 對該目標套用的效果
    public bool randomEffects = false;  // 隨機執行其中效果
    public int randomCounts;            // 隨機其中幾個
    public ValueEntry randomCountsEntry;
}
// 效果
[System.Serializable]
public class Effect
{
    public EffectiveTarget effectTarget;// 生效的目標
    public List<NeedState> targetNeeds;
    public int BaseActivationTimes = 1; // 基礎生效次數
    public ValueEntry ActivationTimeEntry;

    public EffectType effectType;
    public Skill skill;
    public PassiveSkill passiveSkill;
    public ContinuedEffect continuedEffect;
    public Character character;
    public ValueEntry targetValueEntry;
    public int value = 1;
    public float multiplier = 1f;
    public SpecialEffects special;
}

