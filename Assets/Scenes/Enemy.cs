using UnityEngine;

public class Enemy : MonoBehaviour
{ private string enemyName;
    private int health;
    private int attack;
    public int defense;
    private int attackSpeed;
    private int attackCounter;
    private Item dropItem;

    /// <summary>
    /// Creates an enemy with its combat stats and drop item.
    /// </summary>
    public Enemy(string name, int hp, int damage, int armor, int speed, Item item)
    {
        enemyName = name;
        health = hp;
        attack = damage;
        defense = armor;
        attackSpeed = speed;
        dropItem = item;
        attackCounter = 0;
    }

    /// <summary>
    /// Reduces enemy health.
    /// </summary>
    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health < 0)
        {
            health = 0;
        }
    }

    /// <summary>
    /// Checks whether the enemy is alive.
    /// </summary>
    public bool IsAlive()
    {
        return health > 0;
    }

    /// <summary>
    /// Returns the enemy's name.
    /// </summary>
    public string GetName()
    {
        return enemyName;
    }

    /// <summary>
    /// Returns the enemy's current health.
    /// </summary>
    public int GetHealth()
    {
        return health;
    }

    /// <summary>
    /// Returns the enemy's defense.
    /// </summary>
    public int GetDefense()
    {
        return defense;
    }

    /// <summary>
    /// Attacks the player when its attack speed allows.
    /// </summary>
    public void Attack(Player player)
    {
        attackCounter++;

        if (attackCounter >= attackSpeed)
        {
            int diceRoll = Random.Range(1, 21);

            if (diceRoll >= player.GetDefense())
            {
                int damage = attack;

                player.TakeDamage(damage);

                Debug.Log(enemyName + " hits you for " + damage + " damage!");
            }
            else
            {
                Debug.Log(enemyName + " misses!");
            }

            attackCounter = 0;
        }
        else
        {
            Debug.Log(enemyName + " is preparing its next attack.");
        }
    }

    /// <summary>
    /// Returns the item dropped when the enemy is defeated.
    /// </summary>
    public Item DropItem()
    {
        return dropItem;
    }

    /// <summary>
    /// Describes the enemy.
    /// </summary>
    public string Describe()
    {
        return enemyName + " Health: " + health +
               " Attack: " + attack +
               "  Defense: " + defense;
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
