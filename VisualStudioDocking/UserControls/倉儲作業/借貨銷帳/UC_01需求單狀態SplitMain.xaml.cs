using BespokeFusion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using VisualStudioDocking.PagingDatagrid;
using VisualStudioDocking.UserControls.出庫單狀態.SplitVersion;
using VisualStudioDocking.UserControls.新建出庫單;
using Spire.Xls;
using OfficeOpenXml;
using Spire.Pdf.Exporting.XPS.Schema;
using System.IO;

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// Interaction logic for UC_01需求單狀態SplitMainSplitMain.xaml
    /// </summary>


    public partial class UC_01需求單狀態SplitMain : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        //CollectionViewSource stockOutRequestListViewSource;
        //CollectionViewSource stockOutRequestListPalletViewSource;
        //CollectionViewSource stockOutRequestListMaterialViewSource;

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


        private StockOutRequestList selectedList = new StockOutRequestList();
        public StockOutRequestList SelectedList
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

        public UC_01需求單狀態SplitMain()
        {
            InitializeComponent();

            //stockOutRequestListMaterialViewSource = ((CollectionViewSource)(FindResource("stockOutRequestListMaterialViewSource")));
            //stockOutRequestListPalletViewSource = ((CollectionViewSource)(FindResource("stockOutRequestListPalletViewSource")));
            //stockOutRequestListViewSource = ((CollectionViewSource)(FindResource("stockOutRequestListViewSource")));

            if (MyStaticValues.Support_PagingDataGrid)
            {
                model.loaddatahandler += OnLoadingData;
                model.LoadData();

                spPaging.DataContext = model;
                gridStockOutRequestLists.DataContext = model;
            }

            this.DataContext = this;
            UpdateViewSource();

        }
        public List<object> OnLoadingData()
        {


            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (String.IsNullOrEmpty(輸入製令單編號) == false)
            {
                var myResult = db.StockOutRequestLists.AsEnumerable().OrderBy(u => u.管制碼 == null || u.管制碼 == "")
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
                var myResult = db.StockOutRequestLists.AsEnumerable().OrderBy(u => u.管制碼 == null || u.管制碼 == "")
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
        //    db.StockOutRequestLists.Load();

        //    //stockOutRequestListMaterialViewSource.Source = db.StockInListMaterials.Local.ToList();

        //    stockOutRequestListViewSource.Source = db.StockOutRequestLists.Local.ToList();
        //    if (String.IsNullOrEmpty(單號) == false)
        //    {               
        //        gridStockOutRequestLists.SelectedItem = db.StockOutRequestLists.Local.Where(s => s.單號.Equals(單號)).FirstOrDefault();
        //    }
        //    if (String.IsNullOrEmpty(製令單編號) == false)
        //    {
        //        stockOutRequestListViewSource.Source = db.StockOutRequestLists.Local.Where(s => s.管制碼.Contains(製令單編號)).OrderBy(s => s.管制碼.PadRight(20)).ToList(); ;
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
                    gridStockOutRequestLists.ItemsSource = OnLoadingData();
                }
                //StockOutRequestList tmpList = null;
                //if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                //{
                //    tmpList = SelectedList;
                //}


                //List<StockOutRequestList> lists;


                //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //db.StockOutRequestLists.Load();

                //if (String.IsNullOrEmpty(輸入製令單編號))
                //    lists = db.StockOutRequestLists.Local.OrderBy(s => s.管制碼 == null ? s.管制碼 : s.管制碼.PadRight(20)).ToList();
                //    //lists = db.StockOutRequestLists.Local.OrderBy(s => s.管制碼.PadRight(20)).ToList();
                //else
                //    lists = db.StockOutRequestLists.Local.Where(s => s.管制碼.Contains(輸入製令單編號)).OrderBy(s => s.管制碼 == null ? s.管制碼 : s.管制碼.PadRight(20)).ToList();
                //    //lists = db.StockOutRequestLists.Local.Where(s => s.管制碼.Contains(輸入製令單編號)).OrderBy(s =>  s.管制碼.PadRight(20)).ToList();


                //stockOutRequestListViewSource.Source = lists;
                ////StockOutRequestList list = db.StockOutRequestLists.Local.FirstOrDefault();
                ////if (list != null)
                ////{
                ////    更新物料by切換工單(list.單號);
                ////    更新棧板by切換物料(list.單號, 1);
                ////}
                ////else
                ////{
                ////    stockOutRequestListMaterialViewSource.Source = null;
                ////    stockOutRequestListPalletViewSource.Source = null;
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
                //    //   // stockOutRequestListMaterialViewSource.Source = null;
                //    //  //  stockOutRequestListPalletViewSource.Source = null;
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

                SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲修改的出庫單[" + tag單號 + "]已不存在");
                    return;
                }
                if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                {

                    StockOutRequestList CurrentList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                        return;
                    }

                    String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                    if (db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號) && !s.狀態.Equals(未處理)).Any())
                    {
                        MaterialMessageBox.ShowError(@"尚未作業的需求單才可修改, 已作業之需求單只能取消");
                        return;
                    }

                        Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                    object tmp;
                    //if (SelectedList.管制碼.Contains(HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)))
                    {
                        tmp = new UC_01建立需求單(SelectedList.單號);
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

                SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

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


                StockOutRequestList CurrentList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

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

                // StockOutRequestList toDoList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                //List<StockOutRequestListPallet> toDoPallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                Boolean finditfalse = false;
                List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                foreach (StockOutRequestListPallet p in pallets)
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
                foreach (StockOutRequestListPallet p in pallets)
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

                //StockOutRequestList toSend = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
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

                SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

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

                        StockOutRequestList toCopy = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                        List<StockOutRequestListMaterial> toCopyMaterials = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                        List<StockOutRequestListPallet> toCopyPallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                        StockOutRequestList k1 = new StockOutRequestList();
                        MyClone.CloneDifferentClass(toCopy, k1);
                        k1.單號 = EF.Get單號序號(單號種類.STKOT);
                        k1.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
                        k1.備註 = "";
                        db.StockOutRequestLists.Add(k1);

                        foreach (StockOutRequestListMaterial m in toCopyMaterials)
                        {
                            StockOutRequestListMaterial k = new StockOutRequestListMaterial();
                            MyClone.CloneDifferentClass(m, k);
                            k.單號 = k1.單號;
                            db.StockOutRequestListMaterials.Add(k);
                        }
                         
                        單號種類 a = 單號種類.REQUEST_PLT;
                        String kind = HelpFul_Enum.GetDescript(單號種類.REQUEST_PLT);
                        SerialNo sno = db.SerialNoes.Where(s => s.種類.Equals(kind)).FirstOrDefault();
                        string 流水號 = sno.序號;
                        int i流水號 = int.Parse(流水號);

                        foreach (StockOutRequestListPallet m in toCopyPallets)
                        {
                            StockOutRequestListPallet k = new StockOutRequestListPallet();
                            MyClone.CloneDifferentClass(m, k);
                            k.單號 = k1.單號;
                            k.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                            k.出庫日期 = null;
                            k.執行出庫人員 = "";
                            k.備註1 = "";
                            k.備註2 = "";
                            k.派送日期 = null;
                            k.需求編號 = k.單號 + "_" + i流水號.ToString("000"); i流水號++;
                            if (i流水號 > 999) i流水號 = 000;
                            db.StockOutRequestListPallets.Add(k);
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
            //stockOutRequestListViewSource.Source = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            stockOutRequestListMaterialViewSource.Source = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            if (db.StockOutRequestListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                stockOutRequestListPalletViewSource.Source = db.StockOutRequestListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            else
                stockOutRequestListPalletViewSource.Source = null;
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

                SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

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

               
                StockOutRequestList CurrentList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();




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

                StockOutRequestList toDoList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                foreach (var p in pallets)
                {
                    if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        MaterialMessageBox.ShowError("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單取消");
                        return;
                    }
                }




                toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);


                (from x in db.StockOutRequestListPallets
                 where x.單號.Equals(SelectedList.單號)
                 select x).ToList().ForEach(xx => xx.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));

                (from x in db.StockOutRequestListPallets
                 where x.單號.Equals(SelectedList.單號)
                 select x).ToList().ForEach(xx => xx.執行出庫人員 = MyLogin.LoginUserName);



                db.SaveChanges();
                 

                UpdateViewSource();

                var a = stockOutRequestListViewSource.Source;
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

                SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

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

                 
                StockOutRequestList CurrentList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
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

                StockOutRequestList toDoList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                //List<StockOutRequestListPallet> toDoPallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                Boolean finditfalse = false;
                List<StockOutRequestListPallet> totalPallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();


                foreach (StockOutRequestListPallet p in totalPallets)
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
                foreach (StockOutRequestListPallet p in totalPallets)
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



                foreach (StockOutRequestListPallet p in totalPallets)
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
        public static void 調整訂單狀態(List<StockOutRequestListPallet> pallets, StockOutRequestList list)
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
        public static String 出庫單出庫(StockOutRequestList list, List<StockOutRequestListPallet> pallets, TaiJinnEntities db)
        {
            try
            {
                String msg = "";
                //List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(list.單號)).ToList();
                foreach (StockOutRequestListPallet p in pallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT)))
                    {
                        var mat = db.Materials.Where(s => s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();
                        mat.數量 -= p.數量;

                        mat.出庫日期 = p.出庫日期;
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);
                        msg += "<" + p.需求編號 + ">";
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

                SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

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



                StockOutRequestList toDoList = db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                if (toDoList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }
                List<StockOutRequestListPallet> toDoPallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                foreach (var p in toDoPallets)
                {
                    if (!(p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)) || p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED))))
                    {
                        MaterialMessageBox.ShowError("棧板[" + p.需求編號 + "]的狀態須為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT) + "或" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));
                        return;
                    }
                }

                toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);


                //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutRequestList _CurrentList = toDoList; // db.StockOutRequestLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                List<StockOutRequestListMaterial> _MaterialList = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                List<StockOutRequestListPallet> _PalletList = toDoPallets; // db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                
                StockOutRequestListHistory _ListHist = new StockOutRequestListHistory(); MyClone.CloneDifferentClass(_CurrentList, _ListHist);
                db.StockOutRequestListHistories.Add(_ListHist);

                foreach (StockOutRequestListMaterial mat in _MaterialList)
                {
                    StockOutRequestListMaterialHistory _MatHist = new StockOutRequestListMaterialHistory();
                    MyClone.CloneDifferentClass(mat, _MatHist);
                    db.StockOutRequestListMaterialHistories.Add(_MatHist);
                }
                foreach (StockOutRequestListPallet pat in _PalletList)
                {
                    StockOutRequestListPalletHistory _PatHist = new StockOutRequestListPalletHistory();
                    MyClone.CloneDifferentClass(pat, _PatHist);
                    db.StockOutRequestListPalletHistories.Add(_PatHist);


                    Material _Material = db.Materials.Where(s => s.入庫編號.Equals(pat.入庫編號)).FirstOrDefault(); 
                    if (_Material != null && _Material.數量 == 0)
                    {
                        MaterialHist _MaterialHist = new MaterialHist();
                        MyClone.CloneDifferentClass(_Material, _MaterialHist);
                        db.MaterialHists.Add(_MaterialHist);
                        db.Materials.Remove(_Material); 
                    }
                }

                
                db.StockOutRequestLists.Remove(_CurrentList);
                db.StockOutRequestListMaterials.RemoveRange(_MaterialList);
                db.StockOutRequestListPallets.RemoveRange(_PalletList);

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
            // ApplicationCommands.Copy.Execute(null, gridStockOutRequestLists);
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

        public static Boolean 檢查可扣帳(String 出庫單號, String 物料編號, int ID)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            List<StockOutRequestList> list = db.StockOutRequestLists.Where(s => s.單號.Equals(出庫單號)).ToList();

            StockOutRequestListMaterial materials = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

            List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號) && s.ID == ID).ToList();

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

            List<StockOutRequestList> list = db.StockOutRequestLists.Where(s => s.單號.Equals(出庫單號)).ToList();

            StockOutRequestListMaterial materials = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

            List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(出庫單號) && s.物料編號.Equals(物料編號)).ToList();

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
        public static Boolean 檢查可扣帳(String 出庫單號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            List<StockOutRequestList> list = db.StockOutRequestLists.Where(s => s.單號.Equals(出庫單號)).ToList();

            List<StockOutRequestListMaterial> materials = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(出庫單號)).ToList();

            List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(出庫單號)).ToList();

            foreach (var p in pallets)
            {
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                if (p.狀態.Equals(未處理))
                {
                    String 入庫編號 = p.入庫編號;
                    String 儲位位置 = p.位置; 

                    decimal 出庫數量 = (decimal)p.數量;

                    if (db.Materials.Where(s => s.入庫編號.Equals(入庫編號) && s.位置.Equals(儲位位置)).Any())
                    {
                        Material m = db.Materials.Where(s => s.入庫編號.Equals(入庫編號) && s.位置.Equals(儲位位置)).FirstOrDefault();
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
                        MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]於儲位[" + 儲位位置 +"]已無庫存!");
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

            SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError("欲開啟的出庫單[" + tag單號 + "]已不存在");
                return;
            }

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "需求單內容-" + SelectedList.單號 + "-[" + SelectedList.客戶編號 + "-" + SelectedList.客戶名 + "]",
                Content = new UC_01需求單狀態SplitMaterial(SelectedList.單號),
                //SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                Width = 800,
                Height = 450,
                WindowState = WindowState.Maximized,
            };

            window.Show();

            UpdateViewSource();
        }

        //流程: 先列印需求單  堆高機拿走之後  再回去扣帳  
        //所以如果物料已經出庫  出庫單數量為0時就不列印  
        private void PrintCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            var tag單號 = e.Parameter as string;

           
            if (檢查可扣帳(tag單號) == false) return;

            列印需求單(tag單號); 
        }

        public static void 列印需求單(String tag單號)
        {
            try
            {
                String fname = "";
                
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                var SelectedList = db.StockOutRequestLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲匯出的出庫單[" + tag單號 + "]已不存在");
                    return;
                }
                SQLDB mysql = new SQLDB();

                String pth出庫單範本 = mysql.GetEnvFolderPath() + SQLDB.出貨單範本檔案;

                Workbook workbook = new Workbook();
                workbook.LoadFromFile(pth出庫單範本);
                Worksheet sheet = workbook.Worksheets[0];
                sheet.Range["B2"].Text = DateTime.Now.ToString("yyyy/MM/dd");
                if (SelectedList.需求日期 != null)
                    sheet.Range["B4"].Text = ((DateTime)SelectedList.需求日期).ToString("yyyy/MM/dd");
                if (SelectedList.需求日期 != null)
                    fname = ((DateTime)SelectedList.需求日期).ToString("yyyyMMdd");
                sheet.Range["I4"].Text = tag單號; fname += "-" + tag單號;

                sheet.Range["B5"].Text = SelectedList.客戶編號 == null ? "" : SelectedList.客戶編號;
                sheet.Range["D5"].Text = SelectedList.客戶名 == null ? "" : SelectedList.客戶名; fname += "-" + SelectedList.客戶名;
                sheet.Range["B9"].Text = SelectedList.備註 == null ? "" : SelectedList.備註;


                if (db.Customers.Where(s => s.客戶編號.Equals(SelectedList.客戶編號)).Any())
                {
                    Customer customer = db.Customers.Where(s => s.客戶編號.Equals(SelectedList.客戶編號)).FirstOrDefault();
                    sheet.Range["B6"].Text = customer.送貨地址 == null ? "" : customer.送貨地址;

                    sheet.Range["B7"].Text = customer.聯絡人 == null ? "" : customer.聯絡人;
                    sheet.Range["F7"].Text = customer.電話 == null ? "" : customer.電話;

                    sheet.Range["H7"].Text = "傳真號碼: " + (customer.傳真 == null ? "" : customer.傳真);

                    sheet.Range["B8"].Text = MyLogin.LoginUserName;

                }

                int excelRow = 10;
                String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);


                //被借走的不看 自己借的要看  已經出庫 和只有需求的都要列印  
                List<StockOutRequestListPallet> pallets = db.StockOutRequestListPallets
                    .Where(s => s.單號.Equals(SelectedList.單號)
                        && (String.IsNullOrEmpty(s.借貨單編號) || s.借貨單編號.Contains(SelectedList.單號))
                        ).ToList();

                Dictionary<String, String> dic根碼 = new Dictionary<String, String>();
                foreach (var p in pallets)
                {
                    var tmp = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號) &&
                      s.入庫編號.Contains(p.入庫編號)).FirstOrDefault();

                    String 入庫編號位置 = tmp.位置;

                    String 入庫根碼 = p.入庫編號.Substring(0, 13);
                    String 批號 = tmp.批號; 

                    String key = 批號 + ":" + 入庫編號位置; 
                    
                    if (dic根碼.ContainsKey(key) == false)
                        dic根碼.Add(key, p.入庫編號);
                }

                Dictionary<String, 出貨單格式> dic = new Dictionary<string, 出貨單格式>();

                foreach (KeyValuePair<String, String> entry in dic根碼)
                {
                    String key = entry.Key;
                    String[] splits = key.Split(':');
                    String 批號 = splits[0];
                    String 入庫編號位置 = splits[1];
                    //String 入庫編號 = entry.Value;

                    //String 入庫根碼 = 入庫編號.Substring(0, 13);

                    //var 同一棧板已出庫物料清單 = db.StockOutRequestListPallets.Where(s => /*s.單號.Equals(SelectedList.單號) 有可能是被借走單*/
                    //     s.入庫編號.Contains(入庫根碼) 
                    //     && (String.IsNullOrEmpty(s.借貨單編號) || s.借貨單編號.Contains(s.單號))
                    //     && s.狀態.Equals(已出庫)).ToList();

                    var 同一棧板需求中物料清單 = db.StockOutRequestListPallets.Where(s => s.單號.Equals(SelectedList.單號) &&
                         s.批號.Contains(批號) && s.位置.Equals(入庫編號位置) 
                         && (String.IsNullOrEmpty(s.借貨單編號) || s.借貨單編號.Contains(s.單號)) /* 自己鎖貨 被借走的不考慮 */
                         && s.狀態.Equals(已出庫) == false).ToList();


                    if (同一棧板需求中物料清單.Count <= 0)
                    {
                        continue;
                    }
                    var 目前庫存數量 = db.Materials.Where(s => s.批號.Contains(批號) && s.位置.Equals(入庫編號位置) ).Sum(s => s.數量);

                    var 需求認列前庫存數量 = 目前庫存數量;

                    //foreach(var m in 同一棧板已出庫物料清單)
                    //{
                    //    if (m.狀態.Equals(已出庫)) 出庫前庫存數量 += m.數量; 
                    //}

                    string 位置 = 同一棧板需求中物料清單.FirstOrDefault().位置;
                    string 物料編號 = 同一棧板需求中物料清單.FirstOrDefault().物料編號;
                    string 物料品名 = 同一棧板需求中物料清單.FirstOrDefault().物料品名;
                    string 單位 = 同一棧板需求中物料清單.FirstOrDefault().單位 == null ? "" : 同一棧板需求中物料清單.FirstOrDefault().單位;
                    string 規格 = 同一棧板需求中物料清單.FirstOrDefault().規格 == null ? "" : 同一棧板需求中物料清單.FirstOrDefault().規格;
                    //string 批號 = 同一棧板需求中物料清單.FirstOrDefault().批號 == null ? "" : 同一棧板需求中物料清單.FirstOrDefault().批號;
                    string 說明 = 同一棧板需求中物料清單.FirstOrDefault().說明 == null ? "" : 同一棧板需求中物料清單.FirstOrDefault().說明;

                    double 此單同一棧板物料需求準備出庫數量 = (double)同一棧板需求中物料清單.Where(s => s.單號.Equals(SelectedList.單號)).Sum(s => s.數量);
                    //double 同一棧板物料出庫數量 = (double)同一棧板出庫物料清單.Sum(s => s.數量);
                    double 儲位剩餘庫存數量 = (double)需求認列前庫存數量 - 此單同一棧板物料需求準備出庫數量;

                    出貨單格式 f = new 出貨單格式()
                    {
                        //入庫根碼 = 入庫根碼,
                        儲位編號 = 位置,
                        物料編號 = 物料編號,
                        品名規格 = 物料品名,
                        批號 = 批號,
                        數量 = 此單同一棧板物料需求準備出庫數量,
                        單位 = 單位,
                        儲位剩餘庫存數量 = 儲位剩餘庫存數量,
                        備註 = 說明
                    };
                    dic.Add(批號 + " " + 位置, f);
                }



                double 合計 = 0;
                foreach (KeyValuePair<string, 出貨單格式> entry in dic)
                {
                    // do something with entry.Value or entry.Key
                    出貨單格式 pallet = entry.Value;

                    //var pallet = pallets.FirstOrDefault();

                    int lastColumn = sheet.LastColumn;
                    int firstColumn = sheet.FirstColumn;
                    sheet.InsertRow(excelRow + 2, 1);



                    CellRange originDataRang = sheet.Range[excelRow + 3, firstColumn, excelRow + 3, lastColumn];
                    CellRange targetDataRang = sheet.Range[excelRow + 2, firstColumn, excelRow + 2, lastColumn];
                    sheet.Copy(originDataRang, targetDataRang, true);
                    //targetDataRang.Clear(ExcelClearOptions.ClearContent);

                    sheet.Range[string.Format("A{0}", excelRow + 2)].Style = sheet.Range[string.Format("A{0}", excelRow + 3)].Style;
                    sheet.Range[string.Format("B{0}", excelRow + 2)].Style = sheet.Range[string.Format("B{0}", excelRow + 3)].Style;
                    sheet.Range[string.Format("E{0}", excelRow + 2)].Style = sheet.Range[string.Format("E{0}", excelRow + 3)].Style;
                    sheet.Range[string.Format("G{0}", excelRow + 2)].Style = sheet.Range[string.Format("G{0}", excelRow + 3)].Style;
                    sheet.Range[string.Format("J{0}", excelRow + 2)].Style = sheet.Range[string.Format("J{0}", excelRow + 3)].Style;
                    sheet.Range[string.Format("L{0}", excelRow + 2)].Style = sheet.Range[string.Format("L{0}", excelRow + 3)].Style;
                    sheet.Range[string.Format("K{0}", excelRow + 2)].Style = sheet.Range[string.Format("K{0}", excelRow + 3)].Style;


                    //targetDataRang.Style = originDataRang.Style;
                    //targetDataRang.Borders.LineStyle = LineStyleType.None;
                    targetDataRang.RowHeight = originDataRang.RowHeight;

                    sheet.Range["A" + (excelRow + 1).ToString()].Text = pallet.儲位編號;
                    sheet.Range["B" + (excelRow + 1).ToString()].Text = pallet.品名規格;

                    sheet.Range["E" + (excelRow + 1).ToString()].Text = pallet.批號;
                    //int 商 = pallet.品名規格.Length / 14; 
                    //int 餘數 = pallet.品名規格.Length % 14;
                    //int rowAmount = 0;
                    //if (餘數 > 0)
                    //{
                    //    rowAmount = 商 + 1;
                    //}
                    //else
                    //    rowAmount = 商;

                    //int 商2 = pallet.批號.Length / 6 ; 
                    //int 餘數2 = pallet.批號.Length % 6;
                    //int rowAmount2 = 0;
                    //if (餘數2 > 0)
                    //{
                    //    rowAmount2 = 商2 + 1;
                    //}
                    //else
                    //    rowAmount2 = 商2;

                    //if (rowAmount < rowAmount2) rowAmount = rowAmount2;



                    //sheet.Range["D" + (excelRow + 1).ToString()].RowHeight = sheet.Range["D" + (excelRow + 1).ToString()].RowHeight * ((double) rowAmount); 

                    //sheet.Range["G" + (excelRow + 1).ToString()].Text = pallet.批號 == null ? "" : pallet.批號;
                    sheet.Range["G" + (excelRow + 1).ToString()].Text = ((double)pallet.數量).ToString();

                    sheet.Range["J" + (excelRow + 1).ToString()].Text = pallet.單位 == null ? "" : pallet.單位;
                    sheet.Range["K" + (excelRow + 1).ToString()].Text = pallet.儲位剩餘庫存數量.ToString();

                    sheet.Range["L" + (excelRow + 1).ToString()].Text = pallet.備註.ToString();

                    //Spire.Xls.Core.IBorder rightBorder = sheet.Range["L" + (excelRow + 1).ToString()].Borders[BordersLineType.EdgeRight];
                    //rightBorder.LineStyle = LineStyleType.Medium;
                    //rightBorder.Color = Color.bl;


                    合計 += (double)pallet.數量;
                    excelRow++;
                }

                sheet.Range["A" + (excelRow + 3).ToString()].Text = "數量合計:                        " + 合計.ToString();

                sheet.DeleteRow(excelRow + 2);
                sheet.DeleteRow(excelRow + 1);
                sheet.PageSetup.PaperSize = PaperSizeType.PaperA5Rotated;
                //sheet.PageSetup.LeftMargin = 6.11;
                //sheet.PageSetup.RightMargin = 4.44;
                //sheet.PageSetup.TopMargin = 10; 
                //sheet.PageSetup.BottomMargin = 10;
                sheet.PageSetup.FitToPagesWide = 1;
                sheet.PageSetup.FitToPagesTall = 0;
                sheet.PageSetup.PrintArea = "A1:M" + (excelRow + 9).ToString();

                string path = @"C:\大進倉儲需求單\";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                //String saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + "-出庫單.xlsx";
                String saveFile = path + fname + "-創建日" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xlsx";
                workbook.SaveToFile(saveFile, ExcelVersion.Version2016);

                System.Diagnostics.Process.Start(saveFile);


            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}
