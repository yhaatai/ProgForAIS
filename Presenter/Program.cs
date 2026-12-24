    using System;
    using System.Windows.Forms;
    using Core;
    using DataAccessLayer;
    using Ninject;
    using ConsoleUI;
    using Shared;
    using WinFormsApp1;
namespace Presenter
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = ninjectKernel.Get<ILogic>();

            Console.WriteLine("Выберите представление:");
            Console.WriteLine("1. WinForms");
            Console.WriteLine("2. Консоль");
            Console.Write("Выбор: ");
            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Error: введите число!");
                Console.ReadLine();
            }

            if (choice == 1)
            {
                Form1 view = new Form1();
                SimPresenter presenter = new SimPresenter(view, logic);
                Application.Run(view);
            }
            else if (choice == 2)
            {
                ConsoleView view = new ConsoleView();
                SimPresenter presenter = new SimPresenter(view, logic);
                view.Run();
            }
            else
            {
                Console.WriteLine("Выберите 1 или 2");
                Console.ReadLine();
            }
        }
    }
}