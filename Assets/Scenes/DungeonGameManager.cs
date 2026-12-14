
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controls the dungeon, player, movement, combat, and endings.
/// </summary>
public class DungeonGame : MonoBehaviour
{
    private Player player;
    private Room currentRoom;
    private Room exitRoom;

    private Room[] rooms = new Room[10];
    private Room[] roomHistory = new Room[10];

    private int historyCount = 0;
    private bool gameOver = false;


    private void Start()
    {
        player = new Player("Hero", 100, 20, 12);

        BuildDungeon();

        currentRoom = rooms[0];

        Debug.Log("Welcome to The Forgotten Catacombs!");
        Debug.Log("Your adventure begins!");

        player.Describe();
        currentRoom.Describe();

        Debug.Log("W = Forward | S = Back");
        Debug.Log("A = Left | D = Right");
        Debug.Log("Space = Attack | G = Gold");
        Debug.Log("E = Item | I = Inventory | L = Look");
    }

    private void Update()
    {
        if (gameOver)
        {
            return;
        }

        if (!player.IsAlive())
        {
            LoseGame();
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            MoveForward();
        }

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            MoveBackward();
        }

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            ChooseBranch(0);
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            ChooseBranch(1);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AttackEnemy();
        }

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            CollectGold();
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            CollectItem();
        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            player.GetInventory().ListItems();
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            currentRoom.Describe();
        }

        if (!player.IsAlive())
        {
            LoseGame();
        }
    }

   
    private void BuildDungeon()
    {
        Item goblinSword = new Item("Goblin Sword", 5, 0, 0);
        Item skeletonShield = new Item("Bone Shield", 0, 3, 0);
        Item ogreClub = new Item("Ogre Club", 8, 0, 0);
        Item ancientArmor = new Item("Ancient Armor", 0, 5, 0);

        Room room1 = new Room(
            "Entrance Hall",
            "You enter the forgotten catacombs.",
            10, null, null);

        Room room2 = new Room(
            "Guard Chamber",
            "A goblin stands guard.",
            15,
            new Enemy("Goblin", 35, 8, 10, 1, goblinSword),
            null);

        Room room3 = new Room(
            "Crossroads",
            "Two passages lie ahead. A: Treasure Vault. D: Dark Passage.",
            0, null, null);

        Room room4 = new Room(
            "Treasure Vault",
            "An old chamber filled with forgotten riches.",
            50, null,
            new Item("Silver Ring", 2, 2, 0));

        Room room5 = new Room(
            "Crypt",
            "A skeleton rises from its burial ground.",
            10,
            new Enemy("Skeleton", 45, 10, 12, 2, skeletonShield),
            null);

        Room room6 = new Room(
            "Dark Passage",
            "Gold is scattered across the floor.",
            30, null, null);

        Room room7 = new Room(
            "Armory",
            "An ogre guards an abandoned weapons room.",
            20,
            new Enemy("Armory Ogre", 55, 12, 11, 1, ogreClub),
            new Item("Iron Helmet", 0, 2, 0));

        Room room8 = new Room(
            "Ogre's Lair",
            "A massive ogre blocks the way forward.",
            40,
            new Enemy("Ancient Ogre", 75, 15, 13, 2, ancientArmor),
            null);

        Room room9 = new Room(
            "Ancient Shrine",
            "A mysterious shrine contains a healing potion.",
            25, null,
            new Item("Health Potion", 0, 0, 25));

        Room room10 = new Room(
            "Forgotten Gate",
            "You have reached the exit!",
            0, null, null);

       
        rooms[0] = room1;
        rooms[1] = room2;
        rooms[2] = room3;
        rooms[3] = room4;
        rooms[4] = room5;
        rooms[5] = room6;
        rooms[6] = room7;
        rooms[7] = room8;
        rooms[8] = room9;
        rooms[9] = room10;

        room1.AddConnection(room2);
        room2.AddConnection(room3);

        // Branching paths.
        room3.AddConnection(room4);
        room3.AddConnection(room6);

        // Left path.
        room4.AddConnection(room5);
        room5.AddConnection(room8);

        // Right path.
        room6.AddConnection(room7);
        room7.AddConnection(room8);

        // Both paths reconnect.
        room8.AddConnection(room9);
        room9.AddConnection(room10);

        exitRoom = room10;
    }

   
    private bool CanLeaveRoom()
    {
        Enemy enemy = currentRoom.GetEnemy();

        if (enemy != null && enemy.IsAlive())
        {
            Debug.Log("Defeat the enemy before leaving this room!");
            return false;
        }

        return true;
    }

       private void MoveForward()
    {
        if (!CanLeaveRoom())
        {
            return;
        }

        if (currentRoom.GetConnectionCount() == 0)
        {
            Debug.Log("There are no more exits.");
            return;
        }

        if (currentRoom.GetConnectionCount() > 1)
        {
            Debug.Log("Choose a path! Press A for left or D for right.");
            return;
        }

        MoveToRoom(currentRoom.GetConnection(0));
    }

       private void ChooseBranch(int direction)
    {
        if (!CanLeaveRoom())
        {
            return;
        }

        if (currentRoom.GetConnectionCount() <= 1)
        {
            Debug.Log("There is no branch here. Press W to move forward.");
            return;
        }

        Room nextRoom = currentRoom.GetConnection(direction);

        if (nextRoom != null)
        {
            MoveToRoom(nextRoom);
        }
    }

   
    private void MoveBackward()
    {
        if (!CanLeaveRoom())
        {
            return;
        }

        if (historyCount == 0)
        {
            Debug.Log("You cannot go back any further.");
            return;
        }

        currentRoom = roomHistory[historyCount - 1];
        historyCount--;

        Debug.Log("You travel back.");

        currentRoom.Describe();
    }

 
    private void MoveToRoom(Room nextRoom)
    {
        if (historyCount < roomHistory.Length)
        {
            roomHistory[historyCount] = currentRoom;
            historyCount++;
        }

        currentRoom = nextRoom;

        Debug.Log("You enter " + currentRoom.GetName() + ".");

        currentRoom.Describe();

        if (currentRoom == exitRoom)
        {
            WinGame();
        }
    }

    private void AttackEnemy()
    {
        Enemy enemy = currentRoom.GetEnemy();

        if (enemy == null || !enemy.IsAlive())
        {
            Debug.Log("There is no enemy to attack.");
            return;
        }

        // Player attacks first.
        player.AttackEnemy(enemy);

        // Check whether the enemy was defeated.
        if (!enemy.IsAlive())
        {
            Debug.Log(enemy.GetName() + " has been defeated!");

            // Enemy drops its item into inventory.
            Item droppedItem = enemy.DropItem();

            if (droppedItem != null)
            {
                player.PickUpItem(droppedItem);
            }

            currentRoom.ClearEnemy();

            Debug.Log("The room is now clear!");
            return;
        }

        // Enemy attacks if it survived.
        enemy.Attack(player);

        if (!player.IsAlive())
        {
            LoseGame();
        }
    }


    private void CollectGold()
    {
        int amount = currentRoom.CollectGold();

        if (amount > 0)
        {
            player.CollectGold(amount);
        }
        else
        {
            Debug.Log("There is no gold to collect.");
        }
    }

 
    private void CollectItem()
    {
        Item item = currentRoom.CollectItem();

        if (item != null)
        {
            player.PickUpItem(item);
        }
        else
        {
            Debug.Log("There is no item to collect.");
        }
    }


    private void WinGame()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;

        Debug.Log("========================");
        Debug.Log("YOU WIN!");
        Debug.Log("You escaped the Forgotten Catacombs!");
        Debug.Log("========================");

        player.Describe();

        Debug.Log("Your collected items:");
        player.GetInventory().ListItems();
    }

    private void LoseGame()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;

        Debug.Log("========================");
        Debug.Log("GAME OVER");
        Debug.Log(player.GetName() + " has fallen in the dungeon.");
        Debug.Log("========================");
    }
}
