using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data.Entity;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using System.Windows.Media.Media3D;
using System.Collections;
using System.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Contexts;
using System.Collections.ObjectModel;
using System.Windows.Automation.Peers;
using System.Diagnostics;

using Telerik.Windows.Controls;
using System.Runtime.InteropServices;
using BespokeFusion;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;
using System.Collections.Specialized;

using System.IO;
using VisualStudioDocking.UserControls.儲位管理;
using System.Data;

//using VisualStudioDocking.RoutedEventEx;
//using VisualStudioDocking.ICommandEx;

namespace VisualStudioDocking.UserControls.建立入庫單
{
    /// <summary>
    /// UC_建立入庫單.xaml 的互動邏輯
    /// </summary>
    /// 


    public partial class UC_00建立入庫單 : UserControl, INotifyPropertyChanged
    {

        public ObservableCollection<string> Names { get; } =
           new ObservableCollection<string>
           {
                "Apple",
                "Banana",
                "Orange",
                "Grape",
                "Pineapple",
                "Watermelon",
                "Mango"
           };

        CollectionViewSource materialinfoViewSource;
        CollectionViewSource customerViewSource;
        CollectionViewSource employeeViewSource;
        CollectionViewSource vendorViewSource;

        StockInList stkInList = new StockInList();
        public StockInList StockInList
        {
            get
            {
                return stkInList;
            }
            set
            {
                stkInList = value;
                NotifyPropertyChanged();
            }
        }
        public ObservableCollection<StockInListMaterial> StockInListMaterialData { get; }
       = new ObservableCollection<StockInListMaterial>();


        //所有material下的所有pallet皆放於此


        public ObservableCollection<StockInListPallet> StockInListPalletData { get; set; }
       = new ObservableCollection<StockInListPallet>();

        //真正呈現在view 
        //切換所選物料(index) 
        //  public ObservableCollection<StockInListPallet> StockInListMaterialPalletData { get; }
        //= new ObservableCollection<StockInListPallet>();


        #region materials

        //public ObservableCollection<StockInListMaterial> Materials { get; set; } = new ObservableCollection<StockInListMaterial>();
        //public ObservableCollection<StockInListPallet> Palletss { get; set; } = new ObservableCollection<StockInListPallet>();

        #endregion


        //CollectionViewSource stockInListPalletViewSource;
        //CollectionViewSource stockInListMaterialViewSource;

        //CollectionViewSource stockInListViewSource; 
        //String 單號 = "";

        #region Selected 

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
        #endregion Selected 

        public CloseButtonCommand CloseButtonCommand { get; set; }
        MainWindowViewModel windowviewmodel;
        PaneViewModel pane;
        模式 mode = 模式.創建;
        enum 模式
        {
            創建 = 1,
            更改 = 2
        }
        public UC_00建立入庫單(String 單號)
        {
            this.DataContext = this;
            InitializeComponent();

            StockInList.單號 = 單號;
            btnAddList.Content = "更新入庫單";
            mode = 模式.更改;
            //this.windowviewmodel = pane.WindowViewModel;
            CloseButtonCommand = new CloseButtonCommand(this);
            StockInListPalletData.CollectionChanged += OnCollectionChanged;

            LoadingData();

        }

        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            //重新計算Material.總數量 - A 
            //刪除增加才會重新計算material.總數量 
            /*
            foreach (var m in StockInListMaterialData)
            {
                String 單號 = m.單號;
                int 序號 = m.序號;
                m.總數量 = StockInListPalletData.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Sum(s => s.數量);
            } */
        }

        public UC_00建立入庫單(PaneViewModel pane)
        {

            InitializeComponent();
            this.pane = pane;
            mode = 模式.創建;
            this.windowviewmodel = pane.WindowViewModel;
            LoadingData();

        }
        public UC_00建立入庫單()
        {
            InitializeComponent();
            mode = 模式.創建;
            LoadingData();
        }
        public void OnExecute()
        {
            windowviewmodel.RemovePane(pane);
            //MessageBox.Show("Button is clicked");
        }




        // Sets up the form so that user can enter data. Data is later  
        // saved when user clicks Commit.  



        static int count = 0;
        private void LoadingData()
        {
            try
            {
                if (MyStaticValues.入庫單顯示客戶編號 == false)
                {
                    lbl客戶名稱.Visibility = Visibility.Collapsed;
                    lbl客戶編號.Visibility = Visibility.Collapsed;
                    cbo客戶名.Visibility = Visibility.Collapsed;
                    cbo客戶編號.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lbl客戶名稱.Visibility = Visibility.Visible;
                    lbl客戶編號.Visibility = Visibility.Visible;
                    cbo客戶名.Visibility = Visibility.Visible;
                    cbo客戶編號.Visibility = Visibility.Visible;
                }
                DataContext = this;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //stockInListMaterialViewSource = ((CollectionViewSource)(FindResource("stockInListMaterialViewSource")));
                customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));
                employeeViewSource = ((CollectionViewSource)(FindResource("employeeViewSource")));
                vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource")));
                materialinfoViewSource = ((CollectionViewSource)(FindResource("materialinfoViewSource")));

                db.StockInListMaterials.Load();
                db.StockInListPallets.Load();
                db.Customers.Load();
                db.Employees.Load();
                db.Vendors.Load();

                customerViewSource.Source =  db.Customers.Local;

