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

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_00_出庫單狀態.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00出庫單狀態 : UserControl
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        CollectionViewSource stockOutListViewSource;
        CollectionViewSource stockOutListPalletViewSource;
        CollectionViewSource stockOutListMaterialViewSource;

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

        private StockOutListMaterial selectedMaterial = new StockOutListMaterial();
        public StockOutListMaterial SelectedMaterial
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

        private StockOutListPallet selectedPallet = new StockOutListPallet();
        public StockOutListPallet SelectedPallet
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
        public UC_00出庫單狀態()
        {
            InitializeComponent();
            stockOutListMaterialViewSource = ((CollectionViewSource)(FindResource("stockOutListMaterialViewSource")));
            stockOutListPalletViewSource = ((CollectionViewSource)(FindResource("stockOutListPalletViewSource")));
            stockOutListViewSource = ((CollectionViewSource)(FindResource("stockOutListViewSource")));
            this.DataContext = this;
            UpdateViewSource();
        }

        private void 更新清單(String 單號 = "", String 製令單編號 = "")
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            db.StockOutLists.Load();
            stockOutListMaterialViewSource.Source = db.StockInListMaterials.Local.ToList();
            stockOutListViewSource.Source = db.StockOutLists.Local.ToList();
            if (String.IsNullOrEmpty(單號) == false)
            {
                gridStockOutLists.SelectedItem = db.StockOutLists.Local.Where(s => s.單號.Equals(單號)).FirstOrDefault();
            }
            if (String.IsNullOrEmpty(製令單編號) == false)
            {
                stockOutListViewSource.Source = db.StockOutLists.Local.Where(s => s.管制碼.Contains(製令單編號)).ToList(); ;
            }
        }
        private void UpdateViewSource()
        {
            try
            {
                StockOutList tmpList = null;
                if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                {
                    tmpList = SelectedList;
                }


                List<StockOutList> lists;

             
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                db.StockOutLists.Load();

                if (String.IsNullOrEmpty(輸入製令單編號))
                    lists = db.StockOutLists.Local.OrderBy(s => s.管制碼 == null ? s.管制碼 : s.管制碼.PadRight(20)).ToList();
                else
                    lists = db.StockOutLists.Local.Where(s => s.管制碼.Contains(輸入製令單編號)).OrderBy(s => s.管制碼 == null ? s.管制碼 : s.管制碼.PadRight(20)).ToList();


                stockOutListViewSource.Source = lists; 
                //StockOutList list = db.StockOutLists.Local.FirstOrDefault();
                //if (list != null)
                //{
                //    更新物料by切換工單(list.單號);
                //    更新棧板by切換物料(list.單號, 1);
                //}
                //else
                //{
                //    stockOutListMaterialViewSource.Source = null;
                //    stockOutListPalletViewSource.Source = null;
                //}

                if (tmpList != null)
                {
                    SelectedList = lists.Where(s => s.單號.Equals(tmpList.單號)).FirstOrDefault();
                    if (SelectedList != null)
                    {
                        更新物料by切換工單(SelectedList.單號);
                        更新棧板by切換物料(SelectedList.單號, 1);
                    }
                    else
                    {
                        stockOutListMaterialViewSource.Source = null;
                        stockOutListPalletViewSource.Source = null;
                    }
                }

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
                if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                {
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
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
                        Height = 600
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
                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError(@"尚未選擇欲派送PDA的出庫單");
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

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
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
                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError(@"尚未選擇欲複製的出庫單");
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


                        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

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

        //選取不同物料 
        private void 更新棧板by切換物料(String 單號, int 序號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Any())
            {
                stockOutListPalletViewSource.Source = null;
                stockOutListPalletViewSource.Source = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號).ToList();
            }
            else
                stockOutListPalletViewSource.Source = null;

        }
        //選取不同工單 
        private void gridListChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedList is null))
            {
                String 單號 = SelectedList.單號;
                更新物料by切換工單(單號);

            }

        }
        //選取不同物料 
        private void gridMaterialChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedMaterial is null))
            {
                String 單號 = SelectedMaterial.單號;
                int 序號 = SelectedMaterial.序號;
                更新棧板by切換物料(單號, 序號);
            }

        }
        private void CancelPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (SelectedPallet == null)
                {
                    MaterialMessageBox.ShowError(@"尚未選擇欲取消的出庫棧板");
                    return;
                }

                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此出庫棧板[" + SelectedPallet.出庫編號 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },
                };


                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }

                StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號).FirstOrDefault();
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                 
                StockOutListPallet CurrentPallet = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.出庫編號.Equals(SelectedPallet.出庫編號)).FirstOrDefault();


                if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN)))
                {
                    MaterialMessageBox.ShowError("出庫棧板已出庫, 不可取消棧板");
                    return;
                }
                if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
                {
                    MaterialMessageBox.ShowError("出庫棧板已被取消");
                    return;
                }
                CurrentPallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                CurrentPallet.執行出庫人員 = MyLogin.LoginUserName;

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);

                if (totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號) && s.狀態.Equals(已取消) == false).Any())
                    CurrentMaterial.總數量 = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                else
                    CurrentMaterial.總數量 = 0;

                調整訂單狀態(totalPallets, CurrentList);



                db.SaveChanges();


                更新清單(舊單號);
                更新物料by切換工單(舊單號);
                更新棧板by切換物料(舊單號, 舊序號);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                //[Description("已創建")]        可以取消           
                //[Description("已派送")]        可以取消            
                //[Description("部分已執行")]    不可取消           
                //[Description("全部已執行")]    不可取消
                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError(@"尚未選擇欲取消的出庫單");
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

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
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

                //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //StockOutList _CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                //List<StockOutListMaterial> _MaterialList = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                //List<StockOutListPallet> _PalletList = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                //StockOutListHistory _ListHist = new StockOutListHistory(); MyClone.CloneDifferentClass(_CurrentList, _ListHist);
                //db.StockOutListHistories.Add(_ListHist);

                //foreach (StockOutListMaterial mat in _MaterialList)
                //{
                //    StockOutListMaterialHistory _MatHist = new StockOutListMaterialHistory();
                //    MyClone.CloneDifferentClass(mat, _MatHist);
                //    db.StockOutListMaterialHistories.Add(_MatHist);
                //}
                //foreach (StockOutListPallet pat in _PalletList)
                //{
                //    StockOutListPalletHistory _PatHist = new StockOutListPalletHistory();
                //    MyClone.CloneDifferentClass(pat, _PatHist);
                //    db.StockOutListPalletHistories.Add(_PatHist);
                //}

                //db.StockOutLists.Remove(_CurrentList);
                //db.StockOutListMaterials.RemoveRange(_MaterialList);
                //db.StockOutListPallets.RemoveRange(_PalletList);


                //db.SaveChanges();

                UpdateViewSource();

                var a = stockOutListViewSource.Source;
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }


        private void DirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            try
            {
                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲派送的出庫單");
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

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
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

        public String 出庫單出庫(StockOutList list, List<StockOutListPallet> pallets, TaiJinnEntities db)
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
                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲結束的出庫單");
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

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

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

        private void SendMaterialCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (SelectedMaterial == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲派送PDA的物料");
                    return;
                }

                String 舊單號 = SelectedMaterial.單號;
                int 舊序號 = SelectedMaterial.序號;

                if (檢查可扣帳(舊單號, SelectedMaterial.物料編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此物料所有棧板至PDA?" },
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


                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }


                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                var PalletList = totalPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();
                foreach (StockOutListPallet p in PalletList)
                {
                    if (String.IsNullOrEmpty(p.位置))
                    {

                        MaterialMessageBox.Show("棧板需設定儲位才可派送");
                        return;
                    }
                    if ((double)p.數量 <= 0)
                    {

                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }


                Boolean findit = false;
                foreach (var p in PalletList)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        p.派送日期 = DateTime.Now;
                        findit = true;
                    }
                }
                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可派送PDA的物料");
                    return;
                }

                調整訂單狀態(totalPallets, CurrentList);

                db.SaveChanges();

                更新清單(舊單號);
                更新物料by切換工單(舊單號);
                更新棧板by切換物料(舊單號, 舊序號);

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        //直接出庫 
        private void DirectMaterialCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {

                if (SelectedMaterial == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲直接出庫的物料");
                    return;
                }
                String 舊單號 = SelectedMaterial.單號;
                int 舊序號 = SelectedMaterial.序號;

                if (檢查可扣帳(舊單號, SelectedMaterial.物料編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接出庫此物料所有棧板?" },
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

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedMaterial.單號)).ToList();
                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
                var PalletList = totalPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();
                

                bool findit = false;

                foreach (var p in PalletList)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                        findit = true;
                    }
                }

                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可直接出庫的棧板,棧板狀態須為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "]");
                    return;
                }

                findit = false;
                foreach (var p in PalletList)
                {
                    if (String.IsNullOrEmpty(p.位置))
                    {
                        findit = true;
                        MaterialMessageBox.ShowError("棧板位置不可為空");
                        return;
                    }
                    if ((double)p.數量 <= 0)
                    {
                        findit = true;
                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }
                foreach (var p in PalletList)
                {
                    p.執行出庫人員 = MyLogin.LoginUserName;
                    p.出庫日期 = DateTime.Now;
                }


                String message = 出庫單出庫(CurrentList, PalletList, db);

                調整訂單狀態(totalPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接出庫!");
                更新清單(舊單號);
                更新物料by切換工單(舊單號);
                更新棧板by切換物料(舊單號, 舊序號);

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void SendPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (SelectedPallet == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲派送PDA的棧板");
                    return;
                }
                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;

                if (檢查可扣帳(舊單號, SelectedPallet.物料編號, SelectedPallet.出庫編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此棧板[" + SelectedPallet.單號 + "]至PDA?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;


                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                 
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號 && s.次序號 == SelectedPallet.次序號).FirstOrDefault();

                if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + pallet.狀態 + "],不可派送PDA!");
                    return;
                }


                if ((double)pallet.數量 <= 0)
                {

                    MaterialMessageBox.ShowError("棧板數量不可為0");
                    return;
                }

                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                pallet.派送日期 = DateTime.Now;

                調整訂單狀態(totalPallets, CurrentList);


                db.SaveChanges();



                更新清單(舊單號);
                更新物料by切換工單(舊單號);
                更新棧板by切換物料(舊單號, 舊序號);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void DirectPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {

                if (SelectedPallet == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲直接出庫的棧板");
                    return;
                }

                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;

                if (檢查可扣帳(舊單號, SelectedPallet.物料編號, SelectedPallet.出庫編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接出庫此棧板[" + SelectedPallet.出庫編號 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號).FirstOrDefault();
                var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                 

                var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號 && s.次序號 == SelectedPallet.次序號).FirstOrDefault();

                if (String.IsNullOrEmpty(pallet.位置))
                {
                    MaterialMessageBox.ShowError("棧板的儲位為空!不可直接出庫!");
                    return;
                }


                if ((double)(pallet.數量) <= 0)
                {
                    MaterialMessageBox.ShowError("棧板的數量不可為0");
                    return;
                }
                if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                }
                else
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "],才可直接出庫!");
                    return;
                }


                pallet.執行出庫人員 = MyLogin.LoginUserName;
                pallet.出庫日期 = DateTime.Now;

                String message = 出庫單出庫(CurrentList, totalPallets, db);
                調整訂單狀態(totalPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接出庫!");
                更新清單(舊單號);
                更新物料by切換工單(舊單號);
                更新棧板by切換物料(舊單號, 舊序號);

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void 調整訂單狀態(List<StockOutListPallet> pallets, StockOutList list)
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

        private Boolean 檢查出庫單棧板正確(TaiJinnEntities db, StockOutList list, List<StockOutListMaterial> materials)
        {
            try
            {
                foreach (var mat in materials)
                {
                    //double 總數量 = (double)mat.總數量;
                    List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == mat.序號).ToList();
                    foreach (var p in pallets)
                    {
                        if ((double)p.數量 <= 0)
                        {
                            MaterialMessageBox.ShowError("棧板的數量不可為0");
                            return false;
                        }
                    }
                    //double pallet總數量 = (double)pallets.Sum(s => s.數量);
                    //if (總數量 != pallet總數量)
                    //{
                    //    MaterialMessageBox.ShowError("物料編號[" + mat.物料編號 + "],出庫物料數量與棧板加總數量不同!");
                    //    return false;
                    //}
                }

                return true;
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
                return false;
            }
        }

        private void CancelMaterialCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (SelectedMaterial == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲直接出庫的物料");
                    return;
                }
                String 舊單號 = SelectedMaterial.單號;
                int 舊序號 = SelectedMaterial.序號;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此物料所有棧板?" },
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

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }
                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
                var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                var CurrentPallets = totalPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();

                bool findit = false;
                String message = "";

                foreach (var p in CurrentPallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)) || p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA)))
                    {
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        p.執行出庫人員 = MyLogin.LoginUserName;
                        findit = true;
                        message += "<" + p.出庫編號 + ">";
                    }
                }

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                if (CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.狀態.Equals(已取消) == false).Any())
                    CurrentMaterial.總數量 = CurrentPallets.Where(s => s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                else
                    CurrentMaterial.總數量 = 0;

                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可取消的棧板,棧板狀態須為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "]或[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA) + "]");
                    return;
                }

                調整訂單狀態(totalPallets, CurrentList);

                db.SaveChanges();


                MaterialMessageBox.Show(message + " 已取消!");
                更新清單(舊單號);
                更新物料by切換工單(舊單號);
                更新棧板by切換物料(舊單號, 舊序號);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
                return;
            }
        }


        private Boolean 檢查可扣帳(String 出庫單號, String 物料編號, String 出庫編號)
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

        private Boolean 檢查可扣帳(String 出庫單號, String 物料編號)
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
        private Boolean 檢查可扣帳(String 出庫單號)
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
        private void CheckBoxMaterials_Unchecked(object sender, RoutedEventArgs e)
        {
            IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
            if (itemsSource != null)
            {
                foreach (var item in itemsSource)
                {
                    DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (row != null)
                    {
                        CheckBox child = FindVisualChild<CheckBox>(row);
                        ((CheckBox)child).IsChecked = false;
                    }
                }

            }
        }

        private void CheckBoxMaterials_Checked(object sender, RoutedEventArgs e)
        {


            IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
            if (itemsSource != null)
            {
                foreach (var item in itemsSource)
                {
                    DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (row != null)
                    {

                        Boolean isChecked = true;
                        var btns = FindVisualChildren<Button>(row);
                        foreach (var b in btns)
                        {
                            if ((b.Name.Contains("出帳") || b.Name.Contains("派送")) && b.IsEnabled == false)
                            {
                                isChecked = false;
                            }
                        }

                        CheckBox child = FindVisualChild<CheckBox>(row);
                        ((CheckBox)child).IsChecked = isChecked;

                    }
                }
            }
        }

        private void CheckBoxPallets_Checked(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < gridPallet.Items.Count; i++)
            {
                DataGridRow row = (DataGridRow)gridPallet.ItemContainerGenerator.ContainerFromIndex(i);
                if (row == null)
                {
                    gridPallet.UpdateLayout();
                    gridPallet.ScrollIntoView(gridPallet.Items[i]);
                    row = (DataGridRow)gridPallet.ItemContainerGenerator.ContainerFromIndex(i);
                }
                if (row != null)
                {

                    Boolean isChecked = true;
                    var btns = FindVisualChildren<Button>(row);
                    foreach (var b in btns)
                    {
                        if ((b.Name.Contains("入庫") || b.Name.Contains("派送")) && b.IsEnabled == false)
                        {
                            isChecked = false;
                        }
                    }

                    CheckBox child = FindVisualChild<CheckBox>(row);
                    ((CheckBox)child).IsChecked = isChecked;

                }
            }


        }

        private void CheckBoxPallets_Unchecked(object sender, RoutedEventArgs e)
        {
            IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;
            if (itemsSource != null)
            {
                foreach (var item in itemsSource)
                {
                    DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (row != null)
                    {
                        CheckBox child = FindVisualChild<CheckBox>(row);
                        ((CheckBox)child).IsChecked = false;
                    }
                }

            }

        }

        private void btnSendSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
            //https://www.codeproject.com/Questions/619408/how-to-get-rows-and-cells-of-datagrid-in-wpf
            //https://stackoverflow.com/questions/25229503/findvisualchild-reference-issue/25229554#25229554

            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定派送所有勾選的棧板?" },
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

            try
            {
                Dictionary<String, StockOutListPallet> toSendDic = new Dictionary<string, StockOutListPallet>();
                IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListPallet)row.Item).出庫編號, (StockOutListPallet)row.Item);
                            }
                        }

                    }

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲派送的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板,入庫編號=[" + p.入庫編號 + "], 出庫編號=[" + p.出庫編號 + "]已不存在!");
                            return;
                        }
                        if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + pallet.出庫編號 + "]的狀態為[" + pallet.狀態 + "],不可派送PDA!");
                            return;
                        }
                        if ((double)pallet.數量 <= 0)
                        {

                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + pallet.出庫編號 + "]數量不可為0");
                            return;
                        }

                        if (檢查可扣帳(單號, p.物料編號, p.出庫編號) == false) return;

                    }


                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                    List<StockOutListPallet> CurrentPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();

                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }

                    DateTime 派送日期 = DateTime.Now;
                    CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);


                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        pallet.派送日期 = 派送日期;
                    }

                    db.SaveChanges();
                    更新清單(單號);
                    更新物料by切換工單(單號);
                    更新棧板by切換物料(單號, CurrentMaterial.序號);

                }

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void btnDirectSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定直接出庫所有勾選的棧板" },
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

            try
            {
                Dictionary<String, StockOutListPallet> toSendDic = new Dictionary<string, StockOutListPallet>();

                IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;

                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListPallet)row.Item).出庫編號, (StockOutListPallet)row.Item);
                            }
                        }

                    }

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲出庫的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + p.出庫編號 + "]已不存在!");
                            return;
                        }
                        if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + pallet.出庫編號 + "]的狀態為[" + pallet.狀態 + "],不可直接出庫!");
                            return;
                        }
                        if ((double)pallet.數量 <= 0)
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號[" + pallet.出庫編號 + "]數量不可為0");
                            return;
                        }

                        if (檢查可扣帳(單號, pallet.物料編號, pallet.出庫編號) == false) return;
                    }

                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();
                    var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();
                    List<StockOutListPallet> CurrentPallets = totalPallets.Where(s => s.單號.Equals(單號)).ToList();

                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }


                    DateTime 出庫日期 = DateTime.Now;



                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                        pallet.出庫日期 = 出庫日期;
                        pallet.執行出庫人員 = MyLogin.LoginUserName;

                    }


                    String message = 出庫單出庫(CurrentList, CurrentPallets, db);

                    調整訂單狀態(totalPallets, CurrentList);
                    db.SaveChanges();
                    MaterialMessageBox.Show(message + " 已直接出庫!");

                    更新清單(單號);
                    更新物料by切換工單(單號);
                    更新棧板by切換物料(單號, CurrentMaterial.序號);

                    isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void btnCancelSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定取消所有勾選的棧板?" },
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

            try
            {

                Dictionary<String, StockOutListPallet> toDoDic = new Dictionary<string, StockOutListPallet>();

                IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toDoDic.Add(((StockOutListPallet)row.Item).出庫編號, (StockOutListPallet)row.Item);
                            }
                        }
 
                    }

                    if (toDoDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲取消的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;

                    String 單號 = "";
                    String 物料編號 = "";

                    foreach (var item in toDoDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.出庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + p.出庫編號 + "]已不存在!");
                            return;
                        }
                        if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)))
                        {
                            MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]已出庫, 不可取消棧板");
                            return;
                        }
                        if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
                        {
                            MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]已被取消, 不可重複取消棧板");
                            return;
                        }

                    }

                    var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                    List<StockOutListPallet> CurrentPallets = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單[" + CurrentList.單號 + "] 已不存在!");
                        return;
                    }


                    DateTime 入庫日期 = DateTime.Now;

                    foreach (var item in toDoDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        pallet.執行出庫人員 = MyLogin.LoginUserName;
                    }

                    調整訂單狀態(totalPallets, CurrentList);

                    String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);

                    StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                    if (CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                    {
                        if (CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                            CurrentMaterial.總數量 = CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                        else
                            CurrentMaterial.總數量 = 0;
                    }
                    else
                    {
                        CurrentMaterial.總數量 = 0;
                        
                    }

                    db.SaveChanges();

                    更新清單(單號);
                    更新物料by切換工單(單號);
                    更新棧板by切換物料(單號, CurrentMaterial.序號);

                    isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }



        private void btnSendSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定派送所有勾選的物料?" },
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

            try
            {

                Dictionary<String, StockOutListMaterial> toSendDic = new Dictionary<string, StockOutListMaterial>();

                IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListMaterial)row.Item).物料編號, (StockOutListMaterial)row.Item);
                            }
                        }
                         
                    }

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲派送的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    int 最後選擇物料序號 = 0;
                    bool existed = false;

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var material = db.StockOutListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                                if ((double)pallet.數量 <= 0)
                                {
                                    MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]數量不可為0");
                                    return;
                                }
                            }
                        }

                        if (檢查可扣帳(單號, 物料編號) == false) return;

                    }

                    if (existed == false)
                    {
                        MaterialMessageBox.ShowError("沒有棧板可派送!");
                        return;
                    }

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        最後選擇物料序號 = p.序號;
                        CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                        StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        List<StockOutListPallet> CurrentPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();

                        if (CurrentList == null)
                        {
                            MaterialMessageBox.ShowError("此單已不存在!");
                            return;
                        }

                        DateTime 派送日期 = DateTime.Now;
                        CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 已派送PDA);

                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.派送日期 = 派送日期);

                    }
                    db.SaveChanges();
                    更新清單(單號);
                    更新物料by切換工單(單號);
                    更新棧板by切換物料(單號, 最後選擇物料序號);
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void btnDirectSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定出庫所有勾選的物料?" },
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

            try
            {

                Dictionary<String, StockOutListMaterial> toSendDic = new Dictionary<string, StockOutListMaterial>();

                IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListMaterial)row.Item).物料編號, (StockOutListMaterial)row.Item);
                            }
                        }

                     
                    }

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲出庫的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    int 最後選擇物料序號 = 0;
                    bool existed = false;

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var material = db.StockOutListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        if (檢查可扣帳(單號, 物料編號) == false) return;

                        var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                                if ((double)pallet.數量 <= 0)
                                {
                                    MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]數量不可為0");
                                    return;
                                }
                            }
                        }
                    }

                    if (existed == false)
                    {
                        MaterialMessageBox.ShowError("沒有棧板可出庫!");
                        return;
                    }


                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }

                     
                    List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        最後選擇物料序號 = p.序號;
                        StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        DateTime 出庫日期 = DateTime.Now;

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        String 預定出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                        String 執行出庫人員 = MyLogin.LoginUserName;

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 預定出庫);

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.出庫日期 = 出庫日期);

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                           .ToList().ForEach(i => i.執行出庫人員 = 執行出庫人員);

                    }

                    String message = 出庫單出庫(CurrentList, totalPallets, db);
                    調整訂單狀態(totalPallets, CurrentList);
                    db.SaveChanges();
                    MaterialMessageBox.Show(message + " 已直接出庫!");

                    更新清單(單號);
                    更新物料by切換工單(單號);
                    更新棧板by切換物料(單號, 最後選擇物料序號);

                    isMaterialsChecked = false; isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void btnCancelSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定取消所有勾選的物料?" },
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

            try
            {

                Dictionary<String, StockOutListMaterial> toSendDic = new Dictionary<string, StockOutListMaterial>();

                IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                        if (row != null)
                        {
                            CheckBox child = FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListMaterial)row.Item).物料編號, (StockOutListMaterial)row.Item);
                            }
                        }
                    }

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲取消的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";

                    int 最後選擇物料序號 = 0;
                    bool existed = false;

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        最後選擇物料序號 = p.序號;
                        var material = db.StockOutListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                            }
                        }
                    }

                    if (existed == false)
                    {
                        MaterialMessageBox.ShowError("沒有棧板可取消!");
                        return;
                    }


                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }

                    List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();
                 

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        DateTime 入庫日期 = DateTime.Now;

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        String 執行出庫人員 = MyLogin.LoginUserName;

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 已取消);

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                           .ToList().ForEach(i => i.執行出庫人員 = 執行出庫人員);

                        if (totalPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                        {
                            if (totalPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                                CurrentMaterial.總數量 = totalPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                            else
                                CurrentMaterial.總數量 = 0;
                        }
                        else
                        {
                            CurrentMaterial.總數量 = 0;
                             
                        }

                    }

 

                    調整訂單狀態(totalPallets, CurrentList);
                    db.SaveChanges();


                    更新清單(單號);
                    更新物料by切換工單(單號);
                    更新棧板by切換物料(單號, 最後選擇物料序號);


                    isMaterialsChecked = false; isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void 輸入製令單EnterCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            更新清單("", 輸入製令單編號);
        }

        private void CancelSendPDAPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (SelectedPallet == null)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲取消派送PDA的棧板");
                    return;
                }
                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;

               

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消派送此棧板[" + SelectedPallet.單號 + "]至PDA?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;


                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號 && s.次序號 == SelectedPallet.次序號).FirstOrDefault();

                if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA)))
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + pallet.狀態 + "],不可取消派送PDA!");
                    return;
                }

                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                pallet.派送日期 = null; 

                調整訂單狀態(totalPallets, CurrentList);


                db.SaveChanges();



                更新清單(舊單號);
                更新物料by切換工單(舊單號);
                更新棧板by切換物料(舊單號, 舊序號);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
    }
}
