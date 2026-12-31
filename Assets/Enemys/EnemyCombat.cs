using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{

    public EnemyData Data;

    [SerializeField] Action[] Actions;
    [SerializeField] public int HP;
    [SerializeField] public int FP;
    [SerializeField] int MaxHP;
    [SerializeField] int MaxFP;
    [SerializeField] EnemyData.EnemyBehavior Behaviour;
    [SerializeField] public List<Effects> CurrentEffects;


    [Header("Stats")]
    [SerializeField] public int Vitality;
    [SerializeField] public int Mentality;
    [SerializeField] public int Fortitude;
    [SerializeField] public int PhysicalPower;
    [SerializeField] public int Nimbleness;
    [SerializeField] public int Brilliance;
    [SerializeField] public int Hope;

    [Header("Misc")]
    [SerializeField] CombatHandler CombatHandler;
    [SerializeField] DamageText DamageText;
    [SerializeField] float blinkInterval;

    Action ChosenAction;
    PlayerCombat TargetPlayer;
    EnemyCombat TargetEnemy;
    Animator Animator;
    SpriteRenderer SpriteRenderer;
    

    public void LoadData(EnemyData data)
    {
        Animator = GetComponent<Animator>();
        SpriteRenderer = GetComponent<SpriteRenderer>();

        //lodas the data into the enemy
        Data = data;
        HP = Data.HP; FP = Data.FP; MaxHP = Data.MaxHP; MaxFP = Data.MaxFP; Behaviour = Data.Behavior; Actions = Data.Actions;
        Vitality = data.Vitality; Mentality = data.Mentality; Fortitude = data.Fortitude; PhysicalPower = data.PhysicalPower; Nimbleness = data.Nimbleness; Brilliance = data.Brilliance; Hope = data.Hope;
        Animator.Play(data.AnimationClip.name);
        gameObject.name = data.name;
    }
    public void UseAction(Action action, List<Effects> PlayerEffects, PlayerCombat Player)
    {
        if (action.ActionEffect != null)
        {
            Effects effect = action.ActionEffect;
            CurrentEffects.Add(effect);
        }

        float ActualDamage = action.GetDamage(Player);
        if (CurrentEffects.Count != 0)
        {
            foreach (var effect in CurrentEffects)
            {
                ActualDamage = ActualDamage * effect.DamageResistanceMultiplier;
            }
        }
        if (PlayerEffects.Count != 0)
        {
            foreach (var effect in PlayerEffects)
            {
                ActualDamage = ActualDamage * effect.DamageMultiplier;
            }
        }

        switch (action.type)
        {
            case Action.ActionType.damage:
                HP -= (int)ActualDamage;
                DamageText ndam = Instantiate(DamageText, transform.position, Quaternion.identity);
                ndam.bounce(((int)ActualDamage), action.type);
                StartCoroutine(blink());
                break;
            case Action.ActionType.Heal:
                HP += (action.GetHeal(Player));
                DamageText nHeal = Instantiate(DamageText, transform.position, Quaternion.identity);
                nHeal.bounce(action.GetHeal(Player), action.type);
                break;
        }

        CheckDeath();
    }
    public void UseAction(Action action, List<Effects> PlayerEffects, EnemyCombat enemyCombat)
    {
        if (action.ActionEffect != null)
        {
            Effects effect = action.ActionEffect;
            CurrentEffects.Add(effect);
        }

        float ActualDamage = action.GetDamage(enemyCombat);
        if (CurrentEffects.Count != 0)
        {
            foreach (var effect in CurrentEffects)
            {

                ActualDamage = ActualDamage * effect.DamageResistanceMultiplier;

            }

        }
        if (PlayerEffects.Count != 0)
        {
            foreach (var effect in PlayerEffects)
            {
                ActualDamage = ActualDamage * effect.DamageMultiplier;
            }
        }

        switch (action.type)
        {
            case Action.ActionType.damage:
                HP -= (int)ActualDamage;
                DamageText ndam = Instantiate(DamageText, transform.position, Quaternion.identity);
                ndam.bounce(((int)ActualDamage), action.type);
                StartCoroutine(blink());
                break;
            case Action.ActionType.Heal:
                HP += (action.GetHeal(enemyCombat));
                DamageText nHeal = Instantiate(DamageText, transform.position, Quaternion.identity);
                nHeal.bounce(action.GetHeal(enemyCombat), action.type);
                break;
        }


        if (HP <= 0)
        {
            HP = 0;

            CombatHandler.EnemyDeath(this);
            Destroy(gameObject);
        }



        if (HP > MaxHP)
        {
            HP = MaxHP;
        }
    }

    public void UseItem(Item item)
    {
        if (item.Effect != null)
        {
            Effects effect = item.Effect;
            CurrentEffects.Add(effect);
        }

        float ActualDamage = item.Damage;
        if (CurrentEffects.Count != 0)
        {
            foreach (var effect in CurrentEffects)
            {
                ActualDamage = ActualDamage * effect.DamageResistanceMultiplier;
            }
        }

        switch (item.type)
        {
            case Action.ActionType.damage:
                HP -= (int)ActualDamage;
                DamageText ndam = Instantiate(DamageText, transform.position, Quaternion.identity);
                ndam.bounce(((int)ActualDamage), item.type);
                StartCoroutine(blink());
                break;
            case Action.ActionType.Heal:
                HP += (item.Heal);
                DamageText nHeal = Instantiate(DamageText, transform.position, Quaternion.identity);
                nHeal.bounce(item.Heal, item.type);
                break;
        }

        CheckDeath();
    }

    public void UseTurn(List<PlayerCombat> players , List<EnemyCombat> enemies)
    {
        //the enemys turn

        ChosenAction = Actions[0];
        TargetPlayer = players[0];
        TargetEnemy = enemies[0];

        foreach (var effect in CurrentEffects)
        {
            effect.duration--;
            if(effect.duration <= 0)
            {
                Debug.Log("s");
                CurrentEffects.Remove(effect);
            }
        }

        switch (Behaviour)
        {
            //checks how it should act
            case EnemyData.EnemyBehavior.Aggressive:
                AggresivAction(players, enemies);
                break;
            case EnemyData.EnemyBehavior.Defensive:
                DefensiveAction(players, enemies);
                break;
            case EnemyData.EnemyBehavior.Supportive:
                SupportivAction(players, enemies);
                break;
        }
        switch (ChosenAction.Target)
        {
            case Action.PossibleTarget.self:
                UseAction(ChosenAction, CurrentEffects, this);
                break;
            case Action.PossibleTarget.ally:
                TargetEnemy.UseAction(ChosenAction, CurrentEffects, this);
                break;
            case Action.PossibleTarget.enemy:
                TargetPlayer.UseAction(ChosenAction, CurrentEffects, this);
                CombatHandler.combatLog(gameObject.name + " uses " + ChosenAction.name + " on " + TargetPlayer.name);
                break;
        }

    }

    void AggresivAction(List<PlayerCombat> players, List<EnemyCombat> enemies)
    {
        foreach (var action in Actions)
        {
            if (action.GetDamage(this) > ChosenAction.GetDamage(this) && action.FPCost <= FP)
            {
                ChosenAction = action;
            }
        }
        foreach (var player in players)
        {
            if (player.HP > TargetPlayer.HP)
            {
                TargetPlayer = player;
            }
        }
        if (ChosenAction.FPCost > FP)
        {
            foreach (var action in Actions)
            {
                if (action.FPCost <= FP)
                {
                    ChosenAction = action;
                }
            }
        }
    }

    void DefensiveAction(List<PlayerCombat> players, List<EnemyCombat> enemies)
    {
        Action ChosenAction = Actions[0];
        PlayerCombat TargetPlayer = players[0];
        EnemyCombat TargetEnemy = enemies[0];
        TargetPlayer = players[Random.Range(0, players.Count)];
        if (Random.Range(0, 2) == 0)
        {
            foreach (var action in Actions)
            {
                if (action.ActionEffect.DamageResistanceMultiplier <= ChosenAction.ActionEffect.DamageResistanceMultiplier)
                {
                    ChosenAction = action;
                }
            }
        }
        else
        {
            foreach (var action in Actions)
            {
                if (action.GetDamage(this) > ChosenAction.GetDamage(this) && action.FPCost <= FP)
                {
                    ChosenAction = action;
                }
            }
            TargetPlayer.UseAction(ChosenAction, CurrentEffects, this);
        }
        if (ChosenAction.FPCost > FP)
        {
            foreach (var action in Actions)
            {
                if (action.FPCost <= FP)
                {
                    ChosenAction = action;
                }
            }
        }
    }

    void SupportivAction(List<PlayerCombat> players, List<EnemyCombat> enemies)
    {
        Action ChosenAction = Actions[0];
        PlayerCombat TargetPlayer = players[0];
        EnemyCombat TargetEnemy = enemies[0];
        foreach (var enemy in enemies)
        {
            if (enemy.HP < TargetEnemy.HP && enemy.HP < enemy.HP / 2)
            {
                TargetEnemy = enemy;
            }
        }
        if (TargetEnemy.HP < TargetEnemy.MaxHP / 2)
        {
            foreach (var action in Actions)
            {
                if (action.GetHeal(this) > ChosenAction.GetHeal(this))
                {
                    ChosenAction = action;
                }
            }
        }
        else if (Random.Range(0, 2) == 0)
        {
            foreach (var action in Actions)
            {
                if (action.ActionEffect.DamageResistanceMultiplier <= ChosenAction.ActionEffect.DamageResistanceMultiplier && action.FPCost <= FP)
                {
                    ChosenAction = action;
                }
            }
        }
        else
        {
            foreach (var action in Actions)
            {
                if (action.GetDamage(this) > ChosenAction.GetDamage(this))
                {
                    ChosenAction = action;
                }
            }
            TargetPlayer.UseAction(ChosenAction, CurrentEffects, this);
        }
        if (ChosenAction.FPCost > FP)
        {
            foreach (var action in Actions)
            {
                if (action.FPCost <= FP)
                {
                    ChosenAction = action;
                }
            }
        }
    }

    void CheckDeath()
    {
        if (HP <= 0)
        {
            HP = 0;
            CombatHandler.EnemyDeath(this);
            Destroy(gameObject);
        }

        if (HP > MaxHP)
        {
            HP = MaxHP;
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
