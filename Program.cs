Console.WriteLine("Hello, World!");
﻿using System;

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
                Console.WriteLine("-- Player turn --");
                Console.WriteLine("Player Hp: " + playerHealthPoint);
                Console.WriteLine("Enemy Hp: " + enemyHealthPoint);
                Console.WriteLine("Enter 'a' (attack) or 'h' (heal).");

                string choice = Console.ReadLine();

                while ((choice != "a") || (choice != "h"))
                { 
                    Console.WriteLine("Unknown Choice your Turn is over");
                }

                if (choice == "a")
                {
                    enemyHealthPoint -= playerAttack;
                    Console.WriteLine("Player attack enemy and deals " + playerAttack + " damage!");
                }
                else
                {
                    playerHealthPoint += healAmount;
                    Console.WriteLine("Player restores " + healAmount + " health points!");
                }

                //Enemy turn
                if (enemyHealthPoint > 0)
                {
                    Console.WriteLine("-- Enemy Turn --");
                    Console.WriteLine("Player Hp: " + playerHealthPoint);
                    Console.WriteLine("Enemy Hp: " + enemyHealthPoint);

                    int enemyChoice = random.Next(0, 2);

                    if (enemyChoice == 0)
                    {
                        playerHealthPoint -= enemyAttack;
                        Console.WriteLine("Enemy attacks and deals " + enemyAttack + " damage!");
                    }
                    else
                    {
                        enemyHealthPoint += healAmount;
                        Console.WriteLine("Enemy restores " + healAmount + " health points!");
                    }
                }
            }

            if (playerHealthPoint > 0)
            {
                Console.WriteLine("congratulations, you have won!");
            }
            else
            {
                Console.WriteLine("You Lost!");
            }
        }
    }
}
