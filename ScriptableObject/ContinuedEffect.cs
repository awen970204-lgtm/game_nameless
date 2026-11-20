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
    public HoldingEffectTType holdingEffectTType;
    public List<NeedState> targetNeeds;
    public ValueEntry targetValueEntry;
    public int value = 1;
    public float multiplier = 1f;
    public bool consumeTimes = false;
}
public enum HoldingEffectTType
{
    None,
    ImmuneDamage,
    ImmuneBenefit,
    ImmuneHarm,
    ChangeMaxHP,
    ChangeAttackPower,
    ChangeDamageMultiplier,
    ChangeHealPower,
    ChangeDefense,
    ChangeDamageReduction,
}

public enum EffectTendency
{
    None,
    Beneficial,
    harmful
}
public enum StackType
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
    public bool Removable = true;
    public int MaxOverlay = 1;
    public bool endable = true;
    public bool logMessage = true;

    public Trigger_Character endtrigger;
    public int Duration;
    public bool LimitedTimes = true;
    public int TriggerTimes;
    public List<HoldingEffect> holdingEffectEntrys;
    public List<ContinuedEffectEntry> continuedEffectEntrys;
}
