using System;

namespace Main
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create two players, Paramaters = Name, Weapon Action, Weapon Type
            Player player1 = new Player("Mark", "slashes", "sword");
            Player player2 = new Player("Zach", "throws", "axe");

            int winner = GameState(player1, player2);

            if (winner == 1)
            {
                System.Console.WriteLine($"The Winner is {player1.name}");
                System.Console.WriteLine($"{player1.name} Health: {player1.health}. {player2.name} Health: {player2.health}.");

            }
            else if (winner == 2)
            {
                System.Console.WriteLine($"The Winner is {player2.name}");
                System.Console.WriteLine($"{player1.name} Health: {player1.health}. {player2.name} Health: {player2.health}.");

            }
            else
            {
                System.Console.WriteLine("The Game is a draw!");
                System.Console.WriteLine($"{player1.name} Health: {player1.health}. {player2.name} Health: {player2.health}.");
            }
        }

        static public int GameState(Player player1, Player player2)
        {
            Random rnd = new Random();

            for (int i = 1; i < 100; i++)
            {
                // this if statement will give a random number between 1-12 and return a bool if the player has died, true = Alive
                if (player1.TakeDamage((rnd.Next(1, 13))))
                {
                    System.Console.WriteLine($"{player2.name}'s health is now {player2.health}!");
                    System.Console.WriteLine("");
                    if (player2.TakeDamage((rnd.Next(1, 13))))
                    {
                        System.Console.WriteLine($"{player1.name}'s health is now {player1.health}!");
                        System.Console.WriteLine("");
                        Console.WriteLine($"---------- End of round {i}! ----------");
                        System.Console.WriteLine("");
                    }
                    else
                    {
                        return 1;
                    }
                }
                else
                {
                    return 2;
                }
            }
            //to prevent errors during the round the backup will return 3 which will be a draw.
            return 3;

        }
    }

    class Player
    {
        public string name { get; set; }
        public int health { get; set; } = 100;
        Weapon playerWeapon;

        // Player Constructor
        public Player(string newName, string wepaonAction, string weaponType)
        {
            name = newName;
            playerWeapon = new Weapon(wepaonAction, weaponType);
        }

        public bool TakeDamage(int damage)
        {
            playerWeapon.Strike(damage, name);
            health -= damage;
            if (health < 0)
            {
                health = 0;
            }
            return IsAlive(health);
        }

        static public bool IsAlive(int playerHealth)
        {
            if (playerHealth <= 0) {
                return false;
            }
            else {
                return true;
            }
        }
    }

    class Weapon
    {
        public string weaponType = "sword";
        public string weaponAction = "slashes";

        public Weapon(string weaponAction, string weaponType)
        {
            this.weaponType = weaponType;
            this.weaponAction = weaponAction;
        }

        public void Strike(int damage, string playerName)
        {
            System.Console.WriteLine($"{playerName} {weaponAction} his {weaponType}! It causes {damage} damage!");
        }
    }
}

