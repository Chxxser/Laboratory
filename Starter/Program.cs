using System;
using System.Windows.Forms;
using ConsoleApp;
using Logic;
using Ninject;
using Presenter;
using WinForms;

namespace Starter
{
    /// <summary>
    /// Главный класс запуска приложения
    /// </summary>
    internal static class Program
    {
        [STAThread]
        /// <summary>
        /// Главная точка входа в приложение. Инициализирует DI-контейнер и запускает выбранное представление
        /// </summary>
        static void Main()
        {
            IKernel kernel = new StandardKernel(new SimpleConfigModule());
            ILogic logic = kernel.Get<ILogic>();
            ViewModelManager manager = new ViewModelManager(logic);

            Console.WriteLine("Выберите представление (MVVM):");
            Console.WriteLine("1 — Консоль");
            Console.WriteLine("2 — WinForms");
            Console.WriteLine("3 — WPF");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    {
                        PhoneViewModel vm = manager.CreatePhoneViewModel();
                        ConsoleView view = new ConsoleView(vm);
                        view.Run();
                        break;
                    }

                case "2":
                    {
                        Application.EnableVisualStyles();
                        Application.SetCompatibleTextRenderingDefault(false);

                        PhoneViewModel vm = manager.CreatePhoneViewModel();
                        MainForm view = new MainForm(vm);
                        Application.Run(view);
                        break;
                    }

                case "3":
                    {
                        System.Windows.Application application = new System.Windows.Application();

                       
                        WPF.ViewManager viewManager = new WPF.ViewManager(manager);                    
                        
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