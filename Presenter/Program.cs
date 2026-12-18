using System;
using System.Windows.Forms;
using Core;
using DataAccessLayer;
using Ninject;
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

            Form1 view = new Form1();
            SimPresenter presenter = new SimPresenter(view, logic);

            Application.Run(view);
        }
    }
}