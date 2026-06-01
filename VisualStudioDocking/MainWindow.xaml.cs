using BespokeFusion;
using System;
using System.Data;
using System.Deployment.Application;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Docking;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
         

        public MainWindow()
        {
            InitializeComponent();
            //"Warehouse Management \n" +
            Pane1.Header =  "welcome " + MyLogin.LoginUserName;            
            this.Loaded += OnLoaded;
            System.Windows.Application.Current.Exit += OnApplicationExit;      
        }

        

        private void OnApplicationExit(object sender, ExitEventArgs e)
        {
            var viewModel = this.DataContext as MainWindowViewModel;
            if (viewModel != null)
            {
                viewModel.Save(null);
            }
        }
      

        private MainWindowViewModel viewModel;
        public MainWindowViewModel ViewModel
        { get { return viewModel; } }


        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                
                /* Task.Run(() => {

                    if (WebSiteIsAvailable("http://bunnydb.synology.me/joomla") == false)
                {
                    MaterialMessageBox.ShowWarning("更新程式無法確認更新!");                    
                }
                });
                */ 

                
                System.Version myVersion = null ;
                if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
                {
                    myVersion = ApplicationDeployment.CurrentDeployment.CurrentVersion;
                    this.Title = "大進精工倉儲管理程式 ver:" + myVersion.ToString();

                    //if (IsUpdateAvailable()==false)
                    //{
                    //    RadMessageBox.Show("更新程式無法確認更新!", "錯誤!", MessageBoxButtons.OK, RadMessageIcon.Exclamation);                        
                    //}
                }
                 
                //LogWriter.WriteTraceLog("OnLoaded"); 

                viewModel = this.DataContext as MainWindowViewModel;
                if (viewModel != null)
                {
                    viewModel.SaveAction = new Action<Stream>((str) => { this.radDocking.SaveLayout(str); });
                    viewModel.LoadAction = new Action<Stream>((str) => { this.radDocking.LoadLayout(str); });
                    viewModel.Load(null);                   
                  
                    if (MyStaticValues.ReadConnection())
                    {

                        Debug.WriteLine("MyStaticValues ReadConnection true  ");
                        SQLDB mysql = new SQLDB();
                        //if (mysql.GetDocument(SQLDB.儲位編號檔案名稱).Rows.Count > 0)
                        {
                            mysql.Download範本File();                             
                        }

                        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                        Version versionindb = db.Versions.FirstOrDefault();
                        if (myVersion != null)
                        {
                            if (versionindb.systemversion == null)
                            {
                                versionindb.id = 1;
                                versionindb.systemversion = myVersion == null ? "" : myVersion.ToString();
                            }
                            else
                            {
                                if (System.Version.TryParse(versionindb.systemversion, out var vA))
                                {
                                    var vB = myVersion;
                                    int result = vA.CompareTo(vB);

                                    if (result > 0)
                                    {
                                        Console.WriteLine("A 比 B 新");
                                        MaterialMessageBox.ShowWarning("此程式非最新版!請更新!");
                                    }
                                    else if (result < 0)
                                    {
                                        Console.WriteLine("A 比 B 舊"); //
                                        versionindb.systemversion = myVersion.ToString();

                                        db.SaveChangesAsync(); 
                                    }
                                    else
                                        Console.WriteLine("兩個版本相同");
                                }
                                else
                                {
                                    MaterialMessageBox.ShowWarning($"DB 版本格式不正確：{versionindb.systemversion}");
                                }
                                 

                            }
                        }

                    } else
                    {
                        MaterialMessageBox.ShowWarning("無法確認程式為最新版!請檢察Server連線!");
                    }
                     
                }
            }catch(Exception ex)
            {
                var msg = BuildExceptionMessage(ex);
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private static string BuildExceptionMessage(Exception ex)
        {
            var sb = new System.Text.StringBuilder();

            int level = 0;
            while (ex != null)
            {
                sb.AppendLine($"[Level {level}] {ex.GetType().FullName}");
                sb.AppendLine(ex.Message);

                if (!string.IsNullOrWhiteSpace(ex.StackTrace))
                {
                    sb.AppendLine("---- StackTrace ----");
                    sb.AppendLine(ex.StackTrace);
                }

                sb.AppendLine();
                ex = ex.InnerException;
                level++;
            }

            return sb.ToString();
        }

        private void OnPreviewShowCompass(object sender, PreviewShowCompassEventArgs e)
        {
            bool isRootCompass = e.Compass is RootCompass;
            var splitContainer = e.DraggedElement as RadSplitContainer;
            if (splitContainer != null)
            {
                bool isDraggingDocument = splitContainer.EnumeratePanes().Any(p => p is RadDocumentPane);
                var isTargetDocument = e.TargetGroup == null ? true : e.TargetGroup.EnumeratePanes().Any(p => p is RadDocumentPane);
                if (isDraggingDocument)
                {
                    e.Canceled = isRootCompass || !isTargetDocument;
                }
                else
                {
                    e.Canceled = !isRootCompass && isTargetDocument;
                }
            }
        }

        private void OnClose(object sender, Telerik.Windows.Controls.Docking.StateChangeEventArgs e)
        {
            var documents = e.Panes.Select(p => p.DataContext).OfType<PaneViewModel>().Where(vm => vm.IsDocument).ToList();
            foreach (var document in documents)
            {
                ((MainWindowViewModel)this.DataContext).Panes.Remove(document);
            }
        }

        private void FilterActiveViewsSource(object sender, System.Windows.Data.FilterEventArgs e)
        {
            var vm = e.Item as PaneViewModel;
            e.Accepted = vm.IsDocument;
        }

        private void FilterToolboxesSource(object sender, System.Windows.Data.FilterEventArgs e)
        {
            var vm = e.Item as PaneViewModel;
            e.Accepted = !vm.IsDocument;
        }

        //private void gridMain_ClosePane(object sender, ClosePaneEventArgs e)
        //{

        //   // ((MainWindowViewModel)this.DataContext).RemovePane(pane); 
        //}

        private void gridMain_ClosePane(object sender, RoutedEventArgs e)
        {

        }

        private void 重設視窗配置_Click(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            /*  String 入庫單狀態gridMain = "入庫單狀態gridMain";
        String 入庫單狀態入庫單列表 = "入庫單狀態入庫單列表";
        String 入庫單狀態物料列表 = "入庫單狀態物料列表";
        String 入庫單歷史資料gridMain = "入庫單歷史資料gridMain";
        String 出庫單狀態gridMain = "出庫單狀態gridMain";
        String 出庫單歷史資料gridMain = "出庫單歷史資料gridMain"; 
             * 
             */
            //RadMenuItem item = sender as RadMenuItem;
            ToolsShared.DeleteRegist(ToolsShared.入庫單狀態gridMain);
            ToolsShared.DeleteRegist(ToolsShared.入庫單狀態入庫單列表);
            ToolsShared.DeleteRegist(ToolsShared.入庫單狀態物料列表);
            ToolsShared.DeleteRegist(ToolsShared.入庫單歷史資料gridMain);
            ToolsShared.DeleteRegist(ToolsShared.出庫單狀態gridMain);
            ToolsShared.DeleteRegist(ToolsShared.出庫單歷史資料gridMain);

        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
           
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定關閉程式?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },
            };


            msg.Show();
            MessageBoxResult results = msg.Result;
            if (results == MessageBoxResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            e.Cancel = false; 
            base.OnClosing(e);
            // the process of closing can be canceled;
            // uncomment two next lines for a typical use of it:
            //e.Cancel = true;
            //Hide();
        }
    }
}