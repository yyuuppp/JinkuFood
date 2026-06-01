using BespokeFusion;
using LinqKit;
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
 
using VisualStudioDocking.ViewModel;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_00入庫單歷史資料.xaml 的互動邏輯
    /// </summary>
    public partial class U挪位單歷史資料 : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        CollectionViewSource chgLocListHistoryViewSource;
        
        private ChgLocListHistory selectedList = new ChgLocListHistory();
        public ChgLocListHistory SelectedList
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
        public U挪位單歷史資料()
        {
            InitializeComponent();

            chgLocListHistoryViewSource = ((CollectionViewSource)(FindResource("chgLocListHistoryViewSource")));
            

            this.DataContext = this;

            //SearchViewModel.入庫日期起 = DateTime.Now;
            //SearchViewModel.入庫日期迄 = DateTime.Now;
            
            //gridSearchField.DataContext = SearchViewModel; 


        }
        private void UpdateViewSource()
        {
            
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            var predicate_list = PredicateBuilder.True<ChgLocListHistory>(); 
           

             
            Boolean predicateList = false; 
           

            if (!String.IsNullOrEmpty(SearchViewModel.入庫編號.Trim()))
            {
                predicate_list = predicate_list.And(p => p.入庫編號.Contains(SearchViewModel.入庫編號.Trim()));
                predicateList = true; 
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料編號.Trim()))
            {
                predicateList = true;
                predicate_list = predicate_list.And(p => p.物料編號.Contains(SearchViewModel.物料編號.Trim()));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料品名.Trim()))
            {
                predicateList = true;
                predicate_list = predicate_list.And(p => p.物料品名.Contains(SearchViewModel.物料品名.Trim()));
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶編號.Trim()))
            {
                predicate_list = predicate_list.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號.Trim()));
                predicateList = true; 
            }
           
            if (!String.IsNullOrEmpty(SearchViewModel.備註.Trim()))
            {
                predicate_list = predicate_list.And(p => p.說明.Contains(SearchViewModel.備註.Trim()));
                predicateList = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.創建人員.Trim()))
            {
                predicate_list = predicate_list.And(p => p.執行人員.Contains(SearchViewModel.創建人員.Trim()));
                predicateList = true;
            }
             
            
            if (!String.IsNullOrEmpty(SearchViewModel.入庫日期起))
            {
                DateTime dateTime; 
                if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00" , out dateTime)==false)
                {
                    MaterialMessageBox.ShowError(@"執行日期起格式不正確");
                    return; 
                }
                predicate_list = predicate_list.And(p => p.執行日期 >= dateTime);
                predicateList = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
            {
                DateTime dateTime;
                if (DateTime.TryParse(SearchViewModel.入庫日期迄 + " 23:59:59" , out dateTime) == false)
                {
                    MaterialMessageBox.ShowError(@"執行日期迄格式不正確");
                    return; 
                }
                predicate_list = predicate_list.And(p => p.執行日期 <= dateTime);
                predicateList = true;
            }


            if (!String.IsNullOrEmpty(SearchViewModel.位置.Trim()))
            {                 
                predicate_list = predicate_list.And(p => p.變更前位置.Contains(SearchViewModel.位置.Trim()));
                predicateList = true;
            }


            if (!String.IsNullOrEmpty(SearchViewModel.管制碼.Trim()))
            {
                predicate_list = predicate_list.And(p => p.管制碼.Contains(SearchViewModel.管制碼.Trim()));
                predicateList = true;
            }
            
            chgLocListHistoryViewSource.Source = db.ChgLocListHistories.Where(predicate_list).ToList();

            if (db.ChgLocListHistories.Where(predicate_list).ToList().Count <= 0)
            {
                MaterialMessageBox.Show("查無資料", "通知");

            }

        }
        //選取不同工單 
       
        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            
          
            UpdateViewSource();

        }
    }
}
