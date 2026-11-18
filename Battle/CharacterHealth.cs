using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using System.Linq;
using Unity.VisualScripting;

public enum TeamID { Team1, Team2, Enemy }
public enum ActionType
{
    None,
    Card,
    Skill,
    PassiveSkill,
    ContinuedEffect,
}
[System.Serializable]
public class HoldingEffectEntrys
{
    public EffectInstance EffectSource;
    public List<EffectEntry> effectEntry;
}
// 掛在玩家上
public class CharacterHealth : MonoBehaviour
{
    [HideInInspector] public Player ownerPlayer;
    [HideInInspector] public CardCtrl usingCard;
    [HideInInspector] public CharacterHealth summoner;

    [Header("CharacterSystems")]
    public Character character_data;
    public TeamID team;
    public ContinuedEffectCtrl effectCtrl;
    public PassiveSkilCtrl passiveSkillCtrl;

    [Header("UI")]
    public Image highlightRenderer;
    public Image character_Picture;
    public Image character_illustration;

    public TMP_Text healthText;
    public Image healthImage;
    public Image whiteBufferImage;   // 扣血延遲（白）
    public Image greenBufferImage;   // 回血預增（綠）
    private float targetFill = 1f;
    private bool whiteMoving = false;
    private bool greenMoving = false;

    [SerializeField] private float mainSpeed = 8f;
    [SerializeField] private float bufferSpeed = 3f;
    [SerializeField] private float whiteDelay = 0.2f;
    private float whiteDelayTimer;

    public TMP_Text AttackPowerText;
    public TMP_Text DefenseText;
    public Transform stateArea;
    public Transform TipsArea;

    [Header("Long Press Settings")]
    [SerializeField] private float longPressTime = 0.8f;
    private bool isPressing;
    private float pressTimer;
    private bool longPressTriggered;

    // 角色數值
    [HideInInspector] public int level = 1;
    [HideInInspector] public int currentMaxHP;
    [HideInInspector] public int currentHealth;
    [HideInInspector] public int currentAttackPower;
    [HideInInspector] public int currentHealPower;
    [HideInInspector] public int currentDefense;
    [HideInInspector] public float currentDamageMultiplier;
    [HideInInspector] public float currentDamageReduction;
    [HideInInspector] public List<Skill> currentSkills = new List<Skill>();
    [HideInInspector] public List<PassiveSkill> currentPassiveSkills = new List<PassiveSkill>();
    [HideInInspector] public int DrawCardAtTurnStart = 1;

    [HideInInspector] public List<HoldingEffectEntrys> ActingEffectEntrys 
        = new List<HoldingEffectEntrys>();

    // 判定用數值
    [HideInInspector] public List<Skill> invalidSkills = new List<Skill>();
    [HideInInspector] public List<PassiveSkill> invalidPassiveSkills = new List<PassiveSkill>();
    [HideInInspector] public bool IsAlive = true;

    [HideInInspector] public ActionType LastAttackType;
    [HideInInspector] public int lastAttackDamage = 0;
    [HideInInspector] public CharacterHealth lastAttacker;

    [HideInInspector] public ActionType LastDamageType;
    [HideInInspector] public int lastBeAttackedDamage = 0;

    [HideInInspector] public ActionType LastHealType;
    [HideInInspector] public int lastHealAmount = 0;

    [HideInInspector] public CharacterHealth killer;
    [HideInInspector] public int EnterValue = 0;
    [HideInInspector] public Card.CARD_TYPE lastUsedCardType;
    // 單回合記數
    [HideInInspector] public int AttackValueInTrun = 0;
    [HideInInspector] public int DamageValueInTrun = 0;
    [HideInInspector] public int HealValueInTrun = 0;
    [HideInInspector] public int UseSkillTimesInTrun = 0;
    // 事件宣告
    public static event System.Action<CharacterHealth> Open_SkillBar;
    public static event System.Action<CharacterHealth,Skill> OnGetSkill;
    public static event System.Action<CharacterHealth,Skill> OnLoseSkill;
    public static event System.Action<CharacterHealth,PassiveSkill> OnGetPassiveSkill;
    public static event System.Action<CharacterHealth,PassiveSkill> OnLosePassiveSkill;

