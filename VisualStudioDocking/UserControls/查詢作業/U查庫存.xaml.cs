using BespokeFusion;
using LinqKit;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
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
using System.Data.Entity;
using VisualStudioDocking.UserControls.基本資料設定;
namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC02_查詢庫存.xaml 的互動邏輯
    /// </summary>
    public partial class U查庫存 : UserControl, INotifyPropertyChanged
    {
        public ObservableCollection<Customer> CustomerData { get; set; }
            = new ObservableCollection<Customer>();

        CollectionViewSource materialViewSource;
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
        #region for pagingdatagrid 
        PagingViewModel _pagingviewmodel = new PagingViewModel();
        public PagingViewModel pagingviewmodel
        {
            get
            {
                return _pagingviewmodel;
            }
            set
            {
                _pagingviewmodel = value;
                NotifyPropertyChanged("pagingviewmodel");
            }
        }

        #endregion for pagingdatagrid 
        public U查庫存()
        {
            InitializeComponent();

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            materialViewSource = ((CollectionViewSource)(FindResource("materialViewSource")));
            materialinfoViewSource = ((CollectionViewSource)(FindResource("materialinfoViewSource")));
            vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource"))); 
            customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));

            //materialinfoViewSource.Source = db.MaterialInfoes.Select(s=>s.物料品名).Distinct().ToList();
            cbo物料品名.ItemsSource = db.MaterialInfoes.Select(s => s.物料品名).Distinct().ToList();
            vendorViewSource.Source = db.Vendors.ToList();

            db.Customers.Load();
            customerViewSource.Source = db.Customers.Local; 


            using (TaiJinnEntities db1 = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                List<Customer> list = db1.Customers.ToList();
                foreach (var l in list)
                {
                    CustomerData.Add(l);
                }
               
            }
            //customerViewSource.Source = CustomerData;// db.Customers.ToList();
            this.DataContext = this;
            gridSearchField.DataContext = SearchViewModel;
        }

        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            /*
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var predicate_material = PredicateBuilder.True<Material>();

            Boolean predicateMaterial = false;

            

            if (!String.IsNullOrEmpty(SearchViewModel.入庫編號) && toggleBtn入庫編號.IsChecked == true) //相等 
            {
                predicate_material = predicate_material.And(p => p.入庫編號 == (SearchViewModel.入庫編號));
                predicateMaterial = true;
            } else if (!String.IsNullOrEmpty(SearchViewModel.入庫編號) && toggleBtn入庫編號.IsChecked == false) //包含 
            {
                predicate_material = predicate_material.And(p => p.入庫編號.Contains(SearchViewModel.入庫編號));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料編號) && toggleBtn物料編號.IsChecked == true) //相等 
            {
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料編號 == SearchViewModel.物料編號);
            }
            else if (!String.IsNullOrEmpty(SearchViewModel.物料編號) && toggleBtn物料編號.IsChecked == false) //包含 
            {
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料編號.Contains(SearchViewModel.物料編號));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料品名) && toggleBtn物料品名.IsChecked == true) //相等 
            {
                
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料品名 == SearchViewModel.物料品名);
            } else if (!String.IsNullOrEmpty(SearchViewModel.物料品名) && toggleBtn物料品名.IsChecked == false) //包含 
                {
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料品名.Contains(SearchViewModel.物料品名));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.客戶編號))
            {
                predicate_material = predicate_material.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱))
            {
                predicate_material = predicate_material.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.備註))
            {
                predicate_material = predicate_material.And(p => p.備註1.Contains(SearchViewModel.備註));
                predicateMaterial = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.位置))
            {
                predicate_material = predicate_material.And(p => p.位置.Contains(SearchViewModel.位置));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.供應商名稱))
            {
                predicate_material = predicate_material.And(p => p.供應商名稱.Contains(SearchViewModel.供應商名稱));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.管制碼))
            {
                predicate_material = predicate_material.And(p => p.管制碼.Contains(SearchViewModel.管制碼));
                predicateMaterial = true;
            }


            if (!String.IsNullOrEmpty(SearchViewModel.入庫日期起))
            {
                
                DateTime dateTime;

                if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00", out dateTime) == false)
                {
                    MaterialMessageBox.ShowError(@"入庫日期起格式不正確");
                    return;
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
                    return;
                }
                predicate_material = predicate_material.And(p => p.入庫日期 <= dateTime);
                predicateMaterial = true;
            }

            predicate_material = predicate_material.And(p => p.數量 > 0);
            predicateMaterial = true;

            var filteredMaterials = db.Materials.Where(predicate_material).ToList(); 
            if (filteredMaterials.Count <= 0)
            {
                MaterialMessageBox.Show("無庫存");
            }
            */
            if (MyStaticValues.Support_PagingDataGrid)
            {
                #region for pagingdatagrid  
                pagingviewmodel.loaddatahandler += OnLoadingData;
                pagingviewmodel.LoadData();

                pagingviewmodel.loaddatahandler -= OnLoadingData;


                #endregion for pagingdatagrid 
            } else
            {

                materialDataGrid.ItemsSource = OnLoadingData(); 
            }

            //materialViewSource.Source = db.Materials.Where(predicate_material).ToList();
        }
        #region for pagingdatagrid 
        //private 出入庫總表 GetEmpDataTableRow(DataRow dr)
        //{
        //    出入庫總表 oEmp = new 出入庫總表();
        //    oEmp.物料品名 = dr["物料品名"].ToString();
        //    oEmp.物料編號 = dr["物料編號"].ToString();
        //    oEmp.總入庫數量 = float.Parse(dr["總入庫數量"].ToString());
        //    oEmp.總出庫數量 = float.Parse(dr["總出庫數量"].ToString());
        //    oEmp.庫存 = float.Parse(dr["庫存"].ToString());

        //    return oEmp;
        //}
        public List<object> OnLoadingData()
        {
           
            var list = new List<object>();
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var predicate_material = PredicateBuilder.True<Material>();

                Boolean predicateMaterial = false;

                //if (!String.IsNullOrEmpty(SearchViewModel.單號))
                //{
                //    predicate_material = predicate_material.And(p => p.單號.Contains(SearchViewModel.單號));
                //    predicateMaterial = true;
                //}

                if (!String.IsNullOrEmpty(SearchViewModel.入庫編號) ) //包含 
                {
                    predicate_material = predicate_material.And(p => p.入庫編號.Contains(SearchViewModel.入庫編號));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.物料編號)  ) //包含 
                {
                    predicateMaterial = true;
                    predicate_material = predicate_material.And(p => p.物料編號.Contains(SearchViewModel.物料編號));
                }
                /*
                if (!String.IsNullOrEmpty(SearchViewModel.物料品名)  ) //相等 
                {

                    predicateMaterial = true;
                    predicate_material = predicate_material.And(p => p.物料品名 == SearchViewModel.物料品名);
                }
                else */ if (!String.IsNullOrEmpty(SearchViewModel.物料品名) /*&& toggleBtn物料品名.IsChecked == false*/) //包含 
                {
                    predicateMaterial = true;
                    predicate_material = predicate_material.And(p => p.物料品名.Contains(SearchViewModel.物料品名));
                }

                if (!String.IsNullOrEmpty(SearchViewModel.客戶編號))
                {
                    predicate_material = predicate_material.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱))
                {
                    predicate_material = predicate_material.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.備註))
                {
                    predicate_material = predicate_material.And(p => p.備註1.Contains(SearchViewModel.備註));
                    predicateMaterial = true;
                }
                if (!String.IsNullOrEmpty(SearchViewModel.位置))
                {
                    predicate_material = predicate_material.And(p => p.位置.Contains(SearchViewModel.位置));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.供應商名稱))
                {
                    predicate_material = predicate_material.And(p => p.供應商名稱.Contains(SearchViewModel.供應商名稱));
                    predicateMaterial = true;
                }

                if (!String.IsNullOrEmpty(SearchViewModel.管制碼))
                {
                    predicate_material = predicate_material.And(p => p.管制碼.Contains(SearchViewModel.管制碼));
                    predicateMaterial = true;
                }


                if (!String.IsNullOrEmpty(SearchViewModel.入庫日期起))
                {

                    DateTime dateTime;

                    if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00", out dateTime) == false)
                    {
                        MaterialMessageBox.ShowError(@"入庫日期起格式不正確");
                        return list;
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
                        return list;
                    }
                    predicate_material = predicate_material.And(p => p.入庫日期 <= dateTime);
                    predicateMaterial = true;
                }

                predicate_material = predicate_material.And(p => p.數量 > 0);
                predicateMaterial = true;

                //List<Material> mat = db.Materials.Where(s => s.入庫編號.Equals(SearchViewModel.入庫編號)).ToList();

                //return mat.Cast<object>().ToList(); 
                
                var filteredMaterials = db.Materials.Where(predicate_material).ToList();
                if (filteredMaterials.Count <= 0)
                {
                    MaterialMessageBox.Show("無庫存");
                }

                
                thetable = db.Materials.Where(predicate_material).ToList().ToDataTable(); 
                //更新pagingviewmodel裡面的datacollection                
                return db.Materials.Where(predicate_material).ToList().Cast<object>().ToList() ;  
                
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

            return ((IEnumerable)list).Cast<object>().ToList();
        }


        #endregion  for pagingdatagrid 
        private void cbo供應商名稱_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        DataTable thetable = new DataTable();

        private void ExportCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            CultureInfo defined = new CultureInfo("en-US");

            defined.DateTimeFormat.ShortDatePattern = "yyyy/MM/dd";
            defined.DateTimeFormat.LongTimePattern = "HH:mm:ss";

            Thread.CurrentThread.CurrentCulture = defined;

            if (thetable == null || thetable.Rows.Count <= 0)
            {
                MaterialMessageBox.ShowError("無庫存資料!");
                return;
            }

            W選擇列印模板 win = new W選擇列印模板("Material");
            win.Owner = Window.GetWindow(this);

            bool? result = win.ShowDialog();

            if (result != true)
                return;

            try
            {
                List<ExportTemplateColumnInfo> templateColumns = GetTemplateColumns(win.SelectedTemplateId);

                if (templateColumns == null || templateColumns.Count == 0)
                {
                    MaterialMessageBox.ShowError("此模板沒有設定任何欄位!");
                    return;
                }

                DataTable exportTable = BuildExportTableByTemplate(thetable, templateColumns);

                if (exportTable.Columns.Count == 0)
                {
                    MaterialMessageBox.ShowError("模板欄位與庫存資料欄位不相符，無法匯出!");
                    return;
                }

                ExcelHelpers.ExportToExcel(exportTable, win.SelectedTemplateName);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("匯出失敗：" + ex.Message);
            }
        }
        private void ExportCommandHandlerOld(object sender, ExecutedRoutedEventArgs e)
        {
            CultureInfo defined = new CultureInfo("en-US");

            defined.DateTimeFormat.ShortDatePattern = "yyyy/MM/dd";
            defined.DateTimeFormat.LongTimePattern = "HH:mm:ss";
            var a = defined.DateTimeFormat.GetAllDateTimePatterns();
            Thread.CurrentThread.CurrentCulture = defined;

            //List<Material> pallet = (List<Material>)materialViewSource.Source;

            //if (pallet == null || pallet.Count() == 0)
            //{
            //    MaterialMessageBox.ShowError("無庫存資料!");
            //    return;
            //}

            if (thetable.Rows.Count <= 0)
            {
                MaterialMessageBox.ShowError("無庫存資料!");
                return;
            }

            DataTable table = thetable;// pallet.ToDataTable();
            //if (table.Columns.Contains("管制碼"))
            //{
            //    table.Columns["管制碼"].ColumnName = "製令單";
            //}
            //if (table.Columns.Contains("合約編號"))
            //{
            //    int i = table.Columns["合約編號"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}
            //if (table.Columns.Contains("合約明細名稱"))
            //{
            //    int i = table.Columns["合約明細名稱"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}
            //if (table.Columns.Contains("到期通知"))
            //{
            //    int i = table.Columns["到期通知"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}
            //if (table.Columns.Contains("棧板類型"))
            //{
            //    int i = table.Columns["棧板類型"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}
            //if (table.Columns.Contains("租賃棧板"))
            //{
            //    int i = table.Columns["租賃棧板"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}

            //if (table.Columns.Contains("有效期限"))
            //{
            //    int i = table.Columns["有效期限"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}

            //if (table.Columns.Contains("製造日期"))
            //{
            //    int i = table.Columns["製造日期"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}
            //if (table.Columns.Contains("收貨日期"))
            //{
            //    int i = table.Columns["收貨日期"].Ordinal;
            //    table.Columns.RemoveAt(i);
            //}
            ExcelHelpers.ExportToExcel(table, "庫存");
        }
        private List<ExportTemplateColumnInfo> GetTemplateColumns(int templateId)
        {
            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                var columns = db.PrintTemplateColumns
                    .Where(x => x.TemplateId == templateId && x.IsVisible)
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new ExportTemplateColumnInfo
                    {
                        ColumnName = x.ColumnName,
                        DisplayName = x.DisplayName,
                        SortOrder = x.SortOrder
                    })
                    .ToList();

                return columns;
            }
        }

        private DataTable BuildExportTableByTemplate(DataTable sourceTable, List<ExportTemplateColumnInfo> templateColumns)
        {
            DataTable exportTable = new DataTable();

            foreach (ExportTemplateColumnInfo col in templateColumns)
            {
                if (sourceTable.Columns.Contains(col.ColumnName))
                {
                    string displayName = string.IsNullOrWhiteSpace(col.DisplayName)
                        ? col.ColumnName
                        : col.DisplayName;

                    exportTable.Columns.Add(displayName);
                }
            }

            foreach (DataRow sourceRow in sourceTable.Rows)
            {
                DataRow newRow = exportTable.NewRow();

                foreach (ExportTemplateColumnInfo col in templateColumns)
                {
                    if (sourceTable.Columns.Contains(col.ColumnName))
                    {
                        string displayName = string.IsNullOrWhiteSpace(col.DisplayName)
                            ? col.ColumnName
                            : col.DisplayName;

                        newRow[displayName] = sourceRow[col.ColumnName];
                    }
                }

                exportTable.Rows.Add(newRow);
            }

            return exportTable;
        }

    }


    public class ExportTemplateColumnInfo
    {
        public string ColumnName { get; set; }
        public string DisplayName { get; set; }
        public int SortOrder { get; set; }
    }
}
