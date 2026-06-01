using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using System.Windows.Forms.VisualStyles;
using System.Windows.Input;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using VisualStudioDocking.Model;
using OfficeOpenXml;
using Microsoft.Xaml.Behaviors;
using System.Windows;
using GalaSoft.MvvmLight.CommandWpf;
using Telerik.Windows.Controls;
using VisualStudioDocking.View;
using BespokeFusion;

namespace VisualStudioDocking.PBModel
{
    //從usercontrol的viewmodel去關window
    //https://social.msdn.microsoft.com/Forums/en-US/1836278d-735f-4f35-b5ab-67dec950870b/is-there-a-way-to-close-usercontrol-from-viewmodel-in-wpf?forum=wpf
     
    class ProgressBarViewModel : ViewModelBase
    {

        public ICommand CloseCommand => new DelegateCommand(obj =>
        {
            if (obj is Window window)
            {
                window.Close();
            }
        });


        #region Member Fields
        Double _Value;
        bool _IsInProgress;
        int _Min = 0, _Max = 0;
        String _FileName = "";
        String _ProcessName = "";
        Boolean _IsCancelling = false;
        #endregion

        #region Member RelayCommands that implement ICommand
        RelayCommand _Increment;
        RelayCommand _IncrementBy1;
        RelayCommand _IncrementAsBackgroundProcess;
        RelayCommand _ResetCounter;

        RelayCommand _SelectFile;
        RelayCommand _Upload;
        RelayCommand _Cancel;
        #endregion


        public RelayCommand<IClosable> CloseWindowCommand { get; set; } 

        #region Constructors
        /// <summary>
        /// The default constructor
        /// </summary>
        public ProgressBarViewModel()
        {
            this.CloseWindowCommand = new RelayCommand <IClosable> (this.CloseWindow); 
        }
        #endregion

        #region Properties
        /// <summary>
        /// Used to mark if the counter is in progress so the counter can't be started
        /// while it is already running.
        /// </summary>
        public bool IsInProgress
        {
            get { return _IsInProgress; }
            set
            {
                _IsInProgress = value;
                NotifyPropertyChanged("IsInProgress");
                NotifyPropertyChanged("IsNotInProgress");
            }
        }

        public bool IsNotInProgress
        {
            get { return !IsInProgress; }
        }

        public int Max
        {
            get { return _Max; }
            set { _Max = value; NotifyPropertyChanged("Max"); }
        }

        public int Min
        {
            get { return _Min; }
            set { _Min = value; NotifyPropertyChanged("Min"); }
        }

        /// <summary>
        /// This is the Value.  The Counter should display this.
        /// </summary>
        public Double Value
        {
            get { return _Value; }
            set
            {
                if (value <= _Max)
                {
                    if (value >= _Min) { _Value = value; }
                    else { _Value = _Min; }
                }
                else { _Value = _Max; }
                NotifyPropertyChanged("Value");
            }
        }
        public String FileName
        {
            get { return _FileName; }
            set
            {
                _FileName = value;
                NotifyPropertyChanged("FileName");
            }
        }
        public String ProcessName
        {
            get { return _ProcessName; }
            set
            {
                _ProcessName = value;
                NotifyPropertyChanged("ProcessName");
            }
        }
        //_IsCancelling

        public Boolean IsCancelling
        {
            get { return _IsCancelling; }
            set
            {
                _IsCancelling = value;
                NotifyPropertyChanged("IsCancelling");
            }
        }
        #region ICommand Properties
        /// <summary>
        /// An ICommand representation of the Increment() function.
        /// </summary>
        public ICommand IncrementBy1
        {
            get
            {
                if (_IncrementBy1 == null)
                {
                    _IncrementBy1 = new RelayCommand(param => this.Increment());
                }
                return _IncrementBy1;
            }
        }

