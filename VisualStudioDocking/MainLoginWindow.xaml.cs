using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

using System.IO;
using System.Linq;
using System.Windows.Shapes;
using System.Collections.Generic;
using System.Security.Principal;
using System.Management;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using BespokeFusion;
using VisualStudioDocking.Model;
using System.Xml.Linq;
using Telerik.Windows.Controls.ColorEditor.Pad;
using Spire.Pdf.Exporting.XPS.Schema;

namespace VisualStudioDocking
{
    /// <summary>
    /// MainLoginWindow.xaml 的互動邏輯
    /// </summary>


    public class InternetAvailability
    {
        [DllImport("wininet.dll")]
        private extern static bool InternetGetConnectedState(out int description, int reservedValue);

        public static bool IsInternetAvailable()
        {
            int description;
            return InternetGetConnectedState(out description, 0);
        }
    }
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainLoginWindow : Window
    {
        public MainLoginWindow()
        {
            InitializeComponent();

            try
            {
                int mainThreadId;
                mainThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId;
                //MaterialMessageBox.Show("mainThreadId! " + mainThreadId);


                if (ToolsShared.GetRegistData("DB_NAME") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("DB_NAME")) == false)
                    MyStaticValues.資料庫名稱 = ToolsShared.GetRegistData("DB_NAME");


                if (ToolsShared.GetRegistData("SERVER_ENGINE") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("SERVER_ENGINE")) == false)
                    MyStaticValues.連線主機 = ToolsShared.GetRegistData("SERVER_ENGINE");

                if (ToolsShared.GetRegistData("SERVER_PORT") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("SERVER_PORT")) == false)
                    MyStaticValues.連線埠口 = int.Parse(ToolsShared.GetRegistData("SERVER_PORT"));


