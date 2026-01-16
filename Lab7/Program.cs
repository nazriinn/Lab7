using System.Collections.Generic;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

namespace Lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // TASK A
            static void TaskA()
            {
                Console.WriteLine("TASK A");
                Console.Write("Name: ");
                string name = Console.ReadLine();

                File.WriteAllText("ad.txt", name);
                Console.WriteLine("From file: " + File.ReadAllText("ad.txt"));
            }

            // TASK B
            static void TaskB()
            {
                Console.WriteLine("TASK B");
                List<string> list = new List<string>();

                for (int i = 0; i < 3; i++)
                {
                    Console.Write($"Line {i + 1}: ");
                    list.Add(Console.ReadLine());
                }

                File.WriteAllLines("text.txt", list);

                string[] lines = File.ReadAllLines("text.txt");
                Console.WriteLine("Lines:");
                for (int i = 0; i < lines.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {lines[i]}");
                }
                Console.WriteLine($"Total: {lines.Length}");
            }

            // TASK C
            static void TaskC()
            {
                Console.WriteLine("TASK C");
                string[] lines = File.ReadAllLines("text.txt");

                Console.WriteLine("Uppercase:");
                foreach (string line in lines)
                {
                    Console.WriteLine(line.ToUpper());
                }

                string text = string.Join("", lines).ToLower();
                int count = (text.Length - text.Replace("hello", "").Length) / 5;
                Console.WriteLine($"'hello' count: {count}");
            }

            // TASK D
            static void TaskD()
            {
                Console.WriteLine("TASK D");
                string file = "tasks.txt";

                if (!File.Exists(file))
                    File.Create(file).Close();

                while (true)
                {
                    Console.WriteLine("1.Add 2.View 3.Search 4.Exit");
                    Console.Write("Choose: ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("Task: ");
                        string task = Console.ReadLine();
                        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                        File.AppendAllText(file, $"{task} | {time}\n");
                        Console.WriteLine("Added!");
                    }

                    else if (choice == "2")
                    {
                        string[] lines = File.ReadAllLines(file);
                        for (int i = 0; i < lines.Length; i++)
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                    }

                    else if (choice == "3")
                    {
                        Console.Write("Word: ");
                        string word = Console.ReadLine().ToLower();
                        string[] lines = File.ReadAllLines(file);
                        for (int i = 0; i < lines.Length; i++)
                        {
                            if (lines[i].ToLower().Contains(word))
                                Console.WriteLine($"{i + 1}. {lines[i]}");
                        }
                    }

                    else if (choice == "4")
                        break;
                }
            }

            // GAME
            static void Game()
            {
                Console.WriteLine("GAME");
                string record = "record.txt";
                string best = "best.txt";

                if (!File.Exists(record))
                    File.Create(record).Close();
                if (!File.Exists(best))
                    File.Create(best).Close();

                while (true)
                {
                    Console.WriteLine("1.Play 2.Records 3.Best 4.Exit");
                    Console.Write("Choose: ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("Name: ");
                        string name = Console.ReadLine();
                        Random rand = new Random();
                        int number = rand.Next(1, 101);
                        int attempts = 0;

                        while (true)
                        {
                            Console.Write("Guess: ");
                            int guess = int.Parse(Console.ReadLine());
                            attempts++;

                            if (guess < number)
                                Console.WriteLine("Higher!");
                            else if (guess > number)
                                Console.WriteLine("Lower!");
                            else
                            {
                                Console.WriteLine($"Correct! {attempts} attempts");
                                break;
                            }
                        }

                        string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                        File.AppendAllText(record, $"{name} | {attempts} | {time}\n");

                        string bestContent = File.ReadAllText(best).Trim();
                        if (bestContent == "" || attempts < int.Parse(bestContent.Split('|')[1]))
                        {
                            File.WriteAllText(best, $"{name} | {attempts} | {time}\n");
                            Console.WriteLine("NEW RECORD!");
                        }
                    }

                    else if (choice == "2")
                    {
                        string[] lines = File.ReadAllLines(record);
                        for (int i = 0; i < lines.Length; i++)
                            Console.WriteLine($"{i + 1}. {lines[i]}");
                    }

                    else if (choice == "3")
                    {
                        Console.WriteLine(File.ReadAllText(best));
                    }

                    else if (choice == "4")
                        break;
                }
            }

            // MAIN
            static void Main()
            {
                while (true)
                {
                    Console.WriteLine("\nMENU");
                    Console.WriteLine("A.Task A  B.Task B  C.Task C  D.Task D  L.Game  E.Exit");
                    Console.Write("Choose: ");
                    string choice = Console.ReadLine().ToUpper();

                    if (choice == "A")
                        TaskA();
                    else if (choice == "B")
                        TaskB();
                    else if (choice == "C")
                        TaskC();
                    else if (choice == "D")
                        TaskD();
                    else if (choice == "L")
                        Game();
                    else if (choice == "E")
                    {
                        Console.WriteLine("Bye!");
                        break;
                    }
                }
            }
        }




    }

}
           









    
    