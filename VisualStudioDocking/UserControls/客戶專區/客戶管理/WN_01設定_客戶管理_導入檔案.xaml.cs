using BespokeFusion;
using OfficeOpenXml;
using OfficeOpenXml.Style;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.客戶管理
{
    /// <summary>
    /// Interaction logic for WN_02設定_後退式料架_導入檔案.xaml
    /// </summary>客戶管理.WN_01設定_客戶管理_導入檔案
    public partial class WN_01設定_客戶管理_導入檔案 : Window, INotifyPropertyChanged
    {
        public event EventHandler LoadingSuccessEvent;


        SQLDB mysql = new SQLDB();

        String 檔案名 = "";

        String _分頁名稱 = "";
        int _分頁總數 = 0;
        int _目前分頁數 = 0;

        bool _showCancelBtn = true; 
        public bool ShowCancelBtn
        {
            get
            {
                return _showCancelBtn;
            }
            set
            {
                _showCancelBtn = value;
                NotifyPropertyChanged("ShowCancelBtn");
            }
        }

        bool _showCloseBtn = false;
        public bool ShowCloseBtn
        {
            get
            {
                return _showCloseBtn;
            }
            set
            {
                _showCloseBtn = value;
                NotifyPropertyChanged("ShowCloseBtn");
            }
        }

        String _Message = "";
        public String Message
        {
            get
            {
                return _Message;
            }
            set
            {
                _Message = value;
                NotifyPropertyChanged("Message");
            }
        }
        public int 目前分頁數
        {
            get
            {
                return _目前分頁數;
            }
            set
            {
                _目前分頁數 = value;
                NotifyPropertyChanged("目前分頁數");
            }
        }
        public String 分頁名稱
        {
            get
            {
                return _分頁名稱;
            }
            set
            {
                _分頁名稱 = value;
                NotifyPropertyChanged("分頁名稱");
            }
        }

        public int 分頁總數
        {
            get
            {
                return _分頁總數;
            }
            set
            {
                _分頁總數 = value;
                NotifyPropertyChanged("分頁總數");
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
        public WN_01設定_客戶管理_導入檔案(string 檔案名)
        {
            InitializeComponent(); this.檔案名 = 檔案名;
            this.DataContext = this; 
        }

        public WN_01設定_客戶管理_導入檔案()
        {
            InitializeComponent(); this.DataContext = this;
        }
        BackgroundWorker worker; 
        private void Window_ContentRendered(object sender, EventArgs e)
        {
            try
            {
                worker = new BackgroundWorker();
                worker.WorkerReportsProgress = true;
                worker.DoWork += ImportingExcelFile;
                worker.ProgressChanged += worker_ProgressChanged;
                worker.RunWorkerCompleted += worker_RunWorkerCompleted;
                worker.WorkerSupportsCancellation = true;
                worker.RunWorkerAsync();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message);
            }
        }

        private void worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //MaterialMessageBox.Show("讀檔成功"); 
            //this.Close(); 
        }

        //void worker_DoWork(object sender, DoWorkEventArgs e)
        //{
        //    for (int i = 0; i < 100; i++)
        //    {
        //        (sender as BackgroundWorker).ReportProgress(i);
        //        Thread.Sleep(100);
        //    }
        //}

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (worker.IsBusy)
            {
                worker.CancelAsync();
            }
            this.Close(); 
        }       
        void worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            pbStatus.Value = e.ProgressPercentage;
        }

        private int getTotalCustomer(ExcelWorkbook workbook)
        {
            int totalCustomer = 0;
            分頁總數 = 0; 
            foreach (ExcelWorksheet myWorksheet in workbook.Worksheets)
            {
                int totalRows = myWorksheet.Rows.Count();
                int totalColumns = myWorksheet.Columns.Count();

                totalCustomer += totalRows * totalColumns;
                分頁總數 += 1; 
            }
            return totalCustomer;          
        }

        int idx客戶編號 = 1;

        Dictionary<String, String> dicCustomer = new Dictionary<String, String>();
        private void ImportExcelWorkSheet(ExcelWorksheet myWorksheet, object sender,
            DoWorkEventArgs e, TaiJinnEntities db, int totalLocs)
        {
            int rowNum = 0;
            int colNum = 0;
            String 儲位 = ""; 
            try
            {
                
                string 標籤 = myWorksheet.Name;
                

                int totalRows = myWorksheet.Rows.Count();
                int totalColumns = myWorksheet.Columns.Count();

                int 分母 = totalRows  ;
                int 分子 = 0;
                分頁名稱 = myWorksheet.Name;

                Dictionary<String, String> dicCustomer = new Dictionary<String, String>();  

                int progress_count = 0;
                
                (sender as BackgroundWorker).ReportProgress((int)((分子 / 分母) * 100));

                for (rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    String 客戶編號 = myWorksheet.Cells[rowNum + 1, 1].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 1].Value.ToString();
                     
                    if (String.IsNullOrEmpty(客戶編號) || 客戶編號.Equals("客戶編號")) continue;
                    //if (myWorksheet.Rows[rowNum].Cells[0].DisplayedText != null)
                    //    客戶編號 =  myWorksheet.Rows[rowNum].Cells[0].DisplayedText.ToString();
                    //else
                    //    客戶編號 = myWorksheet.Rows[rowNum].Cells[0].Value.ToString();
                    if (dicCustomer.ContainsKey(客戶編號) == false)
                        dicCustomer.Add(客戶編號, 客戶編號);  
                    else
                    {
                        System.Windows.MessageBox.Show("客戶編號[" + 客戶編號 + "]有重複");
                        //return; 
                    }

                }

                idx客戶編號 = 0; 
                for (rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    progress_count++;
                    分子 = progress_count;

                    (sender as BackgroundWorker).ReportProgress((int)((分子 / 分母) * 100));


                    String 客戶編號 = myWorksheet.Cells[rowNum + 1, 1].Text == null ? "" : myWorksheet.Cells[rowNum + 1, 1].Text;

                    if (String.IsNullOrEmpty(客戶編號) || 客戶編號.Equals("客戶編號")) continue;

                    
                    String 客戶全稱 = myWorksheet.Cells[rowNum + 1, 2].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 2].Value.ToString();
                    String 客戶簡稱 = ""; 
                    String 聯絡人 = myWorksheet.Cells[rowNum + 1, 3].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 3].Value.ToString();
                    String 送貨地址 = myWorksheet.Cells[rowNum + 1, 4].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 4].Value.ToString();
                    String 聯絡電話一 = myWorksheet.Cells[rowNum + 1, 5].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 5].Value.ToString();
                    String 發票地址 = ""; // myWorksheet.Cells[rowNum + 1, 6].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 6].Value.ToString();
                    // myWorksheet.Cells[rowNum + 1, 7].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 7].Value.ToString();


                    //if (myWorksheet.Rows[rowNum].Cells[0].DisplayedText != null)
                    //    客戶編號 = myWorksheet.Rows[rowNum].Cells[0].DisplayedText.ToString();
                    //else
                    //    客戶編號 = myWorksheet.Rows[rowNum].Cells[0].Value.ToString();

                     
                    if (String.IsNullOrEmpty(客戶編號)) goto MyLeave;
                    if (db.Customers.Where(s => s.客戶編號.Equals(客戶編號)).Any() == false)
                    {

                        Customer customer = new Customer();
                        customer.客戶編號 = 客戶編號;
                        customer.客戶名 = 客戶全稱;
                        customer.客戶全稱 = 客戶全稱;
                        customer.聯絡人 = 聯絡人;
                        customer.電話 = 聯絡電話一;
                        customer.發票地址 = 發票地址;
                        customer.送貨地址 = 送貨地址;

                        db.Customers.Add(customer);
                    }
                }
MyLeave: 
                
                db.SaveChanges(); 
                 
            }
            catch (Exception ex)
            {
                throw ex; 
                
            };

        }
        private void ImportingExcelFile(object sender, DoWorkEventArgs e)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("yyuuppp");

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var excelFile = new FileInfo(檔案名);

                using (var package = new ExcelPackage(new FileInfo(檔案名)))
                {
                                          
                    int totalLocs = getTotalCustomer(package.Workbook);
                    dicCustomer = new Dictionary<String, String>();

                    foreach (var myWorksheet in package.Workbook.Worksheets)
                    {
                        
                        目前分頁數 += 1;
                        ImportExcelWorkSheet(myWorksheet, sender, e, db, totalLocs);
                    }
                    //db.SaveChangesAsync();

                   

                    //System.Windows.MessageBox.Show(this, "資料匯入完成"); 

                    Message = "資料匯入完成"; 
                    ShowCloseBtn = true;
                    ShowCancelBtn = false;

                    LoadingSuccessEvent?.Invoke(this, EventArgs.Empty);

                }

            }

            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message);         
            }
        }

        private void CloseCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }
    }
}