    void Awake()
    {
        effectCtrl = GetComponent<ContinuedEffectCtrl>();
        passiveSkillCtrl = GetComponent<PassiveSkilCtrl>();
    }
    void OnEnable()
    {
        TurnManager.OnRealTurnEnd += RemakeAmount;
        TurnManager.OnRealTurnEnd += CheckAlive;
        TurnManager.OnAnySkillBegin += handleSkillBegin;
        TurnManager.OnAnyPassiveSkillBegin += handlePassiveSkillBegin;
    } 
    void Start()
    {
        if (character_data == null)
        {
            Debug.LogError("no Character data!");
            return;
        }
        TurnManager.Instance?.Register(this);
        // 綁定角色數值
        character_Picture.sprite = character_data.characterPicture;
        character_Picture.enabled = true;
        character_illustration.sprite = character_data.characterIllustration;

        currentMaxHP = character_data.characterMaxHP;
        currentHealth = character_data.characterStartHP;
        currentAttackPower = character_data.attackPower;
        currentHealPower = character_data.healPower;
        currentDefense = character_data.defense;
        currentDamageMultiplier = character_data.damageMultiplier;
        currentDamageReduction = character_data.damageReduction;
        DrawCardAtTurnStart = character_data.drawCount;

        AttackPowerText.text = $"{currentAttackPower}";
        DefenseText.text = $"{currentDefense}";
        team = ownerPlayer.team;
        
        CharacterSelectionManager.Instance.SetCharacterLevel(this, level);
        UpdateHealthUI();
    }
    void OnDisable()
    {
        TurnManager.OnRealTurnEnd -= RemakeAmount;
        TurnManager.OnRealTurnEnd -= CheckAlive;
        TurnManager.OnAnySkillBegin -= handleSkillBegin;
        TurnManager.OnAnyPassiveSkillBegin -= handlePassiveSkillBegin;
    }
    
    void Update()
    {
        if (isPressing && !longPressTriggered)
        {
            pressTimer += Time.unscaledDeltaTime;

            if (pressTimer >= longPressTime)
            {
                longPressTriggered = true;
                Open_SkillBar.Invoke(this);
            }
        }

        UpdateHPBars();
    }
    private void UpdateHPBars()
    {
        if (healthImage == null) return;
        if (currentMaxHP > 0)
        {
            targetFill = Mathf.Clamp01((float)currentHealth / currentMaxHP);
        }
        else targetFill = 0;
        greenBufferImage.fillAmount = targetFill;

        // 主血條
        healthImage.fillAmount = Mathf.Lerp(
            healthImage.fillAmount,
            targetFill,
            Time.deltaTime * mainSpeed
        );

        // 扣血白條（延遲追）
        if (whiteBufferImage != null && whiteMoving)
        {
            if (whiteBufferImage.fillAmount > healthImage.fillAmount)
            {
                whiteDelayTimer += Time.deltaTime;

                if (whiteDelayTimer >= whiteDelay)
                {
                    whiteBufferImage.fillAmount = Mathf.Lerp(
                        whiteBufferImage.fillAmount,
                        healthImage.fillAmount,
                        Time.deltaTime * bufferSpeed
                    );
                }
            }
            else
            {
                // 主條追上時立即貼齊
                whiteBufferImage.fillAmount = healthImage.fillAmount;
                whiteDelayTimer = 0f;
                whiteMoving = false;
            }
        }

        // 回血綠條（被主條追）
        if (greenBufferImage != null && greenMoving)
        {
            if (greenBufferImage.fillAmount > healthImage.fillAmount)
            {
                // 等主條追上
            }
            else
            {
                greenBufferImage.fillAmount = healthImage.fillAmount;
                greenMoving = false;
            }
        }
    }

