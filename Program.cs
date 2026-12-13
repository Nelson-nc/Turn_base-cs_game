using System;

namespace TurnBased
{
    class Program
    {
        static void Main(string[] args)
        {
            int playerHealthPoint = 40;
            int enemyHealthPoint = 20;

            int playerAttack = 5;
            int enemyAttack = 7;

            int healAmount = 5;

            Random random = new Random();

            while (playerHealthPoint > 0 && enemyHealthPoint > 0)
            {
                // player turn
                Console.WriteLine("\n[@@@@@@@@@@@@ Player turn @@@@@@@@@@@@]");
                Console.WriteLine("Player Hp: " + playerHealthPoint);
                Console.WriteLine("Enemy Hp: " + enemyHealthPoint);
                Console.Write("Enter 'a' (attack) or 'h' (heal): ");

                string? choice = Console.ReadLine();

                if (choice == "a")
                {
                    enemyHealthPoint -= playerAttack;
                    Console.WriteLine("\nPlayer attack enemy and deals " + playerAttack + " damage!\n");
                }
                else if (choice == "h")
                {
                    playerHealthPoint += healAmount;
                    Console.WriteLine("\nPlayer restores " + healAmount + " health points!\n");
                }
                else
                { 
                    int randChoice = random.Next(0, 2);

                    if (randChoice == 0)
                    {    
                        enemyHealthPoint -= playerAttack;
                        Console.WriteLine("\nPlayer attack enemy and deals " + playerAttack + " damage!\n");
                    }
                    else
                    {
                        playerHealthPoint += healAmount;
                        Console.WriteLine("\nPlayer restores " + healAmount + " health points!\n");
                    }

                    Console.WriteLine("\nYou are not serious\n");
                }

                //Enemy turn
                if (enemyHealthPoint > 0)
                {
                    Console.WriteLine("\n[@@@@@@@@@@@@ Enemy Turn @@@@@@@@@@@@]");
                    Console.WriteLine("Player Hp: " + playerHealthPoint);
                    Console.WriteLine("Enemy Hp: " + enemyHealthPoint);

                    int enemyChoice = random.Next(0, 2);

                    if (enemyChoice == 0)
                    {
                        playerHealthPoint -= enemyAttack;
                        Console.WriteLine("\nEnemy attacks and deals " + enemyAttack + " damage!\n");
                    }
                    else
                    {
                        enemyHealthPoint += healAmount;
                        Console.WriteLine("\nEnemy restores " + healAmount + " health points!\n");
                    }
                }
            }

            if (playerHealthPoint > 0)
            {
                Console.WriteLine("\ncongratulations, you have won!");
            }
            else
            {
                Console.WriteLine("\nYou Lost!");
            }
        }
    }
}
