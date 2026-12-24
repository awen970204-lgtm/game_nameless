using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ContinuedEffectEntry
{
    public Trigger_Character triggerCharacter;
    public TriggerTime triggerTime;
    public EffectEntry effectEntry;
}
[System.Serializable]
public class HoldingEffect
{
    public HoldingEffectTType holdingEffectType;
    public ContinuedEffect targetEffect;
    public Character characterData;
    public Trigger_Character targetValueCharacter;
    public List<NeedState> targetNeeds;
    public ValueEntry targetValueEntry;
    public int value = 1;
    public float multiplier = 1f;
    public bool consumeTimes = false;
}
public enum HoldingEffectTType
{
    None,
    ChangeMaxHP,
    ChangeAttackPower,
    ChangeDamageMultiplier,
    ChangeHealPower,
    ChangeDefense,
    ChangeDamageReduction,
    ImmuneDamage,
    ImmuneConsumeHP,
    ImmuneHeal,
    ImmuneChangeMaxHP,
    ImmuneChangeAttackPower,
    ImmuneChangeDamageMultiplier,
    ImmuneChangeHealPower,
    ImmuneChangeDefense,
    ImmuneChangeDamageReduction,
    ImmuneBenefit,
    ImmuneHarm,
    ImmuneTargetContinueEffect,
    ImmuneImmediateDeath,
    Transformation,
    // 技能失效
    // InvalidSkill,
    // InvalidPassiveSkill,
}

public enum EffectTendency // 效果傾向
{
    None,
    Beneficial,
    harmful
}
public enum StackType // 疊加方式(未添加)
{
    Refresh,
    Overlay,
    Independent,
    Replace,
    AddDuration,
    CapAndRefresh
}

[CreateAssetMenu(menuName = "BattleGameObjects/ContinuedEffect")]
public class ContinuedEffect : ScriptableObject
{
    public Sprite EffectImage;
    public string EffectName;
    [TextArea]
    public string Introduse;

    public EffectTendency tendency;
    public bool CanImmune = true;
    public bool Removable = true;

    public int MaxOverlay = 1;
    public int Duration = 1;
    public bool endable = true;
    public bool endBySelf = true;

    public bool LimitedTimes = true;
    public int TriggerTimes;

    public bool logMessage = true;
    public List<HoldingEffect> holdingEffectEntrys;
    public List<ContinuedEffectEntry> continuedEffectEntrys;
}