                //cbo客戶名.ItemsSource = db.Customers.Local;
                employeeViewSource.Source = db.Employees.Local;
                vendorViewSource.Source = db.Vendors.Local;

                if (String.IsNullOrEmpty(StockInList.單號))
                {



                    //lbl創建人員.Text = MyLogin.LoginUserName;


                    //StockInList a = new StockInList();
                    //a.單號 = 單號;
                    //a.備註 = "";
                    //a.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
                    //a.創建人員 = ""; // MyLogin.LoginUserName;
                    //a.客戶名稱 = "";
                    //a.客戶編號 = "";



                    //StockInList.單號 = 單號;
                    StockInList.備註 = "";
                    StockInList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
                    StockInList.創建人員 = MyLogin.LoginUserName;
                    StockInList.客戶名稱 = "";
                    StockInList.客戶編號 = "";
                    StockInList.管制碼 = "";
                    StockInList.供應商名稱 = "";
                    StockInList.供應商編號 = "";
                    StockInList.批號 = "";

                    cbo供應商編號.SelectedIndex = -1;
                    cbo供應商名稱.SelectedIndex = -1;
                    cbo客戶編號.SelectedIndex = -1;
                    cbo客戶名.SelectedIndex = -1;
                    //StockInList = a;


                    //db.StockInLists.Add(StockInList);

                    StockInListMaterial m = new StockInListMaterial();
                    m.單號 = StockInList.單號;
                    m.序號 = 1;
                    StockInListMaterialData.Clear();
                    StockInListMaterialData.Add(m);
                    StockInListPalletData.Clear();
                    ////StockInListMaterialPalletData.Clear();



                    //db.StockInListMaterials.Add(m);

                    //StockInListPallet p = new StockInListPallet();
                    //p.單號 = 單號;
                    //p.序號 = 1;
                    //p.次序號 = 1;
                    //p.入庫編號 = 單號 + "_" + p.次序號.ToString("000"); 

                    //StockInListPalletData.Add(p); 
                    //db.StockInListPallets.Add(p); 

                    //db.SaveChanges();

                    db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    //StockInList = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();

                    db.MaterialInfoes.Load();
                    //db.StockInListMaterials.Load(); 
                    //stockInListMaterialViewSource.Source = db.StockInListMaterials.Local.Where(s => s.單號.Equals(單號)).ToList(); 
                    //stockInListMaterialViewSource.View.Refresh();
                    //stockInListPalletViewSource.View.Refresh();
                    materialinfoViewSource.Source = db.MaterialInfoes.Local;

                    NotifyUpdate();
                }
                else
                {

                    StockInList = db.StockInLists.Where(s => s.單號.Equals(StockInList.單號)).FirstOrDefault();

                    //stockInListMaterialViewSource.Source = db.StockInListMaterials.Local.Where(s => s.單號.Equals(單號));
                    //stockInListPalletViewSource.Source = db.StockInListPallets.Local.Where(s => s.單號.Equals(單號));

                    List<StockInListMaterial> tmp1 = db.StockInListMaterials.Local.Where(s1 => s1.單號.Equals(StockInList.單號)).ToList();
                    StockInListMaterialData.Clear();
                    foreach (StockInListMaterial t in tmp1)
                    {
                        StockInListMaterialData.Add(t);
                    }

                    List<StockInListPallet> tmp = db.StockInListPallets.Local.Where(s1 => s1.單號.Equals(StockInList.單號)).ToList();
                    StockInListPalletData.Clear();
                    foreach (StockInListPallet t in tmp)
                    {
                        if (t.Str數量 == null)
                            t.Str數量 = t.數量.ToString();
                        StockInListPalletData.Add(t);
                    }

                    /*
                    StockInListMaterialPalletData.Clear();
                    if (StockInListPalletData.Where(s => s.序號 == 1).Any())
                    {
                        foreach (StockInListPallet p in StockInListPalletData.Where(s => s.序號 == 1))
                            StockInListMaterialPalletData.Add(p);
                    } */

                }

                gridPallet.ItemsSource = StockInListPalletData.Where(s => s.序號 == 1).ToList();
                gridMaterial.ItemsSource = StockInListMaterialData;

                //if (gridMaterial.Items.Count > 0) 
                {
                    //gridMaterial.SelectedIndex =1 ;
                }

                /*
                FilterViewModelCustomerNo vmNo = new FilterViewModelCustomerNo();
                FilterViewModelCustomerName vmName = new FilterViewModelCustomerName();
                cbo客戶編號.DataContext = vmNo;
                cbo客戶名.DataContext = vmName;  
                */


                //cbo客戶編號.ItemsSource = db.Customers.ToList(); 
                // this.lbl執行人員.Content = MyLogin.LoginUserName; 

                count++;

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void OnlyActiveItems(object sender, FilterEventArgs e)
        {
            e.Accepted = false;


            var item = e.Item as StockInListPallet;
            if (item != null && SelectedMaterial != null)
            {
                if (item.序號 == SelectedMaterial.序號) e.Accepted = true;
            }

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.Closed += MyWindow_Closed;

        }

        private void MyWindow_Closed(object sender, EventArgs e)
        {
            //EF.Rtrn單號序號(單號種類.STKIN, 單號);
            //throw new NotImplementedException();
        }



