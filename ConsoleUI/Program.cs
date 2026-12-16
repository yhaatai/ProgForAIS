using Core;
using DataAccessLayer;
using Ninject;
using Shared;
using System;
using System.Xml.Linq;

namespace ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = ninjectKernel.Get<ILogic>(); // CRUD
            IBLogic bLogic = ninjectKernel.Get<IBLogic>(); // Бизнес функции
            while (true)
            {
                Console.Clear();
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
                    Console.ReadLine();
                    continue;
                }
                if (x == 1)
                {
                    Console.Write("введите имя: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Error: введите корректное имя");
                        Console.ReadLine();
                        continue;
                    }

                    Console.Write("введите возраст: ");
                    int age;
                    if (!int.TryParse(Console.ReadLine(), out age))
                    {
                        Console.WriteLine("Error: введите число");
                        Console.ReadLine();
                        continue;
                    }

                    Console.Write("введите пол (М или Ж): ");
                    string sex = Console.ReadLine();

                    logic.AddSims(name, age, sex);

                }
                else if (x == 2)
                {
                    Console.Write("введите ID: ");
                    var sims = logic.GetSims();
                    foreach (var sim in sims)
                    {
                        Console.WriteLine(sim.ToString());
                    }
                    int id;
                    if (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("Error: введите число");
                        Console.ReadLine();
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
                    Console.ReadLine();
                }
                else if (x == 4)
                {
                    var sims = logic.GetSims();
                    foreach (var sim in sims)
                    {
                        Console.WriteLine(sim.ToString());
                    }
                    Console.Write("введите ID: ");
                    int id;
                    if (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("Error: введите число");
                        Console.ReadLine();
                        continue;
                    }

                    Console.Write("введите новое имя: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Error: введите корректное имя");
                        Console.ReadLine();
                        continue;
                    }

                    Console.Write("введите новый возраст: ");
                    int age;
                    if (!int.TryParse(Console.ReadLine(), out age))
                    {
                        Console.WriteLine("Error: введите число");
                        Console.ReadLine();
                        continue;
                    }

                    Console.Write("введите новый пол (М или Ж): ");
                    string sex = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(sex))
                    {
                        Console.WriteLine("Error: введите корректный пол");
                        Console.ReadLine();
                        continue;
                    }

                    logic.UpdateSim(id, name, age, sex);
                }
                else if (x == 5)
                {
                    var simss = logic.GetSims();
                    foreach (var sim in simss)
                    {
                        Console.WriteLine(sim.ToString());
                    }
                    Console.Write("введите пол (М или Ж): ");
                    string sex = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(sex))
                    {
                        Console.WriteLine("Error: введите корректный пол");
                        continue;
                    }
                    var sims = bLogic.GetSex(sex);
                    foreach (var sim in sims)
                    {
                        Console.WriteLine(sim.ToString()); // Печатаем каждого
                    }
                    Console.ReadLine();
                }
                else if (x == 6)
                {
                    var sims = bLogic.GetAdult();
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
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("введите число от 1 до 6");
                    Console.ReadLine();
                }
                
            }
        }
    }
}
    