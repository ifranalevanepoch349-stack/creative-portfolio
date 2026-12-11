using System;
using System.Threading;

class Program
{
    static void Main()
    {
        Console.CursorVisible = false;
        Random rand = new Random();

        int width = 20;
        int height = 15;
        int maxLevel = 5;
        int levelGoal = 50;

        bool playAgain = true;

        while (playAgain)
        {
            int lives = 3;
            int score = 0;
            int level = 1;

            Console.Clear();
            Console.WriteLine("=== RIVER JOURNEY ===");
            Console.WriteLine();
            Console.WriteLine("Boat soraw: A / D ba Left / Right arrow");
            Console.WriteLine("# = rock (1 ta life kome jabe)");
            Console.WriteLine("$ = coin (+10 score)");
            Console.WriteLine("Mot " + maxLevel + " ta level, 3 ta life!");
            Console.WriteLine();
            Console.WriteLine("Enter the Key ...");
            Console.ReadLine();

            // Level loop
            while (lives > 0 && level <= maxLevel)
            {
                Console.Clear();
                Console.WriteLine("=== LEVEL " + level + " ===");
                Console.WriteLine("Goal: " + levelGoal + " distance");
                Console.WriteLine();
                Console.WriteLine("Ready? ENTER chap...");
                Console.ReadLine();
                Console.Clear();

                int boatX = width / 2;
                int distance = 0;

                // Level barle speed barbe
                int speed = 220 - (level * 30);

                // 3 ta rock ar 2 ta coin (array chara, alada alada variable)
                int rock1X = rand.Next(width);
                int rock1Y = -2;
                int rock2X = rand.Next(width);
                int rock2Y = -7;
                int rock3X = rand.Next(width);
                int rock3Y = -12;
                int coin1X = rand.Next(width);
                int coin1Y = -5;
                int coin2X = rand.Next(width);
                int coin2Y = -10;

                // Level 1 ar 2 te rock3 thakbena (level 3 theke ashbe)
                if (level < 3)
                {
                    rock3Y = -100;
                }

                while (lives > 0 && distance < levelGoal)
                {
                    // 1) Input
                    if (Console.KeyAvailable)
                    {
                        ConsoleKey key = Console.ReadKey(true).Key;

                        if (key == ConsoleKey.A || key == ConsoleKey.LeftArrow)
                        {
                            if (boatX > 0) boatX--;
                        }
                        else if (key == ConsoleKey.D || key == ConsoleKey.RightArrow)
                        {
                            if (boatX < width - 1) boatX++;
                        }
                    }

                    // 2) Shob item niche namao
                    rock1Y++;
                    rock2Y++;
                    coin1Y++;
                    coin2Y++;
                    if (level >= 3)
                    {
                        rock3Y++;
                    }

                    // 3) Collision check (boat ache sobar niche, row = height - 1)
                    if (rock1Y == height - 1 && rock1X == boatX)
                    {
                        lives--;
                        rock1Y = height;
                    }
                    if (rock2Y == height - 1 && rock2X == boatX)
                    {
                        lives--;
                        rock2Y = height;
                    }
                    if (rock3Y == height - 1 && rock3X == boatX)
                    {
                        lives--;
                        rock3Y = height;
                    }
                    if (coin1Y == height - 1 && coin1X == boatX)
                    {
                        score += 10;
                        coin1Y = height;
                    }
                    if (coin2Y == height - 1 && coin2X == boatX)
                    {
                        score += 10;
                        coin2Y = height;
                    }

                    // 4) Nodir niche chole gele abar upor theke shuru
                    if (rock1Y >= height)
                    {
                        rock1Y = -rand.Next(0, 4);
                        rock1X = rand.Next(width);
                    }
                    if (rock2Y >= height)
                    {
                        rock2Y = -rand.Next(0, 4);
                        rock2X = rand.Next(width);
                    }
                    if (rock3Y >= height && level >= 3)
                    {
                        rock3Y = -rand.Next(0, 4);
                        rock3X = rand.Next(width);
                    }
                    if (coin1Y >= height)
                    {
                        coin1Y = -rand.Next(0, 6);
                        coin1X = rand.Next(width);
                    }
                    if (coin2Y >= height)
                    {
                        coin2Y = -rand.Next(0, 6);
                        coin2X = rand.Next(width);
                    }

                    distance++;

                    // 5) Draw
                    Console.SetCursorPosition(0, 0);
                    Console.WriteLine("Level: " + level + "/" + maxLevel + "   Lives: " + lives + "   Score: " + score + "     ");
                    Console.WriteLine("Distance: " + distance + "/" + levelGoal + "     ");

                    // upor er border
                    string border = "+";
                    for (int i = 0; i < width; i++)
                    {
                        border = border + "-";
                    }
                    border = border + "+";
                    Console.WriteLine(border);

                    // nodi
                    for (int y = 0; y < height; y++)
                    {
                        string line = "|";

                        for (int x = 0; x < width; x++)
                        {
                            if (y == rock1Y && x == rock1X) line = line + "#";
                            else if (y == rock2Y && x == rock2X) line = line + "#";
                            else if (y == rock3Y && x == rock3X) line = line + "#";
                            else if (y == coin1Y && x == coin1X) line = line + "$";
                            else if (y == coin2Y && x == coin2X) line = line + "$";
                            else if (y == height - 1 && x == boatX) line = line + "U";
                            else line = line + "~";
                        }

                        line = line + "|";
                        Console.WriteLine(line);
                    }

                    // niche er border
                    Console.WriteLine(border);

                    Thread.Sleep(speed);
                }

                // Level shesh hole
                if (lives > 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("LEVEL " + level + " COMPLETE!");
                    level++;
                }
            }

            // Game shesh
            Console.WriteLine();
            if (lives <= 0)
            {
                Console.WriteLine("GAME OVER! Tumi level " + level + " e hereche. Score: " + score);
            }
            else
            {
                Console.WriteLine("YOU WIN! Shob " + maxLevel + " level shesh! Score: " + score);
            }

            Console.WriteLine();
            Console.WriteLine("Abar khelte ENTER chap, bondho korte Q likhe ENTER chap.");

            // jemon keyboard e chap porechilo shob muche felo
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
            }

            string answer = Console.ReadLine();
            if (answer == "q" || answer == "Q")
            {
                playAgain = false;
            }
        }

        Console.CursorVisible = true;
    }
}