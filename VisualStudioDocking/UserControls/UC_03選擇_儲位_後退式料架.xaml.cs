using BespokeFusion;
using EntityFramework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Contexts;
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
using System.Xml.Linq;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.View;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_03_選擇儲位.xaml 的互動邏輯
    /// </summary>
    public partial class UC_03選擇_儲位_後退式料架 : UserControl, INotifyPropertyChanged
    {

        public class myLoc 
        {
            public String 儲架 { get; set; }
            public int 儲架深度 { get; set; }
            public int 儲架已用 { get; set; }

            public String 倉 { get; set; }
            public int 層 { get; set; } 

            public myLoc(String _儲架, int _儲架深度, int _儲架已用, String _倉, int _層)
            {
                儲架 = _儲架;  儲架深度 = _儲架深度; 儲架已用 = _儲架已用;
                倉 = _倉; 層 = _層; 
            }
            public myLoc() { } 
        };

        ObservableCollection<myLoc> LocList = new ObservableCollection<myLoc>();

       
        public myLoc selectedLoc = new myLoc();
        public myLoc SelectedLoc
        {
            get
            {
                return selectedLoc;
            }
            set
            {
                selectedLoc = value;
                if (value != null)
                    所選儲位 = value.儲架;
                NotifyPropertyChanged();
            }
        }

        private String _MySelected倉別 = "";
        public String MySelected倉別
        {
            get
            {
                return _MySelected倉別;
            }
            set
            {
                _MySelected倉別 = value;
                NotifyPropertyChanged("MySelected倉別");
            }
        }
        private int _MySelected層別 = -1;
        public int MySelected層別
        {
            get
            {
                return _MySelected層別;
            }
            set
            {
                _MySelected層別 = value;
                NotifyPropertyChanged("MySelected層別");
            }
        }


        private String _所選儲位 = "";
        public String 所選儲位
        {
            get
            {
                return _所選儲位;
            }
            set
            {
                _所選儲位 = value; 
                if (FilterDataGrid.ItemsSource.GetEnumerator() != null)
                {
                    foreach(var v in  FilterDataGrid.ItemsSource)
                    {
                        if  (((myLoc)v).儲架.Equals(所選儲位)) {
                            FilterDataGrid.SelectedItem = v; 
                        }
                    }
                }
                NotifyPropertyChanged("所選儲位");
            }
        }

        private String _說明 = ""; 
        public String 說明
        {
            get
            {
                return _說明; 
            }
            set
            {
                _說明= value;
                NotifyPropertyChanged("說明");
            }
        }
        //https://stackoverflow.com/questions/1934935/wpf-using-multiple-filters-on-the-same-listcollectionview
        //GroupFilter gf = new GroupFilter();

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

         
        CollectionViewSource palletViewSource;
        CollectionViewSource locViewSource;

        CollectionViewSource 倉ViewSource;
        CollectionViewSource 層ViewSource;

        StockInListPallet pallet = null;
        StockInListMaterial material = null;
        ChgLocList chgList = null; 

        public ChgLocList ChgList()
        {
            return chgList; 
        }
        public StockInListMaterial Material()
        { return material; }    
        public StockInListPallet Pallet() { return pallet; } 

        //for 入庫使用 
        public UC_03選擇_儲位_後退式料架(StockInListPallet pallet)
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            palletViewSource = ((CollectionViewSource)(FindResource("palletViewSource")));
            palletViewSource.Source = db.StockInListPallets.Where(s => s.物料編號.Equals(pallet.物料編號)).ToList();

            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
             

            倉ViewSource = ((CollectionViewSource)(FindResource("倉ViewSource")));
            層ViewSource = ((CollectionViewSource)(FindResource("層ViewSource")));

            倉ViewSource.Source = db.Locs.Select(s=>s.倉).Distinct().OrderBy(s => s).ToList();

            cbo倉別.SelectedIndex = -1; 
            DataContext = this;
            this.pallet = pallet;
        }

        public UC_03選擇_儲位_後退式料架(StockInListMaterial material)
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            palletViewSource = ((CollectionViewSource)(FindResource("palletViewSource")));
            palletViewSource.Source = db.StockInListPallets.Where(s => s.物料編號.Equals(material.物料編號)).ToList();

            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
            

            倉ViewSource = ((CollectionViewSource)(FindResource("倉ViewSource")));
            層ViewSource = ((CollectionViewSource)(FindResource("層ViewSource")));

            var temp = db.Locs.Select(s => s.倉).Distinct().ToList();
            倉ViewSource.Source = db.Locs.Select(s => s.倉).Distinct().OrderBy(s => s).ToList();

            cbo倉別.SelectedIndex = -1;

            DataContext = this;
            this.material = material;
            
        }

        //for 挪位作業使用 
        public UC_03選擇_儲位_後退式料架(ChgLocList list)
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
          

            倉ViewSource = ((CollectionViewSource)(FindResource("倉ViewSource")));
            層ViewSource = ((CollectionViewSource)(FindResource("層ViewSource")));

            倉ViewSource.Source = db.Locs.Select(s => s.倉).Distinct().OrderBy(s => s).ToList();

            cbo倉別.SelectedIndex = -1;
            DataContext = this;

            sp庫存位置.Visibility = Visibility.Collapsed;
           
            //所選儲位 = list.變更後位置;
            //說明 = list.說明; 
        }
        public UC_03選擇_儲位_後退式料架()
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
          

            倉ViewSource = ((CollectionViewSource)(FindResource("倉ViewSource")));
            層ViewSource = ((CollectionViewSource)(FindResource("層ViewSource")));

            //https://blog.miniasp.com/post/2013/11/07/Entity-Framework-and-Primary-Keys-on-Views
            
            var a = db.Locs.Select(s => s.倉).Distinct().OrderBy(s => s).ToList();
            
            倉ViewSource.Source = a;
            cbo倉別.SelectedIndex = -1;

            DataContext = this;

            sp庫存位置.Visibility = Visibility.Collapsed;
                     
        }
       

    
        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.DialogResult = false;
            myWindow.Close();
        }

       

     

        
        private void 倉別SelectionChangedCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if ((String.IsNullOrEmpty(MySelected倉別)) == false)
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var 層別 =  db.Locs.Where(s=>s.倉.Equals(MySelected倉別)).Select(s=>s.層).Distinct().OrderBy(s=>s).ToList();
                層ViewSource.Source = 層別;
            }
             
            
            //LocList = db.Locs.Where(s => s.倉.Equals(MySelected倉別) && s.層 == MySelected層別).ToList();

            //locViewSource.Source = LocList;

            //SQLDB db = new SQLDB();
            //tbLoc = db.GetLoc(MySelected倉別, MySelected層別); 

            //locViewSource.Source = tbLoc;

            //gf.AddFilter(filter倉別);
            //CollectionViewSource.GetDefaultView(locViewSource).Filter = gf.Filter;
            //CollectionViewSource.GetDefaultView(locViewSource).Refresh(); 
        }

        private void 層別SelectionChangedCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
             
        }

        
       
    
        private void tb所選儲位_TextChanged(object sender, TextChangedEventArgs e)
        {

            //if (String.IsNullOrEmpty(MySelected倉別) || MySelected層別 == -1)
            //{
            //    MaterialMessageBox.Show("請先點選倉別/層別"); return; 
            //}
             
            //var input = tb所選儲位.Text;
            //if (input.Length > _currentInput.Length && input != _currentSuggestion)
            //{
            //    _currentSuggestion = LocList.Select(s=>s.位置).FirstOrDefault(x => x.StartsWith(input));
            //    if (_currentSuggestion != null)
            //    {
            //        _currentText = _currentSuggestion;
            //        _selectionStart = input.Length;
            //        _selectionLength = _currentSuggestion.Length - input.Length;

            //        tb所選儲位.Text = _currentText;
            //        tb所選儲位.Select(_selectionStart, _selectionLength);
            //    }
            //}
            //_currentInput = input;
        }

        private void ButtonSearch_Click(object sender, RoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(MySelected倉別) || MySelected層別 == -1)
            {
                MaterialMessageBox.ShowError("請先選擇倉別與層別"); return;
            }

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //var q = db.Locs.Where(s => s.倉.Equals(MySelected倉別) && s.層 == MySelected層別)
            //     .GroupBy(item => new myLoc {

            //         儲架 = item.儲架,
            //         儲架深度 = (int)item.儲架深度,
            //         儲架已用 = (int)item.儲架已用,
            //         倉 = (String) item.倉, 
            //         層 = (int)item.層 })
            //    .ToDictionary(group => group.Key, group => group.ToList());

            //LocList.Clear(); 

            //foreach (var k in q.Keys)
            //{
            //    LocList.Add(k ); 
            //}

            
            
            locViewSource.Source = db.LocDetailViews.ToList();

        }

        private void ButtonOK_Click(object sender, RoutedEventArgs e)
        {
            try
            {
              

                if (String.IsNullOrEmpty(所選儲位))
                {
                    MaterialMessageBox.ShowError(@"尚未選擇儲位");
                    return;
                }
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                if (db.Locs.Where(s => s.儲架.Equals(所選儲位)).Any() == false)
                {
                    MaterialMessageBox.ShowError(@"此儲位[" + 所選儲位 + "]不存在");
                    return;
                }

                if (pallet != null)
                {
                    pallet.位置 = 所選儲位;
                }

                if (material != null)
                {
                    material.預設儲位位置 = 所選儲位;
                }
                if (chgList != null)
                {
                    chgList.說明 = 說明;
                    chgList.變更後位置 = 所選儲位;
                }

                var myWindow = Window.GetWindow(this);
                myWindow.DialogResult = true;
                myWindow.Close();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
    }
}
