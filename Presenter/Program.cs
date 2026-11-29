using System;
using System.Windows.Forms;
using Logic;
using Ninject;
using WinForms;
using ConsoleApp;
using Presenter.ViewModels;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();

            System.Console.WriteLine("Выберите представление:");
            System.Console.WriteLine("1 — Консоль");
            System.Console.WriteLine("2 — WinForms");
            System.Console.WriteLine("3 — WPF");
            System.Console.Write("Ваш выбор: ");
            string choice = System.Console.ReadLine();

            if (choice == "1")
            {
                ConsoleView consoleView = new ConsoleView();
                PhonePresenter presenter = new PhonePresenter(consoleView, logic);
                consoleView.Run();
            }
            else if (choice == "2")
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                MainForm view = new MainForm();
                PhonePresenter presenter = new PhonePresenter(view, logic);
                Application.Run(view);
            }
            else if (choice == "3")
            {
                System.Windows.Application wpfApplication = new System.Windows.Application();
                ViewModelManager manager = new ViewModelManager(logic);
                manager.ShowPhones();
                wpfApplication.Run();
            }
            else System.Console.WriteLine("Неверный выбор. Завершение работы.");
        }
    }
}