        public ICommand SelectFile
        {
            get
            {
                if (_SelectFile == null)
                {
                    _SelectFile = new RelayCommand(param => this.SelectFileFunc());
                }
                return _SelectFile;
            }
        }

        public ICommand Cancel
        {
            get
            {
                if (_Cancel == null)
                {
                    _Cancel = new RelayCommand(param => this.CancelFunc());
                }
                return _Cancel;
            }
        }

        public ICommand UploadCmd
        {
            get
            {
                if (_Upload == null)
                {
                    _Upload = new RelayCommand(param => this.UploadFunc());
                }
                return _Upload;
            }
        }
        /// <summary>
        /// An ICommand representation of the IncrementProgressForegroundWorker() function.
        /// </summary>
        public ICommand IncrementAsForegroundProcess
        {
            get
            {
                if (_Increment == null)
                {
                    _Increment = new RelayCommand(param => this.IncrementProgressForeground());
                }
                return _Increment;
            }
        }

        /// <summary>
        /// An ICommand representation of the IncrementProgressForeground() function.
        /// </summary>
        public ICommand IncrementAsBackgroundProcess
        {
            get
            {
                if (_IncrementAsBackgroundProcess == null)
                {
                    _IncrementAsBackgroundProcess = new RelayCommand(param => this.IncrementProgressBackgroundWorker());
                }
                return _IncrementAsBackgroundProcess;
            }
        }

        /// <summary>
        /// An ICommand representation of the Reset() function.
        /// </summary>
        public ICommand ResetCounter
        {
            get
            {
                if (_ResetCounter == null)
                {
                    _ResetCounter = new RelayCommand(param => this.Reset());
                }
                return _ResetCounter;
            }
        }
        #endregion ICommand Properties
        #endregion

        #region Functions
        /// <summary>
        /// This function manually increments the counter by 1 in the foreground.
        /// Because it only increments by one, the WPF control bound to Value will
        /// display the new value when this function completes.
        /// </summary>
        /// 

        private void CloseWindow(IClosable window)
        {
            if (window != null)
            {
                window.Close();
            }

        }
        public void CancelFunc()
        {

        }

