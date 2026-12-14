using UnityEngine;

public class Item : MonoBehaviour
{
private string itemName;
private int attackBonus;
private int defenseBonus;
private int healingAmount;

public int GetDefenseBonus()
{
    return defenseBonus;
}
 public Item(string name, int attack, int defense, int healing)
    {
        this.itemName = name;
        this.attackBonus = attack;
        this.defenseBonus = defense;
        this.healingAmount = healing;
    }
    public string Describe ()
    {
        return itemName + ": +" + attackBonus + " Attack, +" + defenseBonus + " Defense, Heals " + healingAmount + " HP.";
    }
   
    public string GetName()
    {
        return itemName;
    }

    public int GetAttackBonus()
    {
        return defenseBonus;
    }

    public int GetHealingAmount()
    {
        return healingAmount;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
