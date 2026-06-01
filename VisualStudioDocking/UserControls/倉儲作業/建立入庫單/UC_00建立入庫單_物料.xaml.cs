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
using System.ComponentModel;
using System.Collections.ObjectModel;
//using VisualStudioDocking.ViewModel;
using Telerik.Windows.Controls;
using VisualStudioDocking.Model;
using System.Data;
using System.Runtime.CompilerServices;
using VisualStudioDocking.FilterModel;
using BespokeFusion;
using LinqKit;
using VisualStudioDocking.ViewModel;
using System.Globalization;
using System.Windows.Media.Media3D;

namespace VisualStudioDocking.UserControls.建立入庫單
{
    /// <summary>
    /// UC_00建立入庫單_物料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立入庫單_物料 : System.Windows.Controls.UserControl
    {
        private StockInListMaterial material = new StockInListMaterial();
        public StockInListMaterial Material
        {
            get
            {
                return material;
            }
            set
            {
                material = value;
                NotifyPropertyChanged();
            }
        }

        public StockInListMaterial GetMaterial()
        {
            return Material; 
        }
        
        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        

        //CollectionViewSource stockInListViewSource;

        //https://stackoverflow.com/questions/26515776/entity-framework-and-observablecollections
        //https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/how-to-specify-the-binding-source?view=netframeworkdesktop-4.8
        //https://social.msdn.microsoft.com/Forums/en-US/8dd49b53-9277-4105-8aa1-694c20a5addd/binding-ef-entities-to-wpf-listbox?forum=adodotnetentityframework 好 
        //https://executecommands.com/crud-operations-in-wpf-efcore-sqlite-net-core/
       
        //CollectionViewSource stockInListMaterialViewSource;
        CollectionViewSource materialinfoViewSource;
        CollectionViewSource vendorViewSource;

        //private ObservableCollection<StockInList> _StockInList;

        ///// <summary>
        ///// ObservableCollection de tous les outage details
        ///// </summary>
        //public ObservableCollection<StockInList> StockInLists
        //{
        //    get
        //    {
        //        return _StockInList;
        //    }
        //    set
        //    {
        //        _StockInList = value;
        //    }
        //}
          
        public UC_00建立入庫單_物料()
        { 
            InitializeComponent(); 
        }


        //新增
        //public UC_00建立入庫單_物料(String 單號, int 序號)
        //{
        //    InitializeComponent();
        //    this.單號 = 單號;
        //    this.序號 = 序號;
        //    this.mode = 1; 
        //    this.Material = mat;

        //    materialinfoViewSource = ((CollectionViewSource)(FindResource("materialinfoViewSource")));
        //    vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource")));
        //    DataContext = this;

        //    //_StockInList = LoadStockInList();
        //    //NewStockInListGrid.DataContext = StockInLists;

        //}
        //修改 

        ObservableCollection<StockInListMaterial> MatData; 
        public UC_00建立入庫單_物料(StockInListMaterial mat, ObservableCollection<StockInListMaterial> matData)
        {
            InitializeComponent();
            //this.單號 = 單號;
            //this.序號 = 序號;

            this.Material = mat;
            this.MatData = matData; 

            materialinfoViewSource = ((CollectionViewSource)(FindResource("materialinfoViewSource")));
            vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource"))); 
            DataContext = this;

            //_StockInList = LoadStockInList();
            //NewStockInListGrid.DataContext = StockInLists;

        }
        //public ObservableCollection<StockInList> LoadStockInList()
        //{
        //if (!String.IsNullOrEmpty(入庫編號))
        //{
        //    _StockInList = context.StockInLists.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
        //} else
        //{
        //    stockInList = context.StockInLists.FirstOrDefault(); 
        //}

        // Charge les données (Load data)
        // context.StockInLists.Load();
        //return StockInLists;//  context.StockInLists.Local;
        //}


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //stockInList = context.StockInLists.FirstOrDefault(); 
            // Load is an extension method on IQueryable,    
            // defined in the System.Data.Entity namespace.   
            // This method enumerates the results of the query,    
            // similar to ToList but without creating a list.   
            // When used with Linq to Entities, this method    
            // creates entity objects and adds them to the context.   
            db.StockInLists.Load();
            // After the data is loaded, call the DbSet<T>.Local property    
            // to use the DbSet<T> as a binding source.   
            //stockInListViewSource.Source = db.StockInLists.Local;
            //stockInListViewSource.Filter += new FilterEventHandler(ShowOnlyBargainsFilter);
            // 請勿在設計階段載入您的資料。
            // if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            // {
            // 	//請在此載入資料並將結果指派給 CollectionViewSource。
            // 	System.Windows.Data.CollectionViewSource myCollectionViewSource = (System.Windows.Data.CollectionViewSource)this.Resources["Resource Key for CollectionViewSource"];
            // 	myCollectionViewSource.Source = your data
            // }

            //if (!String.IsNullOrEmpty(Material.單號) && !(Material.序號 == 0))
            //{
            //    Material = db.StockInListMaterials.Where(s => s.單號.Equals(單號) && s.序號 == 序號).FirstOrDefault();
            //    if (Material == null)
            //    {
            //        Material = new StockInListMaterial();
            //        Material.單號 = 單號;
            //        Material.序號 = 序號;
            //        Material.總板數 = 1; 
            //    }
            //}

            //FilterViewModelVendorNo vmNo = new FilterViewModelVendorNo();
            //FilterViewModelVendorName vmName = new FilterViewModelVendorName();
            //cbo廠商編號.DataContext = vmNo;
            //cbo廠商名.DataContext = vmName;

            

            db.MaterialInfoes.Load();
            db.Vendors.Load();

            var predicate_materialinfo = PredicateBuilder.True<MaterialInfo>();

            foreach(var m in MatData)
            {
                predicate_materialinfo = predicate_materialinfo.And(p => !p.物料編號.Equals(m.物料編號) && p.停用 == false);
            }
 
            materialinfoViewSource.Source = db.MaterialInfoes.Where(predicate_materialinfo).ToList();
            vendorViewSource.Source = db.Vendors.Local;
            cbo物料編號.SelectedIndex = -1;
            cbo供應商編號.SelectedIndex = -1; 

        }
        private void ShowOnlyBargainsFilter(object sender, FilterEventArgs e)
        {
            StockInList product = e.Item as StockInList;
            if (product != null)
            {
                // Filter out products with price 25 or above
                //if (product.入庫編號 == 入庫編號)
                //{
                //    e.Accepted = true;
                //}
                //else
                //{
                //    e.Accepted = false;
                //}
            }
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(Material.物料編號))
                {
                    MaterialMessageBox.ShowError("尚未選擇物料編號");
                    return; 
                }
                if (String.IsNullOrEmpty(Material.物料品名))
                {
                    MaterialMessageBox.ShowError("尚未選擇物料品名"); return;
                }
                if (Material.總板數==null)
                {
                    MaterialMessageBox.ShowError("尚未輸入總板數"); return;
                }
                //if (Material.總數量 == null)
                //{
                //    MaterialMessageBox.ShowError("尚未輸入總數量"); return;
                //}

