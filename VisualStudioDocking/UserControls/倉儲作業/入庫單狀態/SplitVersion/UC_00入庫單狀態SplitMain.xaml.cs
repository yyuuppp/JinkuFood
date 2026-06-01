using BespokeFusion;
using System;
using System.Collections;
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
using VisualStudioDocking.UserControls.建立入庫單;
using VisualStudioDocking.PagingDatagrid;
using LinqKit;
//using VisualStudioDocking.UserControls.建立入庫單;

namespace VisualStudioDocking.UserControls.入庫單狀態.SplitVersion
{
    /// <summary>
    /// UC_00入庫單狀態SplitMain.xaml 的互動邏輯
    /// </summary>
    
    public partial class UC_00入庫單狀態SplitMain : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        //CollectionViewSource stockInListViewSource;

        private String _輸入備註;
        public String 輸入備註
        {
            get
            {
                return _輸入備註;
            }
            set
            {
                _輸入備註 = value;
                NotifyPropertyChanged("輸入備註");
            }
        }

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
        private Boolean _isMaterialsChecked;
        public Boolean isMaterialsChecked
        {
            get
            {
                return _isMaterialsChecked;
            }
            set
            {
                _isMaterialsChecked = value;
                NotifyPropertyChanged("isMaterialsChecked");
            }
        }

        private Boolean _isPalletsChecked;
        public Boolean isPalletsChecked
        {
            get
            {
                return _isPalletsChecked;
            }
            set
            {
                _isPalletsChecked = value;
                NotifyPropertyChanged("isPalletsChecked");
            }
        }
        private StockInList selectedList = new StockInList();
        public StockInList SelectedList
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

        private StockInListMaterial selectedMaterial = new StockInListMaterial();
        public StockInListMaterial SelectedMaterial
        {
            get
            {
                return selectedMaterial;
            }
            set
            {
                selectedMaterial = value;
                NotifyPropertyChanged("SelectedMaterial");
            }
        }