    #region OnPointer
    // Use Event Trigger
    public void OnPointerClick()
    {
        if (TurnManager.Instance.waitingForTarget && TurnManager.Instance.pendingUser?.team != TeamID.Enemy)
        {
            Debug.Log($"選擇角色:{character_data.characterName}({ownerPlayer.Player_nunber})");
            SkillClick();
        }
        if (TooltipUI.Instance.characterInformatuon.activeInHierarchy &&
            (TooltipUI.Instance.characterInformatuon.transform.GetChild(0).GetChild(1).GetComponent<TMP_Text>().text ==
                this.character_data.characterName))
        {
            TooltipUI.Instance.characterInformatuon.SetActive(false);
        }
        else
            TooltipUI.Instance.ShowCharacterInformation(this);

    }
    public void OnPointerEnter()
    {
        if (!TooltipUI.Instance.IsDragging)
            TooltipUI.Instance.ShowCharacterTooltip(this);
    }
    public void OnPointerDown()
    {
        isPressing = true;
        pressTimer = 0f;
        longPressTriggered = false;
    }
    public void OnPointerUp()
    {
        isPressing = false;
        pressTimer = 0f;
    }
    public void OnPointerExit()
    {
        isPressing = false;
        pressTimer = 0f;
        TooltipUI.Instance.HideTooltip();
    }
    
    #endregion

    private void RemakeAmount(Player player) // 刷新數值
    {
        AttackValueInTrun = 0;
        ownerPlayer.DrawCardsInTrun = 0;
        HealValueInTrun = 0;
        UseSkillTimesInTrun = 0;
    }
    private void CheckAlive(Player player) // 確認存活
    {
        if (currentHealth <= 0 && IsAlive)
        {
            IsAlive = false;
            if (usingCard != null)
            {
                var card = usingCard.card_data;

                ownerPlayer.hand.Remove(card);
                ownerPlayer.handUI.Remove(usingCard);
                
                WaitCardManager.Instance.UnregisterCard(usingCard);
                
                Destroy(usingCard);
            }
            // foreach(var skill in new List<Skill>(currentSkills))
            // {
            //     LoseSkill(skill);
            // }
            // foreach(var passiveSkill in new List<PassiveSkill>(currentPassiveSkills))
            // {
            //     LosePassiveSkill(passiveSkill);
            // }

            TurnManager.Instance.RaiseAnyCharacterDead(this);
            TurnManager.Instance?.Unregister(this);
            Debug.Log($"{character_data.characterName} 死亡");
        }
    }

    #region Character Acting
    public IEnumerator ReadyToAttact(int damage, CharacterHealth injured) // 攻擊前
    {
        yield return injured.TakeDamage(damage, this);
    }
    public IEnumerator TakeDamage(int damage, CharacterHealth attacker)// 受到傷害
    {
        attacker.lastAttackDamage = damage;
        attacker.AttackValueInTrun += damage;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, -currentMaxHP, currentMaxHP);
        lastBeAttackedDamage = damage;
        DamageValueInTrun += damage;
        lastAttacker = attacker;
        // 是否擊殺
        if (currentHealth <= 0) killer = attacker;
        
        // 顯示傷害
        Debug.Log($"{attacker.character_data.characterName} 對 {character_data.characterName} 造成 {damage} 點傷害");
        ownerPlayer.ShowFloatingText($"-{damage}", Color.red, this);
        UpdateHealthUI();
        TurnManager.Instance.RaiseAnyAttackEvent(attacker, this);