                if (Material.總板數 == null) Material.總板數 = 0; 
                int 總板數 = (int)Material.總板數; 
                if (總板數 == 0 )
                {
                    MaterialMessageBox.ShowError("尚未輸入總板數"); return;
                }

                if (Material.預設單板數量 == null) Material.預設單板數量 = 0; 

                double 平均一板數量 = (double) Material.預設單板數量;
                if (平均一板數量 == 0)
                {
                    MaterialMessageBox.ShowError("尚未輸入預設單板數量"); return;
                }

                Material.總數量 = 總板數 * 平均一板數量; 

                //double 總數量 = (double)Material.總數量;
                //if (總數量 == 0)
                //{
                //    MaterialMessageBox.ShowError("尚未輸入總數量"); return;
                //}

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                String 單號 = this.Material.單號;
                int 序號 = this.Material.序號;
               
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                
                Material.物料編號 = Material.物料編號.Trim();
                Material.物料品名 = Material.物料品名.Trim(); 

                if (db.MaterialInfoes.Where(s=>s.物料編號.Equals(Material.物料編號) && s.物料品名.Equals(Material.物料品名)).Any() == false)
                {
                    MaterialMessageBox.ShowError("此物料編號/物料品名不存在"); 
                    return;
                }
                   /* 
                if (db.StockInListMaterials.Where(s => s.單號.Equals(Material.單號) && s.序號 == Material.序號).Any())
                {
                    String 已創建 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                    int 之前總棧板數 = (int) db.StockInListPallets.Where(s => s.單號.Equals(Material.單號) && s.序號 == Material.序號).Count();

                    if (db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && !s.狀態.Equals(未處理)).Any())
                    {
                        int 最大已執行次序號 = db.StockInListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && !s.狀態.Equals(未處理)).Max(s => s.次序號);

                        if (最大已執行次序號 > 總板數)
                        {
                            MaterialMessageBox.ShowError("此單已執行" + 最大已執行次序號 + "板, 不可刪減總板數少於" + 最大已執行次序號 + "板");
                            Material.總板數 = 之前總棧板數;

                            return;
                        }
                    }
                    
                } */


