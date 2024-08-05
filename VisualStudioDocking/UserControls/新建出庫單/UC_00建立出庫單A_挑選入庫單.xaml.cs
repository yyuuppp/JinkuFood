using BespokeFusion;
using LinqKit;
using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using VisualStudioDocking.ViewModel;
using static VisualStudioDocking.UserCnontrolVM.VM_00建立出庫單B;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單_A選取入庫單.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單A_挑選入庫單 : UserControl,INotifyPropertyChanged
    {
      
        public delegate void MyDelegate(object value);
        public event MyDelegate MySelectListEvent;
        public UC_00建立出庫單A_挑選入庫單()
        {
            InitializeComponent();
            DataContext = this; 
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
        private ICommand _searchCommand;

        public ICommand SearchCommand
        {
            get { return new DelegateCommand<object>(SearchStockInList); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private ICommand _ConfirmCommand;

        public ICommand ConfirmCommand
        {
            get { return new DelegateCommand<object>(onConfirmSelectListCommand); }
        }

        private ICommand _CancelCommand;

        public ICommand CancelCommand
        {
            get { return new DelegateCommand<object>(onCancelSelectListCommand); }
        }

        public ObservableCollection<StockInList> StockInListData { get; }
     = new ObservableCollection<StockInList>();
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

        private List<StockInList> loadFromStkIn(List<StockInList> Temp)
        {
           

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            var predicate_list = PredicateBuilder.True<StockInList>();
            Boolean predicateList = false;
            if (!String.IsNullOrEmpty(SearchViewModel.單號))
            {
                predicate_list = predicate_list.And(p => p.單號.Contains(SearchViewModel.單號));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶編號))
            {
                predicate_list = predicate_list.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱))
            {
                predicate_list = predicate_list.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.管制碼))
            {
                predicate_list = predicate_list.And(p => p.管制碼.Contains(SearchViewModel.管制碼));
                predicateList = true;
            }

            List<StockInList> list;
            if (predicateList)
            {
                list = db.StockInLists.Where(predicate_list).ToList();
            }
            else
            {
                list = db.StockInLists.ToList();
            }



            foreach (var l in list)
            {
                Temp.Add(l);
            }
            return Temp; 
        }
        private List<StockInList> loadFromStkInHistory(List<StockInList> Temp)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            var predicate_list = PredicateBuilder.True<StockInListHistory>();
            Boolean predicateList = false;
            if (!String.IsNullOrEmpty(SearchViewModel.單號))
            {
                predicate_list = predicate_list.And(p => p.單號.Contains(SearchViewModel.單號));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶編號))
            {
                predicate_list = predicate_list.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號));
                predicateList = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱))
            {
                predicate_list = predicate_list.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱));
                predicateList = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.管制碼))
            {
                predicate_list = predicate_list.And(p => p.管制碼.Contains(SearchViewModel.管制碼));
                predicateList = true;
            }


            List<StockInListHistory> list;
            if (predicateList)
            {
                list = db.StockInListHistories.Where(predicate_list).ToList();
            }
            else
            {
                list = db.StockInListHistories.ToList();
            }

            foreach (var l in list)
            {
                StockInListHistory hist = l as StockInListHistory;
                StockInList stkinlist = new StockInList(); 
                MyClone.CloneDifferentClass(hist, stkinlist);
                Temp.Add(stkinlist);
            }
            return Temp; 
        }

        private void SearchStockInList(object context)
        {
            //this is called when the button is clicked

            List<StockInList> Temp = new List<StockInList>();
            Temp =  loadFromStkIn(Temp);
            Temp =  loadFromStkInHistory(Temp); 
            Temp =   Temp.OrderBy(s => s.單號).ToList();
            StockInListData.Clear();
            
            foreach (var l in Temp)
            {
                StockInListData.Add(l);
            }

        }
        public Boolean resultSelectList = false;
        private void onConfirmSelectListCommand(object context)
        {
            if (gridStockInLists.SelectedItem == null)
            {
                MaterialMessageBox.ShowError("尚未選擇入庫單");
                return;
            }
            resultSelectList = true;
            MySelectListEvent(gridStockInLists.SelectedItem); 
            OnRequestClose(this, new EventArgs());
        }

        public event EventHandler OnRequestClose;


        private void onCancelSelectListCommand(object context)
        {
            resultSelectList = false;
            OnRequestClose(this, new EventArgs());
            //CloseWindowTrigger = true;
        }
        //public StockInList GetSelectedList()
        //{
        //    return SelectedList;
        //}

        //private bool closeWindowTrigger;

        ///// <summary>
        ///// Gets or Sets if the main window should be closed
        ///// </summary>
        //public bool CloseWindowTrigger
        //{
        //    get { return this.closeWindowTrigger; }
        //    set
        //    {
        //        this.closeWindowTrigger = value;
        //        NotifyPropertyChanged(nameof(CloseWindowTrigger));
        //    }
        //}

    }
}
