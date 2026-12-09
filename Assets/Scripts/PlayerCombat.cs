using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] public List<Action> Actions;
    [SerializeField] public int HP;
    [SerializeField] public int FP;
    [SerializeField] public int MaxHP;
    [SerializeField] public int MaxFP;
    [SerializeField] public List<Effects> CurrentEffects;
    public int[] FriendLevel;

    [Header("Level Stats")]
    [SerializeField] public int Vitality;
    [SerializeField] public int Mentality;
    [SerializeField] public int Fortitude;
    [SerializeField] public int PhysicalPower;
    [SerializeField] public int Nimbleness;
    [SerializeField] public int Brilliance;
    [SerializeField] public int Hope;

    [Header("Inventory")]
    [SerializeField] public Item[] inventory = new Item[10];

    [Header("Misc")]
    [SerializeField] public string PlayerName;
    [SerializeField] GameObject EffectHolder;
    [SerializeField] Vector2 EffectOffset;
    [SerializeField] int ListSize = 5;
    [SerializeField] public AnimationClip IdleAnimation;
    [SerializeField] DamageText DamageText;
    [SerializeField] float blinkInterval;

    public bool IsDead = false;


    Canvas Canvas;
    PlayerDataHandler PlayerDataHandler;
    public Animator Animator;
    SpriteRenderer SpriteRenderer;

    private void Awake()
    {
        Canvas = GetComponent<Canvas>();
        Animator = GetComponent<Animator>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        UpdateEffects();
    }

    private void Start()
    {
        PlayerDataHandler = GetComponentInParent<PlayerDataHandler>();
        Animator.Play(IdleAnimation.name);

    }

    public void UseAction(Action action, List<Effects> UsersEffects, EnemyCombat enemy)
    {  
        //is called by the user to effect the player
        if(action.ActionEffect != null)
        {
            Effects effect = ScriptableObject.CreateInstance<Effects>();
            effect.copyFrom(action.ActionEffect);
            CurrentEffects.Add(effect);
        }

        UpdateEffects();

        float ActualDamage = action.GetDamage(enemy);
        if (CurrentEffects.Count != 0)
        {
            foreach (var effect in CurrentEffects)
            {
                
                ActualDamage = ActualDamage * effect.DamageResistanceMultiplier * effect.DamageMultiplier;

            }
        }

        if (UsersEffects.Count != 0)
        {
            foreach (var effect in UsersEffects)
            {
                ActualDamage = ActualDamage * effect.DamageMultiplier;
            }
        }

        switch (action.type)
        {
            case Action.ActionType.damage:
                HP -= (int)ActualDamage;
                DamageText ndam = Instantiate(DamageText, transform.position, Quaternion.identity);
                ndam.bounce(((int)ActualDamage), action.type == Action.ActionType.Heal);
                StartCoroutine(blink());
                break;
            case Action.ActionType.Heal:
                Heal(action.GetHeal(enemy));
                DamageText nHeal = Instantiate(DamageText, transform.position, Quaternion.identity);
                nHeal.bounce(action.GetHeal(enemy), action.type == Action.ActionType.Heal);
                break;
        }


        //hurts the player and clamps the health
        if (HP <= 0)
        {
            HP = 0;
            IsDead = true;
            PlayerDataHandler.UpdateData();
        }


    }

    public void UseAction(Action action, List<Effects> UsersEffects, PlayerCombat Player)
    {
        //is called by the user to effect the player
        if (action.ActionEffect != null)
        {
            Effects effect = ScriptableObject.CreateInstance<Effects>();
            effect.copyFrom(action.ActionEffect);
            CurrentEffects.Add(effect);
        }

        UpdateEffects();

        float ActualDamage = action.GetDamage(Player);
        if (CurrentEffects.Count != 0)
        {
            foreach (var effect in CurrentEffects)
            {

                ActualDamage = ActualDamage * effect.DamageResistanceMultiplier * effect.DamageMultiplier;

            }
        }

        if (UsersEffects.Count != 0)
        {
            foreach (var effect in UsersEffects)
            {
                ActualDamage = ActualDamage * effect.DamageMultiplier;
            }
        }

        //hurts the player and clamps the health
        switch (action.type)
        {
            case Action.ActionType.damage:
                HP -= (int)ActualDamage;
                DamageText ndam = Instantiate(DamageText, transform.position, Quaternion.identity);
                ndam.bounce(((int)ActualDamage), action.type == Action.ActionType.Heal);
                StartCoroutine(blink());
                break;
            case Action.ActionType.Heal:
                Heal(action.GetHeal(Player));
                DamageText nHeal = Instantiate(DamageText, transform.position, Quaternion.identity);
                nHeal.bounce(action.GetHeal(Player), action.type == Action.ActionType.Heal);
                break;
        }
    }

    public void UseFP(int amount)
    {
        FP -= amount;
        PlayerDataHandler.UpdateData();
    }   

    public void Heal(int amount)
    {
        
        HP += amount;
        if (HP <= 0)
        {
            HP = 0;
            IsDead = true;
            PlayerDataHandler.UpdateData();
        }
        else
        {
            IsDead = false;
        }
        if (HP > MaxHP)
        {
            HP = MaxHP;
        }
    }

    void UpdateEffects()
    {
        //places the effects by the charachter
        int rows = 1;
        Vector2 offset = Vector2.zero;
        foreach (var effect in CurrentEffects)
        {
            if((int)(offset.x/ListSize) >= rows) 
            { 
                offset.y += EffectOffset.y;
                offset.x = 0;
                rows++;
            }
            Instantiate(effect.Icon, EffectHolder.transform.position + new Vector3(offset.x, offset.y, 0), Quaternion.identity, EffectHolder.transform);
            offset.x += EffectOffset.x;
        }
    }


    IEnumerator blink()
    {
        for (var i = 0; i < 3; i++)
        {
            SpriteRenderer.enabled = false;
            yield return new WaitForSeconds(blinkInterval);
            SpriteRenderer.enabled = true;
            yield return new WaitForSeconds(blinkInterval);
        }
    }
}
