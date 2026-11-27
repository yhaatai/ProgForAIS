using Core;
using System;
using System.Xml.Linq;

namespace ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            Logic logic = new Logic();
            logic.AddSims("Майдар", 20, "М");
            logic.AddSims("Коля", 20, "М");
            logic.AddSims("Надя", 15, "Ж");ц

            while (true)
            {
                Console.WriteLine("");
                Console.WriteLine("========================================");
                Console.WriteLine("       УПРАВЛЕНИЕ СИМАМИ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Добавить сима");
                Console.WriteLine("2. Удалить сима по ID");
                Console.WriteLine("3. Показать всех симов");
                Console.WriteLine("4. Изменить сима по ID");
                Console.WriteLine("5. Найти по полу");
                Console.WriteLine("6. Показать совершеннолетних");
                Console.Write("Выберите действие: ");

                int x;
                if (!int.TryParse(Console.ReadLine(), out x))
                {
                    Console.WriteLine("Error: введите число!");
                    continue;
                }
                if (x == 1)
                {
                    Console.Write("введите имя: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Error: введите корректное имя");
                        continue;
                    }

                    Console.Write("введите возраст: ");
                    int age;
                    if (!int.TryParse(Console.ReadLine(), out age))
                    {
                        Console.WriteLine("Error: введите число");
                        continue;
                    }

                    Console.Write("введите пол: ");
                    string sex = Console.ReadLine();

                    logic.AddSims(name, age, sex);

                }
                else if (x == 2)
                {
                    Console.Write("введите ID: ");
                    int id;
                    if (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("Error: введите число");
                        continue;
                    }
                    logic.RemoveSims(id);
                }
                else if (x == 3)
                {
                    var sims = logic.GetSims();
                    foreach (var sim in sims)
                    {
                        Console.WriteLine(sim.ToString());
                    }
                }
                else if (x == 4)
                {
                    Console.Write("введите ID");
                    int id;
                    if (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("Error: введите число");
                        continue;
                    }

                    Console.Write("введите новое имя: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Error: введите корректное имя");
                        continue;
                    }

                    Console.Write("введите новый возраст: ");
                    int age;
                    if (!int.TryParse(Console.ReadLine(), out age))
                    {
                        Console.WriteLine("Error: введите число");
                        continue;
                    }

                    Console.Write("введите новый пол: ");
                    string sex = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(sex))
                    {
                        Console.WriteLine("Error: введите корректный пол");
                        continue;
                    }

                    logic.UpdateSim(id, name, age, sex);
                }
                else if (x == 5)
                {
                    Console.Write("введите пол: ");
                    string sex = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(sex))
                    {
                        Console.WriteLine("Error: введите корректный пол");
                        continue;
                    }
                    var sims = logic.GetSex(sex);
                    foreach (var sim in sims)
                    {
                        Console.WriteLine(sim.ToString()); // Печатаем каждого
                    }
                }
                else if (x == 6)
                {
                    var sims = logic.GetAdult();
                    if (sims.Count == 0)
                    {
                        Console.WriteLine("совершеннолетних нет.");
                    }
                    else
                    {
                        foreach (var sim in sims)
                        {
                            Console.WriteLine(sim.ToString());
                        }
                    }
                }
                else
                {
                    Console.WriteLine("введите число от 1 до 6");
                }
            }
        }
    }
}
    