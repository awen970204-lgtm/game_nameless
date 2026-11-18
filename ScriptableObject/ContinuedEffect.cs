using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ContinuedEffectEntry
{
    public Trigger_Character triggerCharacter;
    public TriggerTime triggerTime;
    public EffectEntry effectEntry;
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
    public List<EffectEntry> holdingEffectEntrys;
    public List<ContinuedEffectEntry> continuedEffectEntrys;
}
