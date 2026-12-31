using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{

    [SerializeField] public string Name;
    [SerializeField] public string Description;
    [SerializeField] public int cost;
    [SerializeField] public int sellValue;

    [Header("Combat")]
    [SerializeField] public int Damage;
    [SerializeField] public int Heal;
    [SerializeField] public int FPRegen;
    [SerializeField] public Effects Effect;

    [SerializeField] public Action.PossibleTarget target;
    [SerializeField] public Action.ActionType type;
}