        private StockInListPallet selectedPallet = new StockInListPallet();
        public StockInListPallet SelectedPallet
        {
            get
            {
                return selectedPallet;
            }
            set
            {
                selectedPallet = value;
                NotifyPropertyChanged("SelectedPallet");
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
        public UC_00入庫單狀態SplitMain()
        {
            InitializeComponent();

            //stockInListMaterialViewSource = ((CollectionViewSource)(FindResource("stockInListMaterialViewSource")));
            //stockInListPalletViewSource = ((CollectionViewSource)(FindResource("stockInListPalletViewSource")));

            if (MyStaticValues.Support_PagingDataGrid)
            {
                model.loaddatahandler += OnLoadingData;
                model.LoadData();

                spPaging.DataContext = model;
                gridStockInLists.DataContext = model;
            } else
            {
                
            }
            


            this.DataContext = this;
            
           // stockInListViewSource = ((CollectionViewSource)(FindResource("stockInListViewSource")));

            UpdateViewSource();


        }
        public List<object> OnLoadingData()
        {
           

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            Boolean predicatestockinlist = false; 
            var predicate_stockinlist = PredicateBuilder.True<StockInList>();


            if (String.IsNullOrEmpty(輸入製令單編號) == false) 
            {
                predicate_stockinlist = predicate_stockinlist.And(p => p.管制碼.Contains(輸入製令單編號));
                predicatestockinlist = true;
            }

            if (String.IsNullOrEmpty(輸入備註) ==false) //包含 
            {
                predicate_stockinlist = predicate_stockinlist.And(p => p.備註.Contains(輸入備註));
                predicatestockinlist = true;
            }

            if (predicatestockinlist == true)
            {
                var myResult = db.StockInLists.Where(predicate_stockinlist)
                     .OrderBy(u => u.管制碼 == null || u.管制碼 == "")
                    .ThenBy(u => u.管制碼).AsEnumerable().Select((currRow, idx) => new
                    {
                        No = idx + 1,
                        Row = currRow,
                    });
                 
                IEnumerable<object> second = myResult.Cast<object>();
                var a = second.ToList();
                
                return second.ToList();

            }
            else
            {
                var myResult = db.StockInLists.AsEnumerable()  
                                 .OrderBy(u => u.管制碼 == null || u.管制碼 == "")
                                 .ThenBy(u => u.管制碼)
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
            /*
            if (String.IsNullOrEmpty(輸入製令單編號) == false)
            {
                var myResult = db.StockInLists.AsEnumerable()
                    .OrderBy(u => u.管制碼 == null || u.管制碼 == "")
                    .ThenBy(u => u.管制碼)
                    .Where(s=>s.管制碼.Contains(輸入製令單編號))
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
                var myResult = db.StockInLists.AsEnumerable() //.OrderBy(s=> s.管制碼.PadRight(20))
                                 .OrderBy(u => u.管制碼 == null || u.管制碼 == "")
                                 .ThenBy(u => u.管制碼)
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
            }*/
        }

        //private void 更新清單(String 單號 = "", String 製令單編號 = "")
        //{
        //    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        //    db.StockInLists.Load();
        //    stockInListViewSource.Source = db.StockInLists.Local.ToList();
        //    if (String.IsNullOrEmpty(單號) == false)
        //    {
        //        gridStockInLists.SelectedItem = db.StockInLists.Local.Where(s => s.單號.Equals(單號)).FirstOrDefault();
        //    }

        //    if (String.IsNullOrEmpty(製令單編號) == false)
        //    {
        //        stockInListViewSource.Source = db.StockInLists.Local.Where(s => s.管制碼.Contains(製令單編號)).ToList(); ;
        //    }
        //}
        private void UpdateViewSource()
        {
            try
            {

                if (MyStaticValues.Support_PagingDataGrid == false)
                {
                    gridStockInLists.ItemsSource = OnLoadingData(); 
                }
                else
                {
                    model.LoadData();
                }
                //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //db.StockInLists.Load();

                //List<StockInList> lists;  
                
                //if (String.IsNullOrEmpty(輸入製令單編號))
                //    lists = db.StockInLists.Local.OrderBy(s => s.管制碼.PadRight(20)).ToList(); 
                //else 
                //    lists  = db.StockInLists.Local.Where(s=>s.管制碼.Contains(輸入製令單編號)).OrderBy(s => s.管制碼.PadRight(20)).ToList();
                //stockInListViewSource.Source = lists; 
                 

                //if (tmpList !=null)
                //{
                //    SelectedList = lists.Where(s => s.單號.Equals(tmpList.單號)).FirstOrDefault(); 
                //}
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void UserControl_Loaded(object sender, object e)
        {

        }



        private void ModifyCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                
                SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault(); 


                if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                {
                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "填寫入庫物料細項",
                        Content = new UC_00建立入庫單(SelectedList.單號),
                        WindowState = WindowState.Maximized, 
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                        Width = 800,
                        Height = 450,

                        
                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        UpdateViewSource();
                    }
                }
                else
                {
                    MaterialMessageBox.ShowError(@"入庫單[" + tag單號 + "]已不存在");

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

                SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null || String.IsNullOrEmpty(SelectedList.單號))
                {
                    MaterialMessageBox.ShowError(@"欲派送PDA的入庫單[" + tag單號 + "]已不存在");
                    return;
                }

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此入庫單[" + SelectedList.單號 + "]至PDA?" },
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

                 
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("入庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }
                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可派送!");
                    return;
                }

                // StockInList toDoList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                //List<StockInListPallet> toDoPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                Boolean finditfalse = false;
                List<StockInListPallet> pallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                foreach (StockInListPallet p in pallets)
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
                foreach (StockInListPallet p in pallets)
                {
                    //if (String.IsNullOrEmpty(p.位置))
                    //{
                    //    finditfalse = true;
                    //    MaterialMessageBox.Show("棧板需設定儲位才可派送");
                    //    return;
                    //}
                    if ((double)p.數量 <= 0)
                    {
                        finditfalse = true;
                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }



                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                //StockInList toSend = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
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

                SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError(@"欲複製的入庫單[" + tag單號 + "]已不存在");
                    return;
                }
                else
                {
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定複製此入庫單[" + SelectedList.單號 + "]?" },
                        TxtTitle = { Text = "警告" },
                        BtnOk = { Content = "Yes" },
                        BtnCancel = { Content = "No" },
                    };

                    msg.Show();
                    MessageBoxResult results = msg.Result;

                    if (results == MessageBoxResult.OK)
                    {


                       

                        Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                        StockInList toCopy = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                        List<StockInListMaterial> toCopyMaterials = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                        List<StockInListPallet> toCopyPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                        StockInList k1 = new StockInList();
                        MyClone.CloneDifferentClass(toCopy, k1);
                        k1.單號 = EF.Get單號序號(單號種類.STKIN);
                        k1.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
                        //k1.備註 = "";


                        foreach (StockInListMaterial m in toCopyMaterials)
                        {
                            StockInListMaterial k = new StockInListMaterial();
                            MyClone.CloneDifferentClass(m, k);
                            k.單號 = k1.單號;
                            db.StockInListMaterials.Add(k);
                        }

                        int 流水號 = k1.流水號 == null ? 0 : (int)k1.流水號;

                        foreach (StockInListPallet m in toCopyPallets)
                        {
                            流水號++;
                            StockInListPallet k = new StockInListPallet();
                            MyClone.CloneDifferentClass(m, k);
                            k.單號 = k1.單號;
                            k.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                            k.入庫日期 = null;
                            k.執行入庫人員 = "";
                            k.說明 = "";
                            k.派送日期 = null;
                            k.入庫編號 = k.單號 + "_" + 流水號.ToString("00");
                            db.StockInListPallets.Add(k);
                        }
                        k1.流水號 = 流水號;

                        db.StockInLists.Add(k1);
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




        

        //選取不同物料 
       

       
        //選取不同工單 
        private void gridListChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            
        }
        //選取不同物料 
      
         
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

                SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError(@"欲取消的入庫單[" + tag單號 + "]已不存在");
                    return;
                }

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此入庫單[" + SelectedList.單號 + "]?" },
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

                
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();




                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("入庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }


                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("入庫單狀態非已創建, 不可整單取消, 請取消棧板");
                    return;
                }

                StockInList toDoList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                List<StockInListPallet> toDoPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                foreach (var p in toDoPallets)
                {
                    if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        MaterialMessageBox.ShowError("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單取消");
                        return;
                    }
                }



                toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);

                //CurrentPallet.執行入庫人員 = MyLogin.LoginUserName; 
                (from x in db.StockInListPallets
                 where x.單號.Equals(SelectedList.單號)
                 select x).ToList().ForEach(xx => xx.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));

