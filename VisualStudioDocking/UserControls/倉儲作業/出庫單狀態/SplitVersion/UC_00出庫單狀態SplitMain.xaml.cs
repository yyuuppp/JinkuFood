using BespokeFusion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.Model;
using VisualStudioDocking.UserControls.新建出庫單;
using System.Collections;
using VisualStudioDocking.UserControls.入庫單狀態.SplitVersion;
using Spire.Pdf.Exporting.XPS.Schema;
using VisualStudioDocking.PagingDatagrid;
namespace VisualStudioDocking.UserControls.出庫單狀態.SplitVersion
{
    /// <summary>
    /// UC_00出庫單狀態SplitMain.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00出庫單狀態SplitMain : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        //CollectionViewSource stockOutListViewSource;
        //CollectionViewSource stockOutListPalletViewSource;
        //CollectionViewSource stockOutListMaterialViewSource;

        private String _輸入製令單編號;
        public String 輸入製令單編號
        {
            get
            {
                return _輸入製令單編號;
            }
            set
            {
                _輸入製令單編號 = value;
                NotifyPropertyChanged("輸入製令單編號");
            }
        }
    

        private StockOutList selectedList = new StockOutList();
        public StockOutList SelectedList
        {
            get
            {
                return selectedList;
            }
            set
            {
                selectedList = value;
                NotifyPropertyChanged("SelectedList");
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

        PagingViewModel model = new PagingViewModel();

        public UC_00出庫單狀態SplitMain()
        {
            InitializeComponent();

            //stockOutListMaterialViewSource = ((CollectionViewSource)(FindResource("stockOutListMaterialViewSource")));
            //stockOutListPalletViewSource = ((CollectionViewSource)(FindResource("stockOutListPalletViewSource")));
            //stockOutListViewSource = ((CollectionViewSource)(FindResource("stockOutListViewSource")));

            if (MyStaticValues.Support_PagingDataGrid)
            {
                model.loaddatahandler += OnLoadingData;
                model.LoadData();

                spPaging.DataContext = model;
                gridStockOutLists.DataContext = model;
            }

            this.DataContext = this;
            UpdateViewSource();

        }
        public List<object> OnLoadingData()
        {


            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (String.IsNullOrEmpty(輸入製令單編號) == false)
            {
                var myResult = db.StockOutLists.AsEnumerable().OrderBy(u => u.管制碼 == null || u.管制碼 == "")
                                 .ThenBy(u => u.管制碼)
                    .Where(s => s.管制碼.Contains(輸入製令單編號))
                                 .Select((currRow, idx) => new
                                 {

                                     //位置 = r.位置,
                                     //倉 = r.倉,
                                     //成大九碼 = r.成大九碼,
                                     //日期 = r.日期,
                                     //藥品名稱 = r.藥品名稱,
                                     //藥品編號 = r.藥品編號,
                                     //錯誤訊息 = r.錯誤訊息,
                                     No = idx + 1,
                                     Row = currRow,
                                 });


                IEnumerable<object> second = myResult.Cast<object>();

                return second.ToList();
            }
            else
            {
                var myResult = db.StockOutLists.AsEnumerable().OrderBy(u => u.管制碼 == null || u.管制碼 == "")
                                 .ThenBy(u => u.管制碼)
                               //  .OrderBy(x => x.FirstName ?? x.LastName)
                                 .Select((currRow, idx) => new
                                 {                                      
                                     No = idx + 1,
                                     Row = currRow,
                                 });


                IEnumerable<object> second = myResult.Cast<object>();

                return second.ToList();
            }
        }
        //選取不同工單 
        private void gridListChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

        }

        //private void 更新清單(String 單號 = "", String 製令單編號 = "")
        //{
        //    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        //    db.StockOutLists.Load();
            
        //    //stockOutListMaterialViewSource.Source = db.StockInListMaterials.Local.ToList();
            
        //    stockOutListViewSource.Source = db.StockOutLists.Local.ToList();
        //    if (String.IsNullOrEmpty(單號) == false)
        //    {               
        //        gridStockOutLists.SelectedItem = db.StockOutLists.Local.Where(s => s.單號.Equals(單號)).FirstOrDefault();
        //    }
        //    if (String.IsNullOrEmpty(製令單編號) == false)
        //    {
        //        stockOutListViewSource.Source = db.StockOutLists.Local.Where(s => s.管制碼.Contains(製令單編號)).OrderBy(s => s.管制碼.PadRight(20)).ToList(); ;
        //    }
        //}
        private void UpdateViewSource()
        {
            try
            {

                if (MyStaticValues.Support_PagingDataGrid)
                {
                    model.LoadData();
                    
                }
                else
                {
                    gridStockOutLists.ItemsSource = OnLoadingData();
                }
                //StockOutList tmpList = null;
                //if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                //{
                //    tmpList = SelectedList;
                //}


                //List<StockOutList> lists;


                //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //db.StockOutLists.Load();

                //if (String.IsNullOrEmpty(輸入製令單編號))
                //    lists = db.StockOutLists.Local.OrderBy(s => s.管制碼 == null ? s.管制碼 : s.管制碼.PadRight(20)).ToList();
                //    //lists = db.StockOutLists.Local.OrderBy(s => s.管制碼.PadRight(20)).ToList();
                //else
                //    lists = db.StockOutLists.Local.Where(s => s.管制碼.Contains(輸入製令單編號)).OrderBy(s => s.管制碼 == null ? s.管制碼 : s.管制碼.PadRight(20)).ToList();
                //    //lists = db.StockOutLists.Local.Where(s => s.管制碼.Contains(輸入製令單編號)).OrderBy(s =>  s.管制碼.PadRight(20)).ToList();


                //stockOutListViewSource.Source = lists;
                ////StockOutList list = db.StockOutLists.Local.FirstOrDefault();
                ////if (list != null)
                ////{
                ////    更新物料by切換工單(list.單號);
                ////    更新棧板by切換物料(list.單號, 1);
                ////}
                ////else
                ////{
                ////    stockOutListMaterialViewSource.Source = null;
                ////    stockOutListPalletViewSource.Source = null;
                ////}


                //if (tmpList != null)
                //{
                //    SelectedList = lists.Where(s => s.單號.Equals(tmpList.單號)).FirstOrDefault();
                //    //if (SelectedList != null)
                //    //{
                //    //   // 更新物料by切換工單(SelectedList.單號);
                //    //   // 更新棧板by切換物料(SelectedList.單號, 1);
                //    //}
                //    //else
                //    //{
                //    //   // stockOutListMaterialViewSource.Source = null;
                //    //  //  stockOutListPalletViewSource.Source = null;
                //    //}
                //}

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        
        private void ModifyCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockOutLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲修改的出庫單[" + tag單號 + "]已不存在");
                    return;
                }
                if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                {
                     
                    StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                        return;
                    }

                    String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                    if (db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號) && !s.狀態.Equals(未處理)).Any())
                    {
                        MaterialMessageBox.ShowError(@"尚未作業的出庫工作單才可修改, 已作業之出庫工作單只能取消");
                        return;
                    }

                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                    object tmp;
                    //if (SelectedList.管制碼.Contains(HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)))
                    {
                        tmp = new UC_00建立出庫單A(SelectedList.單號);
                    }
                    //else
                    //{
                    //    tmp = new UC_00建立出庫單A2(SelectedList.單號);
                    //}
                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "填寫出庫物料細項",
                        Content = tmp,
                        //SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                        Width = 800,
                        Height = 600,
                        WindowState = WindowState.Maximized,
                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        UpdateViewSource();
                    }
                }

                else
                {
                    MaterialMessageBox.ShowError(@"請選擇出庫單");

                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void SendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockOutLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲派送的出庫單[" + tag單號 + "]已不存在");
                    return;
                }
               

                if (檢查可扣帳(SelectedList.單號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此出庫單[" + SelectedList.單號 + "]至PDA?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;

                if (results == MessageBoxResult.Cancel
                    )
                {
                    return;
                }

                
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }
                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可派送!");
                    return;
                }

                // StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                //List<StockOutListPallet> toDoPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                Boolean finditfalse = false;
                List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                foreach (StockOutListPallet p in pallets)
                {
                    if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        finditfalse = true;
                    }
                }

                if (finditfalse)
                {
                    MaterialMessageBox.Show("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單派送");
                    return;
                }

                finditfalse = false;
                foreach (StockOutListPallet p in pallets)
                {
                    if (String.IsNullOrEmpty(p.位置))
                    {
                        finditfalse = true;
                        MaterialMessageBox.Show("棧板需設定儲位才可派送");
                        return;
                    }
                    if ((double)p.數量 <= 0)
                    {
                        finditfalse = true;
                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }



                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                //StockOutList toSend = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                //CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.SEND);

                foreach (var p in pallets)
                {
                    p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                    p.派送日期 = DateTime.Now;
                }


                CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);

                db.SaveChanges();
                UpdateViewSource();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void CopyCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockOutLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲複製的出庫單[" + tag單號 + "]已不存在");
                    return;
                }
                 
                else
                {
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定複製此出庫單[" + SelectedList.單號 + "]?" },
                        TxtTitle = { Text = "警告" },
                        BtnOk = { Content = "Yes" },
                        BtnCancel = { Content = "No" },
                    };

                    msg.Show();
                    MessageBoxResult results = msg.Result;

                    if (results == MessageBoxResult.OK)
                    {


                       

                        Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                        StockOutList toCopy = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                        List<StockOutListMaterial> toCopyMaterials = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                        List<StockOutListPallet> toCopyPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                        StockOutList k1 = new StockOutList();
                        MyClone.CloneDifferentClass(toCopy, k1);
                        k1.單號 = EF.Get單號序號(單號種類.STKOT);
                        k1.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
                        k1.備註 = "";
                        db.StockOutLists.Add(k1);

                        foreach (StockOutListMaterial m in toCopyMaterials)
                        {
                            StockOutListMaterial k = new StockOutListMaterial();
                            MyClone.CloneDifferentClass(m, k);
                            k.單號 = k1.單號;
                            db.StockOutListMaterials.Add(k);
                        }

                        foreach (StockOutListPallet m in toCopyPallets)
                        {
                            StockOutListPallet k = new StockOutListPallet();
                            MyClone.CloneDifferentClass(m, k);
                            k.單號 = k1.單號;
                            k.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                            k.出庫日期 = null;
                            k.執行出庫人員 = "";
                            k.備註1 = "";
                            k.備註2 = "";
                            k.派送日期 = null;
                            k.出庫編號 = k.單號 + "_" + k.序號.ToString("00") + "_" + k.次序號.ToString("00");
                            db.StockOutListPallets.Add(k);
                        }
                        db.SaveChanges();
                        UpdateViewSource();

                    }
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }

        //選取不同工單 
        /*
        private void 更新物料by切換工單(String 單號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //stockOutListViewSource.Source = db.StockOutListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            stockOutListMaterialViewSource.Source = db.StockOutListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            if (db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                stockOutListPalletViewSource.Source = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            else
                stockOutListPalletViewSource.Source = null;
        }
        */

     
       
       
        /*

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                //[Description("已創建")]        可以取消           
                //[Description("已派送")]        可以取消            
                //[Description("部分已執行")]    不可取消           
                //[Description("全部已執行")]    不可取消

                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockOutLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲取消的出庫單[" + tag單號 + "]已不存在");
                    return;
                }

              

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此出庫單[" + SelectedList.單號 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },
                };


                msg.Show();
                MessageBoxResult results = msg.Result;

                if (results == MessageBoxResult.Cancel)
                {
                    return;
                }

               
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();




                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }


                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("出庫單狀態非已創建, 不可整單取消, 請取消棧板");
                    return;
                }

                StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                foreach (var p in pallets)
                {
                    if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        MaterialMessageBox.ShowError("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單取消");
                        return;
                    }
                }




                toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);


                (from x in db.StockOutListPallets
                 where x.單號.Equals(SelectedList.單號)
                 select x).ToList().ForEach(xx => xx.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));

                (from x in db.StockOutListPallets
                 where x.單號.Equals(SelectedList.單號)
                 select x).ToList().ForEach(xx => xx.執行出庫人員 = MyLogin.LoginUserName);



                db.SaveChanges();
                 

                UpdateViewSource();

                var a = stockOutListViewSource.Source;
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }*/
        /*

        private void DirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockOutLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲派送的出庫單[" + tag單號 + "]已不存在");
                    return;
                }

                

                if (檢查可扣帳(SelectedList.單號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接出庫此出庫單[" + SelectedList.單號 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },
                };

                msg.Show();
                MessageBoxResult results = msg.Result;

                if (results == MessageBoxResult.Cancel)
                {
                    return;
                }

                 
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }
                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可直接出庫!");
                    return;
                }

                StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                //List<StockOutListPallet> toDoPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                Boolean finditfalse = false;
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();


                foreach (StockOutListPallet p in totalPallets)
                {
                    if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        finditfalse = true;
                    }
                }

                if (finditfalse)
                {
                    MaterialMessageBox.Show("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單直接出庫");
                    return;
                }

                finditfalse = false;
                foreach (StockOutListPallet p in totalPallets)
                {
                    if (String.IsNullOrEmpty(p.位置))
                    {
                        finditfalse = true;
                        MaterialMessageBox.Show("棧板需設定儲位才可整單直接出庫");
                        return;
                    }
                    if ((double)p.數量 <= 0)
                    {
                        finditfalse = true;
                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }



                foreach (StockOutListPallet p in totalPallets)
                {
                    p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                    p.執行出庫人員 = MyLogin.LoginUserName;
                    p.出庫日期 = DateTime.Now;

                }


                String message = 出庫單出庫(CurrentList, totalPallets, db);
                調整訂單狀態(totalPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接出庫!");
                UpdateViewSource();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        */
        public static void 調整訂單狀態(List<StockOutListPallet> pallets, StockOutList list)
        {
            try
            {


                String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                if (pallets.Where(s => s.單號.Equals(list.單號) && s.狀態.Equals(已派送PDA)).Any())
                {
                    list.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);
                    return;
                };
                if (pallets.Where(s => s.單號.Equals(list.單號) && s.狀態.Equals(未處理)).Any())
                {
                    list.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
                    return;
                };

                list.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);


            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        public static String 出庫單出庫(StockOutList list, List<StockOutListPallet> pallets, TaiJinnEntities db)
        {
            try
            {
                String msg = "";
                //List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(list.單號)).ToList();
                foreach (StockOutListPallet p in pallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT)))
                    {
                        var mat = db.Materials.Where(s => s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();
                        mat.數量 -= p.數量;

                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);
                        msg += "<" + p.出庫編號 + ">";
                    }
                }

                return msg;

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);

            }
            return "";

        }

        private void CloseCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockOutLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲結束的出庫單[" + tag單號 + "]已不存在");
                    return;
                }
                 

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定結束此出庫單[" + SelectedList.單號 + "]" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel)
                {
                    return;
                }

                 

                StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                if (toDoList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }
                List<StockOutListPallet> toDoPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                foreach (var p in toDoPallets)
                {
                    if (!(p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)) || p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED))))
                    {
                        MaterialMessageBox.ShowError("棧板[" + p.出庫編號 + "]的狀態須為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT) + "或" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));
                        return;
                    }
                }

                toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);


                //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutList _CurrentList = toDoList; // db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                List<StockOutListMaterial> _MaterialList = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                List<StockOutListPallet> _PalletList = toDoPallets; // db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                StockOutListHistory _ListHist = new StockOutListHistory(); MyClone.CloneDifferentClass(_CurrentList, _ListHist);
                db.StockOutListHistories.Add(_ListHist);

                foreach (StockOutListMaterial mat in _MaterialList)
                {
                    StockOutListMaterialHistory _MatHist = new StockOutListMaterialHistory();
                    MyClone.CloneDifferentClass(mat, _MatHist);
                    db.StockOutListMaterialHistories.Add(_MatHist);
                }
                foreach (StockOutListPallet pat in _PalletList)
                {
                    StockOutListPalletHistory _PatHist = new StockOutListPalletHistory();
                    MyClone.CloneDifferentClass(pat, _PatHist);
                    db.StockOutListPalletHistories.Add(_PatHist);
                }

                db.StockOutLists.Remove(_CurrentList);
                db.StockOutListMaterials.RemoveRange(_MaterialList);
                db.StockOutListPallets.RemoveRange(_PalletList);

                db.SaveChanges();

                UpdateViewSource();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void btnUpdateView_Click(object sender, RoutedEventArgs e)
        {
            UpdateViewSource();
        }

        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            // ApplicationCommands.Copy.Execute(null, gridStockOutLists);
        }

      
      
        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj)
  where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        public static childItem FindVisualChild<childItem>(DependencyObject obj)
            where childItem : DependencyObject
        {
            foreach (childItem child in FindVisualChildren<childItem>(obj))
            {
                return child;
            }

            return null;
        }

        private void 輸入製令單EnterCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            //更新清單("", 輸入製令單編號);

            //model.LoadData();
            UpdateViewSource();
        }

        public static Boolean 檢查可扣帳(String 出庫單號, String 物料編號, String 出庫編號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            List<StockOutList> list = db.StockOutLists.Where(s => s.單號.Equals(出庫單號)).ToList();

            StockOutListMaterial materials = db.StockOutListMaterials.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

            List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號) && s.出庫編號.Equals(出庫編號)).ToList();

            foreach (var p in pallets)
            {
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                if (p.狀態.Equals(未處理))
                {
                    String 入庫編號 = p.入庫編號;
                    decimal 出庫數量 = (decimal)p.數量;

                    if (db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                    {
                        Material m = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                        if (m != null)
                        {
                            decimal 庫存量 = (decimal)m.數量;
                            if (庫存量 < 出庫數量)
                            {
                                MaterialMessageBox.ShowError(m.物料品名 + "的出庫數量[" + 出庫數量 + "]>" + "庫存量[" + 庫存量 + "]");
                                return false;
                            }
                        }

                    }
                    else
                    {
                        MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]已無庫存!");
                        return false;
                    }
                }
            }

            return true;

        }

        public static Boolean 檢查可扣帳(String 出庫單號, String 物料編號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            List<StockOutList> list = db.StockOutLists.Where(s => s.單號.Equals(出庫單號)).ToList();

            StockOutListMaterial materials = db.StockOutListMaterials.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

            List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號)).ToList();

            foreach (var p in pallets)
            {
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                if (p.狀態.Equals(未處理))
                {
                    String 入庫編號 = p.入庫編號;
                    decimal 出庫數量 = (decimal)p.數量;

                    if (db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                    {
                        Material m = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                        if (m != null)
                        {
                            decimal 庫存量 = (decimal)m.數量;
                            if (庫存量 < 出庫數量)
                            {
                                MaterialMessageBox.ShowError(m.物料品名 + "的出庫數量[" + 出庫數量 + "]>" + "庫存量[" + 庫存量 + "]");
                                return false;
                            }
                        }

                    }
                    else
                    {
                        MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]已無庫存!");
                        return false;
                    }
                }
            }

            return true;

        }
        public static  Boolean 檢查可扣帳(String 出庫單號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            List<StockOutList> list = db.StockOutLists.Where(s => s.單號.Equals(出庫單號)).ToList();

            List<StockOutListMaterial> materials = db.StockOutListMaterials.Where(s => s.單號.Equals(出庫單號)).ToList();

            List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(出庫單號)).ToList();

            foreach (var p in pallets)
            {
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                if (p.狀態.Equals(未處理))
                {
                    String 入庫編號 = p.入庫編號;
                    decimal 出庫數量 = (decimal)p.數量;

                    if (db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                    {
                        Material m = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                        if (m != null)
                        {
                            decimal 庫存量 = (decimal)m.數量;
                            if (庫存量 < 出庫數量)
                            {
                                MaterialMessageBox.ShowError(m.物料品名 + "的出庫數量[" + 出庫數量 + "]>" + "庫存量[" + 庫存量 + "]");
                                return false;
                            }
                        }

                    }
                    else
                    {
                        MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]已無庫存!");
                        return false;
                    }
                }
            }

            return true;
        }

        private void OpenDetailCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            var tag單號 = e.Parameter as string;
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            SelectedList = db.StockOutLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError("欲開啟的出庫單[" + tag單號 + "]已不存在");
                return;
            }

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "出庫單內容-" + SelectedList.單號,
                Content = new UC_00出庫單狀態SplitMaterial(SelectedList.單號),
                //SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                Width = 800,
                Height = 450,
                WindowState = WindowState.Maximized,
            };

            window.ShowDialog();
        }
    }
}
