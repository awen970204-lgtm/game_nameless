using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "BattleGameObjects/Character")]
public class Character : ScriptableObject
{
    // 角色類型
    public enum CharacterGender
    {
        ELSE,
        MALE,
        FEMALE,
    }
    public enum CharacterCamp
    {
        Travelers,
        Demons,
        Church,
        Pirates,
        Magicians,
        Empire,
    }

    public int serialNumber = 0; // 編號

    public CharacterGender characterGender;   //性別類型 
    public string characterName;           //角色名
    public Sprite characterPicture;        //角色表現圖
    public Sprite characterAvatar;         //角色頭貼
    public Sprite characterIllustration;
    public CharacterCamp characterCamp;
    public CharacterType characterJob;

    [Header("Amount")]
    public int characterMaxHP = 20;        // 血量上限
    public int characterStartHP = 20;      // 初始血量
    public int attackPower = 0;            // 攻擊力
    public int healPower = 0;              // 恢復力
    public int defense = 0;                // 防禦力
    public float damageMultiplier = 1f;    // 傷害加成(倍率)
    public float damageReduction = 0f;     // 傷害減免(定值)

    public int drawCount = 1;
    public int tauntLevel = 0;
    [Header("skills")]
    public List<Skill> skills;                 // 主動技能
    public List<PassiveSkill> passiveSkills;   // 被動技能
    [TextArea]
    public string backgroundStory;
}
public enum CharacterType
{
    Attacker,
    Denfener,
    Healer,
    Supporter,
}