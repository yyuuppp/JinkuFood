using Spire.Xls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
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
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.供應商管理
{
    /// <summary>
    /// Interaction logic for WN_01設定_供應商管理_導入檔案.xaml
    /// </summary>
    public partial class WN_01設定_供應商管理_導入檔案 : Window, INotifyPropertyChanged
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

        public WN_01設定_供應商管理_導入檔案(string 檔案名)
        {
            InitializeComponent(); this.檔案名 = 檔案名;
            this.DataContext = this;
        }
        public WN_01設定_供應商管理_導入檔案()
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
            
            if ( worker != null && worker.IsBusy)
            {
                worker.CancelAsync();
            }
            this.Close();
        }
        void worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            pbStatus.Value = e.ProgressPercentage;
        }

        private int getTotalVendor(Workbook workbook)
        {
            int totalVendor = 0;
            分頁總數 = 0;
            foreach (Spire.Xls.Worksheet myWorksheet in workbook.Worksheets)
            {
                int totalRows = myWorksheet.Rows.Count();
                int totalColumns = myWorksheet.Columns.Count();

                totalVendor += totalRows * totalColumns;
                分頁總數 += 1;
            }
            return totalVendor;
        }

        int idx供應商編號 = 1;
        private void ImportExcelWorkSheet(Worksheet myWorksheet, object sender,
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

                int 分母 = totalRows;
                int 分子 = 0;
                分頁名稱 = myWorksheet.Name;

                Dictionary<String, String> dicVendor = new Dictionary<String, String>();

                int progress_count = 0;

                for (rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    if (myWorksheet.Rows[rowNum].Cells[0].Value.Equals("廠商編號")) continue;

                    String 供應商編號 = "";
                    if (myWorksheet.Rows[rowNum].Cells[0].DisplayedText != null)
                        供應商編號 = myWorksheet.Rows[rowNum].Cells[0].DisplayedText.ToString();
                    else
                        供應商編號 = myWorksheet.Rows[rowNum].Cells[0].Value.ToString();
                    if (dicVendor.ContainsKey(供應商編號) == false)
                        dicVendor.Add(供應商編號, 供應商編號);
                    else
                    {
                        System.Windows.MessageBox.Show("供應商編號[" + 供應商編號 + "]有重複");
                        return;
                    }

                }

                //idx供應商編號 = 0;
                for (rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    progress_count++;
                    分子 = progress_count;

                    (sender as BackgroundWorker).ReportProgress((int)((分子 / 分母) * 100));

                    if (myWorksheet.Rows[rowNum].Cells[0].Value.Equals("廠商編號")) continue;


                    String 供應商編號 = "";
                    String 供應商簡稱 = myWorksheet.Rows[rowNum].Cells[1].Value.ToString();
                    String 供應商全稱 = myWorksheet.Rows[rowNum].Cells[2].Value.ToString();
                    String 聯絡人 = myWorksheet.Rows[rowNum].Cells[3].Value.ToString();
                    String 聯絡電話一 = myWorksheet.Rows[rowNum].Cells[4].Value.ToString();
                    String 聯絡電話二 = myWorksheet.Rows[rowNum].Cells[5].Value.ToString();
                     
                    if (myWorksheet.Rows[rowNum].Cells[0].DisplayedText != null)
                        供應商編號 = myWorksheet.Rows[rowNum].Cells[0].DisplayedText.ToString();
                    else
                        供應商編號 = myWorksheet.Rows[rowNum].Cells[0].Value.ToString();


                    if (String.IsNullOrEmpty(供應商編號)) goto MyLeave;
                    if (db.Vendors.Where(s => s.供應商編號.Equals(供應商編號)).Any() == false)
                    {

                        Vendor vendor = new Vendor();
                        vendor.供應商編號 = 供應商編號;
                        vendor.供應商名稱 = 供應商簡稱;
                        vendor.供應商全稱 = 供應商全稱;
                        vendor.聯絡人 = 聯絡人;
                        vendor.電話一 = 聯絡電話一;
                        vendor.電話二 = 聯絡電話二;
                        

                        db.Vendors.Add(vendor);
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

                using (Spire.Xls.Workbook workbook = new Spire.Xls.Workbook())
                {

                    workbook.LoadFromFile(檔案名);
                    int totalLocs = getTotalVendor(workbook);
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

            }

            catch (Exception ex)
            {
                this.Close();
                System.Windows.MessageBox.Show(ex.Message);
            }
        }

        private void CloseCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }
    }
}
