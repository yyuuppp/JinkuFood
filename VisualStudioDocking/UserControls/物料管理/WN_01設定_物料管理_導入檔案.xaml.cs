using BespokeFusion;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using Spire.Xls;
using Spire.Xls.Core;


//using Spire.Xls;
//using Spire.Xls.Core;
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

namespace VisualStudioDocking.UserControls.物料管理
{
    /// <summary>
    /// Interaction logic for WN_02設定_後退式料架_導入檔案.xaml
    /// </summary>客戶管理.WN_01設定_客戶管理_導入檔案
    public partial class WN_01設定_物料管理_導入檔案 : Window, INotifyPropertyChanged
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
        public WN_01設定_物料管理_導入檔案(string 檔案名)
        {
            InitializeComponent(); this.檔案名 = 檔案名;
            this.DataContext = this; 
        }

        public WN_01設定_物料管理_導入檔案()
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

                

                int progress_count = 0;
                
                (sender as BackgroundWorker).ReportProgress((int)((分子 / 分母) * 100));

                for (rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    String 產品編號 = myWorksheet.Cells[rowNum + 1, 1].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 1].Value.ToString();
                    if (String.IsNullOrEmpty(產品編號) || 產品編號.Equals("產品編號")) continue;

                    //String 產品編號 = myWorksheet.Rows[rowNum].Cells[0].Value.ToString();


                    if (dicCustomer.ContainsKey(產品編號) == false)
                        dicCustomer.Add(產品編號, 產品編號);  
                    else
                    {
                        System.Windows.MessageBox.Show("產品編號[" + 產品編號 + "]有重複");
                        return; 
                    }

                }
                for (rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    progress_count++;
                    分子 = progress_count;

                    (sender as BackgroundWorker).ReportProgress((int)((分子 / 分母) * 100));

                    //Debug.Print(myWorksheet.Rows[rowNum].Cells[0].Value + "\n"); 
                    String 產品編號 = myWorksheet.Cells[rowNum + 1, 1].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 1].Value.ToString();
                    if ( String.IsNullOrEmpty(產品編號)||  產品編號.Equals("產品編號")) continue;

                    
                    String 品名規格 = myWorksheet.Cells[rowNum + 1, 2].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 2].Value.ToString();
                    String 包裝單位 = myWorksheet.Cells[rowNum + 1, 3].Value ==null ? "" : myWorksheet.Cells[rowNum + 1, 3].Value.ToString();


                    if (String.IsNullOrEmpty(產品編號)) goto MyLeave;
                    
                    if (產品編號.Equals("@HR-720-20/30"))
                    {
                        產品編號 = 產品編號; 
                    }
                    if (db.MaterialInfoes.Where(s => s.物料編號.Equals(產品編號)).Any() == false)
                    {

                        MaterialInfo materialinfo = new MaterialInfo();
                        materialinfo.物料編號 = 產品編號;
                        materialinfo.物料品名 = 品名規格;
                        materialinfo.單位 = 包裝單位;
                        
                        db.MaterialInfoes.Add(materialinfo);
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

                    int progress_count = 0;

                    foreach (var myWorksheet in package.Workbook.Worksheets)
                    {
                        int totalRows = myWorksheet.Rows.Count();
                        int totalColumns = myWorksheet.Columns.Count();

                      

                        for (int rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                        {
                            String 產品編號 = myWorksheet.Cells[rowNum + 1, 1].Value == null ? "" : myWorksheet.Cells[rowNum + 1, 1].Value.ToString();
                            if (String.IsNullOrEmpty(產品編號) || 產品編號.Equals("產品編號")) continue;

                            //String 產品編號 = myWorksheet.Rows[rowNum].Cells[0].Value.ToString();


                            if (dicCustomer.ContainsKey(產品編號) == false)
                                dicCustomer.Add(產品編號, 產品編號);
                            else
                            {
                                //System.Windows.MessageBox.Show("產品編號[" + 產品編號 + "]有重複");
                                
                            }

                        }
                    }
                }


                using (var package = new ExcelPackage(new FileInfo(檔案名)))
                {
                    int totalLocs = getTotalCustomer(package.Workbook);

                    dicCustomer = new Dictionary<String, String>();

                    foreach (var myWorksheet in package.Workbook.Worksheets) {

                        目前分頁數 += 1;
                        ImportExcelWorkSheet(myWorksheet, sender, e, db, totalLocs);
                    }
                     
                    // 建立分頁
                    //var ws = excel.Workbook.Worksheets.Add("MySheet");

                    // 寫入資料試試
                    //ws.Cells[2, 1].Value = "測試測試";

                    // 儲存 Excel
                    //excel.SaveAs(file);
                }
                Message = "資料匯入完成";
                ShowCloseBtn = true;
                ShowCancelBtn = false;

                LoadingSuccessEvent?.Invoke(this, EventArgs.Empty);
                /*

                using (Spire.Xls.Workbook workbook = new Spire.Xls.Workbook())
                {

                    workbook.LoadFromFile(檔案名);
                    int totalLocs = getTotalCustomer(workbook);
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    foreach (Spire.Xls.Worksheet myWorksheet in workbook.Worksheets)
                    {
                        目前分頁數 += 1;
                        ImportExcelWorkSheet(myWorksheet, sender, e, db, totalLocs);
                    }
                    //db.SaveChangesAsync();

                    //儲存本地 
                    FileInfo file = new FileInfo(檔案名);
                    Directory.CreateDirectory(LogWriter.GetBaseDirectory());
                    FileInfo target = new FileInfo(mysql.GetLocationFilePath());
                    if (target.Exists == true)
                    {
                        target.Delete();
                    }
                    file.CopyTo(mysql.GetLocationFilePath());

                    //上傳DB 
                    mysql.CreateAttachment(mysql.GetLocationFilePath());

                    //System.Windows.MessageBox.Show(this, "資料匯入完成"); 

                    Message = "資料匯入完成"; 
                    ShowCloseBtn = true;
                    ShowCancelBtn = false;

                    LoadingSuccessEvent?.Invoke(this, EventArgs.Empty);

                }
                */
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
