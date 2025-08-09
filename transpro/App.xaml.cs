using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Deployment.Application;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace Transpro
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public readonly static Logging Log = new Logging();
        static internal string GetVersion()
        {
            if (ApplicationDeployment.IsNetworkDeployed)
            {
                return ApplicationDeployment.CurrentDeployment.CurrentVersion.ToString();
            }

            return "Debug";
        }
        public App() : base()
        {
            this.Dispatcher.UnhandledException += Dispatcher_UnhandledException;
        }

        private void Dispatcher_UnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Write(e.Exception);
            e.Handled = true;
        }


        //Log log = Log.GetInstance();

        //public App()
        //{
        //    Startup += new StartupEventHandler(App_Startup); // Can be called from XAML 

        //    DispatcherUnhandledException += App_DispatcherUnhandledException; //Example 2 

        //    TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException; //Example 4 

        //}

        //void App_Startup(object sender, StartupEventArgs e)
        //{
        //    //Here if called from XAML, otherwise, this code can be in App() 
        //    AppDomain.CurrentDomain.FirstChanceException += CurrentDomain_FirstChanceException; // Example 1 
        //    AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException; // Example 3 
        //}

        //// Example 1 
        //void CurrentDomain_FirstChanceException(object sender, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
        //{
        //    MessageBox.Show("1. CurrentDomain_FirstChanceException");
        //    //ProcessError(e.Exception);   - This could be used here to log ALL errors, even those caught by a Try/Catch block 
        //}

        //// Example 2 
        //void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        //{
        //    MessageBox.Show("2. App_DispatcherUnhandledException");
        //    log.ProcessError(e.Exception);
        //    e.Handled = true;
        //}

        //// Example 3 
        //void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        //{
        //    MessageBox.Show("3. CurrentDomain_UnhandledException");
        //    var exception = e.ExceptionObject as Exception;
        //    log.ProcessError(exception);
        //    if (e.IsTerminating)
        //    {
        //        //Now is a good time to write that critical error file! 
        //        MessageBox.Show("Goodbye world!");
        //    }
        //}

        //// Example 4 
        //void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        //{
        //    MessageBox.Show("4. TaskScheduler_UnobservedTaskException");
        //    log.ProcessError(e.Exception);
        //    e.SetObserved();
        //}

        //// Example 5 
        //void WinFormApplication_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        //{
        //    MessageBox.Show("5. WinFormApplication_ThreadException");
        //    log.ProcessError(e.Exception);
        //}

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            //try
            //{
            //    if (e.Args.Length == 2)
            //    {
            //        Transpro.MainWindow.ImageFileName = e.Args[0];
            //        var file = new FileInfo(e.Args[1]);
            //        if (file.Extension == "xml")
            //        {
            //            Transpro.MainWindow.CurrentPAGEFileName = e.Args[1];
            //        }
            //        else
            //        {
            //            Transpro.MainWindow.CurrentTextFileName = e.Args[1];
            //        }
            //    }
            //    else
            //        Current.Shutdown();
            //}
            //catch
            //{
            //    Current.Shutdown();
            //}

        }
    }
}