                (from x in db.StockInListPallets
                 where x.單號.Equals(SelectedList.單號)
                 select x).ToList().ForEach(xx => xx.執行入庫人員 = MyLogin.LoginUserName);


                db.SaveChanges();

                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockInList _CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                List<StockInListMaterial> _MaterialList = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                List<StockInListPallet> _PalletList = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                StockInListHistory _ListHist = new StockInListHistory(); MyClone.CloneDifferentClass(_CurrentList, _ListHist);
                db.StockInListHistories.Add(_ListHist);

                foreach (StockInListMaterial mat in _MaterialList)
                {
                    StockInListMaterialHistory _MatHist = new StockInListMaterialHistory();
                    MyClone.CloneDifferentClass(mat, _MatHist);
                    db.StockInListMaterialHistories.Add(_MatHist);
                }
                foreach (StockInListPallet pat in _PalletList)
                {
                    StockInListPalletHistory _PatHist = new StockInListPalletHistory();
                    MyClone.CloneDifferentClass(pat, _PatHist);
                    db.StockInListPalletHistories.Add(_PatHist);
                }

                db.StockInLists.Remove(_CurrentList);
                db.StockInListMaterials.RemoveRange(_MaterialList);
                db.StockInListPallets.RemoveRange(_PalletList);


                db.SaveChanges();

