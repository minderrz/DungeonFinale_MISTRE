using UnityEngine;

public class Room : MonoBehaviour
{
    private string roomName;
    private string description;
    private int gold;
    private Enemy enemy;
    private Item item;
    private Room[] connectedRooms = new Room[2];
    private int connectionCount = 0;
    
    /// <summary>
    /// Creates a room with its details and contents.
    /// </summary>
    public Room(string name, string details, int goldAmount, Enemy roomEnemy, Item roomItem)
    {
        roomName = name;
        description = details;
        gold = goldAmount;
        enemy = roomEnemy;
        item = roomItem;
    }

    /// <summary>
    /// Describes the room and its contents.
    /// </summary>
    public void Describe()
    {
        Debug.Log("=== " + roomName + " ===");
        Debug.Log(description);

        if (gold > 0)
        {
            Debug.Log("Gold available: " + gold);
        }

        if (enemy != null && enemy.IsAlive())
        {
            Debug.Log("Enemy: " + enemy.Describe());
        }

        if (item != null)
        {
            Debug.Log("Item: " + item.Describe());
        }

        if (connectionCount > 0)
        {
          Debug.Log("Available exits:");

         for (int i = 0; i < connectionCount; i++)
              {
                 Debug.Log((i + 1) + ". " + connectedRooms[i].GetName());
              }
}
    }


   public void AddConnection(Room room)
    {
         if (connectionCount < connectedRooms.Length)
             {
                 connectedRooms[connectionCount] = room;
                 connectionCount++;
             }
    }

   
    public string GetName()
    {
        return roomName;
    }

   public Room GetConnection(int index)
{
    if (index >= 0 && index < connectionCount)
    {
        return connectedRooms[index];
    }

    return null;
}

    public int GetConnectionCount()
    {
        return connectionCount;
    }
    public Enemy GetEnemy()
    {
        return enemy;
    }

  
    public Item GetItem()
    {
        return item;
    }

   
    public int GetGold()
    {
        return gold;
    }

    
    public int CollectGold()
    {
        int collected = gold;
        gold = 0;
        return collected;
    }

    public Item CollectItem()
    {
        Item collected = item;
        item = null;
        return collected;
    }

   
    public void ClearEnemy()
    {
        enemy = null;
    } // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
