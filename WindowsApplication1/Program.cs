using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsApplication1
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            Application.EnableVisualStyles();//Frank's bug
            Application.SetCompatibleTextRenderingDefault(false);
            //Environment.SetEnvironmentVariable("tsrExcelProcessId", "");
            //upgrade settings if required
            try
            {
                if (Properties.Settings.Default.UpgradeRequired)
                {
                    Properties.Settings.Default.Upgrade();
                    //only upgrade if assembly version changes
                    Properties.Settings.Default.UpgradeRequired = false;
                }
            }
            catch
            {
                MessageBox.Show("Previous User Settings could not be restored/upgraded");
            }
            Application.Run(new MasterForm());
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            try
            {
                MessageBox.Show("Whoops!, Please send this message, the test script file, and trial# where this issue occurred to Tony Folen:\n\n"
                    + ex.Message + ex.StackTrace, "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            finally
            {
                //killExcelProcess();
                Application.Exit();
            }
        }

        public static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            string crashFileName = @"\\engfile6\Transfer\PublicDrop\TSR\crashData\TSR_Crash_" + Environment.UserName + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
            try
            {
                MessageBox.Show("Whoops! An unforseen error has occurred. This will be looked into asap.", "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                using (System.IO.StreamWriter w = System.IO.File.AppendText(crashFileName))
                {
                    w.WriteLine(e.Exception.Message);
                    w.WriteLine(e.Exception.StackTrace);
                    w.Close();
                }
                Application.Exit();
            }
            catch
            {
                Application.Exit();
            }
        }

        //private static void killExcelProcess()
        //{
        //    int procId = Int32.Parse(Environment.GetEnvironmentVariable("tsrExcelProcessId"));
        //    if (procId > 0)
        //    {
        //        try
        //        {
        //            Process excelProcess = Process.GetProcessById(procId);
        //            excelProcess.Kill();
        //        }
        //        catch
        //        { }
        //    }
        //}

    }
}