                UpdateViewSource();


            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }

        */
        /*
        private void DirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲派送的入庫單[" + tag單號 + "]已不存在");
                    return;
                }

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接入庫此入庫單[" + SelectedList.單號 + "]?" },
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

                
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("入庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }
                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可直接入庫!");
                    return;
                }

                StockInList toDoList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                //List<StockInListPallet> toDoPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                //Boolean finditfalse = false;
                //List<StockInListPallet> pallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                //foreach (StockInListPallet p in pallets)
                //{
                //    if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                //    {
                //        finditfalse = true;
                //    }
                //}

                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                if (CurrentPallets.Where(s => s.狀態.Equals(未處理) == false).Any())
                {
                    MaterialMessageBox.Show("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單直接入庫");
                    return;
                }

                Boolean finditfalse = false;
                foreach (StockInListPallet p in CurrentPallets)
                {
                    if (String.IsNullOrEmpty(p.位置))
                    {
                        finditfalse = true;
                        MaterialMessageBox.Show("棧板需設定儲位才可整單直接入庫");
                        return;
                    }
                    if ((double)p.數量 <= 0)
                    {
                        finditfalse = true;
                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }


                DateTime 入庫日期 = DateTime.Now;

                foreach (StockInListPallet p in CurrentPallets)
                {
                    p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN);
                    p.入庫日期 = 入庫日期;
                    p.執行入庫人員 = MyLogin.LoginUserName;

                }


                String message = 入庫單入庫(CurrentList, CurrentPallets, db);
                調整訂單狀態(CurrentPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接入庫!");
                UpdateViewSource();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        */
        public static String 入庫單入庫(StockInList list, List<StockInListPallet> pallets, TaiJinnEntities db)
        {
            try
            {
                String msg = "";
                Dictionary<String, Loc> 紀錄位置 = new Dictionary<String, Loc>();

                foreach (StockInListPallet p in pallets)
                {
                    StockInListMaterial stkinmaterial = db.StockInListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN)))
                    {
                        Material m = new Material();
                        m.入庫編號 = p.入庫編號;
                        m.物料編號 = p.物料編號;
                        m.物料品名 = p.物料品名;
                        m.位置 = p.位置;
                        m.批號 = p.批號; 
                        if (MyStaticValues.支援後退式 == true)
                        {
                            if (紀錄位置.ContainsKey(p.位置)) //這裡的pallet.位置是儲架  
                            {
                                Loc myloc = 紀錄位置.FirstOrDefault(s => s.Key.Equals(p.位置)).Value;//儲架
                                m.位置 = myloc.儲架 + "-" + myloc.儲架已用; 

                            } else {
                                var loc = db.Locs.Where(s => s.儲架.Equals(p.位置)).FirstOrDefault();
                                if (loc.儲架深度 > 1)
                                {
                                    var a = (int)loc.儲架已用 + 1;
                                    if (a <= loc.儲架深度)
                                    {
                                        m.深度 = a;
                                        m.儲架 = p.位置;
                                        String 儲位 = p.位置 + "-" + a;

                                        var locs = db.Locs.Where(s => s.儲架.Equals(p.位置)).ToList();
                                        locs.ForEach(i => i.儲架已用 = a);

                                        if (db.Locs.Where(s => s.位置.Equals(儲位)).Any())
                                        {   m.位置 = 儲位;                                              
                                            紀錄位置.Add(p.位置, loc); 
                                        }
                                        else
                                        {
                                            throw new Exception("無此位置[" + 儲位 + "]");
                                        }
                                    }
                                    else
                                    {
                                        throw new Exception(p.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                                    }
                                }
                            }
                           
                        }
                        
                       
                        m.客戶編號 = p.客戶編號;
                        m.數量 = p.數量;
                        //m.總重 = p.總重;
                        m.單位 = p.單位;
                        m.規格 = p.規格;
                        //m.收貨日期 = p.收貨日期;
                        m.入庫日期 = p.入庫日期;
                        m.製造日期 = p.製造日期;
                        m.有效期限 = p.有效期限;
                        m.說明 = p.說明;
                        //m.備註 = p.備註;
                        m.管制碼 = p.管制碼;
                        m.客戶編號 = p.客戶編號;
                        m.客戶名稱 = p.客戶名稱;
                        m.供應商編號 = p.供應商編號;
                        m.供應商名稱 = p.供應商名稱;
                        m.備註1 = list.備註; //指派客戶
                        m.備註2 = stkinmaterial.備註;  //stockinlistmaterial 備註 
                        db.Materials.Add(m);
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN);
                        msg += "<" + p.入庫編號 + ">";

                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN);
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

                SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲結束的入庫單[" + tag單號 + "]已不存在");
                    return;
                }

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定結束此入庫單[" + SelectedList.單號 + "]" },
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

                 

                StockInList toDoList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                List<StockInListPallet> toDoPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                foreach (var p in toDoPallets)
                {
                    if (!(p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN)) || p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED))))
                    {
                        MaterialMessageBox.ShowError("棧板[" + p.入庫編號 + "]的狀態須為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN) + "或" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));
                        return;
                    }
                }

                toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);


                //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockInList _CurrentList = toDoList; // db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                List<StockInListMaterial> _MaterialList = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                List<StockInListPallet> _PalletList = toDoPallets; // db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                StockInListHistory _ListHist = new StockInListHistory(); MyClone.CloneDifferentClass(_CurrentList, _ListHist);
                db.StockInListHistories.Add(_ListHist);

                foreach (StockInListMaterial mat in _MaterialList)
                {
                    StockInListMaterialHistory _MatHist = new StockInListMaterialHistory();
                    MyClone.CloneDifferentClass(mat, _MatHist);
                    db.StockInListMaterialHistories.Add(_MatHist);
                }
                foreach (StockInListPallet pat in _PalletList)
                {
                    StockInListPalletHistory _PatHist = new StockInListPalletHistory();
                    MyClone.CloneDifferentClass(pat, _PatHist);
                    db.StockInListPalletHistories.Add(_PatHist);
                }

                db.StockInLists.Remove(_CurrentList);
                db.StockInListMaterials.RemoveRange(_MaterialList);
                db.StockInListPallets.RemoveRange(_PalletList);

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

        /* no use 
        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            ApplicationCommands.Copy.Execute(null, gridStockInLists);
        }
        */
         
        public static void 調整訂單狀態(List<StockInListPallet> pallets, StockInList list)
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

        private Boolean 檢查入庫單棧板正確(TaiJinnEntities db, StockInList list, List<StockInListMaterial> materials)
        {
            try
            {

                foreach (var mat in materials)
                {
                    double 總數量 = (double)mat.總數量;
                    List<StockInListPallet> pallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(mat.物料編號)).ToList();
                    foreach (var p in pallets)
                    {
                        if ((double)p.數量 <= 0)
                        {
                            MaterialMessageBox.ShowError("棧板的數量不可為0");
                            return false;
                        }
                        if (String.IsNullOrEmpty(p.位置))
                        {
                            MaterialMessageBox.ShowError("棧板的儲位不可為空!");
                            return false;
                        }
                        if (!db.Locs.Where(s => s.位置.Equals(p.位置)).Any())
                        {
                            MaterialMessageBox.ShowError("此儲位位置[" + p.位置 + "]不存在!");
                            return false;
                        }
                    }
                    double pallet總數量 = (double)pallets.Sum(s => s.數量);
                    if (總數量 != pallet總數量)
                    {
                        MaterialMessageBox.ShowError("物料編號[" + mat.物料編號 + "],出庫物料數量與棧板加總數量不同!");
                        return false;
                    }
                }

                return true;

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
                return false;
            }
        }

        private void TransferCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {


                System.Windows.Forms.OpenFileDialog dialog = new System.Windows.Forms.OpenFileDialog();
                dialog.Title = "Select file";
                dialog.InitialDirectory = ".\\";
                dialog.Filter = "xls files (*.*)|*.xls;*.xlsx";


                // Show open file dialog box
                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.Cancel) return;



                string 檔案名 = dialog.FileName;

                WN_00入庫單狀態_勾選輸入製令單 win = new WN_00入庫單狀態_勾選輸入製令單(檔案名);
                bool r = (bool)win.ShowDialog();
                List<String> 勾選製令單號 = null;
                if (r)
                {
                    勾選製令單號 = win.勾選製令單號;
                }
                else
                {
                    return;
                }

                if (勾選製令單號 == null) return;
                if (勾選製令單號.Count <= 0)
                {
                    MaterialMessageBox.ShowWarning("沒有勾選製令單!");
                    return;
                }
                string 所選儲位 = "";
                if (MyStaticValues.支援後退式)
                {

                    UC_03選擇_儲位_後退式料架 my選擇儲位 = new UC_03選擇_儲位_後退式料架();
                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "預設儲位",
                        Content = my選擇儲位,
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        所選儲位 = my選擇儲位.所選儲位;
                    }
                    else
                    {
                        return;
                    }
                } else
                {
                    UC_03選擇_儲位 my選擇儲位 = new UC_03選擇_儲位();
                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "預設儲位",
                        Content = my選擇儲位,
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        所選儲位 = my選擇儲位.所選儲位;
                    }
                    else
                    {
                        return;
                    }
                }

                List<訂單> orders = new List<訂單>();

                List<StockInList> list = new List<StockInList>();

                List<StockInListMaterial> materials = new List<StockInListMaterial>();

                List<StockInListPallet> pallets = new List<StockInListPallet>();

                using (Spire.Xls.Workbook workbook = new Spire.Xls.Workbook())
                {

                    workbook.LoadFromFile(檔案名);

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    List<MaterialInfo> materialinfoes = db.MaterialInfoes.ToList();

                    List<MaterialInfo> toAddMaterialInfoes = new List<MaterialInfo>();
                    foreach (Spire.Xls.Worksheet myWorksheet in workbook.Worksheets)
                    {


                        int totalRows = myWorksheet.Rows.Count();
                        int totalColumns = myWorksheet.Columns.Count();
                        String 舊訂單單號 = "";

                        for (int rowNum = 5; rowNum < totalRows; rowNum++) //selet starting row here
                        {
                            int beginCol = 0;
                            String 訂單單號 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                                Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;

                            if (勾選製令單號.Contains(訂單單號) == false) continue;

                            String 客戶編號 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                               Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;
                            String 客戶簡稱 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                               Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;
                            String 型號 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                               Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;
                            String 品名 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                               Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;

                            String 規格 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                              Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;

                            String 數量 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                               Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;


                            String 總數 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                              Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;
                            String 單位 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                              Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;
                            String 指送客戶名稱 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                             Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                            beginCol++;
                            String 顏色 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                             Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));

                            if (String.IsNullOrEmpty(訂單單號) == true) continue;

                            if (db.StockInLists.Where(s => s.管制碼.Equals(訂單單號)).Any())
                            {
                                StockInList l = db.StockInLists.Where(s => s.管制碼.Equals(訂單單號)).FirstOrDefault();
                                if (db.StockInListMaterials.Where(s => s.單號.Equals(l.單號) && s.物料編號 == 型號).Any())
                                {
                                    MaterialMessageBox.ShowError("訂單單號[" + 訂單單號 + "]下的物料編號[" + 型號 + "]已存在入庫單!");
                                    return;
                                }
                            }

                            if (db.Customers.Where(s => s.客戶編號.Equals(客戶編號) && !s.客戶名.Equals(客戶簡稱)).Any())
                            {
                                MaterialMessageBox.ShowError("客戶編號[" + 客戶編號 + "],客戶簡稱[" + 客戶簡稱 + "]與目前客戶資料不符!");
                                return;
                            }
                            if (MyStaticValues.my物料編號種類 == 物料編號種類.FROM_SELF_DEFINED)
                            {

                                if ((materialinfoes.Where(s => s.物料編號.Contains(型號) && s.物料品名.Equals(品名)).Any()))
                                {
                                    String 新物料編號 = materialinfoes.Where(s => s.物料編號.Contains(型號) && s.物料品名.Equals(品名)).Select(s => s.物料編號).FirstOrDefault();
                                    型號 = 新物料編號;
                                }
                                else if (materialinfoes.Where(s => s.物料編號.Contains(型號)).Where(s => s.物料品名.Equals(品名) == false).Count() > 0)
                                {
                                    int max = (int)materialinfoes.Where(s => s.物料編號.Contains(型號)).Select(s => s.物料編號延伸1).Max() + 1;
                                    型號 = 型號 + "@" + max.ToString("000");

                                    MaterialInfo m = new MaterialInfo()
                                    {
                                        物料編號 = 型號,
                                        物料編號延伸1 = max,
                                        物料品名 = 品名,
                                        客戶編號 = 客戶編號,
                                        客戶名稱 = 客戶簡稱,
                                    };

                                    materialinfoes.Add(m);
                                    toAddMaterialInfoes.Add(m);

                                    //MaterialMessageBox.ShowError("物料編號[" + 型號 + "],物料品名[" + 品名 + "]與目前物料資料不符!");
                                    //return;
                                }
                                else if (!materialinfoes.Where(s => s.物料編號.Contains(型號) == true).Any())
                                {

                                    MaterialInfo m = new MaterialInfo()
                                    {
                                        物料編號 = 型號,
                                        物料編號延伸1 = 0,
                                        物料品名 = 品名,
                                        客戶編號 = 客戶編號,
                                        客戶名稱 = 客戶簡稱,
                                    };

                                    materialinfoes.Add(m);
                                    toAddMaterialInfoes.Add(m);
                                }
                            }
                            else
                            {
                                if (db.MaterialInfoes.Where(s => s.物料編號.Equals(型號) && s.客戶編號.Equals(客戶編號) && !s.物料品名.Equals(品名)).Any())
                                {
                                    MaterialMessageBox.ShowError("客戶編號[" + 客戶編號 + "],客戶簡稱[" + 客戶簡稱 + "],物料編號[" + 型號 + "],物料品名[" + 品名 + "]與目前客戶物料資料不符!");
                                    return;
                                }
                            }


                            訂單 order = new 訂單
                            {
                                訂單單號 = 訂單單號,
                                客戶編號 = 客戶編號,
                                客戶簡稱 = 客戶簡稱,
                                型號 = 型號,
                                品名 = 品名,
                                數量 = decimal.Parse(數量),
                                總數 = decimal.Parse(總數),
                                單位 = 單位,
                                指送客戶名稱 = 指送客戶名稱,
                                規格 = 規格,
                                顏色 = 顏色
                            };

                            orders.Add(order);
                        }
                    }

                    if (toAddMaterialInfoes.Count > 0)
                    {
                        db.MaterialInfoes.AddRange(toAddMaterialInfoes);
                    }

                    /*
                    if (MyStaticValues.my物料編號種類 == 物料編號種類.FROM_SELF_DEFINED)
                    {
                        var materials_list = orders.GroupBy(s => new { s.品名, s.型號 }).Select(g => new
                        {
                            品名 = g.Key.品名,
                            型號 = g.Key.型號,
                        }); ;

                        foreach (var m in materials_list)
                        {
                            if (materials_list.Where(s => s.型號.Equals(m.型號)).Count() >= 2)
                            {
                                MaterialMessageBox.ShowError("[" + m.型號 + "]有兩筆以上的物料名稱");
                                return;
                            }
                        }
                        foreach (var m in materials_list)
                        {
                            if (!db.MaterialInfoes.Where(s => s.物料編號.Equals(m.型號)).Any())
                            {
                                db.MaterialInfoes.Add(new MaterialInfo
                                {
                                    物料編號 = m.型號,
                                    物料品名 = m.品名
                                });
                            }
                        }
                    }
                    */
                    var customer_list = orders.GroupBy(s => new { s.客戶編號, s.客戶簡稱 }).Select(g => new
                    {
                        客戶編號 = g.Key.客戶編號,
                        客戶名稱 = g.Key.客戶簡稱
                    });
                    foreach (var c in customer_list)
                    {
                        if (!db.Customers.Where(s => s.客戶編號.Equals(c.客戶編號)).Any())
                        {
                            db.Customers.Add(new Customer
                            {
                                客戶編號 = c.客戶編號,
                                客戶名 = c.客戶名稱
                            });
                        }
                    }


                    var dis_list = orders.Select(s => s.訂單單號).Distinct().ToList();
                    foreach (var 訂單單號 in dis_list)
                    {
                        Boolean 併單 = false;
                        String 單號 = "";
                        if (db.StockInLists.Where(s => s.管制碼.Equals(訂單單號)).Any())
                        {
                            併單 = true;
                            單號 = db.StockInLists.Where(s => s.管制碼.Equals(訂單單號)).Select(s => s.單號).FirstOrDefault();
                        }
                        else
                        {
                            併單 = false;
                            單號 = EF.Get單號序號(單號種類.STKIN);
                        }


                        String 客戶編號 = orders.Where(s => s.訂單單號.Equals(訂單單號)).FirstOrDefault().客戶編號;
                        String 客戶名稱 = orders.Where(s => s.訂單單號.Equals(訂單單號)).FirstOrDefault().客戶簡稱;


                        String 指送客戶名稱 = orders.Where(s => s.訂單單號.Equals(訂單單號)).FirstOrDefault().指送客戶名稱;


                        var mat_list = orders.Where(s => s.訂單單號.Equals(訂單單號)).Select(s => s.型號).Distinct().ToList();
                        int 序號 = 0;
                        int 流水號 = 1;

                        if (併單)
                        {
                            序號 = db.StockInListMaterials.Where(s => s.單號.Equals(單號)).Select(s => s.序號).Max();

                            //List<String> numbers = db.StockInListPallets.Where(s => s.單號.Equals(單號)).Select(s => s.入庫編號).ToList();

                            //List<int> inumbers = new List<int>();
                            //foreach(var a in numbers)
                            //{
                            //    inumbers.Add(int.Parse(a.Substring(13, 4))); 
                            //}
                            //流水號 = inumbers.Max() ; 
                            流水號 = DBHelper.GetNext入庫編號(單號);
                        }
                        foreach (var 型號 in mat_list)
                        {
                            訂單 o = orders.Where(s => s.訂單單號.Equals(訂單單號) && s.型號.Equals(型號)).FirstOrDefault();

                            decimal 數量 = 0;
                            if (orders.Where(s => s.訂單單號.Equals(訂單單號) && s.型號.Equals(型號)).Any())
                                數量 = orders.Where(s => s.訂單單號.Equals(訂單單號) && s.型號.Equals(型號)).Sum(s => s.數量);
                            else
                                數量 = 0;

                            var pal_list = orders.Where(s => s.訂單單號.Equals(訂單單號) && s.型號.Equals(型號)).ToList();
                            materials.Add(new StockInListMaterial
                            {
                                單號 = 單號,
                                序號 = ++序號,
                                物料編號 = 型號,
                                物料品名 = o.品名,
                                總數量 = double.Parse(數量.ToString()),
                                總板數 = pal_list.Count,
                                工令數量 = double.Parse(數量.ToString()),
                                預設單板數量 = double.Parse(數量.ToString()),
                                預設儲位位置 = 所選儲位,
                                備註 = ""
                            });

                            int 次序號 = 0;


                            foreach (var p in pal_list)
                            {


                                pallets.Add(new StockInListPallet
                                {
                                    單號 = 單號,
                                    序號 = 序號,
                                    次序號 = ++次序號,
                                    入庫編號 = 單號 + "_" + 流水號.ToString("00"),
                                    物料編號 = 型號,
                                    物料品名 = p.品名,
                                    位置 = 所選儲位,
                                    單位 = p.單位,
                                    數量 = double.Parse(p.數量.ToString()),
                                    客戶編號 = 客戶編號,
                                    客戶名稱 = 客戶名稱,
                                    管制碼 = 訂單單號,
                                    規格 = o.規格,
                                    顏色 = o.顏色,
                                    狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL),
                                    列印次數 = 0
                                });

                                流水號++;
                            }


                        }
                        if (併單 == false)
                        {
                            list.Add(new StockInList
                            {
                                單號 = 單號,
                                客戶編號 = 客戶編號,
                                客戶名稱 = 客戶名稱,
                                狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL),
                                管制碼 = 訂單單號,
                                備註 = 指送客戶名稱,
                                創建人員 = MyLogin.LoginUserName,
                                流水號 = 流水號,
                                LockKey = false,
                                LockTime = DateTime.Now,
                                合約編號 = "",

                            });
                        }
                        else
                        {
                            var l = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                            l.流水號 = 流水號;
                        }

                    }


                    db.StockInLists.AddRange(list);
                    db.StockInListMaterials.AddRange(materials);
                    db.StockInListPallets.AddRange(pallets);


                    db.SaveChanges();

                }

                UpdateViewSource();
            }

            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
                //System.Windows.MessageBox.Show(ex.Message);                 
            }
        }

        private void PrintCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            //List<StockInListHistory> hisdata = new List<StockInListHistory>();

            WN_00入庫單狀態_列印標籤 window = new WN_00入庫單狀態_列印標籤();
            window.Show();
        }

        private void PrintSingleCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            var tag單號 = e.Parameter as string;
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();


            WN_00入庫單狀態_列印標籤 window = new WN_00入庫單狀態_列印標籤(SelectedList.單號);
            window.Show();
        }

        public IEnumerable<DataGridRow> GetDataGridRows(System.Windows.Controls.DataGrid grid)
        {
            var itemsSource = grid.ItemsSource as IEnumerable;
            if (null == itemsSource) yield return null;
            foreach (var item in itemsSource)
            {
                var row = grid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                if (null != row) yield return row;
            }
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



 

        //private void txt列印備註_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    TextBox tb = sender as TextBox;
        //    String 物料編號 = (String)tb.Tag; 
        //    e.
        //}




       
        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲刪除的入庫單[" + tag單號 + "]已不存在");
                    return;
                }

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定刪除此入庫單[" + SelectedList.單號 + "]?" },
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

               
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                List<StockInListMaterial> Materials = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                List<StockInListPallet> Pallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                db.StockInLists.Remove(CurrentList);
                db.StockInListMaterials.RemoveRange(Materials);
                db.StockInListPallets.RemoveRange(Pallets);

                db.SaveChanges();

                UpdateViewSource(); 
                /*
                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                if (db.StockInLists.Any())
                {
                    String 單號 = db.StockInLists.Select(s => s.單號).FirstOrDefault();
                    更新清單(單號);
                
                }
                else
                {
                    更新清單();
                    
                }*/
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }



        private void 輸入製令單EnterCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
        	model.LoadData();
        	/*
            UpdateViewSource(); 
            //更新清單("", 輸入製令單編號);
            //if (MyStaticValues.Support_PagingDataGrid)
            //    model.LoadData();
            //else
            //{

            //}
            */
        }

      

        private void OpenDetailCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            var tag單號 = e.Parameter as string;
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            SelectedList = db.StockInLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();


            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title =  "入庫單內容-" + SelectedList.單號 ,
                Content = new UC_00入庫單狀態SplitMaterial(SelectedList.單號),
                //SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                Width = 800,
                Height = 450,
                WindowState = WindowState.Maximized,
            };

            window.ShowDialog();
             
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