        public void UploadFunc()
        {
            try
            {
                if (檢查資料(FileName) == false) return;

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                ExcelPackage.License.SetNonCommercialOrganization("yyuuppp");
                using (ExcelPackage xlPackage = new ExcelPackage(new FileInfo(FileName))) // @"" + dialog.FileName )))
                {
                    Boolean doall = false;

                    foreach (ExcelWorksheet myWorksheet in xlPackage.Workbook.Worksheets)
                    {

                        //var myWorksheet = xlPackage.Workbook.Worksheets.First(); //select sheet here
                        var totalRows = myWorksheet.Dimension.End.Row;
                        var totalColumns = myWorksheet.Dimension.End.Column;

                        Max = totalRows;
                        Min = 1;
                        ProcessName = myWorksheet.Name;


                        for (int rowNum = 1; rowNum <= totalRows; rowNum++) //selet starting row here
                        {
                            if (IsCancelling == true)//停止
                            {
                              
                                return;
                            }


                            Value = rowNum;


                            String 客戶編號 = myWorksheet.Cells[rowNum, 1].Value == null ? "" : myWorksheet.Cells[rowNum, 1].Value.ToString().Trim();


                            String 客戶名 = myWorksheet.Cells[rowNum, 2].Value == null ? "" : myWorksheet.Cells[rowNum, 2].Value.ToString().Trim();

                            String 物料編號 = myWorksheet.Cells[rowNum, 3].Value == null ? "" : myWorksheet.Cells[rowNum, 3].Value.ToString().Trim();
                            String 物料品名 = myWorksheet.Cells[rowNum, 4].Value == null ? "" : myWorksheet.Cells[rowNum, 4].Value.ToString().Trim();
                            String 成分 = myWorksheet.Cells[rowNum, 5].Value == null ? "" : myWorksheet.Cells[rowNum, 5].Value.ToString().Trim();
                            String 原料分類 = myWorksheet.Cells[rowNum, 6].Value == null ? "" : myWorksheet.Cells[rowNum, 6].Value.ToString().Trim();
                            String 貨品分類 = myWorksheet.Cells[rowNum, 7].Value == null ? "" : myWorksheet.Cells[rowNum, 7].Value.ToString().Trim();

                            String 保存天數 = myWorksheet.Cells[rowNum, 8].Value == null ? "" : myWorksheet.Cells[rowNum, 8].Value.ToString().Trim();
                            String 到期通知 = myWorksheet.Cells[rowNum, 9].Value == null ? "" : myWorksheet.Cells[rowNum, 9].Value.ToString().Trim();
                            String 商品周轉率 = myWorksheet.Cells[rowNum, 10].Value == null ? "" : myWorksheet.Cells[rowNum, 10].Value.ToString().Trim();
                            String 單位 = myWorksheet.Cells[rowNum, 11].Value == null ? "" : myWorksheet.Cells[rowNum, 11].Value.ToString().Trim();
                            String 備註 = myWorksheet.Cells[rowNum, 12].Value == null ? "" : myWorksheet.Cells[rowNum, 12].Value.ToString().Trim();

                            if (String.IsNullOrEmpty(客戶編號)) continue;
                            if (String.IsNullOrEmpty(物料品名)) continue;

                            if (物料品名.Contains("物料品名")) continue;


                            MaterialInfo info = new MaterialInfo();
                            Boolean 要更新 = false;
                            Boolean 要新增 = false;

                            Boolean checkExists = db.MaterialInfoes.Where(s => s.客戶編號.Equals(客戶編號) && s.物料編號.Equals(物料編號)).Any();
                            if (checkExists)
                            {
                                要更新 = true;
                            }
                            else
                            {
                                要新增 = true;
                            }

                            if (要更新)
                                info = db.MaterialInfoes.Where(s => s.客戶編號.Equals(客戶編號) && s.物料編號.Equals(物料編號)).FirstOrDefault();
                            info.客戶編號 = 客戶編號;
                            info.客戶名稱 = 客戶名;
                            info.物料編號 = 物料編號;
                            info.物料品名 = 物料品名;
                            info.成分 = 成分;
                            info.原料分類 = 原料分類;
                            info.貨品分類 = 貨品分類;
                            info.保存天數 = int.Parse(保存天數);
                            info.到期通知 = int.Parse(到期通知);
                            info.商品周轉率 = 商品周轉率;
                            info.單位 = 單位;
                            info.備註 = 備註;
                            if (要新增)
                            {
                                db.MaterialInfoes.Add(info);
                            }
                            db.SaveChanges();
                            LogWriter.WriteTraceLog("建構客戶編號[" + 客戶編號 + "],物料編號[" + 物料編號 + "]進SQLDB , 成功!");
                        }
                    }

                    db.SaveChanges();
                    MaterialMessageBox.Show("資料匯入完成", "通知");
                     
                    return;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private Boolean 檢查資料(String 檔案名稱)
        {
            try
            {
                ExcelPackage.License.SetNonCommercialOrganization("yyuuppp");
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                using (ExcelPackage xlPackage = new ExcelPackage(new FileInfo(檔案名稱))) // @"" + dialog.FileName )))
                {
                    Boolean doall = false;
                    
                    ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                    foreach (ExcelWorksheet myWorksheet in xlPackage.Workbook.Worksheets)
                    {

                        //var myWorksheet = xlPackage.Workbook.Worksheets.First(); //select sheet here
                        var totalRows = myWorksheet.Dimension.End.Row;
                        var totalColumns = myWorksheet.Dimension.End.Column;

                        //var sb = new StringBuilder(); //this is your your data

                        for (int rowNum = 1; rowNum <= totalRows; rowNum++) //selet starting row here
                        {
                            //var row = myWorksheet.Cells[rowNum, 1, rowNum, totalColumns].Select(c => c.Value == null ? string.Empty : c.Value.ToString());
                            // sb.AppendLine(string.Join(",", row));

                            String 客戶編號 = myWorksheet.Cells[rowNum, 1].Value == null ? "" : myWorksheet.Cells[rowNum, 1].Value.ToString().Trim();


                            String 客戶名 = myWorksheet.Cells[rowNum, 2].Value == null ? "" : myWorksheet.Cells[rowNum, 2].Value.ToString().Trim();

                            String 物料編號 = myWorksheet.Cells[rowNum, 3].Value == null ? "" : myWorksheet.Cells[rowNum, 3].Value.ToString().Trim();
                            String 物料品名 = myWorksheet.Cells[rowNum, 4].Value == null ? "" : myWorksheet.Cells[rowNum, 4].Value.ToString().Trim();
                            String 成分 = myWorksheet.Cells[rowNum, 5].Value == null ? "" : myWorksheet.Cells[rowNum, 5].Value.ToString().Trim();
                            String 原料分類 = myWorksheet.Cells[rowNum, 6].Value == null ? "" : myWorksheet.Cells[rowNum, 6].Value.ToString().Trim();
                            String 貨品分類 = myWorksheet.Cells[rowNum, 7].Value == null ? "" : myWorksheet.Cells[rowNum, 7].Value.ToString().Trim();

                            String 保存天數 = myWorksheet.Cells[rowNum, 8].Value == null ? "" : myWorksheet.Cells[rowNum, 8].Value.ToString().Trim();
                            String 到期通知 = myWorksheet.Cells[rowNum, 9].Value == null ? "" : myWorksheet.Cells[rowNum, 9].Value.ToString().Trim();
                            String 商品周轉率 = myWorksheet.Cells[rowNum, 10].Value == null ? "" : myWorksheet.Cells[rowNum, 10].Value.ToString().Trim();
                            String 單位 = myWorksheet.Cells[rowNum, 11].Value == null ? "" : myWorksheet.Cells[rowNum, 11].Value.ToString().Trim();
                            String 備註 = myWorksheet.Cells[rowNum, 12].Value == null ? "" : myWorksheet.Cells[rowNum, 12].Value.ToString().Trim();



                            if (String.IsNullOrEmpty(客戶編號)) continue;
                            if (String.IsNullOrEmpty(物料品名)) continue;

                            if (物料品名.Contains("物料品名")) continue;

                            if (db.Customers.Where(s => s.客戶編號.Equals(客戶編號) && s.客戶名.Equals(客戶名)).Any() == false)
                            {
                                MaterialMessageBox.ShowError("第" + rowNum + "行,客戶編號[" + 客戶編號 + "]/客戶名[" + 客戶名 + "]不存在!");
                                return false;
                            }
                            int tmp = 0;
                            if (int.TryParse(保存天數, out tmp) == false)
                            {
                                MaterialMessageBox.ShowError("第" + rowNum + "行,保存天數非數字!");                                 
                                return false;
                            }
                            tmp = 0;
                            if (int.TryParse(到期通知, out tmp) == false)
                            {
                                MaterialMessageBox.ShowError("第" + rowNum + "行,到期通知非數字!");                                 
                                return false;
                            }
                            //原料,成品
                            if (!(原料分類.Equals("原料") || 原料分類.Equals("成品")))
                            {
                                MaterialMessageBox.ShowError("第" + rowNum + "行,原料分類非原料/成品!");                                 
                                return false;
                            }
                            //冷凍,生鮮
                            if (!(貨品分類.Equals("冷凍") || 貨品分類.Equals("生鮮")))
                            {
                                MaterialMessageBox.ShowError("第" + rowNum + "行,貨品分類非冷凍/生鮮!");                                 
                                return false;
                            }
                            //桶  個  箱   袋   板  條
                            if (!(單位.Equals("桶") || 單位.Equals("個") || 單位.Equals("箱") || 單位.Equals("袋") || 單位.Equals("板") || 單位.Equals("條")))
                            {
                                MaterialMessageBox.ShowError("第" + rowNum + "行,單位非桶/個/箱/袋/板/條!");                                 
                                return false;
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                return false;
            }
        }
        public void SelectFileFunc()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog();
            // dialog.FileName = "Document"; // Default file name
            // dialog.DefaultExt = ".txt"; // Default file extension
            dialog.Filter = "xls files (*.*)|*.xls;*.xlsx"; // Filter files by extension

            // Show open file dialog box
            bool? result = dialog.ShowDialog();

            // Process open file dialog box results
            if (result == true)
            {
                // Open document
                FileName = dialog.FileName;
            }
        }
        public void Increment()
        {
            // If we are in progress already, don't do anything
            if (IsInProgress)
                return;

            // If the value is already at 10, start the counting over.
            if (Value == 10)
                Reset();
            Value++;
        }

        /// <summary>
        /// This function starts the counter as a foreground process.
        /// This doesn't work.  It counts to 10 but the UI is not updated
        /// until the function completes.  This is especially problematic
        /// since the buttons are left enabled.
        /// </summary>
        public void IncrementProgressForeground()
        {
            // If we are in progress already, don't do anything
            if (IsInProgress)
                return;
            Reset();
            IsInProgress = true;
            Value = 0;
            for (int i = _Min; i < _Max; i++)
            {
                Value++;
                Thread.Sleep(1000);
            }
            IsInProgress = false;
        }

        /// <summary>
        /// This starts the counter as a background process.
        /// </summary>
        public void IncrementProgressBackgroundWorker()
        {
            // If we are in progress already, don't do anything
            if (IsInProgress)
                return;

            Reset();
            IsInProgress = true;
            BackgroundWorker worker = new BackgroundWorker();
            // Configure the function that will run when started
            worker.DoWork += new DoWorkEventHandler(worker_DoWork);

            /*The progress reporting is not needed with this implementation and is therefore
            commented out.  However, in your more complex application, you may have a use for
            for this.
 
            //Enable progress and configure the progress function
            worker.WorkerReportsProgress = true;
            worker.ProgressChanged += new ProgressChangedEventHandler(worker_ProgressChanged);
 
            */

            // Configure the function to run when completed
            worker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(worker_RunWorkerCompleted);

            // Launch the worker
            worker.RunWorkerAsync();
        }

        /// <summary>
        /// This is the function that is called when the worker is launched with the RunWorkerAsync() call.
        /// </summary>
        /// <param name="sender">The worker as Object, but it can be cast to a worker.</param>
        /// <param name="e">The DoWorkEventArgs object.</param>
        void worker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            for (int i = _Min; i < _Max; i++)
            {
                Value++;
                Thread.Sleep(1000);
            }
        }

        /// <summary>
        /// This worker_ProgressChanged function is not in use for this project. Thanks to INotifyPropertyChanged, this is
        /// completely unnecessary.
        /// </summary>
        /// <param name="sender">The worker as Object, but it can be cast to a worker.</param>
        /// <param name="e">The ProgressChangedEventArgs object.</param>
        void worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            // Does nothing yet
            throw new NotImplementedException();
        }

        /// <summary>
        /// This worker_RunWorkerCompleted is called when the worker is finished.
        /// </summary>
        /// <param name="sender">The worker as Object, but it can be cast to a worker.</param>
        /// <param name="e">The RunWorkerCompletedEventArgs object.</param>
        void worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            IsInProgress = false;
        }

        /// <summary>
        /// This function resets the Value of the counter to 0.
        /// </summary>
        private void Reset()
        {
            Value = Min;
        }
        #endregion
    }



}
