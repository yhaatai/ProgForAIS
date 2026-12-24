using Core;
using DataAccessLayer;
using Ninject;
using Shared;
using System;
using System.Xml.Linq;

namespace ConsoleUI
{
    public class ConsoleView : IView
    {
        public event EventHandler AddClicked;
        public event EventHandler DeleteClicked;
        public event EventHandler ShowClicked;
        public event EventHandler UpdateClicked;
        public event EventHandler GetSexClicked;
        public event EventHandler GetAdultClicked;

        public string SimName { get; private set; }
        public string AgeText { get; private set; }
        public string Sex { get; private set; }
        public string IdText { get; private set; }

        public void SetSims(IEnumerable<SimDto> sims)
        {
            foreach (var s in sims)
            {
                Console.WriteLine($"Id: {s.Id}, {s.Name} — {s.Sex} ({s.Age} лет)");
            }
        }
        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("       УПРАВЛЕНИЕ СИМАМИ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Добавить сима");
                Console.WriteLine("2. Удалить сима по ID");
                Console.WriteLine("3. Показать всех симов");
                Console.WriteLine("4. Изменить сима по ID");
                Console.WriteLine("5. Найти по полу");
                Console.WriteLine("6. Показать совершеннолетних");
                Console.WriteLine("0. Выход");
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
                    SimName = Console.ReadLine();
                    Console.Write("введите возраст: ");
                    AgeText = Console.ReadLine();
                    Console.Write("введите пол (М или Ж): ");
                    Sex = Console.ReadLine();
                    AddClicked?.Invoke(this, EventArgs.Empty);
                }
                else if (x == 2)
                {
                    ShowClicked?.Invoke(this, EventArgs.Empty);
                    Console.Write("введите ID: ");
                    IdText = Console.ReadLine();
                    DeleteClicked?.Invoke(this, EventArgs.Empty);
                }
                else if (x == 3)
                {
                    ShowClicked?.Invoke(this, EventArgs.Empty);
                    Console.ReadLine();
                }
                else if (x == 4)
                {
                    ShowClicked?.Invoke(this, EventArgs.Empty);
                    Console.Write("введите ID: ");
                    IdText = Console.ReadLine();
                    Console.Write("введите новое имя: ");
                    SimName = Console.ReadLine();
                    Console.Write("введите новый возраст: ");
                    AgeText = Console.ReadLine();
                    Console.Write("введите новый пол (М или Ж): ");
                    Sex = Console.ReadLine();
                    UpdateClicked?.Invoke(this, EventArgs.Empty);
                }
                else if (x == 5)
                {
                    ShowClicked?.Invoke(this, EventArgs.Empty);
                    Console.Write("введите пол (М или Ж): ");
                    Sex = Console.ReadLine();
                    GetSexClicked?.Invoke(this, EventArgs.Empty);
                    Console.ReadLine();
                }
                else if (x == 6)
                {
                    ShowClicked?.Invoke(this, EventArgs.Empty);
                    GetAdultClicked?.Invoke(this, EventArgs.Empty);
                    Console.ReadLine();
                }
                else if (x == 0)
                {
                    return;
                }
                else
                {
                    Console.WriteLine("введите число от 0 до 6");
                    Console.ReadLine();
                }
            }
        }
    }
}

