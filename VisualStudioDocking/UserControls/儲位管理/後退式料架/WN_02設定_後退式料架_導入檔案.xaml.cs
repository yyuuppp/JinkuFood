using BespokeFusion;
using OfficeOpenXml.Style;
using Spire.Xls;
using Spire.Xls.Core;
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

namespace VisualStudioDocking.UserControls.儲位管理.後退式料架
{
    /// <summary>
    /// Interaction logic for WN_02設定_後退式料架_導入檔案.xaml
    /// </summary>
    public partial class WN_02設定_後退式料架_導入檔案 : Window, INotifyPropertyChanged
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
        public WN_02設定_後退式料架_導入檔案(string 檔案名)
        {
            InitializeComponent(); this.檔案名 = 檔案名;
            this.DataContext = this; 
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

        private int getTotalLoc(Workbook workbook)
        {
            int totalLoc = 0;
            分頁總數 = 0; 
            foreach (Spire.Xls.Worksheet myWorksheet in workbook.Worksheets)
            {
                int totalRows = myWorksheet.Rows.Count();
                int totalColumns = myWorksheet.Columns.Count();
                
                totalLoc += totalRows * totalColumns;
                分頁總數 += 1; 
            }
            return totalLoc;          
        }
        private void ImportExcelWorkSheet(Worksheet myWorksheet, object sender,
            DoWorkEventArgs e, TaiJinnEntities db, int totalLocs)
        {
            int rowNum = 0;
            int colNum = 0;
            String 儲位 = ""; 
            try
            {
                
                string 標籤 = myWorksheet.Name;
                String 倉 = 標籤.Substring(0, 1); 
                int 層 = int.Parse(標籤.Substring(1,1)); 

                int totalRows = myWorksheet.Rows.Count();
                int totalColumns = myWorksheet.Columns.Count();

                int 分母 = totalRows * totalColumns;
                int 分子 = 0;
                分頁名稱 = myWorksheet.Name;

                Dictionary<String, Loc> dicLoc = new Dictionary<String, Loc>();  

                int progress_count = 0;
                for (rowNum = 0; rowNum < totalRows; rowNum++) //selet starting row here
                {
                    for (colNum = 0; colNum < totalColumns; colNum++)
                    {
                        //Thread.Sleep(100); 
                        progress_count++;
                        分子 = progress_count;

                        if ((rowNum == 2) && (colNum ==1))
                        {
                            int abc = 0; 
                        }
                        int 進度 = (int)((分子 * 100 / 分母)) ;
                        Debug.WriteLine(分頁名稱 + " : " + 進度 + ":rowNum[" + +rowNum + "],colNum[" + colNum+ "],totalRows=["+ totalRows+ "],totalColumns=[" + totalColumns+"]"); 
                        (sender as BackgroundWorker).ReportProgress(進度);

                        儲位 = myWorksheet.Rows[rowNum].Cells[colNum].Value == null ? "" : Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[colNum].Value.ToString().Trim()));

                        
                        if (儲位.Trim().Equals("")) continue;
                        if (儲位.Contains("車道")) continue;
                       
                        if (儲位.Contains("貨架")) continue;
                        if (儲位.Contains("門口")) continue;
                        if (儲位.Contains("外倉")) continue;
                        　

                        if (儲位.Length <= 2) continue; // 不處理 | 
                        if (int.TryParse(儲位, out int a) == true) continue; //不處1,2,.....48 

                        String 儲架 = "";
                        int? i深度 = null;
                        //有深度的儲位 
                        if (MyStaticValues.支援後退式)
                        {
                            if (儲位.IndexOf("-") > 0)
                            {
                                儲架 = 儲位.Substring(0, 儲位.IndexOf("-"));

                                String _深度 = 儲位.Remove(0, 儲位.IndexOf("-") + 1);
                                i深度 = int.Parse(_深度);

                            }
                        } else
                        {
                            儲架 = 儲位;
                        }
                        
                        //new 
                        {
                            Loc loc = new Loc();
                            loc.位置 = 儲位;
                            loc.儲架 = 儲架;
                            loc.儲架深度 = i深度;
                            loc.儲架已用 = 0; 
                            loc.倉 = 倉;
                            loc.層 = 層;

                            loc.標籤 = 標籤;
                            loc.idCOL = colNum;
                            loc.idROW = rowNum;

                            loc.狀態 = ""; // HelpFul_Enum.GetDescript(LOC_STATUS.無);

                            var backColor = myWorksheet.Rows[rowNum].Cells[colNum].Style.Color;

                            loc.背景色 = -1;//backColor.ToArgb();

                            if (dicLoc.ContainsKey(loc.位置) == false)
                            {
                                dicLoc.Add(loc.位置,loc); 
                            }
                        }
                    }
                }

                var distinct = dicLoc.Select(s=>s.Value.儲架).Distinct().ToList(); 
                foreach(var d in distinct) {
                    var c = dicLoc.Where(s => s.Value.儲架.Equals(d)).Count();
                    var list = dicLoc.Where(s => s.Value.儲架.Equals(d)).ToList(); 
                    foreach(var v in list)
                    {
                        v.Value.儲架深度 = c; 
                    }
                }
                
                foreach(var v in dicLoc) 
                {
 
                    Boolean checkExists = db.Locs.Where(s => s.位置.Equals(v.Value.位置)).Any();
                    if (checkExists)
                    {
                        //即使重複仍然全部更新 
                        Loc loc = db.Locs.Where(s => s.位置.Equals(v.Value.位置)).FirstOrDefault();
                        loc.標籤 = 標籤;
                        loc.idCOL = v.Value.idCOL;
                        loc.idROW = v.Value.idROW;
                        loc.儲架深度 = v.Value.儲架深度;
                        loc.儲架 = v.Value.儲架;
                        loc.倉 = 倉;
                        loc.層 = 層;
                        //var backColor = myWorksheet.Rows[rowNum].Cells[colNum].Style.Color;
                        loc.背景色 = -1;//backColor.ToArgb();

                    }
                    else //新增
                    {
                        /*
                        Loc loc = new Loc();
                        loc.idCOL = v.Value.idCOL;
                        loc.idROW = v.Value.idROW;
                        loc.儲架深度 = v.Value.儲架深度;

                        loc.倉 = 倉;
                        loc.層 = 層;

                        loc.標籤 = 標籤;
                        loc.idCOL = colNum;
                        loc.idROW = rowNum;

                        loc.狀態 = ""; // HelpFul_Enum.GetDescript(LOC_STATUS.無);

                        var backColor = myWorksheet.Rows[rowNum].Cells[colNum].Style.Color;

                        loc.背景色 = -1;//backColor.ToArgb(); */
                        db.Locs.Add(v.Value);

                    }
                }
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
                    int totalLocs = getTotalLoc(workbook);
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
                System.Windows.MessageBox.Show(ex.Message);         
            }
        }

        private void CloseCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }
    }
}