        private void ShowOnlySameMaterialFilter(object sender, FilterEventArgs e)
        {
            StockInListMaterial product = e.Item as StockInListMaterial;
            if (product != null && !String.IsNullOrEmpty(StockInList.單號))
            {
                // Filter out products with price 25 or above
                if (product.單號 == StockInList.單號)
                {
                    e.Accepted = true;
                }
                else
                {
                    e.Accepted = false;
                }
            }
            else
                e.Accepted = false;
        }
        private void ShowOnlySameListFilter(object sender, FilterEventArgs e)
        {
            StockInList product = e.Item as StockInList;
            if (product != null && !String.IsNullOrEmpty(StockInList.單號))
            {
                // Filter out products with price 25 or above
                if (product.單號 == StockInList.單號)
                {
                    e.Accepted = true;
                }
                else
                {
                    e.Accepted = false;
                }
            }
            else
                e.Accepted = false;
        }

        private void NotifyUpdate()
        {

            var listingPeer = DataGridAutomationPeer.FromElement(gridMaterial);
            if (listingPeer == null)
                listingPeer = UIElementAutomationPeer.CreatePeerForElement(gridMaterial);

            listingPeer.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);

        }

        private void updateMaterial(object sender, RoutedEventArgs e)
        {
            if (SelectedMaterial == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲更新的物料");
                return;
            }

            if (String.IsNullOrEmpty(StockInList.單號))
            {
                MaterialMessageBox.ShowError("請先載入入庫單單號");
                return;
            }

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            SelectedMaterial.單號 = StockInList.單號;

            UC_00建立入庫單_物料 u = new UC_00建立入庫單_物料(SelectedMaterial, StockInListMaterialData);
            int 序號 = SelectedMaterial.序號;
            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "填寫入庫物料細項",
                Content = u,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            //StockInListMaterialData.Remove(SelectedMaterial);

            //StockInListMaterial mat = u.GetMaterial();
            //StockInListMaterialData.Add(mat);
            //StockInListMaterialData.OrderBy(s => s.序號); 
            bool result = (bool)window.ShowDialog();
            if (result == true)
            {

                UpdatePalletData(SelectedMaterial);


                object item = gridMaterial.Items[序號 - 1]; // = Product X
                gridMaterial.SelectedItem = item;

                切換所選物料(序號);
            }

        }

        private void UpdatePalletData(StockInListMaterial Material)
        {
            try
            {
                int 總板數 = (int)Material.總板數;
                double 總數量 = (double)Material.總數量;
                double 平均數量 = 0;
                double 餘數 = 0;

                if (Material.預設單板數量 != null)
                {
                    平均數量 = (double)Material.預設單板數量;
                    餘數 = 總數量 - (平均數量 * 總板數);
                }


                List<StockInListPallet> toRemoved = StockInListPalletData.Where(s => s.單號.Equals(StockInList.單號) && s.序號 == Material.序號).ToList();
                foreach (var a in toRemoved) StockInListPalletData.Remove(a);
                int 次序號 = 0;

                int 流水號 = getGetNext入庫編號fromPallets(StockInListPalletData);  //StockInList.流水號 == null ? 0 : (int)StockInList.流水號;

                TaiJinnEntities _db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                String _單位 = _db.MaterialInfoes.Where(s => s.物料編號.Equals(Material.物料編號)).FirstOrDefault().單位;
                for (int i = 0; i < 總板數; i++)
                {
                    StockInListPallet p = new StockInListPallet();
                    p.序號 = Material.序號;
                    p.次序號 = ++次序號;
                    p.單號 = StockInList.單號;

                    p.入庫編號 = StockInList.單號 + "_" + 流水號.ToString("00"); 流水號++;

                    p.物料編號 = Material.物料編號;
                    p.物料品名 = Material.物料品名;
                    if (Material.預設單板數量 != null)
                        p.數量 = (double)Material.預設單板數量;// 平均數量;

                    p.Str數量 = p.數量.ToString();
                    //if (Material.預設單板數量 != null && i == tmp - 1 && 餘數 > 0)
                    //{
                    //    p.數量 = 餘數;
                    //}
                    p.客戶編號 = StockInList.客戶編號;
                    p.客戶名稱 = StockInList.客戶名稱;
                    p.供應商編號 = Material.供應商編號;
                    p.供應商名稱 = Material.供應商名稱;
                    p.位置 = Material.預設儲位位置;
                    p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                    p.批號 = Material.批號;
                    p.單位 = _單位;
                    StockInListPalletData.Add(p);
                }

                StockInList.流水號 = 流水號;

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }
        private void deleteMaterial(object sender, RoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (SelectedMaterial == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲刪除的物料");
                return;
            }
            else if (gridMaterial.Items.Count == 0)
            {
                MaterialMessageBox.ShowError("至少需一項物料");
                return;
            }


            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定刪除此物料[" + SelectedMaterial.物料編號 + ":" + SelectedMaterial.物料品名 + "]?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },
            };

            msg.Show();
            MessageBoxResult results = msg.Result;

            if (results == MessageBoxResult.OK)
            {

                //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                foreach (var item in StockInListPalletData.Where(item => item.單號.Equals(SelectedMaterial.單號) && item.序號 == SelectedMaterial.序號).ToList())
                {

                    StockInListPalletData.Remove(item);

                }
                StockInListMaterialData.Remove(SelectedMaterial);
                int 序號j = 0;
                foreach (StockInListMaterial m in StockInListMaterialData)
                {

                    String _單號 = m.單號;
                    int 舊序號 = m.序號;
                    int 新序號 = ++序號j;
                    m.序號 = 新序號;

                    (from o in StockInListPalletData where o.序號 == 舊序號 select o)
                    .ToList()
                    .ForEach(
                        s => s.序號 = 新序號);

                }

                if (StockInListMaterialData.Count <= 0)
                {
                    StockInListMaterial mat = new StockInListMaterial();
                    mat.單號 = StockInList.單號;
                    mat.序號 = 1;
                    StockInListMaterialData.Clear();
                    StockInListPalletData.Clear();
                    StockInListMaterialData.Add(mat);
                    切換所選物料(mat.序號);
                }
            }
        }


        private void deletePallet(object sender, RoutedEventArgs e)
        {


            {

                String 單號 = SelectedPallet.單號;
                String 入庫編號 = SelectedPallet.入庫編號;
                int 序號 = SelectedPallet.序號;
                int 次序號 = SelectedPallet.次序號;

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


                var i = StockInListPalletData.Where(item => item.單號.Equals(單號) && item.序號 == 序號 && item.次序號 == 次序號).FirstOrDefault();
                if (i != null)
                {
                    StockInListPalletData.Remove(i);
                }


                重新計算總數量();


                //計算總板數
                var m = StockInListMaterialData.Where(item => item.單號.Equals(單號) && item.序號 == 序號).FirstOrDefault();
                m.總板數 -= 1;

                次序號 = 1;
                //重排次序號 和入庫編號  
                foreach (StockInListPallet p in StockInListPalletData.Where(item => item.單號.Equals(單號) && item.序號 == 序號).ToList())
                {
                    string _單號 = p.單號;
                    int _序號 = p.序號;
                    p.次序號 = 次序號;
                    //p.入庫編號 = StockInList.單號 + "_" + _序號.ToString("00") + "_" + 次序號.ToString("00");

                    次序號++;
                }

                切換所選物料(序號);
            }

        }

        private void 重新計算總數量()
        {
            String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
            String 單號 = SelectedPallet.單號;

            if (單號 == null) return;
            int 序號 = SelectedPallet.序號;
            int 次序號 = SelectedPallet.次序號;
            var m = StockInListMaterialData.Where(item => item.單號.Equals(單號) && item.序號 == 序號).FirstOrDefault();
            //重新計算Material.總數量 - B 
            m.總數量 = StockInListPalletData.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && !s.狀態.Equals(已取消)).Sum(s => s.數量);

        }
        private void Cmb_KeyUp(object sender, KeyEventArgs e)
        {
            /*
            if (sender is ComboBox)
            {
                if (((ComboBox)sender).Name.Equals("cbo客戶名"))
                {

                    //cbo客戶名.SelectionChanged -= cbo客戶名_SelectionChanged;

                    CollectionView itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView(cbo客戶名.ItemsSource);

                    itemsViewOriginal.Filter = ((o) =>
                    {
                        return true;
                    });
                    itemsViewOriginal.Refresh();

                    itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView(cbo客戶名.ItemsSource);

                    itemsViewOriginal.Filter = ((o) =>
                    {
                        if (String.IsNullOrEmpty(cbo客戶名.Text)) return true;
                        else
                        {
                            if (((Customer)o).客戶名.Contains(cbo客戶名.Text)) return true;
                            else return false;
                        }
                    });


                    itemsViewOriginal.Refresh();

                    //cbo客戶名.SelectionChanged += cbo客戶名_SelectionChanged;

                }
            }*/
        }
        /*
        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (cbo客戶編號.SelectedValue == null) return; 
            //String no = cbo客戶編號.SelectedValue.ToString();
            //if (String.IsNullOrEmpty(no)) return;
            //var v = db.Customers.Where(s => s.客戶編號.Equals(no)).FirstOrDefault();
            //cbo客戶名.SelectedValue = v.客戶名;
        }

        private void cbo客戶名_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (cbo客戶名.SelectedValue == null) return;
            //String no =((Customer) cbo客戶名.SelectedValue).客戶名.ToString();
            //if (String.IsNullOrEmpty(no)) return;
            //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //var v = db.Customers.Where(s => s.客戶名.Equals(no)).FirstOrDefault();
            //cbo客戶編號.SelectedValue = v.客戶編號;
        } */

        private void gridMaterial_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            e.Cancel = true;
        }


        private void addMaterial(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(StockInList.單號))
            {
                MaterialMessageBox.ShowError("請先載入入庫單單號");
                return;
            }


            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            //int len =   db.StockInListMaterials.Local.Count();

            int count = StockInListMaterialData.Count; //db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.序號 > 0 && !String.IsNullOrEmpty(s.物料編號)).Count();

            if (count == 1 && String.IsNullOrEmpty(StockInListMaterialData.FirstOrDefault().物料編號))
            {
                MaterialMessageBox.ShowError("第一項物料編號尚未編輯, 請先編輯第一項物料編號");
                return;
            }

            int 序號 = count + 1;
            SelectedMaterial.單號 = StockInList.單號;
            StockInListMaterial mat = new StockInListMaterial();
            mat.單號 = StockInList.單號;
            mat.序號 = 序號;
            mat.供應商編號 = StockInList.供應商編號;
            mat.供應商名稱 = StockInList.供應商名稱;
            mat.批號 = StockInList.批號;

            UC_00建立入庫單_物料 u = new UC_00建立入庫單_物料(mat, StockInListMaterialData);

            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "填寫入庫物料細項",
                Content = u,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
            };

            mat = u.GetMaterial();

            StockInListMaterialData.Add(mat);
            StockInListMaterialData.OrderBy(s => s.序號);

            bool result = (bool)window.ShowDialog();
            if (result == true)
            {

                // db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                //    db.StockInListMaterials.Load();
                //stockInListMaterialViewSource.Source = db.StockInListMaterials.Local.Where(s => s.單號.Equals(單號));
                //stockInListMaterialViewSource.View.Refresh();

                String str單位 = db.MaterialInfoes.Where(s => s.物料編號.Equals(mat.物料編號)).FirstOrDefault().單位;


                if (mat.總板數 != null)
                {
                    int 流水號 = getGetNext入庫編號fromPallets(StockInListPalletData);  //StockInList.流水號 == null ? 0 : (int)(StockInList.流水號);



                    //StockInListMaterialPalletData.Clear(); 
                    for (int i = 0; i < mat.總板數; i++)
                    {


                        StockInListPallet pallet = new StockInListPallet()
                        {
                            單號 = mat.單號,
                            位置 = mat.預設儲位位置,
                            序號 = mat.序號,
                            次序號 = i + 1,
                            入庫編號 = mat.單號 + "_" + 流水號.ToString("00"),

                            物料編號 = mat.物料編號,
                            物料品名 = mat.物料品名,
                            狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL),
                            客戶編號 = StockInList.客戶編號,
                            客戶名稱 = StockInList.客戶名稱,
                            供應商編號 = SelectedMaterial.供應商編號,
                            供應商名稱 = SelectedMaterial.供應商名稱,
                            數量 = mat.預設單板數量,
                            Str數量 = mat.預設單板數量.ToString(),
                            批號 = mat.批號,
                            單位 = str單位,

                        }; //
                        流水號++;
                        StockInListPalletData.Add(pallet);

                        //   StockInListMaterialPalletData.Add(pallet); 
                    }

                    StockInList.流水號 = 流水號;
                }
                object item = gridMaterial.Items[序號 - 1]; // = Product X
                gridMaterial.SelectedItem = item;
            }
        }

        private int getGetNext入庫編號fromPallets(IList<StockInListPallet> pallets = null)
        {

            int max = 0;
            if (pallets != null)
            {
                foreach (var p in pallets)
                {
                    string 編號 = p.入庫編號.Substring(11, 2);
                    int b = int.Parse(編號);
                    max = Math.Max(max, b);
                }
            }

            return max + 1;

        }

        private void test()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


            var duplicates = db.StockInListPallets
                    .GroupBy(i => i.入庫編號)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key);

            foreach (var d in duplicates)
            {
                String 入庫編號 = (String)d;
                // String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                // var p = StockInListPalletData.Where(s => s.入庫編號.Equals(入庫編號) && s.狀態 == 未處理).First();

            }

        }
        private void AddListCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            //test(); return; 

            try
            {

                if (StockInListMaterialData.Count == 0)
                {
                    MaterialMessageBox.ShowError("至少輸入一項物料編號");
                    return;
                }

                //if (String.IsNullOrEmpty(StockInListMaterialData.First().物料編號))
                //{
                //    MaterialMessageBox.ShowError("至少輸入一項物料編號");
                //    return;
                //}
                if (String.IsNullOrEmpty(StockInList.單號))
                {
                    MaterialMessageBox.ShowError("尚未輸入單號");
                    return;
                }

                if (MyStaticValues.入庫單必填客戶編號)
                {
                    if (String.IsNullOrEmpty(StockInList.客戶名稱))
                    {
                        MaterialMessageBox.ShowError("尚未輸入客戶名稱");
                        return;
                    }
                    if (String.IsNullOrEmpty(StockInList.客戶編號))
                    {
                        MaterialMessageBox.ShowError("尚未輸入客戶編號");
                        return;
                    }
                }

                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL); 
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                foreach (var p in StockInListPalletData)
                {
                    if (p.狀態.Equals(未處理))
                    {
                        if (db.Materials.Where(s => s.位置.Equals(p.位置) && s.數量 > 0).Any())
                        {
                            MaterialMessageBox.ShowError("此儲位[" + p.位置 + "]已有物料!");
                            return;
                        }
                    }
                    
                }

                StockInList.LockKey = false;
                StockInList.LockTime = DateTime.Now;

                foreach (var m in StockInListMaterialData)
                {
                    if (String.IsNullOrEmpty(m.物料編號))
                    {
                        MaterialMessageBox.ShowError("有物料為空!");
                        return;
                    }
                }


                if (String.IsNullOrEmpty(StockInList.客戶名稱) == false || String.IsNullOrEmpty(StockInList.客戶編號) == false)
                {
                    if (!db.Customers.Where(s => s.客戶名.Equals(StockInList.客戶名稱) && s.客戶編號.Equals(StockInList.客戶編號)).Any())
                    {
                        MaterialMessageBox.ShowError("此客戶編號[" + StockInList.客戶編號 + "]和客戶名稱[" + StockInList.客戶名稱 + "]不存在");
                        return;
                    }
                }

                //檢查物料總數一致 
                while (true)
                {
                    IEnumerable<String> duplicates = StockInListPalletData
                                .GroupBy(i => i.入庫編號)
                                .Where(g => g.Count() > 1)
                                .Select(g => g.Key);

                    if (duplicates.Any() == false) { break; }
                    int 流水號 = getGetNext入庫編號fromPallets(StockInListPalletData); //  StockInList.流水號 == null ? 0 : (int)(StockInList.流水號);

                    foreach (var d in duplicates)
                    {
                        String 入庫編號 = (String)d;
                         
                        var p = StockInListPalletData.Where(s => s.入庫編號.Equals(入庫編號) && s.狀態 == 未處理).First();


                        p.入庫編號 = p.單號 + "_" + 流水號.ToString("00"); 流水號++;
                    }
                    StockInList.流水號 = 流水號;
                }

                Dictionary<String, String> 檢查儲位 = new Dictionary<String, String>();

                foreach (var p in StockInListPalletData)
                {

                    if (String.IsNullOrEmpty(p.客戶編號)) p.客戶編號 = StockInList.客戶編號;
                    if (String.IsNullOrEmpty(p.客戶名稱)) p.客戶名稱 = StockInList.客戶名稱;
                    if (String.IsNullOrEmpty(p.管制碼)) p.管制碼 = StockInList.管制碼;

                    if (p.列印次數 == null) p.列印次數 = 0;


                    if (p.數量 == 0)
                    {
                        MaterialMessageBox.ShowError("此儲位" + p.位置.Trim() + "數量不可為空/0!");
                        return;
                    }

                    if (!String.IsNullOrEmpty(p.位置))
                    {
                        if (db.Locs.Where(s => s.位置.Equals(p.位置.Trim())).Any() == false)
                        {
                            MaterialMessageBox.ShowError("此儲位" + p.位置.Trim() + "位置不存在!");
                            return;
                        }

                        if (檢查儲位.ContainsKey(p.位置) == false)
                            檢查儲位.Add(p.位置, p.位置);
                        else
                        {
                            MaterialMessageBox.ShowError("此儲位" + p.位置.Trim() + "在此單重複!");
                            return;
                        }

                        if (db.StockInListPallets.Where(s=>s.位置.Equals(p.位置) && s.入庫編號.Equals(p.入庫編號) == false).Any())
                        {
                            StockInListPallet pallet = db.StockInListPallets.Where(s => s.位置.Equals(p.位置) && s.入庫編號.Equals(p.入庫編號) == false).FirstOrDefault(); 
                            MaterialMessageBox.ShowError("此儲位" + p.位置.Trim() + "與入庫編號[" + pallet.入庫編號 + "]客戶編號[" + pallet.客戶編號 + "]物料編號[" + pallet.物料編號 + "]位置重複!");
                            return;
                        }
                    }


                    //while (true)
                    //{
                    //    if (db.StockInListPallets.Where(s => s.入庫編號.Equals(p.入庫編號) && !(s.序號 == p.序號 && s.次序號 == p.次序號 && s.物料編號 == p.物料編號)).Any() == false)
                    //    {
                    //        break; 
                    //    }
                    //    else 
                    //        //檢查入庫編號重複//....                 
                    //        //if (db.StockInListPallets.Where(s => s.入庫編號.Equals(p.入庫編號) && !(s.序號 == p.序號 && s.次序號 == p.次序號 && s.物料編號 == p.物料編號)).Any())
                    //    {
                    //        int 流水號 = getGetNext入庫編號fromPallets(StockInListPalletData);

                    //        p.入庫編號 = p.單號 + "_" + 流水號.ToString("00"); 
                    //        StockInList.流水號 = 流水號;
                    //    }
                    //}
                }

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);

                foreach (var t in StockInListMaterialData)
                {
                    decimal material_總數量 = (decimal)t.總數量;
                    decimal pallet_總數量 = (decimal)StockInListPalletData.Where(s => s.序號 == t.序號 && !s.狀態.Equals(已取消)).Sum(s => s.數量);
                    if (material_總數量 != pallet_總數量)
                    {
                        MaterialMessageBox.ShowError("此物料[" + t.物料品名 + "]登記的總數量[" + material_總數量 + "]和棧板加總數量[" + pallet_總數量 + "]不符合!重新輸入棧板數量會自動重新加總");
                        return;
                    }

                    int pallet_總棧板數 = StockInListPalletData.Where(s => s.序號 == t.序號 && !s.狀態.Equals(已取消)).Count();
                    if (pallet_總棧板數 != t.總板數)
                    {
                        MaterialMessageBox.ShowError("此物料[" + t.物料品名 + "]總板數[" + t.總板數 + "]和總棧板數量[" + pallet_總棧板數 + "]不符合! ");
                        return;
                    }

                    if (!String.IsNullOrEmpty(t.供應商編號) || !String.IsNullOrEmpty(t.供應商名稱))
                    {
                        if (!db.Vendors.Where(s => s.供應商編號.Equals(t.供應商編號) && s.供應商名稱.Equals(t.供應商名稱)).Any())
                        {
                            MaterialMessageBox.ShowError("供應商編號[" + t.供應商編號 + "]供應商名稱[" + t.供應商名稱 + "]不存在");
                            return;
                        }
                    }
                }

                UC_00入庫單狀態.調整訂單狀態(StockInListPalletData.ToList(), StockInList);

                if (mode == 模式.創建)
                {

                    db.StockInLists.Add(StockInList);
                    db.StockInListMaterials.AddRange(StockInListMaterialData);
                    db.StockInListPallets.AddRange(StockInListPalletData);
                    db.SaveChanges();

                    MaterialMessageBox.Show("建檔成功!", "通知");

                    StockInList.單號 = "";
                    LoadingData();
                }
                else
                {


                    db.StockInLists.RemoveRange(db.StockInLists.Where(s => s.單號.Equals(StockInList.單號)));
                    db.StockInLists.Add(StockInList);
                    db.StockInListMaterials.RemoveRange(db.StockInListMaterials.Where(s => s.單號.Equals(StockInList.單號)));
                    db.StockInListMaterials.AddRange(StockInListMaterialData);

                    db.StockInListPallets.RemoveRange(db.StockInListPallets.Where(s => s.單號.Equals(StockInList.單號)));
                    db.StockInListPallets.AddRange(StockInListPalletData);

                    db.SaveChanges();

                    var myWindow = Window.GetWindow(this);
                    myWindow.DialogResult = true;

                    MaterialMessageBox.Show("更新成功!", "通知");

                    myWindow.Close();

                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }

        private void CancelListCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            //檢查物料總數一致 
            while (true)
            {

                IEnumerable<String> duplicates = db.StockInListPallets
                            .GroupBy(i => i.入庫編號)
                            .Where(g => g.Count() > 1)
                            .Select(g => g.Key);

                if (duplicates.Any() == false) { break; }
                //  StockInList.流水號 == null ? 0 : (int)(StockInList.流水號);

                foreach (var d in duplicates)
                {
                    db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    String 入庫編號 = (String)d;
                    String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                    Debug.Print(入庫編號 + "\n");

                    StockInListPallet p = db.StockInListPallets.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                    List<StockInListPallet> pallets = db.StockInListPallets.Where(s => s.單號.Equals(p.單號)).ToList();

                    int 流水號 = getGetNext入庫編號fromPallets(pallets);

                    var p2 = pallets.Where(s => s.入庫編號.Equals(入庫編號) && s.狀態 == 未處理).First();

                    p2.入庫編號 = p.單號 + "_" + 流水號.ToString("00"); //流水號++;
                    StockInList l = db.StockInLists.Where(s => s.單號.Equals(p.單號)).FirstOrDefault();
                    l.流水號 = 流水號;
                    db.SaveChanges();
                }

                //var StockInList = db.StockInLists.Where(s=>s.單號.Equals())
                //StockInList.流水號 = 流水號;
            }

            //if (mode == 模式.創建)
            //{
            //    EF.Rtrn單號序號(單號種類.STKIN, StockInList.單號);
            //    if (pane != null && windowviewmodel != null)
            //        windowviewmodel.RemovePane(pane);
            //}
            //else
            //{
            //    var myWindow = Window.GetWindow(this);
            //    myWindow.DialogResult = false;
            //    myWindow.Close();
            //}

        }


        private void btn選擇位置_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPallet is null) return;

            if (String.IsNullOrEmpty(SelectedPallet.物料編號))
            {
                MaterialMessageBox.ShowError("請先選擇物料編號");
                return;
            }
            //((Button)(sender)).Content = "Hello";

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            UC_03選擇_儲位 my選擇儲位 = new UC_03選擇_儲位(SelectedPallet);

            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "填寫入庫物料細項",
                Content = my選擇儲位,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)window.ShowDialog();
            if (result == true)
            {

                切換所選物料(SelectedPallet.序號);
                //  TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //  db.StockInListPallets.Load();
                //  stockInListPalletViewSource.Source = db.StockInListPallets.Local.Where(s => s.單號.Equals(單號) && s.序號 == 序號);
                //  stockInListPalletViewSource.View.Refresh();
            }
        }

        private void gridMaterial_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectedMaterial == null) return;

            if (!String.IsNullOrEmpty(SelectedMaterial.物料編號))
            {
                int 所選序號 = SelectedMaterial.序號;
                切換所選物料(所選序號);
            }
            else
            {
                gridPallet.ItemsSource = null;
            }
        }
        private void 切換所選物料(int 所選序號)
        {
            if (StockInList.單號 == null)
            {
                MaterialMessageBox.ShowError("單號 為null");
                return;
            }
            // List<StockInListPallet> list = StockInListPalletData.Where(s => s.單號.Equals(StockInList.單號) && s.序號.Equals(所選序號)).ToList();
            ////StockInListMaterialPalletData.Clear();
            ////foreach (var l in list)
            ////{
            ////    StockInListMaterialPalletData.Add(l);
            ////}             
            ////gridPallet.ItemsSource = StockInListMaterialPalletData; 
            ///
            if (StockInListPalletData.Where(s => s.單號.Equals(StockInList.單號) && s.序號.Equals(所選序號)).Any())
            {
                gridPallet.ItemsSource = StockInListPalletData.Where(s => s.單號.Equals(StockInList.單號) && s.序號.Equals(所選序號)).ToList();
            }
            else
            {
                gridPallet.ItemsSource = null;
            }

        }

        private void ApplyNoCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            while (true)
            {
                StockInList.單號 = EF.Get單號序號(單號種類.STKIN);
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                if (db.StockInLists.Where(s => s.單號.Equals(StockInList.單號)).Any())
                {
                    continue;
                }
                else
                {
                    //StockInList.單號 = StockInList.單號;
                    break;
                }
            }

        }


        private void DataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (gridPallet.CurrentColumn == null) return;

            var editedTextbox = e.EditingElement as TextBox;

            if (editedTextbox == null) { return; }
            if (editedTextbox.Text == null) return;


            if (gridPallet.CurrentColumn.Header.Equals("位置"))
            {
                if (SelectedPallet != null)
                {
                    String s = editedTextbox.Text;
                    StockInListPalletData.Where(w => w.單號.Equals(SelectedPallet.單號) && w.序號 == SelectedPallet.序號 && w.次序號 == SelectedPallet.次序號).ToList().ForEach(i => i.位置 = s);
                }
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            

            var k = sender as TextBox;
            double s = 0;
            if ( k.Text.Length >0  && double.TryParse(k.Text, out s) == false )
                return;

            if (SelectedPallet == null) return;

            //StockInListPalletData.Where(w => w.單號.Equals(SelectedPallet.單號) && w.序號 == SelectedPallet.序號 && w.次序號 == SelectedPallet.次序號).ToList().ForEach(i => i.數量 = s);

            重新計算總數量();
             
        }

        private void addPallet(object sender, RoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            if (SelectedPallet == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲增加的棧板類型");
                return;
            }



            String 單號 = SelectedPallet.單號;
            int 序號 = SelectedPallet.序號;
            int 次序號 = SelectedPallet.次序號;

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


            var i = StockInListPalletData.Where(item => item.單號.Equals(單號) && item.序號 == 序號 && item.次序號 == 次序號).FirstOrDefault();
            if (i != null)
            {
                StockInListPallet plt = MyClone.Clone(i);
                int max次序號 = StockInListPalletData.Where(item => item.單號.Equals(單號) && item.序號 == 序號).Max(s => s.次序號);

                plt.次序號 = max次序號 + 1;
                plt.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                int 流水號 = getGetNext入庫編號fromPallets(StockInListPalletData);// StockInList.流水號 == null ? 0 : (int)StockInList.流水號;

                plt.入庫編號 = plt.單號 + "_" + 流水號.ToString("00");
                StockInList.流水號 = 流水號;
                StockInListPalletData.Add(plt);
            }


            重新計算總數量();


            //計算總板數
            String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
            var m = StockInListMaterialData.Where(item => item.單號.Equals(單號) && item.序號 == 序號).FirstOrDefault();
            m.總板數 = StockInListPalletData.Where(item => item.單號.Equals(單號) && item.序號 == 序號 && !item.狀態.Equals(已取消)).Count();


            切換所選物料(序號);


        }

        private void btn選擇預設批號_Click(object sender, RoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


            WN_00建立入庫單_物料_選擇預設批號 pickBatchNo = new WN_00建立入庫單_物料_選擇預設批號(StockInList.供應商編號)
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "設定預設批號",

                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)pickBatchNo.ShowDialog();
            if (result == true)
            {
                StockInList.批號 = pickBatchNo.預設批號;
                StockInListMaterialData.ToList().ForEach(c => c.批號 = pickBatchNo.預設批號);
                StockInListPalletData.ToList().ForEach(c => c.批號 = pickBatchNo.預設批號);

            }
        }

        private bool handle供應商名稱 = true;
        private void cbo供應商名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            handle供應商名稱 = !cmb.IsDropDownOpen;
            Handle供應商名稱();            
        }
        private void cbo供應商名稱_DropDownClosed(object sender, EventArgs e)
        {
            if (handle供應商名稱) Handle供應商名稱();
            handle供應商名稱 = true;
        }
        private void Handle供應商名稱()
        {
            if (cbo供應商名稱.SelectedItem == null) return;
            Vendor thevendor = (Vendor)cbo供應商名稱.SelectedItem;
            String text = thevendor.供應商名稱;
            StockInList.供應商名稱 = text;
            StockInListMaterialData.ToList().ForEach(c => c.供應商名稱 = StockInList.供應商名稱);
            StockInListPalletData.ToList().ForEach(c => c.供應商名稱 = StockInList.供應商名稱);
        }


        private bool handle供應商編號 = true;
        private void cbo供應商編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            handle供應商編號 = !cmb.IsDropDownOpen;
            Handle供應商編號();
        }

        private void cbo供應商編號_DropDownClosed(object sender, EventArgs e)
        {
            if (handle供應商編號) Handle供應商編號();
            handle供應商編號 = true;
        }

        private void Handle供應商編號()
        {
            if (cbo供應商編號.SelectedItem == null) return;
            Vendor thevendor =(Vendor) cbo供應商編號.SelectedItem;
            String text = thevendor.供應商編號; 
            StockInList.供應商編號 = text;
            StockInListMaterialData.ToList().ForEach(c => c.供應商編號 = StockInList.供應商編號);
            StockInListPalletData.ToList().ForEach(c => c.供應商編號 = StockInList.供應商編號);
        }

     

       
    }
    class 訂單
    {
        public String 訂單單號 = "";
        public String 客戶編號 = "";
        public String 客戶簡稱 = "";
        public String 型號 = "";
        public String 品名 = "";
        public decimal 數量 = 0;
        public decimal 總數 = 0;
        public String 單位 = "";
        public String 指送客戶名稱 = "";
        public String 規格 = "";
        public String 顏色 = "";
    }


}
