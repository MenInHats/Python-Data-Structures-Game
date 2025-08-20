using System;

namespace Main
{
  class Program
  {
    static void Main(string[] args)
    {   
        public var player1 = Player1Class();
        public var player2 = Player2Class();

        player1.takeDamage(3);

        Console.WriteLine("Player 1 took 3 Damage");
        Console.WriteLine("Player 1's Health", player1.health);

      Console.WriteLine("Hello World!");    
    }
  }

  class Player1Class {
    public string name = "Mark";
    public int health = 10;

    public void takeDamage(int damage) {
        this.health -= damage;
    }
  }

    class Player2Class {
    public string name = "Zach";
    public int health = 10;

    public void takeDamage(int damage) {
        this.health -= damage;
    }
  }
}