                if (ToolsShared.GetRegistData("PRINTER_IP") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("PRINTER_IP")) == false)
                    MyStaticValues.印表機IP = ToolsShared.GetRegistData("PRINTER_IP");

                if (ToolsShared.GetRegistData("PRINTER_PORT") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("PRINTER_PORT")) == false)
                    MyStaticValues.印表機埠口 = int.Parse(ToolsShared.GetRegistData("PRINTER_PORT"));

                if (ToolsShared.GetRegistData("PRINTER_USB") != null && String.IsNullOrEmpty(ToolsShared.GetRegistData("PRINTER_USB")) == false)
                    MyStaticValues.印表機USB = Boolean.Parse(ToolsShared.GetRegistData("PRINTER_USB"));

                if (MyStaticValues.連線主機.Equals("192.168.1.118"))
                {
                    MyStaticValues.連線主機 = "192.168.1.142";
                    ToolsShared.WTRegedit("SERVER_ENGINE", MyStaticValues.連線主機);
                }
               
                //lblIP.Content = MyStaticValues.連線主機; 

                if (WebSiteIsAvailable("http://bunnydb.synology.me/joomla") == false)
                {
                    MaterialMessageBox.ShowWarning("更新程式無法確認更新!");
                }

                SystemFeature.LoadingSystemFeatures();

                Boolean connected = Tools.IsPortOpen(MyStaticValues.連線主機, MyStaticValues.連線埠口, TimeSpan.FromSeconds(5));
                MyStaticValues.WriteConnection(connected);


                //thread = new Thread(checkConnection);
                //thread.Start();

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

            //Uncomment if you want to show only the Azure Login side.
            //SplitGrid.Visibility = Visibility.Collapsed;
            //LocalLoginGrid.Visibility = Visibility.Collapsed;
            //if (AzureLoginGrid.Visibility == Visibility.Visible)
            //{
            //    AzureUserNameTextBox.Focus();
            //}



            // Uncomment if you want to show only the Local Login side.
            //AzureLoginGrid.Visibility = Visibility.Collapsed;
            //SplitGrid.Visibility = Visibility.Collapsed;
            //if (LocalLoginGrid.Visibility == Visibility.Visible)
            //{
            //    LocalUserNameTextBox.Focus();
            //}

        }

        Thread thread;
        private void checkConnection()
        {

            try
            {

                int threadid = System.Threading.Thread.CurrentThread.ManagedThreadId;

                Debug.WriteLine("MainLoginWindow  checkConnection  threadid! " + threadid);


                while (true)
                {
                    //some process 
                    Boolean connected = Tools.IsPortOpen(MyStaticValues.連線主機, MyStaticValues.連線埠口, TimeSpan.FromSeconds(5));

                    MyStaticValues.WriteConnection(connected);

                    Debug.WriteLine("MainLoginWindow  checkConnection  while  threadid! " + threadid);
                    //Task.Delay(TimeSpan.FromSeconds(5));

                   
                        Thread.Sleep(5000);
                }
            }
            catch (Exception ex)
            {
                Application.Current.Dispatcher.Invoke((Action)delegate
                {
                    MaterialMessageBox.ShowError(ex.Message);
                });

            }
            /*
            Task.Run(() =>
            {
                if (InternetAvailability.IsInternetAvailable())
                {
                    Boolean connected = Tools.IsPortOpen(MyStaticValues.連線主機, MyStaticValues.連線埠口, TimeSpan.FromSeconds(5));
                    if (connected)
                    {
                        MyStaticValues.WriteConnection(connected);
                    }
                }

                if (WebSiteIsAvailable("http://bunnydb.synology.me/joomla") == false)
                {
                    MaterialMessageBox.ShowWarning("更新程式無法確認更新!");
                }
            });*/
        }
        /// <summary>
        /// Function that check's if current user is in Aministrator role
        /// </summary>
        /// <returns></returns>



        private void CheckBoxChanged(object sender, RoutedEventArgs e)
        {
            if (WindowsCredentialsCheckBox.IsChecked == true)
            {
                LocalUserNameTextBox.Text = Environment.UserName;
                LocalPasswordBox.Password = "SHOW_SOME_PASSWORD";
            }
            else
            {
                LocalUserNameTextBox.Text = string.Empty;
                LocalPasswordBox.Password = string.Empty;
            }
        }

        private void BtnActionMinimize_OnClick(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnActionSystemInformation_OnClick(object sender, RoutedEventArgs e)
        {
            //var systemInformationWindow = new SystemInformationWindow();
            //systemInformationWindow.Show();
        }

        private void btnActionClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //thread.Suspend();
                if (thread != null)
                {
                    thread.Abort();
                    thread = null;
                }
                //this.Close();
                //Application.Current.MainWindow.Close();

                //foreach (Window window in Application.Current.Windows)
                //{
                //    if (window is MainWindow || window is MainLoginWindow )
                //    {
                //        window.Close();
                //        break;
                //    }

                //}

                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void Thumb_OnDragDelta(object sender, DragDeltaEventArgs e)
        {
            Left = Left + e.HorizontalChange;
            Top = Top + e.VerticalChange;
        }

        private void LoginCommandHandler(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            檢查登入();
        }

        public void 檢查登入()
        {
            String name = LocalUserNameTextBox.Text;
            String pwd = LocalPasswordBox.Password;


            try
            {
                if (name.Equals("sysadmin") && pwd.Equals("sysadmin123"))
                {
                    MyLogin.LoginUserName = "sysadmin";
                    MyLogin.authority = "admin";
                    MyLogin.LoginUserID = "sysadmin";

                    if (thread != null) thread.Abort();

                    Debug.WriteLine("thread  abort ");

                    MainWindow win2 = new MainWindow();
                    win2.Show();

                    this.Close();

                }
                else if (name.Equals("admin") && pwd.Equals("0000"))
                {
                    MyLogin.LoginUserName = "admin";
                    MyLogin.authority = "admin";
                    MyLogin.LoginUserID = "admin";

                    if (thread != null)
                        thread.Abort();

                    Debug.WriteLine("thread  abort ");

                    MainWindow win2 = new MainWindow();
                    win2.Show();


                    this.Close();
                }
                else if (MyStaticValues.ReadConnection() == true)
                {
                    //2023.07.15
                    //if (InternetAvailability.IsInternetAvailable())
                    //Boolean connected = Tools.IsPortOpen(MyStaticValues.連線主機, MyStaticValues.連線埠口, TimeSpan.FromSeconds(5));
                    //if (connected)
                    {
                        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                        if (db.Employees.Where(s => s.工號.Equals(name) && s.密碼.Equals(pwd)).Any())
                        {
                            Employee emp = db.Employees.Where(s => s.工號.Equals(name) && s.密碼.Equals(pwd)).FirstOrDefault();
                            MyLogin.LoginUserID = emp.工號;
                            MyLogin.LoginUserName = emp.姓名;
                            MyLogin.authority = emp.權限;


                            MainWindow win2 = new MainWindow();
                            win2.Show();

                            if (thread != null) thread.Abort();
                            this.Close();

                        }
                        else
                        {
                            MaterialMessageBox.ShowError(" 帳號密碼錯誤!");
                            return;
                        }

                    }
                }
                else
                {
                    MaterialMessageBox.ShowError(" 無網路連線!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void OnKeyDownHandler(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Return)
                檢查登入();
        }




        public bool WebSiteIsAvailable(string Url)
        {
            string Message = string.Empty;
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(Url);

            // Set the credentials to the current user account
            request.Credentials = System.Net.CredentialCache.DefaultCredentials;
            request.Method = "GET";

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    // Do nothing; we're only testing to see if we can get the response
                }
            }
            catch (WebException ex)
            {
                Message += ((Message.Length > 0) ? "\n" : "") + ex.Message;
            }

            return (Message.Length == 0);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //檢查登入();
        }

        //private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        //{
        //    //base.OnClosed(e);
        //    //Application.Current.Shutdown();
        //    //e.Cancel = false;
        //    //base.OnClosing(e);
        //}
        //protected override void OnClosed(EventArgs e)
        //{
        //    base.OnClosed(e);

        //    //Application.Current.Shutdown();
        //}
    }
}
