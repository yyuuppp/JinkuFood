using BespokeFusion;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Management;
using System.Printing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.View;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_01設定_資料庫設定.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_資料庫設定 : System.Windows.Controls.UserControl
    {
        CollectionViewSource customerViewSource;

        private bool _印表機USB = false; 
        public bool 印表機USB
        {
            get
            {
                return _印表機USB; 
            }
            set
            {
                _印表機USB = value;
                NotifyPropertyChanged();
            }
        }
        //印表機IP
        private String _印表機IP = "";
        public String 印表機IP
        {
            get
            {
                return _印表機IP;
            }
            set
            {
                _印表機IP = value;
                NotifyPropertyChanged();
            }
        }
        //印表機埠口
        private String _印表機埠口 = "";
        public String 印表機埠口
        {
            get
            {
                return _印表機埠口;
            }
            set
            {
                _印表機埠口 = value;
                NotifyPropertyChanged();
            }
        }

        private String _資料庫IP =  "";
        public String 資料庫IP
        {
            get
            {
                return _資料庫IP;
            }
            set
            {
                _資料庫IP = value;
                NotifyPropertyChanged();
            }
        }
        //資料庫埠口
        private String _資料庫埠口 = "";
        public String 資料庫埠口
        {
            get
            {
                return _資料庫埠口;
            }
            set
            {
                _資料庫埠口 = value;
                NotifyPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public UC_01設定_資料庫設定()
        {
            InitializeComponent();
            
            if (ToolsShared.GetRegistData("SERVER_ENGINE") != null)
                資料庫IP = ToolsShared.GetRegistData("SERVER_ENGINE");

            if (ToolsShared.GetRegistData("SERVER_PORT") != null)
                資料庫埠口 = ToolsShared.GetRegistData("SERVER_PORT");


            if (ToolsShared.GetRegistData("PRINTER_IP") != null)
                印表機IP = ToolsShared.GetRegistData("PRINTER_IP");

            if (ToolsShared.GetRegistData("PRINTER_PORT") != null)
                印表機埠口 = ToolsShared.GetRegistData("PRINTER_PORT");

            if (ToolsShared.GetRegistData("PRINTER_USB") != null)
                印表機USB = bool.Parse( ToolsShared.GetRegistData("PRINTER_USB") ) ;


            DataContext = this;     
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            InputPasswordDialog ids = new InputPasswordDialog("修改權限密碼", "0000", "請輸入密碼"); 
            
            bool result = (bool)ids.ShowDialog();
            if (result == true)
            {
                ToolsShared.WTRegedit("SERVER_ENGINE", 資料庫IP);
                ToolsShared.WTRegedit("SERVER_PORT", 資料庫埠口);
                ToolsShared.WTRegedit("PRINTER_IP", 印表機IP);
                ToolsShared.WTRegedit("PRINTER_PORT", 印表機埠口);

                ToolsShared.WTRegedit("PRINTER_USB", 印表機USB.ToString());
                System.Windows.Forms.MessageBox.Show("更新成功!請重啟程式!", "通知",
                     MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UploadFileCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog dialog;
            dialog = new System.Windows.Forms.OpenFileDialog();
            dialog.Title = "Select file";
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "xls files (*.*)|*.xls;*.xlsx";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                String fname = dialog.FileName;
               

                SQLDB mysql = new SQLDB();
                if (!File.Exists(fname))
                {
                    MaterialMessageBox.ShowError("此路徑不存在檔案!");                   
                    return;
                }
                mysql.CreateAttachment(fname);
                MaterialMessageBox.Show("下載完成!");
                 
            }
        }

        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            var scope = new ManagementScope(@"\\.\root\cimv2");
            var query = new ObjectQuery("SELECT * FROM win32_tcpipprinterport");
            var searcher = new ManagementObjectSearcher(scope, query);
            var collection = searcher.Get();

            foreach (var col in collection)
            {
                Console.WriteLine("Port name: {0}\tHostAddress: {1}", col["Name"], col["HostAddress"]);
            }

            //String pkInstalledPrinters;
            //for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
            //{
            //    pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
            //    var a = 0; 
            //}

            //var server = new PrintServer();
            //Console.WriteLine("Listing Shared Printers");
            //var queues = server.GetPrintQueues(new[]
            //{ EnumeratedPrintQueueTypes.Shared, EnumeratedPrintQueueTypes.Connections });
            //foreach (var item in queues)
            //{
            //    Console.WriteLine(item.FullName + " " + item.Location  + " " + item.Description +  " " + item.QueuePort.Name + " " + item.Name);
            //}
            //Console.WriteLine("\nListing Local Printers Now");
            //queues = server.GetPrintQueues(new[]
            //{ EnumeratedPrintQueueTypes.Local });
            //foreach (var item in queues)
            //{


            //    String printerPortName = item.QueuePort.Name;
            //    Microsoft.Win32.RegistryKey key = Registry.LocalMachine.OpenSubKey(@"System\CurrentControlSet\Control\Print\Monitors\Standard TCP/IP Port\Ports\" + printerPortName, RegistryKeyPermissionCheck.Default, System.Security.AccessControl.RegistryRights.QueryValues);
            //    if (key != null)
            //    {
            //        String IP = (String)key.GetValue("IPAddress", String.Empty, RegistryValueOptions.DoNotExpandEnvironmentNames);
            //        Console.WriteLine(item.FullName + " " + item.QueuePort.Name + " " +  item.Name + " " + IP );
            //    } else
            //        Console.WriteLine(item.FullName + " " + item.QueuePort.Name + " " + item.Name );

            //}


        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }


    public class ViewModel : INotifyPropertyChanged
    {
        public ViewModel()
        {
            Initialsource = new ObservableCollection<int>();
            for (int i = 0; i < 101; i++)
            {
                Initialsource.Add(i);
            }
        }

        private int _selectedsourceItem;
        public int SelectedsourceItem
        {
            get { return _selectedsourceItem; }
            set
            {
                _selectedsourceItem = value;
                SubsetSource = new ObservableCollection<int>(Initialsource.Where(p => p > _selectedsourceItem));
                InvokePropertyChanged(new PropertyChangedEventArgs("SubsetSource"));
                InvokePropertyChanged(new PropertyChangedEventArgs("SelectedsourceItem"));
            }
        }

        private ObservableCollection<int> _initialsource;
        public ObservableCollection<int> Initialsource
        {
            get { return _initialsource; }
            set
            {
                _initialsource = value;
                InvokePropertyChanged(new PropertyChangedEventArgs("Initialsource"));
            }
        }

        private ObservableCollection<int> _subsetSource;
        public ObservableCollection<int> SubsetSource
        {
            get { return _subsetSource ?? (_subsetSource = new ObservableCollection<int>()); }
            set
            {
                _subsetSource = value;
                InvokePropertyChanged(new PropertyChangedEventArgs("SubsetSource"));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void InvokePropertyChanged(PropertyChangedEventArgs e)
        {

            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }
    }
}
