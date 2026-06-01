//#define MYTEST
using BarcodePrinter_API.Comm;
using BarcodePrinter_API.Emulation.PPLZ;
using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.UserControls.人員群組管理;
using static VisualStudioDocking.UserControls.人員群組管理.UC_01設定_人員群組管理;
using System.IO;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using BarcodePrinter_API;
using BarcodePrinter_API.Comm;
using BarcodePrinter_API.Emulation.PPLZ;
using BarcodePrinter_API.Emulation.PPLB;
using Spire.Xls;
using VisualStudioDocking.Model.SQLDB;
using System.Threading;
using System.Diagnostics.Eventing.Reader;

namespace VisualStudioDocking.UserControls.入庫單狀態
{
    /// <summary>
    /// WN_00入庫單狀態_列印標籤.xaml 的互動邏輯
    /// </summary>
    /// 

    public partial class WN_00入庫單狀態_列印標籤 : Window, INotifyPropertyChanged
    {
        //public ObservableCollection<TreeViewItem> TreeData { get; set; }
        //  = new ObservableCollection<TreeViewItem>(); 

        enum 標籤模式
        {
            單筆, 群組 
        }
        enum 列印模式
        {
            入庫單, 
            歷史入庫單 
        };

        列印模式 Mode = 列印模式.入庫單; 
        public WN_00入庫單狀態_列印標籤()
        {
            InitializeComponent();
            LoadingData();
        }
        public WN_00入庫單狀態_列印標籤(String 單號)
        {
            InitializeComponent();
            LoadingData(單號);
        }
        public WN_00入庫單狀態_列印標籤(List<StockInListHistory> hisdata)
        {
            InitializeComponent();
            Mode = 列印模式.歷史入庫單;
            LoadingHistoryData(hisdata);
        }
        private void LoadingHistoryData(List<StockInListHistory> hisdata)
        {
            root = new TreeViewItem("stockinlisthistory")
            {
                IsChecked = false,
                Name = "stockinlisthistory",
            };

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            foreach (var item in hisdata)
            {
                String Name = "單號 " + item.單號.ToString();
                TreeViewItem child = new TreeViewItem(Name)
                {
                    IsChecked = false,
                };

                root.Children.Add(child);
                //root.Children.Add(child); 
                foreach (var subitem in db.StockInListMaterialHistories.Where(s => s.單號.Equals(item.單號)).ToList())
                {
                    String _Name = "物料編號 " + subitem.物料編號.ToString() + " " + subitem.物料品名.ToString();
                    TreeViewItem grandchild = new TreeViewItem(_Name)
                    {
                        IsChecked = false,
                    };
                    child.Children.Add(grandchild);

                    foreach (var subsubitem in db.StockInListPalletHistories.Where(s => s.單號.Equals(item.單號) && s.序號 == subitem.序號).ToList())
                    {
                        String __Name = "入庫編號 " + subsubitem.入庫編號.ToString();
                        TreeViewItem grandgrandchild = new TreeViewItem(__Name)
                        {
                            IsChecked = false,
                        };
                        grandchild.Children.Add(grandgrandchild);
                    }
                }
                child.Initialize();
            }
            this.DataContext = root;
        }

        TreeViewItem root = null;
        private void LoadingData(String 單號="")
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            root = new TreeViewItem("stockinlist")
            {
                IsChecked = false,
                Name = "stockinlist",
            };

            int maxLength = db.StockInLists.Select(s => s.管制碼).Max(s => s.Length); 
            int max客戶名稱Length = db.StockInLists.Select(s => s.客戶名稱).Max(s => s.Length);

            foreach (var item in db.StockInLists.OrderBy(s => s.管制碼).ToList())
            {
                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);

                if (db.StockInListPallets.Where(s => s.單號.Equals(item.單號) && s.狀態 != 已取消).Any() == false)
                {
                    continue;
                }

                String Name = "製令單 " + item.管制碼.PadRight(12) + ",客戶名稱 " + item.客戶名稱.ToString().PadRight(max客戶名稱Length + 1) + ",單號 " + item.單號.ToString();
                TreeViewItem child = new TreeViewItem(Name)
                {
                    IsChecked = false,
                };