        yield return new WaitForSeconds(0.1f);
    }
    public void Heal(int amount)// 回血
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, -currentMaxHP, currentMaxHP);
        lastHealAmount = amount;
        HealValueInTrun += amount;
        // 顯示回血
        ownerPlayer.ShowFloatingText($"+{amount}", Color.green, this);
        UpdateHealthUI();
        TurnManager.Instance.RaiseAnyBeHealed(this);
        // 是否擊殺
        if (currentHealth > 0) killer = null;
    }
    public void ChangeMaxHP(int amount)// 變換血量最大值
    {
        int nowCurrentHealth = currentHealth;
        currentMaxHP += amount;
        currentHealth = Mathf.Clamp(currentHealth, -999, currentMaxHP);
        // 顯示變化
        int change = nowCurrentHealth - currentHealth;
        if (nowCurrentHealth > currentHealth) ownerPlayer.ShowFloatingText($"-{change}", Color.purple, this);
        UpdateHealthUI();

    }
    public void ConsumeHP(int amount)// 消耗血量
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, -currentMaxHP, currentMaxHP);
        // 顯示變化
        ownerPlayer.ShowFloatingText($"-{amount}", Color.purple, this);
        UpdateHealthUI();

        TurnManager.Instance.RaiseAnyConsumeHP(this);
    }
    public void CheckActingEffects() // 確認持續生效的效果
    {
        var (pendingMaxHP,
             pendingAttact,
             pendingDefense,
             pendingHealPower,
             pendingDamageMultiplier,
             pendingDamageReduction)
         = ( character_data.characterMaxHP,
             character_data.attackPower,
             character_data.defense,
             character_data.healPower,
             character_data.damageMultiplier,
             character_data.damageReduction);

        foreach(var AE in ActingEffectEntrys)
        {
            foreach(var effectEntry in AE.effectEntry)
            {
                foreach(var effect in effectEntry.effects)
                {
                    switch (effect.effectType)
                    {
                        case EffectType.ChangeMaxHP:
                            pendingMaxHP += effect.value;
                            break;
                    }
                }
            }
        }
    }
    private bool ImmuneDamage()
    {
        foreach(var AE in ActingEffectEntrys)
        {
            foreach(var effectEntry in AE.effectEntry)
            {
                foreach(var effect in effectEntry.effects)
                {
                    if (effect.effectType == EffectType.ImmuneDamage)
                    return true;
                }
            }
        }
        return false;
    }

    // 技能
    public void ChangeSkillTime(Skill skill, int time)
    {
        if (!currentSkills.Contains(skill))
        {
            Debug.Log($"角色未持有技能:{skill.skillName}");
            return;
        }

        var key = (this, skill);
        if (!TurnManager.Instance.skillUseCounter.ContainsKey(key))
            TurnManager.Instance.skillUseCounter[key] = 0;

        if (TurnManager.Instance.skillUseCounter[key] > 0)
            TurnManager.Instance.skillUseCounter[key] += time;
        if (TurnManager.Instance.skillUseCounter[key] <= 0)
            TurnManager.Instance.skillUseCounter[key] = 0;
        
    }
    public void GetSkill(Skill skill)
    {
        if (currentSkills.Contains(skill)) return;
        CharacterSelectionManager.Instance.SelectSkill(skill, this);
        CharacterSelectionManager.currentSelectingPlayer = null;
        OnGetSkill?.Invoke(this, skill);
    }
    public void LoseSkill(Skill skill)
    {
        if (!currentSkills.Contains(skill)) return;
        ReplySkill(skill);
        CharacterSelectionManager.Instance.RemoveSkill(skill, this);
        OnLoseSkill?.Invoke(this, skill);
    }
    public void InvalidSkill(Skill skill)
    {
        if (currentSkills.Contains(skill))
            invalidSkills.Add(skill);
    }
    public void ReplySkill(Skill skill)
    {
        if (invalidSkills.Contains(skill))
            invalidSkills.Remove(skill);
    }
    // 被動技能
    public void ChangePassiveSkillTime(PassiveSkill passive, int time)
    {
        if (!currentPassiveSkills.Contains(passive))
        {
            Debug.Log($"角色未持有技能:{passive.skillName}");
            return;
        }
        
        PassiveSkilCtrl psc = GetComponent<PassiveSkilCtrl>();
        var key = (this, passive);
        if (!psc.passiveUseCounter.ContainsKey(key))
            psc.passiveUseCounter[key] = 0;

        if (psc.passiveUseCounter[key] > 0)
            psc.passiveUseCounter[key] += time;
        if (psc.passiveUseCounter[key] <= 0)
            psc.passiveUseCounter[key] = 0;

        psc.PassiveFinish(passive);
    }
    public void GetPassiveSkill(PassiveSkill passive)
    {
        if (currentPassiveSkills.Contains(passive)) return;
        CharacterSelectionManager.Instance.SelectPassiveSkill(passive, this);
        CharacterSelectionManager.currentSelectingPlayer = null;
        OnGetPassiveSkill?.Invoke(this, passive);
    }
    public void LosePassiveSkill(PassiveSkill passive)
    {
        if (!currentPassiveSkills.Contains(passive)) return;
        ReplyPassiveSkill(passive);
        CharacterSelectionManager.Instance.RemovePassiveSkill(passive, this);
        OnLosePassiveSkill?.Invoke(this, passive);
    }
    public void InvalidPassiveSkill(PassiveSkill passive)
    {
        if (currentPassiveSkills.Contains(passive))
            invalidPassiveSkills.Add(passive);
    }
    public void ReplyPassiveSkill(PassiveSkill passive)
    {
        if (invalidPassiveSkills.Contains(passive))
            invalidPassiveSkills.Remove(passive);
    }
    
    private void handleSkillBegin(CharacterHealth character, Skill skill)
    {
        if (character != this || !currentSkills.Contains(skill)) return;

        StartCoroutine(SkillDisplay());
    }
    private void handlePassiveSkillBegin(CharacterHealth character, PassiveSkill skill)
    {
        if (character != this || !currentPassiveSkills.Contains(skill)) return;

        StartCoroutine(SkillDisplay());
    }
    private IEnumerator SkillDisplay()
    {
        character_illustration.gameObject.SetActive(true);
        yield return new WaitUntil(()=> TurnManager.Instance.waitingForAction);
        yield return new WaitForSeconds(0.5f);
        character_illustration.gameObject.SetActive(false);
    }
    public IEnumerator SpecialDisplay(SpecialEffects special, List<CharacterHealth> allTarget)// 顯示特效
    {
        if (special == SpecialEffects.None)
            yield break;

        GameObject ES = CharacterSelectionManager.Instance.effectSpecials[(int)special - 1];
        if (ES != null)
        {
            switch(special)
            {
                case SpecialEffects.OnDamage_Normal:
                case SpecialEffects.OnHeal_Normal:
                case SpecialEffects.buff:
                case SpecialEffects.debuff:
                    if (character_Picture.transform != null)
                    {
                        GameObject nes = Instantiate(ES, character_Picture.transform);
                        nes.SetActive(true);
                    }
                    break;
            }
        }
    }

    private void UpdateHealthUI()// 更新血量
    {
        if (healthText != null)
            healthText.text = $"{currentHealth}/{currentMaxHP}";

        float newFill = 0;
        if (currentMaxHP > 0)
        {
            newFill = Mathf.Clamp01((float)currentHealth / currentMaxHP);
        }

        if (newFill < healthImage.fillAmount)
        {
            if (whiteBufferImage != null && greenBufferImage != null)
            {
                whiteBufferImage.fillAmount = healthImage.fillAmount;
                greenBufferImage.fillAmount = newFill;
                whiteMoving = true;
            }
            Debug.Log($"{character_data.characterName}血量比例降低");
            
            whiteDelayTimer = 0;
            targetFill = newFill;
        }
        else if (newFill > healthImage.fillAmount)
        {
            if (whiteBufferImage != null && greenBufferImage != null)
            {
                whiteBufferImage.fillAmount = healthImage.fillAmount;
                greenBufferImage.fillAmount = newFill;
                greenMoving = true;
            }

        }
        targetFill = newFill;
    }
    
    #endregion

    #region Click

    public void SkillClick()
    {
        if (!IsAlive)
        {
            Debug.LogWarning("該角色已死亡");
            LogWarning.Instance.Warning("該角色已死亡");
            return;
        }
        if (TurnManager.Instance != null && TurnManager.Instance.waitingForTarget)
        {
            TurnManager.Instance.OnTargetToggled(this);
        }
    }

    public void ToggleHighlight(bool active)// 選中後改變顯示
    {
        if (highlightRenderer != null)
            highlightRenderer.enabled = active;
    }

    public void OpenSkillBar()// 開啟技能欄
    {
        Open_SkillBar?.Invoke(this);
    }

    #endregion
}
