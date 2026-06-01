using BespokeFusion;
using LinqKit;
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
using VisualStudioDocking.UserControls.建立入庫單;
using VisualStudioDocking.View;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_03_選擇儲位.xaml 的互動邏輯
    /// </summary>
    public partial class UC_03選擇_儲位 : UserControl, INotifyPropertyChanged
    {
        private String _所選倉 = "";
        public String 所選倉
        {
            get
            {
                return _所選倉;
            }
            set
            {
                _所選倉 = value;
                NotifyPropertyChanged("所選倉");
            }
        }

        private String _所選層 = "";
        public String 所選層
        {
            get
            {
                return _所選層;
            }
            set
            {
                _所選層 = value;
                NotifyPropertyChanged("所選層");
            }
        }

        private String _所選行 = "";
        public String 所選行
        {
            get
            {
                return _所選行;
            }
            set
            {
                _所選行 = value;
                NotifyPropertyChanged("所選行");
            }
        }
        private String _所選列 = "";
        public String 所選列
        {
            get
            {
                return _所選列;
            }
            set
            {
                _所選列 = value;
                NotifyPropertyChanged("所選列");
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
                NotifyPropertyChanged("所選儲位");
            }
        }

        private LocDetailView _SelectedLoc; 
        public LocDetailView SelectedLoc
        {
            get
            {
                return _SelectedLoc; 
            }
            set
            {
                _SelectedLoc = value;
                所選儲位 = _SelectedLoc.位置; 
                NotifyPropertyChanged("SelectedLoc");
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

        //public ObservableCollection<Loc> LocData { get; set; }
        //    = new ObservableCollection<Loc>();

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
        public UC_03選擇_儲位(StockInListPallet pallet)
        {
            InitializeComponent();

            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //palletViewSource = ((CollectionViewSource)(FindResource("palletViewSource")));
                //palletViewSource.Source = db.Locs.Where(s => s.物料編號.Equals(pallet.物料編號)).ToList();

                locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
                var test = db.LocDetailViews
                            .Select(x => new
                            {
                                x.位置,
                                x.儲架,
                                x.背景色,
                                x.儲架深度,
                                x.idROW,
                                x.倉,
                                x.層,
                                x.行,
                                x.列,
                                x.標籤,
                                x.物料編號,
                                x.狀態,
                                x.儲架已用,
                                x.入庫編號,
                                x.idCOL,

                            })
                            .ToList();

                var obj = FindResource("locViewSource");
                if (obj == null)
                {
                    MessageBox.Show("找不到資源 locViewSource");
                    return;
                }

                locViewSource = obj as CollectionViewSource;
                if (locViewSource == null)
                {
                    MessageBox.Show("locViewSource 不是 CollectionViewSource");
                    return;
                }

                if (db == null)
                {
                    MessageBox.Show("db 是 null");
                    return;
                }

                if (db.LocDetailViews == null)
                {
                    MessageBox.Show("db.LocDetailViews 是 null");
                    return;
                }

                var list = db.LocDetailViews.ToList();
                if (list == null)
                {
                    MessageBox.Show("查詢結果 list 是 null");
                    return;
                }

                locViewSource.Source = list;

                DataContext = this;
                this.pallet = pallet;
                sp庫存位置.Visibility = Visibility.Visible;
                sp說明.Visibility = Visibility.Collapsed;

            }catch(Exception ex)
            {
                LogWriter.ShowFullException(ex);
            }
        }

        public UC_03選擇_儲位(StockInListMaterial material)
        {
            InitializeComponent();
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //palletViewSource = ((CollectionViewSource)(FindResource("palletViewSource")));
                //palletViewSource.Source = db.StockInListPallets.Where(s => s.物料編號.Equals(material.物料編號)).ToList();

                locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
                locViewSource.Source = db.LocDetailViews.ToList();

                DataContext = this;
                this.material = material;
                sp庫存位置.Visibility = Visibility.Visible;
                sp說明.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex);
            }
        }

        //for 挪位作業使用 
        public UC_03選擇_儲位(ChgLocList list)
        {
            InitializeComponent();
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
                locViewSource.Source = db.LocDetailViews.ToList();

                DataContext = this;

                sp庫存位置.Visibility = Visibility.Visible;
                sp說明.Visibility = Visibility.Collapsed;
                所選儲位 = list.變更後位置;
                說明 = list.說明;
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex);
            }
        }
        public UC_03選擇_儲位()
        {
            InitializeComponent();
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
                locViewSource.Source = db.LocDetailViews.ToList();

                DataContext = this;

                sp庫存位置.Visibility = Visibility.Visible;
                sp說明.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex);
            }
        }
       

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (String.IsNullOrEmpty(所選儲位))
                {
                    MaterialMessageBox.ShowError(@"尚未選擇儲位");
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
                LogWriter.ShowFullException(ex);
            }
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.DialogResult = false;
            myWindow.Close();
        }

        private void ButtonNo_Click(object sender, RoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.DialogResult = true;
            所選儲位 = "";
            if (pallet != null)
            {
                pallet.位置 = 所選儲位;
            }
            myWindow.Close();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                cbo倉別.ItemsSource = db.Locs.Select(s => s.倉).Distinct().ToList();
                cbo層別.ItemsSource = db.Locs.Select(s => s.層).Distinct().ToList();
                cbo行別.ItemsSource = db.Locs.Select(s => s.行).Distinct().ToList();
                cbo列別.ItemsSource = db.Locs.Select(s => s.列).Distinct().ToList();

            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex);
            }
        }

        private void Button_Search(object sender, RoutedEventArgs e)
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                var predicate_loc = PredicateBuilder.True<LocDetailView>();

                Boolean predicateLoc = false;

                String 倉 = cbo倉別.Text.Trim();
                String 層 = cbo層別.Text.Trim();
                String 行 = cbo行別.Text.Trim();
                String 列 = cbo列別.Text.Trim();


                if (!String.IsNullOrEmpty(倉)) //相等 
                {
                    predicate_loc = predicate_loc.And(p => p.倉 == 倉);
                    predicateLoc = true;
                }
                if (!String.IsNullOrEmpty(層)) //相等 
                {
                    int i層 = int.Parse(層);
                    predicate_loc = predicate_loc.And(p => p.層 == i層);
                    predicateLoc = true;
                }
                if (!String.IsNullOrEmpty(行)) //相等 
                {
                    int i行 = int.Parse(行);
                    predicate_loc = predicate_loc.And(p => p.行 == i行);
                    predicateLoc = true;
                }
                if (!String.IsNullOrEmpty(列)) //相等 
                {
                    int i列 = int.Parse(列);
                    predicate_loc = predicate_loc.And(p => p.列 == i列);
                    predicateLoc = true;
                }
                var filteredLocs = db.LocDetailViews.Where(predicate_loc).ToList();
                palletViewSource = ((CollectionViewSource)(FindResource("palletViewSource")));
                palletViewSource.Source = filteredLocs;
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex);
            }
        }
         
        private void Button圖選儲位_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                U查顯示儲位總表 win = new U查顯示儲位總表(true);

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


                Window pickLoc = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "圖選儲位",
                    Content = win,
                    //SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                };

                bool result = (bool)pickLoc.ShowDialog();
                if (result == true)
                {
                    所選儲位 = win.點選儲位;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex);
            }
        }
    }
}
