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
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls.入庫單狀態.SplitVersion
{
    /// <summary>
    /// UC_00入庫單狀態SplitMaterial.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00入庫單狀態SplitMaterial : UserControl, INotifyPropertyChanged
    {
        String 單號 = ""; 
        CollectionViewSource stockInListViewSource;
        CollectionViewSource stockInListPalletViewSource;
        CollectionViewSource stockInListMaterialViewSource;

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
        //private StockInList selectedList = new StockInList();
        //public StockInList SelectedList
        //{
        //    get
        //    {
        //        return selectedList;
        //    }
        //    set
        //    {
        //        selectedList = value;
        //        NotifyPropertyChanged("SelectedList");
        //    }
        //}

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

        public UC_00入庫單狀態SplitMaterial(String 單號)
        {
            InitializeComponent();
            stockInListMaterialViewSource = ((CollectionViewSource)(FindResource("stockInListMaterialViewSource")));
            stockInListPalletViewSource = ((CollectionViewSource)(FindResource("stockInListPalletViewSource")));
            //stockInListViewSource = ((CollectionViewSource)(FindResource("stockInListViewSource")));
            this.單號 = 單號;
            UpdateViewSource(單號);
            
            this.DataContext = this;
        }

       
        private void UpdateViewSource(String 單號)
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //db.StockInLists.Load();
                //stockInListViewSource.Source = db.StockInLists.Local.OrderBy(s => s.管制碼.PadRight(20)).ToList();
                StockInList list = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault(); 
                if (list != null)
                {
                    更新物料by切換工單(list.單號);
                    更新棧板by切換物料(list.單號, 1);    
                }
                else
                {
                    stockInListMaterialViewSource.Source = null;
                    stockInListPalletViewSource.Source = null;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void btnDirectSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
           

            try
            {

                Dictionary<String, StockInListMaterial> toSendDic = new Dictionary<string, StockInListMaterial>();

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
                                toSendDic.Add(((StockInListMaterial)row.Item).物料編號, (StockInListMaterial)row.Item);
                            }
                        }


                    }
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定入庫所有勾選的物料編號,共[" + toSendDic.Count + "]件?" },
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

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲入庫的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockInList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    int 最後選擇物料序號 = 0;
                    bool existed = false;

                    //一張入庫單放後退式料價 只能放同一個深度 
                    Dictionary<String, Loc> 紀錄位置 = new Dictionary<String, Loc>();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var material = db.StockInListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        var pallets = db.StockInListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        if (pallets.Where(s => String.IsNullOrEmpty(s.位置)).Any())
                        {
                            MaterialMessageBox.ShowError("棧板位置不可為空!");
                            return;
                        }

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                                if ((double)pallet.數量 <= 0)
                                {
                                    MaterialMessageBox.ShowError("棧板[" + pallet.入庫編號 + "]數量不可為0");
                                    return;
                                }
                            }

                            if (MyStaticValues.支援後退式 == true)
                            {
                                if (紀錄位置.ContainsKey(pallet.位置)) //這裡的pallet.位置是儲架  
                                { }
                                else
                                {
                                    var loc = db.Locs.Where(s => s.儲架.Equals(pallet.位置)).FirstOrDefault();

                                    if (loc.儲架深度 > 1)
                                    {
                                        var a = (int)loc.儲架已用 + 1;
                                        if (a > loc.儲架深度)
                                        {
                                            MaterialMessageBox.ShowError(pallet.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                                            return;
                                        }
                                    }
                                    紀錄位置.Add(pallet.位置, loc); 
                                }
                            }
                        }
                    }

                    if (existed == false)
                    {
                        MaterialMessageBox.ShowError("沒有棧板可入庫!");
                        return;
                    }


                    CurrentList = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }

                    List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(單號)).ToList();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        最後選擇物料序號 = p.序號;
                        StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        DateTime 入庫日期 = DateTime.Now;

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        String 預定入庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN);
                        String 執行入庫人員 = MyLogin.LoginUserName;



                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.入庫日期 = 入庫日期);

                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                           .ToList().ForEach(i => i.執行入庫人員 = 執行入庫人員);

                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                        .ToList().ForEach(i => i.狀態 = 預定入庫);


                    }

                    String message = UC_00入庫單狀態SplitMain.入庫單入庫(CurrentList, CurrentPallets, db);
                    UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);
                    db.SaveChanges();
                    MaterialMessageBox.Show(message + " 已直接入庫!");

                    //更新清單(單號);2024.05.04
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, 最後選擇物料序號);

                    更新物料棧板資料(); 

                    isMaterialsChecked = false; 
                    isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void btnCancelSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
            

            try
            {

                Dictionary<String, StockInListMaterial> toSendDic = new Dictionary<string, StockInListMaterial>();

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
                                toSendDic.Add(((StockInListMaterial)row.Item).物料編號, (StockInListMaterial)row.Item);
                            }
                        }
                    }

                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定取消所有勾選的物料[" + toSendDic.Count + "]件?" },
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

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲取消的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockInList CurrentList;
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
                        var material = db.StockInListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        var pallets = db.StockInListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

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


                    CurrentList = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }

                    List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(單號)).ToList();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        DateTime 入庫日期 = DateTime.Now;

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        String 執行入庫人員 = MyLogin.LoginUserName;

                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                         .ToList().ForEach(i => i.執行入庫人員 = 執行入庫人員);


                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 已取消);


                        if (CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                        {
                            CurrentMaterial.總數量 = CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                            CurrentMaterial.總板數 = CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Count();
                        }
                        else
                        {
                            CurrentMaterial.總數量 = 0;
                            CurrentMaterial.總板數 = 0;
                        }

                    }




                    UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);
                    db.SaveChanges();


                    //更新清單(單號);2024.05.04
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, 最後選擇物料序號);

                    更新物料棧板資料();

                    isMaterialsChecked = false; isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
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
                            if ((b.Name.Contains("入帳") || b.Name.Contains("派送")) && b.IsEnabled == false)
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
                        if ((b.Name.Equals("入庫") || b.Name.Equals("派送"))  && b.IsEnabled == false)
                        {
                            isChecked = false;
                        }
                    }

                    CheckBox child = FindVisualChild<CheckBox>(row);
                    ((CheckBox)child).IsChecked = isChecked;

                }
            }


            /*
            IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;
            if (itemsSource != null)
            {
                foreach (var item in itemsSource)
                {
                    DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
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
            */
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

        private void btnSendSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
           

            try
            {

                Dictionary<String, StockInListMaterial> toSendDic = new Dictionary<string, StockInListMaterial>();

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
                                toSendDic.Add(((StockInListMaterial)row.Item).物料編號, (StockInListMaterial)row.Item);
                            }
                        }

                      
                    }

                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定派送所有勾選的物料,共["+toSendDic.Count+ "]件?" },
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
                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲派送的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockInList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    int 最後選擇物料序號 = 0;
                    bool existed = false;
                    //一張入庫單放後退式料價 只能放同一個深度 
                    Dictionary<String, Loc> 紀錄位置 = new Dictionary<String, Loc>();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var material = db.StockInListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        var pallets = db.StockInListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                                if ((double)pallet.數量 <= 0)
                                {
                                    MaterialMessageBox.ShowError("棧板[" + pallet.入庫編號 + "]數量不可為0");
                                    return;
                                }
                            }

                            if (MyStaticValues.支援後退式 == true && String.IsNullOrEmpty(pallet.位置)==false)
                            {
                                if (紀錄位置.ContainsKey(pallet.位置)) //這裡的pallet.位置是儲架  
                                { }
                                else
                                {
                                    var loc = db.Locs.Where(s => s.儲架.Equals(pallet.位置)).FirstOrDefault();
                                    if (loc.儲架深度 > 1)
                                    {
                                        var a = (int)loc.儲架已用 + 1;
                                        if (a > loc.儲架深度)
                                        {
                                            MaterialMessageBox.ShowError(pallet.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                                            return;
                                        }
                                    }
                                    紀錄位置.Add(pallet.位置, loc);
                                }
                            }
                        }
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
                        CurrentList = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                        StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(單號)).ToList();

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
                            .ToList().ForEach(i => i.派送日期 = 派送日期);
                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 已派送PDA);
                    }
                    db.SaveChanges();
                    //更新清單(單號); 2024.05.04
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, 最後選擇物料序號);

                    更新物料棧板資料();
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void btnCancelSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
            

            try
            {

                Dictionary<String, StockInListPallet> toDoDic = new Dictionary<string, StockInListPallet>();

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
                                toDoDic.Add(((StockInListPallet)row.Item).入庫編號, (StockInListPallet)row.Item);
                            }
                        }

                        
                    }
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定取消所有勾選的棧板,共[" + toDoDic.Count + "]件?" },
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
                    if (toDoDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲取消的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockInList CurrentList;

                    String 單號 = "";
                    String 物料編號 = "";

                    foreach (var item in toDoDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        var pallet = db.StockInListPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板[" + p.入庫編號 + "]已不存在!");
                            return;
                        }
                        if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN)))
                        {
                            MaterialMessageBox.ShowError("入庫棧板[" + pallet.入庫編號 + "]已入庫, 不可取消棧板");
                            return;
                        }
                        if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
                        {
                            MaterialMessageBox.ShowError("入庫棧板[" + pallet.入庫編號 + "]已被取消, 不可重複取消棧板");
                            return;
                        }

                    }

                    List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                    CurrentList = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單[" + CurrentList.單號 + "] 已不存在!");
                        return;
                    }


                    DateTime 入庫日期 = DateTime.Now;

                    foreach (var item in toDoDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        pallet.執行入庫人員 = MyLogin.LoginUserName;
                    }

                    UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);

                    String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);

                    StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                    if (CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                    {
                        CurrentMaterial.總數量 = CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                        CurrentMaterial.總板數 = CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Count();
                    }
                    else
                    {
                        CurrentMaterial.總數量 = 0;
                        CurrentMaterial.總板數 = 0;
                    }

                    db.SaveChanges();

                    //更新清單(單號);2024.05.04
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, CurrentMaterial.序號);
                    更新物料棧板資料();

                    isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void btnSendSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
            //https://www.codeproject.com/Questions/619408/how-to-get-rows-and-cells-of-datagrid-in-wpf
            //https://stackoverflow.com/questions/25229503/findvisualchild-reference-issue/25229554#25229554

           

            try
            {

                Dictionary<String, StockInListPallet> toSendDic = new Dictionary<string, StockInListPallet>();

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
                                toSendDic.Add(((StockInListPallet)row.Item).入庫編號, (StockInListPallet)row.Item);
                            }
                        }

                        
                    }

                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定派送所有勾選的棧板,共[" + toSendDic.Count + "]件?" },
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

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲派送的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockInList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";

                    //一張入庫單放後退式料價 只能放同一個深度 
                    Dictionary<String, Loc> 紀錄位置 = new Dictionary<String, Loc>();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var pallet = db.StockInListPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板[" + p.入庫編號 + "]已不存在!");
                            return;
                        }
                        if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                        {
                            MaterialMessageBox.ShowError("棧板[" + pallet.入庫編號 + "]的狀態為[" + pallet.狀態 + "],不可派送PDA!");
                            return;
                        }
                        if ((double)pallet.數量 <= 0)
                        {

                            MaterialMessageBox.ShowError("棧板[" + pallet.入庫編號 + "]數量不可為0");
                            return;
                        }

                        if (MyStaticValues.支援後退式 == true)
                        {
                            if (紀錄位置.ContainsKey(pallet.位置)) //這裡的pallet.位置是儲架  
                            { }
                            else
                            {
                                var loc = db.Locs.Where(s => s.儲架.Equals(pallet.位置)).FirstOrDefault();
                                if (loc.儲架深度 > 1)
                                {
                                    var a = (int)loc.儲架已用 + 1;
                                    if (a > loc.儲架深度)
                                    {
                                        MaterialMessageBox.ShowError(pallet.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                                        return;
                                    }
                                }
                                紀錄位置.Add(pallet.位置, loc);
                            }
                        }
                    }

                    CurrentList = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                    List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(單號)).ToList();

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
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        pallet.派送日期 = 派送日期;
                    }

                    db.SaveChanges();
                    //更新清單(單號);2024.05.04
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, CurrentMaterial.序號);
                    更新物料棧板資料();
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void btnDirectSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
          
          
            try
            {

                Dictionary<String, StockInListPallet> toSendDic = new Dictionary<string, StockInListPallet>();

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
                                toSendDic.Add(((StockInListPallet)row.Item).入庫編號, (StockInListPallet)row.Item);
                            }
                        }
 
                    }

                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定直接入庫所有勾選的棧板[" + toSendDic.Count + "]件" },
                        TxtTitle = { Text = "警告" },
                        BtnOk = { Content = "Yes" },
                        BtnCancel = { Content = "No" },

                    };

                    msg.Show();
                    MessageBoxResult results = msg.Result;
                    if (results == MessageBoxResult.Cancel)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲入庫的棧板!"); return;
                        return;
                    }


                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲入庫的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockInList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";

                    //一張入庫單放後退式料價 只能放同一個深度 
                    Dictionary<String, Loc> 紀錄位置 = new Dictionary<String, Loc>();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        var pallet = db.StockInListPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板[" + p.入庫編號 + "]已不存在!");
                            return;
                        }
                        if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                        {
                            MaterialMessageBox.ShowError("棧板[" + pallet.入庫編號 + "]的狀態為[" + pallet.狀態 + "],不可直接入庫!");
                            return;
                        }
                        if ((double)pallet.數量 <= 0)
                        {

                            MaterialMessageBox.ShowError("棧板[" + pallet.入庫編號 + "]數量不可為0");
                            return;
                        }
                        if (String.IsNullOrEmpty(pallet.位置))
                        {
                            MaterialMessageBox.ShowError("棧板[" + pallet.入庫編號 + "]的儲位為空!不可直接入庫!");
                            return;
                        }
                        if (MyStaticValues.支援後退式 == true)
                        {
                            if (紀錄位置.ContainsKey(pallet.位置)) //這裡的pallet.位置是儲架  
                            { }
                            else
                            {
                                var loc = db.Locs.Where(s => s.儲架.Equals(pallet.位置)).FirstOrDefault();
                                if (loc.儲架深度 > 1)
                                {
                                    var a = (int)loc.儲架已用 + 1;
                                    if (a > loc.儲架深度)
                                    {
                                        MaterialMessageBox.ShowError(pallet.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                                        return;
                                    }
                                }
                                紀錄位置.Add(pallet.位置, loc);
                            }
                        }

                    }

                    CurrentList = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                    List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(單號)).ToList();

                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }


                    DateTime 入庫日期 = DateTime.Now;



                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN);
                        pallet.入庫日期 = 入庫日期;
                        pallet.執行入庫人員 = MyLogin.LoginUserName;

                    }


                    String message = UC_00入庫單狀態SplitMain.入庫單入庫(CurrentList, CurrentPallets, db);

                    UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);
                    db.SaveChanges();
                    MaterialMessageBox.Show(message + " 已直接入庫!");

                    //更新清單(單號);2024.05.04
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, CurrentMaterial.序號);
                    更新物料棧板資料();

                    isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void 更新棧板by切換物料(String 單號, int 序號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Any())
            {
                stockInListPalletViewSource.Source = null;
                stockInListPalletViewSource.Source = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號).ToList();
            }
            else
                stockInListPalletViewSource.Source = null;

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

        private void 儲存列印備註CommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            DependencyObject dep = (DependencyObject)e.OriginalSource;

            // iteratively traverse the visual tree
            while ((dep != null) && !(dep is DataGridCell) && !(dep is System.Windows.Controls.Primitives.DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }

            if (dep == null)
                return;

            if (dep is DataGridCell)
            {
                DataGridCell cell = dep as DataGridCell;
                // navigate further up the tree
                while ((dep != null) && !(dep is DataGridRow))
                {
                    dep = VisualTreeHelper.GetParent(dep);
                }

                DataGridRow row = dep as DataGridRow;
                if (row != null)
                {
                    var tb = FindVisualChild<TextBox>(row);

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    StockInListMaterial a = (StockInListMaterial)row.Item;

                    var mat = db.StockInListMaterials.Where(s => s.單號.Equals(a.單號) && s.物料編號.Equals(a.物料編號)).FirstOrDefault();
                    mat.列印備註 = ((TextBox)tb).Text;
                    db.SaveChanges();

                    MaterialMessageBox.Show(mat.物料品名 + "儲存成功!");
                    //ComponentData cd = row.DataContext as ComponentData;
                    //statusMessage(cd.ComponentNumber);
                }
            }
        }


        private void gridCellPalletCancelSendPDACommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag入庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedPallet = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.入庫編號.Equals(tag入庫編號)).FirstOrDefault();
                if (SelectedPallet == null || SelectedPallet.入庫編號 == null)
                {                    
                    MaterialMessageBox.ShowError("欲取消派送PDA的棧板[" + tag入庫編號 + "]已不存在");
                    return;
                }


                String 舊單號 = SelectedPallet.單號;
                String 入庫編號 = SelectedPallet.入庫編號;

                if (String.IsNullOrEmpty(舊單號) || String.IsNullOrEmpty(入庫編號))
                {
                    MaterialMessageBox.ShowError("尚未選擇欲取消派送PDA的棧板");
                    return;
                }
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消派送此棧板[" + SelectedPallet.入庫編號 + "]" },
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

                
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(舊單號)).FirstOrDefault();
                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(舊單號)).ToList();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.入庫編號.Equals(入庫編號)).FirstOrDefault();


                if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA)))
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + pallet.狀態 + "],不可取消派送PDA!");
                    return;
                }

                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                pallet.派送日期 = null;


                UC_00入庫單狀態.調整訂單狀態(CurrentPallets, CurrentList);

                db.SaveChanges();

                //更新物料by切換工單(pallet.單號);
                //更新棧板by切換物料(pallet.單號, pallet.序號);

                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        //狀態更新為已取消
        private void gridCellPalletCancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag入庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedPallet = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.入庫編號.Equals(tag入庫編號)).FirstOrDefault();

                if (SelectedPallet == null || SelectedPallet.入庫編號 == null)
                {
                    
                    MaterialMessageBox.ShowError(@"欲取消的入庫棧板[" + tag入庫編號 + "]已不存在");
                    return;
                }

                String 舊單號 = SelectedPallet.單號;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此入庫棧板[" + SelectedPallet.入庫編號 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },
                };


                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;

                
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
                StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號)).FirstOrDefault();
                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                StockInListPallet CurrentPallet = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.入庫編號.Equals(SelectedPallet.入庫編號)).FirstOrDefault();

                if (CurrentPallet == null)
                {
                    MaterialMessageBox.ShowError("此棧板已不存在, 不可取消棧板");
                    return;
                }
                if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN)))
                {
                    MaterialMessageBox.ShowError("入庫棧板已入庫, 不可取消棧板");
                    return;
                }
                if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
                {
                    MaterialMessageBox.ShowError("入庫棧板已被取消");
                    return;
                }



                
                CurrentPallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                CurrentPallet.執行入庫人員 = MyLogin.LoginUserName;
                UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);


                if (CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號) && s.狀態.Equals(已取消) == false).Any())
                {
                    CurrentMaterial.總數量 = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                    CurrentMaterial.總板數 = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號) && s.狀態.Equals(已取消) == false).Count();
                }
                else
                {
                    CurrentMaterial.總數量 = 0;
                    CurrentMaterial.總板數 = 0;
                }

                db.SaveChanges();


                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, CurrentPallet.序號);
                更新物料棧板資料();

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }


        }
        /*
        //private void RevCancelPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        //{
        //    try
        //    {

        //        if (SelectedPallet == null)
        //        {
        //            MaterialMessageBox.ShowError(@"尚未選擇欲反取消的入庫棧板");
        //            return;
        //        }

        //        String 舊單號 = SelectedPallet.單號;
        //        String 入庫編號 = SelectedPallet.入庫編號;
        //        //int 舊序號 = SelectedPallet.序號;



        //        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        //        StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
        //        StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號)).FirstOrDefault();
        //        List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
        //        StockInListPallet CurrentPallet = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.入庫編號.Equals(SelectedPallet.入庫編號)).FirstOrDefault();

        //        if (CurrentPallet == null)
        //        {
        //            MaterialMessageBox.ShowError("此棧板已不存在, 不可反取消棧板");
        //            return;
        //        }

        //        if (!CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
        //        {
        //            MaterialMessageBox.ShowError("入庫棧板非取消, 不可被取消");
        //            return;
        //        }

        //        CurrentPallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
        //        CurrentPallet.執行入庫人員 = "";
        //        CurrentPallet.入庫日期 = null;

        //        UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);

        //        //要重新計算總數 沒做 因為此function用不到 

        //        db.SaveChanges();

        //        //更新清單(舊單號);
        //        //更新物料by切換工單(舊單號);
        //        //更新棧板by切換物料(舊單號, CurrentPallet.序號);

        //        更新物料棧板資料();

        //    }
        //    catch (Exception ex)
        //    {
        //        MaterialMessageBox.ShowError(ex.Message);
        //    }

        //}
         */
        private void gridCellMaterialSendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var praramsArray = (object[])e.Parameter;  //(sender as Button).Tag.ToString(); 
                int 序號 = (int)praramsArray[0];
                string tag物料編號 = (string)praramsArray[1];
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && s.物料編號.Equals(tag物料編號)).FirstOrDefault();

                if (SelectedMaterial == null || SelectedMaterial.物料編號 == null)
                {                    
                    MaterialMessageBox.ShowError("欲派送PDA的物料[" + tag物料編號 + "],序號[" + 序號 + "]已不存在");
                    return;
                }

                String 舊單號 = SelectedMaterial.單號;
                String 物料編號 = SelectedMaterial.物料編號;


                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此物料[" + 物料編號 + "]所有棧板至PDA?" },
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


                
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();

                StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.物料編號.Equals(SelectedMaterial.物料編號)).FirstOrDefault();

                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedMaterial.單號)).ToList();
                List<StockInListPallet> MaterialPallets = CurrentPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.物料編號.Equals(SelectedMaterial.物料編號)).ToList();

                DateTime 派送日期 = DateTime.Now;

                foreach (StockInListPallet p in MaterialPallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        if ((double)p.數量 <= 0)
                        {
                            MaterialMessageBox.ShowError("棧板[" + p.入庫編號 + "]數量不可為0");
                            return;
                        }
                    }

                    if (MyStaticValues.支援後退式 == true && String.IsNullOrEmpty(p.位置) == false)
                    {
                        var loc = db.Locs.Where(s => s.儲架.Equals(p.位置)).FirstOrDefault();
                        if (loc.儲架深度 > 1)
                        {
                            var a = (int)loc.儲架已用 + 1;
                            if (a > loc.儲架深度)
                            {
                                MaterialMessageBox.ShowError(p.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                                return;
                            }
                        }
                    }
                }


                Boolean findit = false;
                foreach (var p in MaterialPallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        p.派送日期 = 派送日期;
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        findit = true;
                    }
                }
                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可派送PDA的物料");
                    return;
                }

                CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);

                UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);

                db.SaveChanges();

                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, CurrentMaterial.序號);

                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }
        private void gridCellMaterialDirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var praramsArray = (object[])e.Parameter;  //(sender as Button).Tag.ToString(); 
                int 序號 = (int)praramsArray[0];
                string tag物料編號 = (string) praramsArray[1];
                 
                
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && s.物料編號.Equals(tag物料編號)).FirstOrDefault();

                if (SelectedMaterial == null || SelectedMaterial.物料編號 == null )
                {                    
                    MaterialMessageBox.ShowError("欲直接入庫的物料[" + tag物料編號 + "],序號[" + 序號 + "]已不存在");
                    return;
                }

                String 舊單號 = 單號;
                String 物料編號 = tag物料編號;


                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接入庫此物料[" + 物料編號 + "]所有棧板?" },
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

                
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(舊單號)).FirstOrDefault();
                StockInListMaterial CurrentMaterial = db.StockInListMaterials.Where(s => s.單號.Equals(舊單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(舊單號)).ToList();


                List<StockInListPallet> MaterialPallets = CurrentPallets.Where(s => s.單號.Equals(舊單號) && s.物料編號.Equals(物料編號)).ToList();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }


                bool findit = false;
                Dictionary<String, Loc> 紀錄位置 = new Dictionary<String, Loc>();

                foreach (var p in MaterialPallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        if (String.IsNullOrEmpty(p.位置))
                        {
                            findit = true;
                            MaterialMessageBox.ShowError("棧板[" + p.入庫編號 + "]位置不可為空");
                            return;
                        }
                        if ((double)p.數量 <= 0)
                        {
                            findit = true;
                            MaterialMessageBox.ShowError("棧板[" + p.入庫編號 + "]數量不可為0");
                            return;
                        }
                        if (MyStaticValues.支援後退式 == true)
                        {
                            if (紀錄位置.ContainsKey(p.位置)) //這裡的pallet.位置是儲架  
                            { }
                            else
                            {
                                var loc = db.Locs.Where(s => s.儲架.Equals(p.位置)).FirstOrDefault();
                                if (loc.儲架深度 > 1)
                                {
                                    var a = (int)loc.儲架已用 + 1;
                                    if (a > loc.儲架深度)
                                    {
                                        MaterialMessageBox.ShowError(p.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                                        return;
                                    }
                                    紀錄位置.Add(p.位置, loc);
                                }
                            }
                        }
                    }
                }
                findit = false;
                DateTime 入庫日期 = DateTime.Now;
                foreach (var p in MaterialPallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN);
                        p.入庫日期 = 入庫日期;
                        findit = true;
                    }
                }

                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可直接入庫的棧板,棧板狀態須為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "]");
                    return;
                }

                foreach (var p in MaterialPallets)
                {
                    p.執行入庫人員 = MyLogin.LoginUserName;
                }

                String message = UC_00入庫單狀態SplitMain.入庫單入庫(CurrentList, MaterialPallets, db);

                UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接入庫!");
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, CurrentMaterial.序號);

                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }

        private void gridCellPalletSendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            try
            {
                var tag入庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedPallet = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.入庫編號.Equals(tag入庫編號)).FirstOrDefault();
                if (SelectedPallet == null || SelectedPallet.入庫編號 == null )
                {
                    
                    MaterialMessageBox.ShowError("欲派送PDA的棧板[" + tag入庫編號 + "]已不存在");
                    return;
                }


                String 舊單號 = SelectedPallet.單號;
                String 入庫編號 = SelectedPallet.入庫編號;

                if (String.IsNullOrEmpty(舊單號) || String.IsNullOrEmpty(入庫編號))
                {
                    MaterialMessageBox.ShowError("尚未選擇欲派送PDA的棧板");
                    return;
                }
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此棧板[" + SelectedPallet.入庫編號 + "]至PDA?" },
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

               
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(舊單號)).FirstOrDefault();
                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(舊單號)).ToList();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.入庫編號.Equals(入庫編號)).FirstOrDefault();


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

                if (MyStaticValues.支援後退式 == true && String.IsNullOrEmpty(pallet.位置) == false)
                {
                    var loc = db.Locs.Where(s => s.儲架.Equals(pallet.位置)).FirstOrDefault();
                    if (loc.儲架深度 > 1)
                    {
                        var a = (int)loc.儲架已用 + 1;
                        if (a > loc.儲架深度)
                        {
                            MaterialMessageBox.ShowError(pallet.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                            return;
                        }
                    }
                }
                DateTime 派送日期 = DateTime.Now;

                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                pallet.派送日期 = 派送日期;

                CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);

                UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);

                db.SaveChanges();
                //更新清單(舊單號);
                //更新物料by切換工單(pallet.單號);
                //更新棧板by切換物料(pallet.單號, pallet.序號);

                更新物料棧板資料();

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }

        private void gridCellPalletCancelStockInCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag入庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedPallet = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.入庫編號.Equals(tag入庫編號)).FirstOrDefault();
                if (SelectedPallet == null || SelectedPallet.入庫編號 == null)
                {

                    MaterialMessageBox.ShowError("欲取消入庫的棧板[" + tag入庫編號 + "]已不存在");
                    return;
                }


                String 舊單號 = SelectedPallet.單號;
                String 入庫編號 = SelectedPallet.入庫編號;



                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此棧板[" + SelectedPallet.入庫編號 + "]的入庫?此棧板將返回未處理狀態." },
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

                

                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();

                Boolean 已出庫 = false;
                if (db.StockOutListPallets.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                    已出庫 =true;

                if (db.StockOutListPalletHistories.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                    已出庫 = true;

                var mat = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();  

                //數量不對 已有出庫者 
                if (mat.數量 != SelectedPallet.數量)
                {
                    已出庫 = true;
                }

                if (已出庫)
                {
                    MaterialMessageBox.ShowError("此棧板已有出庫或出庫中!不可取消入庫!");
                    return;
                }

                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.入庫編號.Equals(SelectedPallet.入庫編號)).FirstOrDefault();
 
 
                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                pallet.入庫日期 = null; 
                pallet.執行入庫人員 = "";
                     
                if (db.Materials.Where(s=>s.入庫編號.Equals(入庫編號)).Any())
                {
                    Material material = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                    db.Materials.Remove(material); 
                }

                
                UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(pallet.入庫編號 + " 已取消入庫!");
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(pallet.單號, pallet.序號);

                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void gridCellPalletDirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag入庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedPallet = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.入庫編號.Equals(tag入庫編號)).FirstOrDefault();
                if (SelectedPallet == null || SelectedPallet.入庫編號 == null)
                {
                    
                    MaterialMessageBox.ShowError("欲直接入庫的棧板[" + tag入庫編號 + "]已不存在");
                    return;
                }
                

                String 舊單號 = SelectedPallet.單號;
                String 入庫編號 = SelectedPallet.入庫編號;



                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接入庫此棧板[" + SelectedPallet.入庫編號 + "]?" },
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

              
                StockInList CurrentList = db.StockInLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
                List<StockInListPallet> CurrentPallets = db.StockInListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.入庫編號.Equals(SelectedPallet.入庫編號)).FirstOrDefault();

                if (String.IsNullOrEmpty(pallet.位置))
                {
                    MaterialMessageBox.ShowError("棧板的儲位為空!不可直接入庫!");
                    return;
                }


                if (MyStaticValues.支援後退式 == true && String.IsNullOrEmpty(pallet.位置) == false)
                {
                    var loc = db.Locs.Where(s => s.儲架.Equals(pallet.位置)).FirstOrDefault();
                    if (loc.儲架深度 > 1)
                    {
                        var a = (int)loc.儲架已用 + 1;
                        if (a > loc.儲架深度)
                        {
                            MaterialMessageBox.ShowError(pallet.位置 + "超過儲架深度為[" + loc.儲架深度 + "]");
                            return;
                        }
                    }
                }

                if ((double)(pallet.數量) <= 0)
                {
                    MaterialMessageBox.ShowError("棧板的數量不可為0");
                    return;
                }
                DateTime 入庫日期 = DateTime.Now;

                if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN);
                    pallet.入庫日期 = 入庫日期;
                    pallet.執行入庫人員 = MyLogin.LoginUserName;
                }
                else
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "],才可直接入庫!");
                    return;
                }


                String message = UC_00入庫單狀態SplitMain.入庫單入庫(CurrentList, CurrentPallets, db);
                UC_00入庫單狀態SplitMain.調整訂單狀態(CurrentPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接入庫!");
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(pallet.單號, pallet.序號);

                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void gridMaterialChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedMaterial is null))
            {
                String 單號 = SelectedMaterial.單號;
                int 序號 = SelectedMaterial.序號;
                更新棧板by切換物料(單號, 序號);
            }

        }

        private void 更新物料棧板資料()
        {
            try { 

                StockInListMaterial tmpMaterial = null;
                StockInListPallet tmpPallet = null;

                if (SelectedMaterial != null && String.IsNullOrEmpty(SelectedMaterial.單號) == false)
                {
                    單號 = SelectedMaterial.單號;
                    tmpMaterial = SelectedMaterial;
                }

                if (SelectedPallet != null && String.IsNullOrEmpty(SelectedPallet.單號) == false)
                {
                    tmpPallet = SelectedPallet;
                }


                List<StockInListMaterial> mlists;
                List<StockInListPallet> plists;

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                mlists = db.StockInListMaterials.Where(s => s.單號.Equals(單號)).ToList();

                if (tmpMaterial != null)
                {
                    plists = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == tmpMaterial.序號).ToList();
                } else
                {
                    plists = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
                }

                stockInListMaterialViewSource.Source = mlists;
                stockInListPalletViewSource.Source = plists;

                /*if (db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                    stockOutListPalletViewSource.Source = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
                else
                    stockOutListPalletViewSource.Source = null;
                */

                if (tmpMaterial != null)
                {
                    SelectedMaterial = mlists.Where(s => s.單號.Equals(單號) && s.序號 == tmpMaterial.序號).FirstOrDefault();
                }

                if (tmpPallet != null && plists != null)
                {
                    SelectedPallet = plists.Where(s => s.單號.Equals(單號) && s.序號 == tmpPallet.序號 && s.次序號 == tmpPallet.次序號).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void 更新物料by切換工單(String 單號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //stockInListViewSource.Source = db.StockInListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            stockInListMaterialViewSource.Source = db.StockInListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            if (db.StockInListMaterials.Where(s => s.單號.Equals(單號)).Any())
            {
                gridMaterial.SelectedIndex = 0; 
            }
            if (db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
            {
                gridPallet.SelectedIndex = 0; 
                stockInListPalletViewSource.Source = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            }
            else
                stockInListPalletViewSource.Source = null;
        }

         
        
    }
}