                if (String.IsNullOrEmpty(單號) ||  (String.IsNullOrEmpty(單號) == false && item.單號.Equals(單號) )  )
                {
                    root.Children.Add(child);
                    //root.Children.Add(child); 
                    foreach (var subitem in db.StockInListMaterials.Where(s => s.單號.Equals(item.單號)).ToList())
                    {
                        if (db.StockInListPallets.Where(s => s.單號.Equals(item.單號) && s.序號 == subitem.序號 && s.狀態 != 已取消).Any() == false)
                        {
                            continue;
                        }

                        String _Name = "物料編號 " + subitem.物料編號.ToString() + " " + subitem.物料品名.ToString();
                        TreeViewItem grandchild = new TreeViewItem(_Name)
                        {
                            IsChecked = false,
                        };
                        child.Children.Add(grandchild);

                        foreach (var subsubitem in db.StockInListPallets.Where(s => s.單號.Equals(item.單號) && s.序號 == subitem.序號).ToList())
                        {
                            if (subsubitem.狀態 != 已取消)
                            {
                                String __Name = "入庫編號 " + subsubitem.入庫編號.ToString() + ",規格 " + subsubitem.規格 + ", 數量 " + subsubitem.數量 + ",顏色 " + subsubitem.顏色;
                                TreeViewItem grandgrandchild = new TreeViewItem(__Name)
                                {
                                    IsChecked = false,
                                };
                                grandchild.Children.Add(grandgrandchild);
                            }
                        }
                    }
                    child.Initialize();
                }
            } 
            //root.Initialize();
            this.DataContext = root;
            //TreeData.Add(root); 
        }
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
 
        private void AdjuctRowHeight( String content,  CellRange range)
        {

            //content = "一二三四五六七八九十一二三"; 
            Font arialBold = new Font("微軟正黑體", 32.0F);
            System.Drawing.Size textSize = System.Windows.Forms.TextRenderer.MeasureText(content, arialBold);

            System.Drawing.Size 標準Size = System.Windows.Forms.TextRenderer.MeasureText("一二三四五六七八九十一二三", arialBold);
            double original = 40; // 標準Size.Height; //
            double temp = range.RowHeight;
           
            if (textSize.Width > range.RowHeight)
            {
                range.RowHeight = original + original;               
            }
            if (content.Length > 標準Size.Width*2)
            {
                range.RowHeight = range.RowHeight + original;                
            }
            if (content.Length > 標準Size.Width*3)
            {
                range.RowHeight = range.RowHeight + original;                 
            }
            if (content.Length > 標準Size.Width*4)
            {
                range.RowHeight = range.RowHeight + original;                
            }
        }

       
        private void PrintCode(String 客戶="", String 工令編號="", String 品名="",
            String 規格="", double 數量=0, String 顏色="", String 條碼=""  , 標籤模式 模式 = 標籤模式.單筆)
        {


            if (String.IsNullOrEmpty(客戶)) 客戶 = "";
            if (String.IsNullOrEmpty(工令編號)) 工令編號 = "";
            if (String.IsNullOrEmpty(品名)) 品名 = "";
            if (String.IsNullOrEmpty(規格)) 規格 = "";
            if (String.IsNullOrEmpty(顏色)) 顏色 = "";
            if (String.IsNullOrEmpty(條碼)) 條碼 = "";

           

            BarcodePrinter BarcodePrinter = null;
            IPrinterConnection fs = null;

            Boolean byPass = true;

            try
            {

#if (!MYTEST)

                if (MyStaticValues.印表機USB)
                    {
                        string m_USBDevicePath = "";
                        USBDialog USBsetdlg = new USBDialog();
                        USBsetdlg.DevicePath = m_USBDevicePath;
                        if (System.Windows.Forms.DialogResult.OK == USBsetdlg.ShowDialog())
                        {
                            // setting USB Device.
                            m_USBDevicePath = USBsetdlg.DevicePath;
                        }

                        USBConnection uSBConnection = new USBConnection(m_USBDevicePath);
                        BarcodePrinter = new BarcodePrinter();
                        BarcodePrinter.AddConnection(uSBConnection);
                        BarcodePrinter.Connection.Open(); // equal to fs.Open();

                    }
                    else
                    {
                        if (!Tools.IsPortOpen(MyStaticValues.印表機IP, MyStaticValues.印表機埠口, TimeSpan.FromSeconds(5)))
                        {
                            MaterialMessageBox.ShowError("無法開啟印表機TCP連線!IP=[" + MyStaticValues.印表機IP + "],Port=[" + MyStaticValues.印表機埠口 + "]");
                            return;
                        };


                        TCPDialog tcpsetdlg = new TCPDialog();
                        tcpsetdlg.Address = MyStaticValues.印表機IP;
                        tcpsetdlg.Port = MyStaticValues.印表機埠口;
                        tcpsetdlg.MultiSelect = false;

                        string m_TCPAddress = tcpsetdlg.Address;
                        int m_TCPPort = tcpsetdlg.Port;


                        fs = new TCPConnection(tcpsetdlg.Address, m_TCPPort);
                        if (null == fs)
                        {
                            //error 
                            MaterialMessageBox.ShowError("無法開啟印表機TCP連線");
                            return;
                        }

                        BarcodePrinter = new BarcodePrinter();
                        BarcodePrinter.AddConnection(fs);
                        BarcodePrinter.Connection.Open(); // equal to fs.Open();
                    }

                    PPLZ PPLZEmulation;
                    PPLZEmulation = new PPLZ();
                    BarcodePrinter.AddEmulation(PPLZEmulation);

                    PPLZEmulation.SetUtil.SetUnit(PPLZUnitType.Dot);
                    PPLZEmulation.SetUtil.SetMediaTrack(PPLZMediaTrack.Non_Continuous_Mdeia_Web_Sensing);
                    PPLZEmulation.SetUtil.SetOrientation(false);
                    PPLZEmulation.SetUtil.SetMirror(false);
                    PPLZEmulation.SetUtil.SetPrintMode(PPLZPrintMode.Tear_Off);
                    PPLZEmulation.SetUtil.SetMediaType(PPLZMediaType.Direct_Thermal_Media);


                    byte[] buf;
                    Encoding encoder = Encoding.Default;
                    PPLZEmulation.SetUtil.SetUnit(PPLZUnitType.Dot);
                    PPLZEmulation.SetUtil.SetMediaTrack(PPLZMediaTrack.Non_Continuous_Mdeia_Web_Sensing);
                    PPLZEmulation.SetUtil.SetOrientation(false);
                    PPLZEmulation.SetUtil.SetMirror(false);
                    PPLZEmulation.SetUtil.SetPrintMode(PPLZPrintMode.Tear_Off);
                    PPLZEmulation.SetUtil.SetMediaType(PPLZMediaType.Direct_Thermal_Media);

#endif
                using (Workbook workbook = new Workbook())
                {
                    String 標籤檔案 = ""; 
                    if (模式 == 標籤模式.單筆)
                        標籤檔案 = SQLDB.Get單筆標籤範本檔案FilePath(); 
                    else
                        標籤檔案 = SQLDB.Get群組標籤範本檔案FilePath();
                    
                    workbook.LoadFromFile(標籤檔案);
                    Worksheet sheet = workbook.Worksheets[0];

                    if (模式 == 標籤模式.單筆)
                    {
                        //sheet.Range["C3:C8"].Style.Font.Size = 50;

                        sheet[3, 3].Text = 客戶;
                        sheet[4, 3].Text = 工令編號;
                        sheet[5, 3].Text = 品名;
                        sheet[6, 3].Text = 規格;
                        sheet[7, 3].Text = 數量.ToString();
                        sheet[8, 3].Text = 顏色;
                        sheet[9, 3].Text = 條碼;

                        sheet.Range["C9:C9"].Style.Font.Size = 30;
                        sheet.Range["C3:C9"].AutoFitRows();
                    } else
                    {

                        //sheet.Range["C3:C5"].Style.Font.Size = 50;

                        sheet[3, 3].Text = 客戶;
                        sheet[4, 3].Text = 工令編號;
                        sheet[5, 3].Text = 品名;
                        //sheet[6, 3].Text = 條碼;o

                        sheet.Range["C3:C5"].AutoFitRows();
                    }
 

                    QRCoder coder = new QRCoder();
                    Bitmap bitmap = coder.CreateQrCode(條碼, 550, 550);
                    bitmap.Save(SQLDB.GetQRCodeImage檔案());

                    if (模式 == 標籤模式.單筆)
                    {
                        sheet.Pictures.Add(11, 2, SQLDB.GetQRCodeImage檔案());  //C11 => B11 
                    } else
                    {
                        //B8 
                        sheet.Pictures.Add(7, 2, SQLDB.GetQRCodeImage檔案());
                    }

                                       
                   System.Drawing.Image image = sheet.ToImage(1, 1, 16, 3); 

                    if (模式 == 標籤模式.群組)
                        image = sheet.ToImage(1, 1, 13, 3); 
                    else
                        image = sheet.ToImage(1, 1, 17, 3);


                    Bitmap bitimage = new Bitmap(image);
                    bitimage = resizeImage(bitimage, new System.Drawing.Size(1000, 1577));
                    bitimage.Save(SQLDB.GetTagImage檔案());

#if (!MYTEST)
                    PPLZEmulation.GraphicsUtil.PrintGraphic(0, 0, bitimage, PPLZDataFormat.Base64_LZ77);

#endif
                    //workbook.Save();

                    //String now = DateTime.Now.ToString("yyyy-MM-dd HHmmss"); 
                    //workbook.SaveToFile("d:/sample" + now + ".xlsx");
                }

#if (!MYTEST)
                PPLZEmulation.SetUtil.SetPrintOut(1, 0, 1, false);                
                PPLZEmulation.IOUtil.PrintOut();
#endif
                


            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
                return;
            }
            finally
            {
                //BarcodePrinter.Connection.Close();

                if ((null != fs))
                {
                    fs.Close();// equal to BarcodePrinter.Connection.Close();
                    fs = null;
                }
            }
        }
        public static Bitmap resizeImage(System.Drawing.Image imgToResize, System.Drawing.Size size)
        {
            return (Bitmap)(new Bitmap(imgToResize, size));
        }
        //x = 120, y = 250 
        private void WriteOneRow(PPLZ PPLZEmulation, String 字串A, String 字串B, int x, int y)
        {
            if (字串A.Length == 4)
            {
                PPLZEmulation.TextUtil.StoreTextGraphic("細明體", 30, true, false, false, false, PPLZStorage.Dram, "text2", "工令");
                PPLZEmulation.GraphicsUtil.PrintStoreGraphic(x, y - 30, PPLZStorage.Dram, "text2", 1, 1);
                //PPLZEmulation.GraphicsUtil.PrintBox(x - 20, y - 50, 200, 150, 5);

                PPLZEmulation.TextUtil.StoreTextGraphic("細明體", 30, true, false, false, false, PPLZStorage.Dram, "text2", "編號");
                PPLZEmulation.GraphicsUtil.PrintStoreGraphic(x, y + 30, PPLZStorage.Dram, "text2", 1, 1);
                //PPLZEmulation.GraphicsUtil.PrintBox(x - 20, y - 50, 200, 150, 5);

            }
            else
            {
                PPLZEmulation.TextUtil.StoreTextGraphic("細明體", 30, true, false, false, false, PPLZStorage.Dram, "text2", 字串A);
                PPLZEmulation.GraphicsUtil.PrintStoreGraphic(x, y, PPLZStorage.Dram, "text2", 1, 1);
                //PPLZEmulation.GraphicsUtil.PrintBox(x - 20, y - 50, 200, 150, 5);
            }

            if (字串B.Length > 12)
            {
                PPLZEmulation.TextUtil.StoreTextGraphic("細明體", 34, true, false, false, false, PPLZStorage.Dram, "text3", 字串B);
                PPLZEmulation.GraphicsUtil.PrintStoreGraphic(x + 200, y - 5, PPLZStorage.Dram, "text3", 1, 1);
                //PPLZEmulation.GraphicsUtil.PrintBox(x + 180, y - 50, 600, 150, 5);
            }
            else
            {
                PPLZEmulation.TextUtil.StoreTextGraphic("細明體", 48, true, false, false, false, PPLZStorage.Dram, "text3", 字串B);
                PPLZEmulation.GraphicsUtil.PrintStoreGraphic(x + 200, y - 5, PPLZStorage.Dram, "text3", 1, 1);
                //PPLZEmulation.GraphicsUtil.PrintBox(x + 180, y - 50, 600, 150, 5);
            }
        }

        private void printSingleCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            PrintSingle(root);

            resetTree(root);

            MaterialMessageBox.Show("列印結束"); 
        }

        private void resetTree(TreeViewItem root)
        {
            foreach (var c in root.Children)
            {
                if (c != null && c.IsChecked )
                {
                    c.IsChecked = false; 
                }
                resetTree(c); 
            }
        }
        private void PrintSingle(TreeViewItem root)
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                foreach (var c in root.Children)
                {
                    if (c != null && c.IsChecked && c.Name.Contains("入庫編號"))
                    {
                        String[] arrays = c.Name.Split(',');
                        String 入庫編號 = (arrays[0]).Replace("入庫編號", "").Trim();


                        if (Mode == 列印模式.入庫單)
                        {
                            StockInListPallet pallet = db.StockInListPallets.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                            //客戶名稱改為指送客戶
                            //PrintCode(pallet.客戶名稱, pallet.管制碼, pallet.物料品名, pallet.規格, (double)pallet.數量, pallet.顏色, 入庫編號);
                            String 指送客戶 = db.StockInLists.Where(s => s.單號.Equals(pallet.單號)).Select(s => s.備註).FirstOrDefault();

                            PrintCode(指送客戶, pallet.管制碼, pallet.物料品名, pallet.規格, (double)pallet.數量, pallet.顏色, 入庫編號, 標籤模式.單筆);

                            pallet.列印次數 = pallet.列印次數 + 1;
                        }
                        else
                        {
                            StockInListPalletHistory pallet = db.StockInListPalletHistories.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                            //客戶名稱改為指送客戶
                            String 指送客戶 = db.StockInListHistories.Where(s => s.單號.Equals(pallet.單號)).Select(s => s.備註).FirstOrDefault();
                            //PrintCode(pallet.客戶名稱, pallet.管制碼, pallet.物料品名, pallet.規格, (double)pallet.數量, pallet.顏色, 入庫編號);
                            PrintCode(指送客戶, pallet.管制碼, pallet.物料品名, pallet.規格, (double)pallet.數量, pallet.顏色, 入庫編號, 標籤模式.單筆);

                            pallet.列印次數 = pallet.列印次數 + 1;
                        }

                       // Thread.Sleep(100);
                    }

                    
                    PrintSingle(c);
                }
                db.SaveChanges();

               

            }
            catch(Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message); 
            }
        }
        private void printGroupCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            聯合物料品名 = "";
            聯合條碼 = "";
            聯合客戶名稱 = "";
            聯合管制碼 = "";


            printGroup(root);

            PrintCode(聯合客戶名稱, 聯合管制碼, 聯合物料品名, "", 0, "", 聯合條碼, 標籤模式.群組);

            resetTree(root);

            MaterialMessageBox.Show("列印結束");
        }

        String 聯合物料品名 = "";
        String 聯合條碼 = "";
        String 聯合客戶名稱 = "";
        String 聯合管制碼 = "";

        private void printGroup(TreeViewItem root)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            foreach (var c in root.Children)
            {
                if (c != null && c.IsChecked && c.Name.Contains("入庫編號"))
                {
                    String[] arrays = c.Name.Split(',');
                    String 入庫編號 = (arrays[0]).Replace("入庫編號", "").Trim();
                    if (Mode == 列印模式.入庫單)
                    {
                        StockInListPallet pallet = db.StockInListPallets.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();

                        String 指送客戶 = db.StockInLists.Where(s => s.單號.Equals(pallet.單號)).Select(s => s.備註).FirstOrDefault();

                        //聯合客戶名稱 = pallet.客戶名稱;
                        聯合客戶名稱 = 指送客戶; 
                        聯合管制碼 = pallet.管制碼;

                        pallet.列印次數 = pallet.列印次數 + 1; 
                    } else
                    {
                        StockInListPalletHistory pallet = db.StockInListPalletHistories.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                         
                        String 指送客戶 = db.StockInListHistories.Where(s => s.單號.Equals(pallet.單號)).Select(s => s.備註).FirstOrDefault();

                        //聯合客戶名稱 = pallet.客戶名稱;
                        聯合客戶名稱 = 指送客戶; 

                        聯合管制碼 = pallet.管制碼;
                        pallet.列印次數 = pallet.列印次數 + 1;

                    }
                    聯合條碼 += (arrays[0]).Replace("入庫編號", "") + " ";
                }

                if (c != null && c.IsChecked && c.Name.Contains("物料編號"))
                {
                    String[] arrays = c.Name.Split(' ');
                    聯合物料品名 += " " + arrays[2].Trim();
                }
                printGroup(c);
            }

            db.SaveChanges();

        }
    }


}
