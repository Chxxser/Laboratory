
using System;
using System.Windows.Forms;
using Logic;
using Ninject;
using WinForms;
using ConsoleApp;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            IKernel kernel =
                new StandardKernel(new SimpleConfigModule());

            ILogic logic = kernel.Get<ILogic>();

            Console.WriteLine("Выберите представление:");
            Console.WriteLine("1 — Консоль");
            Console.WriteLine("2 — WinForms");
            Console.WriteLine("3 — WPF");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    {
                        ConsoleView view = new ConsoleView();

                        PhonePresenter presenter =
                            new PhonePresenter(view, logic);

                        view.Run();
                        break;
                    }

                case "2":
                    {
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);

                        MainForm view = new MainForm();

                        PhonePresenter presenter =
                            new PhonePresenter(view, logic);

                        Application.Run(view);
                        break;
                    }

                case "3":
                    {
                        System.Windows.Application application =
                            new System.Windows.Application();

                        ViewModelManager manager =
                            new ViewModelManager(logic);

                        manager.ShowPhones();

                        application.Run();
                        break;
                    }

                default:
                    Console.WriteLine("Неверный выбор.");
                    break;
            }
        }
    }
}
