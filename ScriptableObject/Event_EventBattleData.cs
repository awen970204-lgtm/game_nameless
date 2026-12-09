using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Event/Battle")]
public class EventBattleData : ScriptableObject
{
    public bool FixedLevel = false;
    public bool Fixedteammate = false;
    public List<CharacterEntry> teammates;
    public int teammateLevel;

    public List<CharacterEntry> enemys;
    public int enemyLevel;
    public Card[] enemyCards;

    public bool recordBattle = true;
    public BattleOver[] battleOvers;
}

[System.Serializable]
public class CharacterEntry
{
    public Character character;
    public List<ContinuedEffect> startContinueEffect;
}

[System.Serializable]
public class BattleOver
{
    public BattleResult result;
    public List<EventEffectEntry> eventEffectEntries;
}
public enum BattleResult
{
    None,
    Victory,
    Defeat,
}

