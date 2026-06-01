using BespokeFusion;
using LinqKit;
using OfficeOpenXml;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
 
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.PagingDatagrid;
using VisualStudioDocking.PBModel;
using VisualStudioDocking.ViewModel;

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// UC02_查詢庫存.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01查詢_庫存需求 : UserControl, INotifyPropertyChanged
    {

        public ObservableCollection<Customer> CustomerData { get; set; }
           = new ObservableCollection<Customer>();

        private Material selectedMaterial = new Material();
        public Material SelectedMaterial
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

        private ObservableCollection<Material> materials = new ObservableCollection<Material>();

       // CollectionViewSource materialViewSource;
        CollectionViewSource materialinfoViewSource;
        CollectionViewSource vendorViewSource;
        CollectionViewSource customerViewSource;

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        SearchViewModel svm = new SearchViewModel();
        public SearchViewModel SearchViewModel
        {
            get
            {
                return svm;
            }
            set
            {
                svm = value;
                NotifyPropertyChanged("SearchViewModel");
            }
        }
        
        public UC_01查詢_庫存需求()
        {
            InitializeComponent();

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //materialViewSource = ((CollectionViewSource)(FindResource("materialViewSource")));
            materialinfoViewSource = ((CollectionViewSource)(FindResource("materialinfoViewSource")));
            vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource"))); 
            customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));

            //materialinfoViewSource.Source = db.MaterialInfoes.Select(s=>s.物料品名).Distinct().ToList();
            cbo物料品名.ItemsSource = db.MaterialInfoes.Select(s => s.物料品名).Distinct().ToList();
            vendorViewSource.Source = db.Vendors.ToList();
            customerViewSource.Source = db.Customers.ToList();

            //db.Customers.Load();
            //customerViewSource.Source = db.Customers.Local;


            using (TaiJinnEntities db1 = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                List<Customer> list = db1.Customers.ToList();
                foreach (var l in list)
                {
                    CustomerData.Add(l);
                }

            }

            this.DataContext = this;
            gridSearchField.DataContext = SearchViewModel;

            materials.CollectionChanged += this.OnCollectionChanged;
        }
        void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            //Get the sender observable collection
            ObservableCollection<Material> obsSender = sender as ObservableCollection<Material>;
            NotifyCollectionChangedAction action = e.Action;
            //if (action == NotifyCollectionChangedAction.Add)
            //    lblStatus.Content = "New person added";
            //if (action == NotifyCollectionChangedAction.Remove)
            //    lblStatus.Content = "Person deleted";

            tb庫存數量.Text = materials.Sum(s=>s.數量).ToString(); 
        }
        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {                      
            materialDataGrid.ItemsSource = OnLoadingData();              
        }
        
        public ObservableCollection<Material> OnLoadingData()
        {
           
            //var list = new List<Material>();
            materials.Clear(); 
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var predicate_material = PredicateBuilder.True<Material>();

                Boolean predicateMaterial = false;

              

                if (!String.IsNullOrEmpty(SearchViewModel.入庫編號.Trim()) ) //包含 
                {
                    predicate_material = predicate_material.And(p => p.入庫編號.Contains(SearchViewModel.入庫編號.Trim()));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.物料編號.Trim())  ) //包含 
                {
                    predicateMaterial = true;
                    predicate_material = predicate_material.And(p => p.物料編號.Contains(SearchViewModel.物料編號.Trim()));
                }
                if (!String.IsNullOrEmpty(SearchViewModel.物料品名.Trim()) /*&& toggleBtn物料品名.IsChecked == false*/) //包含 
                {
                    predicateMaterial = true;
                    predicate_material = predicate_material.And(p => p.物料品名.Contains(SearchViewModel.物料品名.Trim()));
                }

                if (!String.IsNullOrEmpty(SearchViewModel.客戶編號.Trim()))
                {
                    predicate_material = predicate_material.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號.Trim()));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱.Trim()))
                {
                    predicate_material = predicate_material.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱.Trim()));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.備註.Trim()))
                {
                    predicate_material = predicate_material.And(p => p.備註1.Contains(SearchViewModel.備註.Trim()));
                    predicateMaterial = true;
                }
                if (!String.IsNullOrEmpty(SearchViewModel.位置.Trim()))
                {
                    predicate_material = predicate_material.And(p => p.位置.Contains(SearchViewModel.位置.Trim()));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.供應商名稱.Trim()))
                {
                    predicate_material = predicate_material.And(p => p.供應商名稱.Contains(SearchViewModel.供應商名稱.Trim()));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.管制碼.Trim()))
                {
                    predicate_material = predicate_material.And(p => p.管制碼.Contains(SearchViewModel.管制碼.Trim()));
                    predicateMaterial = true;
                }
                if (!String.IsNullOrEmpty(SearchViewModel.批號.Trim()))
                {
                    predicate_material = predicate_material.And(p => p.批號.Contains(SearchViewModel.批號.Trim()));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.入庫日期起))
                {

                    DateTime dateTime;

                    if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00", out dateTime) == false)
                    {
                        MaterialMessageBox.ShowError(@"入庫日期起格式不正確");
                        return materials;
                    }
                    predicate_material = predicate_material.And(p => p.入庫日期 >= dateTime);
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
                {
                    DateTime dateTime;
                    if (DateTime.TryParse(SearchViewModel.入庫日期迄 + " 23:59:59", out dateTime) == false)
                    {
                        MaterialMessageBox.ShowError(@"入庫日期迄格式不正確");
                        return materials;
                    }
                    predicate_material = predicate_material.And(p => p.入庫日期 <= dateTime);
                    predicateMaterial = true;
                }

                if (SearchViewModel.庫存數量大於0)
                {
                    predicate_material = predicate_material.And(p => p.數量 > 0);
                    predicateMaterial = true;
                }
                //List<Material> mat = db.Materials.Where(s => s.入庫編號.Equals(SearchViewModel.入庫編號)).ToList();

                //return mat.Cast<object>().ToList(); 
                
                var filteredMaterials = db.Materials.Where(predicate_material).ToList();
                if (filteredMaterials.Count <= 0)
                {
                    MaterialMessageBox.Show("無庫存");
                    //挪走gridPallet
                    //gridPallet.ItemsSource = null; 
                }

                
                thetable = db.Materials.Where(predicate_material).ToList().ToDataTable();
                //更新pagingviewmodel裡面的datacollection                

                List<Material> list = db.Materials.Where(predicate_material).ToList(); 

                foreach (var material in list)
                {
                    materials.Add(material);
                }
                return materials;  
                
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

            return materials;
        }
         
        private void cbo供應商名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        DataTable thetable = new DataTable(); 

        private void ExportCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            CultureInfo defined = new CultureInfo("en-US");

            defined.DateTimeFormat.ShortDatePattern = "yyyy/MM/dd";
            defined.DateTimeFormat.LongTimePattern = "HH:mm:ss";
            var a = defined.DateTimeFormat.GetAllDateTimePatterns();
            Thread.CurrentThread.CurrentCulture = defined;
           
            if (thetable.Rows.Count <= 0)
            {
                MaterialMessageBox.ShowError("無庫存資料!");
                return;
            }

            DataTable table = thetable;
           
            if (table.Columns.Contains("管制碼"))
            {
                //table.Columns["管制碼"].ColumnName = "製令單";
                int i = table.Columns["管制碼"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("合約編號"))
            {
                int i = table.Columns["合約編號"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("合約明細名稱"))
            {
                int i = table.Columns["合約明細名稱"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("到期通知"))
            {
                int i = table.Columns["到期通知"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("棧板類型"))
            {
                int i = table.Columns["棧板類型"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("租賃棧板"))
            {
                int i = table.Columns["租賃棧板"].Ordinal;
                table.Columns.RemoveAt(i);
            }

            //if (table.Columns.Contains("有效期限"))
            //{
            //    int i = table.Columns["有效期限"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}

            if (table.Columns.Contains("製造日期"))
            {
                int i = table.Columns["製造日期"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("收貨日期"))
            {
                int i = table.Columns["收貨日期"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("儲架"))
            {
                int i = table.Columns["儲架"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if (table.Columns.Contains("深度"))
            {
                int i = table.Columns["深度"].Ordinal;
                table.Columns.RemoveAt(i);
            }
             
            ExcelPackage.License.SetNonCommercialOrganization("yyuuppp");
            ExcelHelpers.ExportToExcel(table, "庫存資料"); 
              
            
        }

        private void gridMaterialChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedMaterial is null))
            {
                String 入庫編號 = SelectedMaterial.入庫編號;
                 
                更新棧板by切換物料(入庫編號);
            }

        }
        private void 更新棧板by切換物料(String 入庫編號)
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                List<StockOutRequestListPallet> list = new List<StockOutRequestListPallet>();
                if (db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                {
                    List<StockOutRequestListPallet> tmp = db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(入庫編號)).ToList();
                    list.AddRange(tmp);
                }
                if (db.StockOutRequestListPalletHistories.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                {
                    List<StockOutRequestListPalletHistory> tmp2 = db.StockOutRequestListPalletHistories.Where(s => s.入庫編號.Equals(入庫編號)).ToList();
                    List<StockOutRequestListPallet> pallets = new List<StockOutRequestListPallet>();
                    foreach(var src in tmp2)
                    {
                         
                        StockOutRequestListPallet trg = new StockOutRequestListPallet();
                        MyClone.CloneDifferentClass(src, trg); 
                        list.Add(trg);
                    }
                   
                }

                list.OrderBy(s => s.出庫日期);
                //挪走gridPallet
                //gridPallet.ItemsSource = list;

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
    }


   
}
