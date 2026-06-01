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
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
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

        //資料庫名稱
        private String _資料庫名稱 = "";
        public String 資料庫名稱
        {
            get
            {
                return _資料庫名稱;
            }
            set
            {
                _資料庫名稱 = value;
                NotifyPropertyChanged();
            }
        }


        private String _資料庫IP = "";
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

            if (ToolsShared.GetRegistData("DB_NAME") != null)
                資料庫名稱 = ToolsShared.GetRegistData("DB_NAME");

            if (ToolsShared.GetRegistData("SERVER_ENGINE") != null)
                資料庫IP = ToolsShared.GetRegistData("SERVER_ENGINE");

            if (ToolsShared.GetRegistData("SERVER_PORT") != null)
                資料庫埠口 = ToolsShared.GetRegistData("SERVER_PORT");


            if (ToolsShared.GetRegistData("PRINTER_IP") != null)
                印表機IP = ToolsShared.GetRegistData("PRINTER_IP");

            if (ToolsShared.GetRegistData("PRINTER_PORT") != null)
                印表機埠口 = ToolsShared.GetRegistData("PRINTER_PORT");

            if (ToolsShared.GetRegistData("PRINTER_USB") != null)
                印表機USB = bool.Parse(ToolsShared.GetRegistData("PRINTER_USB"));


            DataContext = this;
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            InputPasswordDialog ids = new InputPasswordDialog("修改權限密碼", "0000", "請輸入密碼");

            bool result = (bool)ids.ShowDialog();
            if (result == true)
            {
                ToolsShared.WTRegedit("DB_NAME", 資料庫名稱);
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

        private void Check1()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<Material> materials = db.Materials.Where(s => String.IsNullOrEmpty(s.鎖貨單編號) == false).ToList();

            foreach (var material in materials)
            {
                if (String.IsNullOrEmpty(material.鎖貨單編號) == false)
                {

                    if (db.StockOutRequestListPallets.Where(s => s.需求編號.Equals(material.鎖貨單編號)).Any())
                    {
                        var palet = db.StockOutRequestListPallets.Where(s => s.需求編號.Equals(material.鎖貨單編號)).FirstOrDefault();
                        if (palet.入庫編號.Equals(material.入庫編號) == false)
                        {
                            txtLog.AppendText(material.入庫編號 + "\r\n");
                            txtLog.ScrollToEnd();
                        }
                    }

                }
            }

            MaterialMessageBox.Show("ok");
        }
        private void Check2()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<Material> materials = db.Materials.Where(s => String.IsNullOrEmpty(s.鎖貨單編號) == false).ToList();

            foreach (var material in materials)
            {
                if (String.IsNullOrEmpty(material.借貨單編號) == false)
                {

                    if (db.StockOutRequestListPallets.Where(s => s.需求編號.Equals(material.借貨單編號)).Any())
                    {
                        var palet = db.StockOutRequestListPallets.Where(s => s.需求編號.Equals(material.借貨單編號)).FirstOrDefault();
                        if (palet.入庫編號.Equals(material.入庫編號) == false)
                        {
                            txtLog.AppendText(material.入庫編號 + "\r\n");
                            txtLog.ScrollToEnd();
                        }
                    }

                }
            }

            MaterialMessageBox.Show("ok");
        }

        private void Check3()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<Material> materials = db.Materials.Where(s => String.IsNullOrEmpty(s.鎖貨單編號) == false).ToList();

            foreach (var material in materials)
            {

                if ((!String.IsNullOrEmpty(material.借貨單編號)  && !String.IsNullOrEmpty(material.借貨客戶名稱)  && !String.IsNullOrEmpty(material.借貨客戶編號) ) ||
                     (String.IsNullOrEmpty(material.借貨單編號) == true && String.IsNullOrEmpty(material.借貨客戶名稱) == true && String.IsNullOrEmpty(material.借貨客戶編號) == true))

                {

                }
                else
                {
                    txtLog.AppendText(material.入庫編號 + "\r\n");
                    txtLog.ScrollToEnd();
                }


            }

            MaterialMessageBox.Show("ok");
        }

        private void Check4()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<Material> materials = db.Materials.Where(s => String.IsNullOrEmpty(s.鎖貨單編號) == false).ToList();

            foreach (var material in materials)
            {

                if ((!String.IsNullOrEmpty(material.鎖貨單編號) && !String.IsNullOrEmpty(material.客戶編號)  && !String.IsNullOrEmpty(material.客戶名稱)) ||
                     (String.IsNullOrEmpty(material.鎖貨單編號) == true && String.IsNullOrEmpty(material.客戶編號) == true && String.IsNullOrEmpty(material.客戶名稱) == true))

                {

                }
                else
                {
                    txtLog.AppendText(material.入庫編號 + "\r\n");
                    txtLog.ScrollToEnd();
                }


            }

            MaterialMessageBox.Show("ok");
        }

        private void Check5()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<StockOutRequestListPalletHistory> pallets = db.StockOutRequestListPalletHistories.ToList(); 

            foreach (var pallet in pallets)
            {
                String 單號 = pallet.單號; 
                if (db.StockOutRequestListHistories.Where(s=>s.單號.Equals(單號)).Any() == false)
                {
                    txtLog.AppendText(pallet.入庫編號 + "\r\n");
                    txtLog.ScrollToEnd();
                }
            }

            MaterialMessageBox.Show("ok");
        }
        private void Check6()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets.ToList();

            foreach (var pallet in pallets)
            {
                String 單號 = pallet.單號;
                if (db.StockOutRequestLists.Where(s => s.單號.Equals(單號)).Any() == false)
                {
                    txtLog.AppendText(pallet.入庫編號 + "\r\n");
                    txtLog.ScrollToEnd();
                }
            }

            MaterialMessageBox.Show("ok");
        }

        private void Check7()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<StockInListPalletHistory> palletHistories =  db.StockInListPalletHistories.ToList();  

            foreach(var hist in palletHistories)
            {
                double 數量 = (double)hist.數量;
                var material = db.Materials.Where(s => s.入庫編號.Equals(hist.入庫編號)).FirstOrDefault();
                double 出庫數量 = (double) db.StockOutRequestListPalletHistories.Where(s => s.入庫編號.Equals(hist.入庫編號) && s.狀態.Equals("已出庫")).Sum(s => s.數量);
                出庫數量 += (double)db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(hist.入庫編號) && s.狀態.Equals("已出庫")).Sum(s => s.數量);
                if ((數量 - 出庫數量) != material.數量)
                {
                    txtLog.AppendText(hist.入庫編號 + "\r\n");
                    txtLog.ScrollToEnd();
                }
            }
            MaterialMessageBox.Show("ok");
        }
        private void Check8()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<StockInListPallet> palletHistories = db.StockInListPallets.ToList();

            foreach (var hist in palletHistories)
            {
                double 數量 = (double)hist.數量;

                var material = db.Materials.Where(s => s.入庫編號.Equals(hist.入庫編號)).FirstOrDefault();

                if (db.StockOutRequestListPalletHistories.Where(s => s.入庫編號.Equals(hist.入庫編號) && s.狀態.Equals("已出庫")).Any())
                {
                    double 出庫數量 = (double)db.StockOutRequestListPalletHistories.Where(s => s.入庫編號.Equals(hist.入庫編號) && s.狀態.Equals("已出庫")).Sum(s => s.數量);
                    if (db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(hist.入庫編號) && s.狀態.Equals("已出庫")).Any())
                    {
                        出庫數量 += (double)db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(hist.入庫編號) && s.狀態.Equals("已出庫")).Sum(s => s.數量);
                    }
                    if ((數量 - 出庫數量) != material.數量)
                    {
                        txtLog.AppendText(hist.入庫編號 + "\r\n");
                        txtLog.ScrollToEnd();
                    }
                }
            }
            MaterialMessageBox.Show("ok");
        }
        private void DebugCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            Check8();
            //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //var pallets = db.StockOutRequestListPallets.ToList(); 
            //foreach(var pallet in pallets)
            //{
            //    if (db.StockOutRequestLists.Where(s=>s.單號.Equals(pallet.單號)).Any() == false)
            //    {

            //        txtLog.AppendText(pallet.單號 +     "\r\n");
            //        txtLog.ScrollToEnd();
            //    }
            //}

            //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //var 要改的 = db.StockInListPallets.Where(s => s.序號 == 1).ToList();  
            //foreach(var v in 要改的)
            //{
            //    if (String.IsNullOrEmpty(v.供應商編號))
            //    {
            //        var material = db.StockInListMaterials.Where(s => s.序號 == v.序號 && s.物料編號.Equals(v.物料編號)).FirstOrDefault();
            //        v.供應商編號 = material.供應商編號;
            //        v.供應商名稱 = material.供應商名稱; 
            //    }
            //}

            //var 要改的庫存 = db.Materials.Where(s => String.IsNullOrEmpty(s.供應商編號) == true).ToList(); 
            //foreach(var v in 要改的庫存)
            //{
            //    var p = db.StockInListPallets.Where(s => s.入庫編號.Equals(v.入庫編號)).FirstOrDefault();
            //    v.供應商編號 = p.供應商編號;
            //    v.供應商名稱 = p.供應商名稱; 
            //}
            //db.SaveChangesAsync();
        }


        private void Debug2CommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var pallets = db.StockOutRequestListPallets.ToList();
            foreach (var pallet in pallets)
            {

                if (String.IsNullOrEmpty(pallet.借貨單編號) && pallet.狀態.Equals("未處理"))
                {
                    String 需求編號 = pallet.需求編號;
                    String 入庫編號 = pallet.入庫編號;
                    Material material = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                    if (material.鎖貨單編號.Equals(需求編號) == false)
                    {
                        txtLog.AppendText("material.鎖貨單編號不對[" + 入庫編號 + "]\r\n");
                        txtLog.ScrollToEnd();
                    }
                    if (pallet.需求編號 != pallet.鎖貨單編號)
                    {
                        txtLog.AppendText("pallet.鎖貨單編號不對[" + pallet.需求編號 + "]\r\n");
                        txtLog.ScrollToEnd();
                    }
                }
            }

            var pallethistorys = db.StockOutRequestListPalletHistories.ToList();
            foreach (var pallet in pallethistorys)
            {

                if (String.IsNullOrEmpty(pallet.借貨單編號) && pallet.狀態.Equals("已出庫"))
                {
                    String 需求編號 = pallet.需求編號;
                    String 入庫編號 = pallet.入庫編號;
                    Material material = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                    if (material.鎖貨單編號.Equals(需求編號) == false)
                    {
                        txtLog.AppendText("hist, material.鎖貨單編號不對[" + 入庫編號 + "]\r\n");
                        txtLog.ScrollToEnd();
                    }
                    if (pallet.需求編號 != pallet.鎖貨單編號)
                    {
                        txtLog.AppendText("hist, pallet.鎖貨單編號不對[" + pallet.需求編號 + "]\r\n");
                        txtLog.ScrollToEnd();
                    }
                }
            }

            MaterialMessageBox.Show("ok");
        }

        private void debug0616()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<Material> materials = db.Materials.Where(s=>s.數量>0 && String.IsNullOrEmpty(s.鎖貨單編號)==false).ToList();
            foreach (var material in materials)
            {
                String 鎖貨單編號 = material.鎖貨單編號; 
                if (db.StockOutRequestListPallets.Where(s=>s.需求編號.Equals(鎖貨單編號)).Any() == false)
                {
                    txtLog.AppendText("hist, material.鎖貨單編號不對[" + 鎖貨單編號 + "]\r\n");
                    txtLog.ScrollToEnd();
                }
            }
        }

        private void Debug0701()
        {
            String 單號 = "C250627_04"; 
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
           
            var _ListHist = db.StockOutRequestListHistories.Where(s => s.單號.Equals("C250627_04")).FirstOrDefault();
            StockOutRequestList _CurrentLis = new StockOutRequestList();
              
            MyClone.CloneDifferentClass(_ListHist, _CurrentLis);
            db.StockOutRequestLists.Add(_CurrentLis);

            List<StockOutRequestListMaterialHistory> _MaterialList = db.StockOutRequestListMaterialHistories.Where(s => s.單號.Equals(單號)).ToList();

            foreach (StockOutRequestListMaterialHistory matHist in _MaterialList)
            {
                StockOutRequestListMaterial _Mat = new StockOutRequestListMaterial();
                MyClone.CloneDifferentClass(matHist, _Mat);
                db.StockOutRequestListMaterials.Add(_Mat);
            }

            List<StockOutRequestListPalletHistory> _PalletList = db.StockOutRequestListPalletHistories.Where(s => s.單號.Equals(單號)).ToList(); ;
            foreach (StockOutRequestListPalletHistory patHist in _PalletList)
            {
                StockOutRequestListPallet _Pat = new StockOutRequestListPallet();
                var mat = db.Materials.Where(s => s.入庫編號.Equals(patHist.入庫編號)).FirstOrDefault();
                mat.數量 = patHist.數量; 

                MyClone.CloneDifferentClass(patHist, _Pat);
                db.StockOutRequestListPallets.Add(_Pat);
            }

            

            db.SaveChangesAsync();

        }

        public void Debug0226()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            List<StockOutRequestListHistory> listHist = db.StockOutRequestListHistories.ToList();  ; 
            
            foreach(var l in listHist)
            {
                List<StockOutRequestListPalletHistory> plthist = db.StockOutRequestListPalletHistories
                    .Where(s=>s.單號.Trim().Equals(l.單號.Trim())).ToList();
                foreach(var p in plthist)
                {
                    if (String.IsNullOrEmpty(p.鎖貨單編號) || p.鎖貨單客戶編號.Equals("C260226_06_645"))
                    {
                        p.鎖貨單編號 = p.需求編號;   
                    }
                    if (String.IsNullOrEmpty(p.鎖貨單客戶編號))
                    {
                        p.鎖貨單客戶編號 = l.客戶編號;
                    }
                    if (String.IsNullOrEmpty(p.鎖貨單客戶名稱))
                    {
                        p.鎖貨單客戶名稱 = l.客戶名; 
                    }
                }
            }


            List<StockOutRequestList> list = db.StockOutRequestLists.ToList(); ;

            foreach (var l in list)
            {
                List<StockOutRequestListPallet> plt = db.StockOutRequestListPallets
                    .Where(s => s.單號.Equals(l.單號)).ToList();
                foreach (var p in plt)
                {
                    if (String.IsNullOrEmpty(p.鎖貨單編號))
                    {
                        p.鎖貨單編號 = p.需求編號;
                    }
                    if (String.IsNullOrEmpty(p.鎖貨單客戶編號))
                    {
                        p.鎖貨單客戶編號 = l.客戶編號;
                    }
                    if (String.IsNullOrEmpty(p.鎖貨單客戶名稱))
                    {
                        p.鎖貨單客戶名稱 = l.客戶名;
                    }
                }
            }
            db.SaveChangesAsync(); 
            MaterialMessageBox.Show("已結束"); 

        }
        private void DebugFixCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            //Debug0701(); 
            Debug0226();
            return; 
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var pallets = db.StockOutRequestListPallets.ToList();
            foreach (var pallet in pallets)
            {

                if (String.IsNullOrEmpty(pallet.借貨單編號) && pallet.狀態.Equals("未處理"))
                {
                    String 需求編號 = pallet.需求編號;
                    String 入庫編號 = pallet.入庫編號;
                    Material material = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                    if (material.鎖貨單編號.Equals(需求編號) == false)
                    {
                        //txtLog.AppendText("material.鎖貨單編號不對[" + 入庫編號 + "]\r\n");
                        //txtLog.ScrollToEnd();
                        material.鎖貨單編號 = 需求編號;
                    }
                    if (pallet.需求編號 != pallet.鎖貨單編號)
                    {
                        // txtLog.AppendText("pallet.鎖貨單編號不對[" + pallet.需求編號 + "]\r\n");
                        // txtLog.ScrollToEnd();
                        pallet.鎖貨單編號 = pallet.需求編號;
                    }
                }
            }

            var pallethistorys = db.StockOutRequestListPalletHistories.ToList();
            foreach (var pallet in pallethistorys)
            {

                if (String.IsNullOrEmpty(pallet.借貨單編號) && pallet.狀態.Equals("已出庫"))
                {
                    String 需求編號 = pallet.需求編號;
                    String 入庫編號 = pallet.入庫編號;
                    Material material = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                    if (material.鎖貨單編號.Equals(需求編號) == false)
                    {
                        //txtLog.AppendText("hist, material.鎖貨單編號不對[" + 入庫編號 + "]\r\n");
                        //txtLog.ScrollToEnd();
                        material.鎖貨單編號 = 需求編號;
                    }
                    if (pallet.需求編號 != pallet.鎖貨單編號)
                    {
                        //txtLog.AppendText("hist, pallet.鎖貨單編號不對[" + pallet.需求編號 + "]\r\n");
                        //txtLog.ScrollToEnd();
                        pallet.鎖貨單編號 = pallet.需求編號;
                    }
                }
            }

            db.SaveChanges();
            MaterialMessageBox.Show("ok");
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
