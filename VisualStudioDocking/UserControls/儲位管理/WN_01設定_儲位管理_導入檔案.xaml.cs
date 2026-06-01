using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
using System.Threading;
using System.Data.Entity.Validation;
using System.IO;
using System.Windows.Forms;
using VisualStudioDocking.Model;
using Microsoft.VisualStudio.DesignTools.Extensibility.Interaction;
using Spire.Xls;
using System.Drawing;
using System.Runtime.CompilerServices;
using VisualStudioDocking.Model.SQLDB;
using BespokeFusion;

namespace VisualStudioDocking.UserControls.儲位管理
{
    /// <summary>
    /// WN_01設定_儲位管理_導入檔案.xaml 的互動邏輯
    /// </summary>
    public partial class WN_01設定_儲位管理_導入檔案 : Window, INotifyPropertyChanged
    {
        SQLDB mysql = new SQLDB();

        String 檔案名 = "";

        String _分頁名稱 = "";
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
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public WN_01設定_儲位管理_導入檔案(string 檔案名)
        {
            InitializeComponent();
            this.檔案名 = 檔案名;
        }

        private void Window_ContentRendered(object sender, EventArgs e)
        {
            BackgroundWorker worker = new BackgroundWorker();
            worker.WorkerReportsProgress = true;
            worker.DoWork += ImportingExcelFile;
            worker.ProgressChanged += worker_ProgressChanged;


            worker.RunWorkerAsync();
        }
        void worker_DoWork(object sender, DoWorkEventArgs e)
        {
            for (int i = 0; i < 100; i++)
            {
                (sender as BackgroundWorker).ReportProgress(i);
                Thread.Sleep(100);
            }
        }

        void worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            pbStatus.Value = e.ProgressPercentage;
        }

        private void ImportExcelWorkSheet(Worksheet myWorksheet, object sender, DoWorkEventArgs e, TaiJinnEntities db)
        {
            try
            {
                string 標籤 = myWorksheet.Name;
                int totalRows = myWorksheet.Rows.Count();
                int totalColumns = myWorksheet.Columns.Count();

                int 分母 = totalRows * totalColumns;
                int 分子 = 0;
                分頁名稱 = myWorksheet.Name;

                int progress_count = 0;
                for (int rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    for (int colNum = 0; colNum < totalColumns; colNum++)
                    {
                        progress_count++;
                        分子 = progress_count;

                        (sender as BackgroundWorker).ReportProgress((int)((分子 / 分母) * 100));

                        String 儲位 = myWorksheet.Rows[rowNum].Cells[colNum].Value == null ? "" : Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[colNum].Value.ToString().Trim()));

                        if (儲位.Trim().Equals("")) continue;
                        if (儲位.Equals("車道")) continue;
                        if (儲位.Equals("貨架")) continue;
                        if (儲位.Equals("門口")) continue;
                        if (儲位.Equals("外倉")) continue;
                        if (儲位.Equals("佳里倉")) continue;
                        if (儲位.Length <= 3) continue; // 不處理 | 
                        if (int.TryParse(儲位, out int a) == true) continue; //不處1,2,.....48 



                        Boolean checkExists = db.Locs.Where(s => s.位置.Equals(儲位)).Any();
                        if (checkExists)
                        {
                            //即使重複仍然全部更新 
                            Loc loc = db.Locs.Where(s => s.位置.Equals(儲位)).FirstOrDefault();
                            loc.idCOL = colNum;
                            loc.idROW = rowNum;
                            loc.標籤 = 標籤;
                            var backColor = myWorksheet.Rows[rowNum].Cells[colNum].Style.Color;
                            loc.背景色 = -1;//backColor.ToArgb();

                            db.SaveChanges();
                        }
                        else //新增
                        {

                            Loc loc = new Loc();
                            loc.idCOL = colNum;
                            loc.idROW = rowNum;
                            loc.標籤 = 標籤;
                            loc.位置 = 儲位;
                            loc.狀態 = ""; // HelpFul_Enum.GetDescript(LOC_STATUS.無);

                            var backColor = myWorksheet.Rows[rowNum].Cells[colNum].Style.Color;

                            loc.背景色 = -1;//backColor.ToArgb();
                            db.Locs.Add(loc);


                        }
                    }
                }
            }

            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message);
            }
        }
        private void ImportingExcelFile(object sender, DoWorkEventArgs e)
        {
            try
            {
                using (Spire.Xls.Workbook workbook = new Spire.Xls.Workbook())
                {

                    workbook.LoadFromFile(檔案名);

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    foreach (Spire.Xls.Worksheet myWorksheet in workbook.Worksheets)
                    {
                        ImportExcelWorkSheet(myWorksheet, sender, e, db);
                    }
                    db.SaveChanges();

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

                    this.Close();
                }

            }

            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message);
            }
        }

    }
}
