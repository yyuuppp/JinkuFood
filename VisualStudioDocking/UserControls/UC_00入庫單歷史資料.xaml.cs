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
using VisualStudioDocking.UserControls.入庫單狀態;
using VisualStudioDocking.ViewModel;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_00入庫單歷史資料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00入庫單歷史資料 : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        CollectionViewSource stockInListViewSource;
        CollectionViewSource stockInListPalletViewSource;
        CollectionViewSource stockInListMaterialViewSource; 

        List<StockInListHistory> stockInListHistory = new List<StockInListHistory>(); //沒有當property binding  
                                                                                      //給列印條碼時使用 
        private StockInListHistory selectedList = new StockInListHistory();
        public StockInListHistory SelectedList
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

        private StockInListMaterialHistory selectedMaterial = new StockInListMaterialHistory();
        public StockInListMaterialHistory SelectedMaterial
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
        public UC_00入庫單歷史資料()
        {
            InitializeComponent();
            
            stockInListMaterialViewSource = ((CollectionViewSource)(FindResource("stockInListMaterialViewSource")));
            stockInListPalletViewSource = ((CollectionViewSource)(FindResource("stockInListPalletViewSource")));
            stockInListViewSource = ((CollectionViewSource)(FindResource("stockInListViewSource")));

            this.DataContext = this;
            //SearchViewModel.入庫日期起 = DateTime.Now;
            //SearchViewModel.入庫日期迄 = DateTime.Now;
            gridSearchField.DataContext = SearchViewModel; 


        }
        private void UpdateViewSource()
        {
            
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            
            var predicate_pallet = PredicateBuilder.True<StockInListPalletHistory>(); 
            var predicate_list = PredicateBuilder.True<StockInListHistory>();
            var predicate_material = PredicateBuilder.True<StockInListMaterialHistory>();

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
            if (!String.IsNullOrEmpty(SearchViewModel.客戶編號.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號.Trim()));
                predicatePallet = true; 
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱.Trim()));
                predicatePallet = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.備註.Trim()))
            {
                predicate_material = predicate_material.And(p => p.備註.Contains(SearchViewModel.備註.Trim()));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.創建人員.Trim()))
            {
                predicate_list = predicate_list.And(p => p.創建人員.Contains(SearchViewModel.創建人員.Trim()));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.供應商名稱.Trim()))
            {
                predicate_material = predicate_material.And(p => p.供應商名稱.Contains(SearchViewModel.供應商名稱.Trim()));
                predicateMaterial = true; 
            }
                        
            if (!String.IsNullOrEmpty(SearchViewModel.狀態.Trim()))
            {
                predicate_list = predicate_list.And(p => p.狀態.Contains(SearchViewModel.狀態.Trim()));
                predicateList = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.管制碼.Trim()))
            {
                predicate_list = predicate_list.And(p => p.管制碼.Contains(SearchViewModel.管制碼.Trim()));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.批號.Trim()))
            {
                predicate_pallet = predicate_pallet.And(p => p.批號.Contains(SearchViewModel.批號.Trim()));
                predicatePallet = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.入庫日期起))
            {
                DateTime dateTime; 
                if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00" , out dateTime)==false)
                {
                    MaterialMessageBox.ShowError(@"入庫日期起格式不正確");
                       return; 
                }               
                predicate_pallet = predicate_pallet.And(p => p.入庫日期 >= dateTime);
                predicatePallet = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
            {
                DateTime dateTime;
                if (DateTime.TryParse(SearchViewModel.入庫日期迄 + " 23:59:59" , out dateTime) == false)
                {
                    MaterialMessageBox.ShowError(@"入庫日期迄格式不正確");
                    return; 
                }
                predicate_pallet = predicate_pallet.And(p => p.入庫日期 <= dateTime);
                predicatePallet = true;
            }
           // if (predicateList)
           //{
           //     var list = db.StockInListHistories.Where(predicate_list).ToList();
           //     foreach (var l in list)
           //     {
           //         predicate_pallet = predicate_pallet.And(s => s.單號.Equals(l.單號));
           //     }
           //}

            //三個subset去AND 


            ILookup<String, StockInListHistory> ListLookUp = db.StockInListHistories.Where(predicate_list).ToLookup(i => i.單號);
            ILookup<String, StockInListMaterialHistory> materialListLookUp = db.StockInListMaterialHistories.Where(predicate_material).ToLookup(i => i.單號);
            ILookup<String, StockInListPalletHistory> palletListLookUp = db.StockInListPalletHistories.Where(predicate_pallet).ToLookup(i => i.單號);

            var tmp = db.StockInListHistories.Where(predicate_list).ToDictionary(s => s.單號);

            if (ListLookUp != null)
            {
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
            }

            //var pallet_list = db.StockInListPalletHistories.Where(predicate_pallet).ToList();
            predicate_list = PredicateBuilder.False<StockInListHistory>();

            if (tmp != null)
            {
                if (tmp.Count > 500)
                {
                    MaterialMessageBox.Show("數量過多 請增加檢索條件", "通知");
                    return;
                }
                foreach (KeyValuePair<string, StockInListHistory> item in tmp)
                {
                    predicate_list = predicate_list.Or(s => s.單號.Equals(item.Key));
                }
            }


            stockInListViewSource.Source = db.StockInListHistories.Where(predicate_list).ToList();
            stockInListHistory = db.StockInListHistories.Where(predicate_list).ToList();

            if (db.StockInListHistories.Where(predicate_list).ToList().Count <= 0)
            {
                MaterialMessageBox.Show("查無資料", "通知");
                
            }
            //選第一個  
            StockInListHistory s = db.StockInListHistories.Where(predicate_list).FirstOrDefault();  
            if (s == null || s.單號 == null)
            {
                stockInListMaterialViewSource.Source = null; 
                stockInListPalletViewSource.Source = null;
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
            stockInListMaterialViewSource.Source = db.StockInListMaterialHistories.Where(s => s.單號.Equals(單號)).ToList();

            if (db.StockInListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                stockInListPalletViewSource.Source = db.StockInListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            else
                stockInListPalletViewSource.Source = null;
        }

        //選取不同物料 
        private void 切換所選物料(String 單號, int 序號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (db.StockInListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Any())
            {
                stockInListPalletViewSource.Source = null;
                stockInListPalletViewSource.Source = db.StockInListPalletHistories.Where(s => s.單號.Equals(單號) && s.序號 == 序號).ToList();
            }
            else
                stockInListPalletViewSource.Source = null;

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

            //if (!String.IsNullOrEmpty(SearchViewModel.入庫日期起) && String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
            //{
                
            //    MaterialMessageBox.ShowError(@"請挑選入庫日期迄");
            //    return; 
            //}


            //if (String.IsNullOrEmpty(SearchViewModel.入庫日期起) && !String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
            //{

            //    MaterialMessageBox.ShowError(@"請挑選入庫日期起");
            //    return;
            //}


            UpdateViewSource();

        }

        private void PrintCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError("尚未選擇入庫單列印!"); 
                return;
            }

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            WN_00入庫單狀態_列印標籤 window = new WN_00入庫單狀態_列印標籤(stockInListHistory); 
            window.ShowDialog();
        }

        private void ExportCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            CultureInfo defined = new CultureInfo("en-US");
            
            defined.DateTimeFormat.ShortDatePattern = "yyyy/MM/dd";
            defined.DateTimeFormat.LongTimePattern = "HH:mm:ss";
            var a = defined.DateTimeFormat.GetAllDateTimePatterns();
            Thread.CurrentThread.CurrentCulture = defined;

            List<StockInListHistory> list = (List <StockInListHistory> ) stockInListViewSource.Source;

            if (list == null || list.Count() == 0 )
            {
                MaterialMessageBox.ShowError("無入庫棧板資料!");
                return;
            }

            List<StockInListPalletHistory> pallet = new List<StockInListPalletHistory>(); 
            foreach (StockInListHistory st in list)
            {
               
                    var l = db.StockInListPalletHistories.Where(s => s.單號.Equals(st.單號)).ToList();
                    pallet.AddRange(l); 
                 
            }
            if (pallet.Count() == 0)
            {
                MaterialMessageBox.ShowError("無入庫棧板資料!");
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
            if(table.Columns.Contains("棧板類型"))
            {
                int i = table.Columns["棧板類型"].Ordinal;
                table.Columns.RemoveAt(i);
            }
            if(table.Columns.Contains("租賃棧板"))
            {
                int i = table.Columns["租賃棧板"].Ordinal;
                table.Columns.RemoveAt(i);
            }

            if (table.Columns.Contains("有效期限"))
            {
                int i = table.Columns["有效期限"].Ordinal;
                table.Columns.RemoveAt(i);
            }

            if (table.Columns.Contains("製造日期"))
            {
                int i = table.Columns["製造日期"].Ordinal;
                table.Columns.RemoveAt(i);
            }

            ExcelHelpers.ExportToExcel(table, "入庫單歷史資料"); 

        }
    }
}
