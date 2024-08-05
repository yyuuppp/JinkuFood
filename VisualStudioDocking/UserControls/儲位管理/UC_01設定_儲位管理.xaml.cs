using BespokeFusion;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
 
using VisualStudioDocking.Model;
using VisualStudioDocking.UserControls.儲位管理;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_01設定_儲位管理.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_儲位管理 : System.Windows.Controls.UserControl, INotifyPropertyChanged
    {

        MyPagedCollectionView2 view2;
        public MyPagedCollectionView2 View2
        {
            get
            {
                if (view2 == null)
                {
                    view2 = new MyPagedCollectionView2() { PageSize = 10 };
                    view2.SetCount(25000000);
                }

                return view2;
            }
        }

        private int itemCount;
        public int ItemCount
        {
            get { return this.itemCount; }
            set
            {
                this.itemCount = value;
                NotifyPropertyChanged("ItemCount");
            }
        }
        private int pageSize;
        public int PageSize
        {
            set
            {
                this.pageSize = value;
                NotifyPropertyChanged("PageSize");
            }
            get
            {
                return this.pageSize;
            }
        }

        private int pageIndex; 
        public int PageIndex
        {
            set { 
                this.pageIndex = value; 
                NotifyPropertyChanged("PageIndex"); }
            get { 
                return this.pageIndex; 
            }
        }


        MyPagedCollectionView view;
        public MyPagedCollectionView View
        {
            get
            {
                if (view == null)
                {
                    view = new MyPagedCollectionView() { PageSize = 10 };
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    int count = db.Locs.Count();
                    view.SetCount(count);

                    //view = new MyPagedCollectionView() { PageSize = 10 };
                    //view.SetCount(25000000);
                }
                return view;
            }
            set
            {
                view = value;
                NotifyPropertyChanged("View");
            }
        }
        private Loc selectedOne = new Loc();
        public Loc SelectedOne
        {
            get
            {
                return selectedOne;
            }
            set
            {
                selectedOne = value;
                NotifyPropertyChanged("SelectedOne");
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
        
        //CollectionViewSource locViewSource;

        public UC_01設定_儲位管理()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void UpdateView()
        {
            //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
            //db.Locs.Load();
            //locViewSource.Source = db.Locs.Local;
        }
        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            int old = PageIndex;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "新增儲位",
                Content = new UC_01設定_儲位管理_新增儲位(),
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)window.ShowDialog();
            if (result == true)
            {
                View = null; 

                //TaiJinnEntities _db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
                //_db.Locs.Load();
                //locViewSource.Source = _db.Locs.Local;
                NotifyPropertyChanged("View");
                PageIndex = old;
            }

        }
        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            int old = PageIndex; 

            if (SelectedOne == null || SelectedOne.位置 == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲刪除的物料"); return;
            }
            else
            {
                
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


                if (db.Materials.Where(s => s.位置.Equals(SelectedOne.位置) && s.數量 > 0).Any())
                {
                    MaterialMessageBox.ShowError("此儲位尚有物料,不可清除!"); 
                    return;
                }

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                if (db.StockInListPallets.Where(s => s.位置.Equals(SelectedOne.位置) && !s.狀態.Equals(已取消)).Any())
                {
                    MaterialMessageBox.ShowError("入庫單欲使用此儲位,不可清除!"); return;
                }
                Loc todeleted = db.Locs.Where(s => s.位置.Equals(SelectedOne.位置)).FirstOrDefault();

                db.Locs.Remove(todeleted);
                db.SaveChanges();
                
                View = null;
                NotifyPropertyChanged("View");
                
                int totals = ( ItemCount / PageSize ) -1 ;                
                int b = ItemCount % PageSize;
                if (b > 0 )
                {
                    totals++; 
                }                
                if (old > totals)
                {
                    old--; 
                } 
                PageIndex = old;

                //}
            }
        }

        private void AddFromFileCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定要上傳儲位檔案? " },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },
            };

            msg.Show();
            MessageBoxResult results = msg.Result;

            if (results == MessageBoxResult.Cancel) return;

            msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "先將舊儲位全部刪除?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "刪除舊儲位" },
                BtnCancel = { Content = "保留舊儲位" },
            };

            msg.Show();
            if (results == MessageBoxResult.OK)
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var locs = db.Locs.ToList();
                db.Locs.RemoveRange(locs);
                db.SaveChanges();
            }

            System.Windows.Forms.OpenFileDialog dialog = new System.Windows.Forms.OpenFileDialog();
            dialog.Title = "Select file";
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "xls files (*.*)|*.xls;*.xlsx";


            // Show open file dialog box
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // Open document
                string filename = dialog.FileName;
                var window = new WN_01設定_儲位管理_導入檔案(filename);
                window.ShowDialog();

                NotifyPropertyChanged("View");
            }

            //Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
            //TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //Window window = new Window
            //{
            //    Name = "ProgressBarWindow",
            //    Icon = BitmapFrame.Create(iconUri),
            //    Title = "選擇檔案上傳",
            //    Content = new VisualStudioDocking.UserControlTools.UC_ProgressBar(),
            //    SizeToContent = SizeToContent.WidthAndHeight,
            //    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
            //};

            ////bool result = (bool)
            //bool result = (bool)window.ShowDialog();
            //if (result == false)
            //{
            //    db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //    materialInfoViewSource.Source = db.MaterialInfoes.ToList();
            //    //vendorViewSource.View.Refresh(); 
            //}
        }
    }
}
