using UnityEngine;

public class Player : MonoBehaviour
{
    private string playerName;
    private int health;
    private int maxHealth;
    private int attack;
    public int defense;
    private int gold;
    private Inventory inventory;

    /// <summary>
    /// Creates the player with starting stats.
    /// </summary>
    public Player(string name, int hp, int damage, int armor)
    {
        playerName = name;
        health = hp;
        maxHealth = hp;
        attack = damage;
        defense = armor;
        gold = 0;
        inventory = new Inventory();
    }

    /// <summary>
    /// Reduces player health.
    /// </summary>
    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health < 0)
        {
            health = 0;
        }

        Debug.Log(playerName + " has " + health + " health remaining.");
    }

    /// <summary>
    /// Adds gold to the player's total.
    /// </summary>
    public void CollectGold(int amount)
    {
        gold += amount;
        Debug.Log("Collected " + amount + " gold! Total gold: " + gold);
    }

    /// <summary>
    /// Adds an item and applies its bonuses.
    /// </summary>
    public void PickUpItem(Item item)
    {
        if (item == null)
        {
            Debug.Log("There is no item to collect.");
            return;
        }

        inventory.AddItem(item);

        attack += item.GetAttackBonus();
        defense += item.GetDefenseBonus();

        if (item.GetHealingAmount() > 0)
        {
            health += item.GetHealingAmount();

            if (health > maxHealth)
            {
                health = maxHealth;
            }
        }

        Debug.Log("Collected " + item.GetName() + "!");
        Debug.Log("Attack: " + attack + " | Defense: " + defense);
    }

    /// <summary>
    /// Attacks an enemy.
    /// </summary>
    public void AttackEnemy(Enemy enemy)
    {
        if (enemy == null || !enemy.IsAlive())
        {
            Debug.Log("There is no enemy to attack.");
            return;
        }

        int diceRoll = Random.Range(1, 21);

        Debug.Log(playerName + " rolls " + diceRoll + ".");

        if (diceRoll >= enemy.GetDefense())
        {
            enemy.TakeDamage(attack);
            Debug.Log("You hit " + enemy.GetName() + " for " + attack + " damage!");

            if (!enemy.IsAlive())
            {
                Debug.Log(enemy.GetName() + " has been defeated!");
            }
        }
        else
        {
            Debug.Log("You missed!");
        }
    }

   
    public bool IsAlive()
    {
        return health > 0;
    }


    public int GetDefense()
    {
        return defense;
    }

  
    public int GetHealth()
    {
        return health;
    }

   
    public string GetName()
    {
        return playerName;
    }


    public Inventory GetInventory()
    {
        return inventory;
    }


    public void Describe()
    {
        Debug.Log("=== " + playerName + " ===");
        Debug.Log("Health: " + health + "/" + maxHealth);
        Debug.Log("Attack: " + attack);
        Debug.Log("Defense: " + defense);
        Debug.Log("Gold: " + gold);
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