                var myWindow = Window.GetWindow(this);
                myWindow.DialogResult = true; 
                myWindow.Close();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }
        private void cbo供應商編號_PreviewKeyDown(object sender, KeyEventArgs e)
        { 
            /*
            CollectionView itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView(cbo廠商編號.ItemsSource);
            var cmb = (ComboBox)sender;
            cmb.IsDropDownOpen = true;
            var textbox = cmb.Template.FindName("PART_EditableTextBox", cmb) as TextBox;
            cmb.ItemsSource = itemsViewOriginal..Where(p => string.IsNullOrEmpty(cmb.Text) || p.Name.ToLower().Contains(textbox.Text.ToLower())).ToList();
            */
        }
        private void Cmb_KeyUp(object sender, KeyEventArgs e)
        {  /*
            if (sender is ComboBox)
            {
                if (((ComboBox)sender).Name.Equals("cbo供應商編號"))
                {
                    CollectionView itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView("cbo供應商編號".ItemsSource);

                    itemsViewOriginal.Filter = ((o) =>
                    {
                        if (String.IsNullOrEmpty(cbo供應商編號.Text)) return true;
                        else
                        {
                            //if (o ==null) return true;
                            if (((Vendor)o).供應商編號.Contains(cbo供應商編號.Text)) return true;
                            else return false;
                        }
                    });

                    itemsViewOriginal.Refresh();
                }
                else if (((ComboBox)sender).Name.Equals("cbo供應商名"))
                {
                    CollectionView itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView(cbo供應商名.ItemsSource);

                    itemsViewOriginal.Filter = ((o) =>
                    {
                        if (String.IsNullOrEmpty(cbo供應商名.Text)) return true;
                        else
                        {
                            if (((string)o).Contains(cbo供應商名.Text)) return true;
                            else return false;
                        }
                    });

                    itemsViewOriginal.Refresh();
                }
            } */
        }
        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.DialogResult = false;
            myWindow.Close();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            

        }

       private void cbo供應商編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (cbo供應商編號.SelectedValue == null) return; 

            //String no = cbo供應商編號.SelectedValue.ToString(); 
            //if (String.IsNullOrEmpty(no)) return;
            //var v = db.Vendors.Where(s=>s.供應商編號.Equals(no)).FirstOrDefault();
            //cbo供應商名.SelectedValue = v.供應商名稱; 
        }

        private void cbo供應商名_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //if (cbo供應商名.SelectedValue == null) return;
            //String no = cbo供應商名.SelectedValue.ToString();
            //if (String.IsNullOrEmpty(no)) return;
            //var v = db.Vendors.Where(s => s.供應商名稱.Equals(no)).FirstOrDefault();
            //cbo供應商編號.SelectedValue = v.供應商編號;

        }


        private void cbo物料編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cbo物料品名_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cbo英文名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void 總板數TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //if (String.IsNullOrEmpty(數量TextBox.Text)) return;
           // 預設單板數量TextBox.Text = ((int)(int.Parse(數量TextBox.Text) / int.Parse(總板數TextBox.Text))).ToString(); 
        }

        private void 數量TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            //if (String.IsNullOrEmpty(總板數TextBox.Text)) return;
            

        }

        private void btn選擇位置_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                if (MyStaticValues.支援後退式)
                {
                    UC_03選擇_儲位_後退式料架 u = new UC_03選擇_儲位_後退式料架(Material);

                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "填寫入庫物料細項",
                        Content = u,
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        Material = u.Material();

                    }
                } else
                {
                    UC_03選擇_儲位 u = new UC_03選擇_儲位(Material);

                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "填寫入庫物料細項",
                        Content = u,
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        Material = u.Material();

                    }

                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void cbo物料編號_KeyUp(object sender, KeyEventArgs e)
        {
            //CollectionView itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView(cbo物料編號.ItemsSource);

            //itemsViewOriginal.Filter = ((o) =>
            //{
            //    if (String.IsNullOrEmpty(cbo物料編號.Text)) return true;
            //    else
            //    {
            //        if (((MaterialInfo)o).物料編號.Contains(cbo物料編號.Text)) return true;
            //        else return false;
            //    }
            //});

            //itemsViewOriginal.Refresh();

            // if datasource is a DataView, then apply RowFilter as below and replace above logic with below one
            /* 
             DataView view = (DataView) Cmb.ItemsSource; 
             view.RowFilter = ("Name like '*" + Cmb.Text + "*'"); 
            */

        }

        private void btn選擇預設批號_Click(object sender, RoutedEventArgs e)
        {
            
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


            WN_00建立入庫單_物料_選擇預設批號 pickBatchNo = new WN_00建立入庫單_物料_選擇預設批號(Material.供應商編號)
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "設定預設批號",
               
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)pickBatchNo.ShowDialog();
            if (result == true)
            {
                Material.批號 = pickBatchNo.預設批號;                  
            }
        }
    }
}
  
