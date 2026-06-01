using BespokeFusion;
using LinqKit;
using System;
using System.Collections.Generic;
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
using System.Windows.Data;
using System.Windows.Documents;
 
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
 
using VisualStudioDocking.Model;
using VisualStudioDocking.ViewModel;

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// UC_01需求單歷史資料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01需求單歷史資料 : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        CollectionViewSource stockOutRequestListViewSource;
        CollectionViewSource stockOutRequestListPalletViewSource;
        CollectionViewSource stockOutRequestListMaterialViewSource;
        private StockOutRequestListHistory selectedList = new StockOutRequestListHistory();
        public StockOutRequestListHistory SelectedList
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

        private StockOutRequestListMaterialHistory selectedMaterial = new StockOutRequestListMaterialHistory();
        public StockOutRequestListMaterialHistory SelectedMaterial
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
        public UC_01需求單歷史資料()
        {
            InitializeComponent();
            
            stockOutRequestListMaterialViewSource = ((CollectionViewSource)(FindResource("stockOutRequestListMaterialViewSource")));
            stockOutRequestListPalletViewSource = ((CollectionViewSource)(FindResource("stockOutRequestListPalletViewSource")));
            stockOutRequestListViewSource = ((CollectionViewSource)(FindResource("stockOutRequestListViewSource")));

            this.DataContext = this;
            //SearchViewModel.出庫日期起 = DateTime.Now;
            //SearchViewModel.出庫日期迄 = DateTime.Now;
            gridSearchField.DataContext = SearchViewModel; 


        }
        private void UpdateViewSource()
        {
            
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            var predicate_pallet = PredicateBuilder.True<StockOutRequestListPalletHistory>(); 
            var predicate_list = PredicateBuilder.True<StockOutRequestListHistory>();
            var predicate_material = PredicateBuilder.True<StockOutRequestListMaterialHistory>();

            Boolean predicatePallet = false; 
            Boolean predicateList = false; 
            Boolean predicateMaterial = false; 

            if (!String.IsNullOrEmpty(SearchViewModel.單號.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.單號.Contains(SearchViewModel.單號.Trim()));
                predicatePallet = true; 
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料編號.Trim()))
            {
                predicatePallet = true;
                predicate_pallet = predicate_pallet.And(p => p.物料編號.Contains(SearchViewModel.物料編號.Trim()));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料品名.Trim()))
            {
                predicatePallet = true;
                predicate_pallet = predicate_pallet.And(p => p.物料品名.Contains(SearchViewModel.物料品名.Trim()));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.管制碼.Trim()))
            {
                predicatePallet = true;
                predicate_pallet = predicate_pallet.And(p => p.管制碼.Contains(SearchViewModel.管制碼.Trim()));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.鎖貨客戶編號.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.鎖貨單客戶編號.Contains(SearchViewModel.鎖貨客戶編號.Trim()));
                predicateList = true; 
            }
            if (!String.IsNullOrEmpty(SearchViewModel.鎖貨客戶名稱.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.鎖貨單客戶名稱.Contains(SearchViewModel.鎖貨客戶名稱.Trim()));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.物料備註.Trim()))
            {
                predicate_material = predicate_material.And(p => p.備註.Contains(SearchViewModel.物料備註.Trim()));
                predicateMaterial = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.需求單備註.Trim()))
            {
                predicate_list = predicate_list.And(p => p.備註.Contains(SearchViewModel.需求單備註.Trim()));
                predicateList = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.創建人員.Trim()))
            {
                predicate_list = predicate_list.And(p => p.創建人員.Contains(SearchViewModel.創建人員.Trim()));
                predicateList = true;
            }
             
                        
            if (!String.IsNullOrEmpty(SearchViewModel.狀態.Trim()))
            {
                predicate_list = predicate_list.And(p => p.狀態.Contains(SearchViewModel.狀態.Trim()));
                predicateList = true;
            }
            
            if (!String.IsNullOrEmpty(SearchViewModel.出庫日期起))
            {
                DateTime dateTime; 
                if (DateTime.TryParse(SearchViewModel.出庫日期起 + " 00:00:00" , out dateTime)==false)
                {
                    MaterialMessageBox.ShowError(@"出庫日期起格式不正確");
                       return; 
                }               
                predicate_pallet = predicate_pallet.And(p => p.出庫日期 >= dateTime);
                predicatePallet = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.出庫日期迄))
            {
                DateTime dateTime;
                if (DateTime.TryParse(SearchViewModel.出庫日期迄 + " 23:59:59" , out dateTime) == false)
                {
                    MaterialMessageBox.ShowError(@"出庫日期迄格式不正確");
                    return; 
                }
                predicate_pallet = predicate_pallet.And(p => p.出庫日期 <= dateTime);
                predicatePallet = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.鎖貨客戶編號.Trim()))
            {
                 
                predicate_pallet = predicate_pallet.And(p => p.鎖貨單客戶編號.Contains(SearchViewModel.鎖貨客戶編號.Trim()));
                predicatePallet = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.鎖貨客戶名稱.Trim()))
            {

                predicate_pallet = predicate_pallet.And(p => p.鎖貨單客戶名稱.Contains(SearchViewModel.鎖貨客戶名稱.Trim()));
                predicatePallet = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.借貨客戶編號.Trim()))
            {

                predicate_pallet = predicate_pallet.And(p => p.借貨單客戶編號.Contains(SearchViewModel.借貨客戶編號.Trim()));
                predicatePallet = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.借貨客戶名稱.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.借貨單客戶名稱.Contains(SearchViewModel.借貨客戶名稱.Trim()));
                predicatePallet = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.入庫編號.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.入庫編號.Contains(SearchViewModel.入庫編號.Trim()));
                predicatePallet = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.批號.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.批號.Contains(SearchViewModel.批號.Trim()));
                predicatePallet = true;
            }
            // if (predicateList)
            //{
            //     var list = db.StockOutRequestListHistories.Where(predicate_list).ToList();
            //     foreach (var l in list)
            //     {
            //         predicate_pallet = predicate_pallet.And(s => s.單號.Equals(l.單號));
            //     }
            //}

            //三個subset去AND 


            ILookup<String, StockOutRequestListHistory> ListLookUp = db.StockOutRequestListHistories.Where(predicate_list).ToLookup(i => i.單號);
            ILookup<String, StockOutRequestListMaterialHistory> materialListLookUp = db.StockOutRequestListMaterialHistories.Where(predicate_material).ToLookup(i => i.單號);
            ILookup<String, StockOutRequestListPalletHistory> palletListLookUp = db.StockOutRequestListPalletHistories.Where(predicate_pallet).ToLookup(i => i.單號);

            var tmp = db.StockOutRequestListHistories.Where(predicate_list).ToDictionary(s => s.單號); 

            foreach (var l in ListLookUp)
            {
                if (materialListLookUp.Contains(l.Key) == false)
                {
                    tmp.Remove((string)l.Key); 
                }
                if (palletListLookUp.Contains(l.Key) == false)
                {
                    tmp.Remove((string)l.Key);
                }
            }

            //var pallet_list = db.StockOutRequestListPalletHistories.Where(predicate_pallet).ToList();
            predicate_list = PredicateBuilder.False<StockOutRequestListHistory>();

            if (tmp.Count > 500)
            {
                MaterialMessageBox.Show("數量過多 請增加檢索條件", "通知");
                return;
            }
            foreach (KeyValuePair<string, StockOutRequestListHistory> item in tmp)
            {
                predicate_list = predicate_list.Or(s => s.單號.Equals(item.Key));
            }


            stockOutRequestListViewSource.Source = db.StockOutRequestListHistories.Where(predicate_list).ToList();

            if (db.StockOutRequestListHistories.Where(predicate_list).ToList().Count ==0)
            {
                MaterialMessageBox.Show("查無資料!", "通知");
            }
            //選第一個  
            StockOutRequestListHistory s = db.StockOutRequestListHistories.Where(predicate_list).FirstOrDefault(); 
            if (s == null )
            {
                stockOutRequestListMaterialViewSource.Source = null; 
                stockOutRequestListPalletViewSource.Source = null;
            }
            else
            {
                切換所選工單(s.單號);
                切換所選物料(s.單號, 1);
            }
        }
        //選取不同工單 
        private void 切換所選工單(String 單號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());             
            stockOutRequestListMaterialViewSource.Source = db.StockOutRequestListMaterialHistories.Where(s => s.單號.Equals(單號)).ToList();

            if (db.StockOutRequestListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                stockOutRequestListPalletViewSource.Source = db.StockOutRequestListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            else
                stockOutRequestListPalletViewSource.Source = null;
        }

        //選取不同物料 
        private void 切換所選物料(String 單號, int 序號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (db.StockOutRequestListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Any())
            {
                stockOutRequestListPalletViewSource.Source = null;
                stockOutRequestListPalletViewSource.Source = db.StockOutRequestListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 序號).ToList();
            }
            else
                stockOutRequestListPalletViewSource.Source = null;

        }
        private void gridListChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedList is null))
            {
                String 單號 = SelectedList.單號;
                切換所選工單(單號);

            }
        }
        private void gridMaterialChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedMaterial is null))
            {
                String 單號 = SelectedMaterial.單號;
                int 序號 = SelectedMaterial.序號;
                切換所選物料(單號, 序號);
            }

        }

        private void RadButton_Click(object sender, RoutedEventArgs e)
        {

        }

        //private void btn更新資料_Click(object sender, RoutedEventArgs e)
        //{
        //    UpdateViewSource();
        //}

        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            
          
            UpdateViewSource();

        }

        private void CommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
        {

        }

        private void ExportCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            CultureInfo defined = new CultureInfo("en-US");
           // defined.DateTimeFormat.FullDateTimePattern = "yyyy-MM-dd HH:mm:ss";
            //defined.DateTimeFormat.LongDatePattern = "yyyy/MM/dd";
            defined.DateTimeFormat.ShortDatePattern = "yyyy/MM/dd";
            defined.DateTimeFormat.LongTimePattern = "HH:mm:ss";
            var a = defined.DateTimeFormat.GetAllDateTimePatterns(); 
            Thread.CurrentThread.CurrentCulture = defined;

            List<StockOutRequestListHistory> list = (List<StockOutRequestListHistory>)stockOutRequestListViewSource.Source;

            if (list == null || list.Count() == 0)
            {
                MaterialMessageBox.ShowError("無出庫棧板資料!");
                return;
            }

            List<StockOutRequestListPalletHistory> pallet = new List<StockOutRequestListPalletHistory>();
            foreach (StockOutRequestListHistory st in list)
            {

                var l = db.StockOutRequestListPalletHistories.Where(s => s.單號.Equals(st.單號)).ToList();
                pallet.AddRange(l);

            }
            if (pallet.Count() == 0)
            {
                MaterialMessageBox.ShowError("無出庫棧板資料!");
                return;
            }


            DataTable table = pallet.ToDataTable();
            if (table.Columns.Contains("管制碼"))
            {
                table.Columns["管制碼"].ColumnName = "製令單";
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

            if (table.Columns.Contains("有效日期"))
            {
                int i = table.Columns["有效日期"].Ordinal;
                table.Columns.RemoveAt(i);
            }

            if (table.Columns.Contains("製造日期"))
            {
                int i = table.Columns["製造日期"].Ordinal;
                table.Columns.RemoveAt(i);
            }

            ExcelHelpers.ExportToExcel(table, "出庫單歷史資料");

        }
    }
}
