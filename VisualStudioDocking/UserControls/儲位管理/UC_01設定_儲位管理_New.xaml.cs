using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Printing;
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


namespace VisualStudioDocking.UserControls.儲位管理
{
    /// <summary>
    /// UC_01設定_儲位管理_New.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_儲位管理_New : System.Windows.Controls.UserControl, INotifyPropertyChanged
    {
        

        private Loc selectedLoc = new Loc();
        public Loc SelectedLoc
        {
            get
            {
                return selectedLoc;
            }
            set
            {
                selectedLoc = value;
                NotifyPropertyChanged();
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

        //view會被filter 
        CollectionViewSource locViewSource;

        //給paging使用filtered 過的資料去分頁 
        //List<Loc> loclist; 

        //放全部的資料  給filtereddatagrid去產生filter欄位 
        public ObservableCollection<Object> _MyCol = new ObservableCollection<Object>();
        public ObservableCollection<Object> MyCol
        {
            get
            {
                return _MyCol;
            }
            set
            {
                if (value != _MyCol)
                {
                    _MyCol = value;
                    NotifyPropertyChanged("MyCol");
                }
            }
        }

        public UC_01設定_儲位管理_New()
        {
            InitializeComponent();


            UpdateView();
            DataContext = this;
            
          //  FilterDataGrid.OriginalSource = MyCol;

            // initialNumOfRec();

            //locViewSource的source變 不會呼叫 , 但是 CollectionViewSource 被filter會呼叫 
            FilterDataGrid.CollectionViewSource.CollectionChanged += (s, e) =>
            {                              
                //Debugger.Break();
            };

            FilterDataGrid.CollectionViewSource.CollectionChanged  += 
                new NotifyCollectionChangedEventHandler(ThisIsCalledWhenPropertyIsChanged);

          //  initialNumOfRec();
            //failed  
            //var dpd = DependencyPropertyDescriptor.FromProperty(ItemsControl.ItemsSourceProperty, typeof(System.Windows.Controls.DataGrid));
            //if (dpd != null)
            //{
            //    dpd.AddValueChanged(FilterDataGrid, ThisIsCalledWhenPropertyIsChanged);
            //}
        }

        private void ThisIsCalledWhenPropertyIsChanged(object sender, EventArgs e)
        {
         //   Navigate((int)PagingMode.First);
                // Debugger.Break();
                // var filteredItems = FilterDataGrid.CollectionViewSource.Cast<Loc>();
                //loclist.Clear();
                //loclist.AddRange(filteredItems);
                //   MyCol.Add(filteredItems);

                // initialNumOfRec();
        }

        

        //總量有增加或刪除 
        private void UpdateView() 
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));           
            locViewSource.Source = db.Locs.ToList();
            //MyCol.AddRange(db.Locs.ToList());
            // loclist = db.Locs.ToList();

        }
        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {           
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

                UpdateView();
                //TaiJinnEntities _db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                //locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
                //_db.Locs.Load();
                //locViewSource.Source = _db.Locs.Local;
            }    

        }
        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
             

            if (selectedLoc == null || selectedLoc.位置 == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲刪除的物料"); return;
            }
            else
            {

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);


                if (db.Materials.Where(s => s.位置.Equals(selectedLoc.位置) && s.數量 > 0).Any())
                {
                    MaterialMessageBox.ShowError("此儲位尚有物料,不可清除!");
                    return;
                }

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                if (db.StockInListPallets.Where(s => s.位置.Equals(selectedLoc.位置) && !s.狀態.Equals(已取消)).Any())
                {
                    MaterialMessageBox.ShowError("入庫單欲使用此儲位,不可清除!"); return;
                }
                Loc todeleted = db.Locs.Where(s => s.位置.Equals(selectedLoc.位置)).FirstOrDefault();

                db.Locs.Remove(todeleted);
                db.SaveChanges();

                UpdateView(); 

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

        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var index = e.Row.GetIndex() + 1;
            e.Row.Header = $"{index}";
        }

        #region Pagination 

        private void initialNumOfRec()
        {
            cbNumberOfRecords.Items.Add("10");
            cbNumberOfRecords.Items.Add("20");
            cbNumberOfRecords.Items.Add("30");
            cbNumberOfRecords.Items.Add("50");
            cbNumberOfRecords.Items.Add("100");
            cbNumberOfRecords.SelectedItem = 100; 
        }
        int pageIndex = 1;
        private int numberOfRecPerPage;
        //To check the paging direction according to use selection.
        private enum PagingMode { First = 1, Next = 2, Previous = 3, Last = 4, PageCountChange = 5 };

        private void btnFirst_Click(object sender, System.EventArgs e)
        {
            Navigate((int)PagingMode.First);
        }

        private void btnNext_Click(object sender, System.EventArgs e)
        {
            Navigate((int)PagingMode.Next);

        }


        private void btnPrev_Click(object sender, RoutedEventArgs e)
        {
            Navigate((int)PagingMode.Previous);
        }
        private void btnLast_Click(object sender, System.EventArgs e)
        {
            Navigate((int)PagingMode.Last);
        }

        private void cbNumberOfRecords_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Navigate((int)PagingMode.PageCountChange);
        }

        private void Navigate(int mode)
        {
            List<Loc> filteredItems = (List<Loc>)FilterDataGrid.CollectionViewSource.SourceCollection;// .Cast<Loc>();
            int count;
            switch (mode)
            {
                case (int)PagingMode.Next:
                    btnPrev.IsEnabled = true;
                    btnFirst.IsEnabled = true;

                    if (filteredItems.Count >= (pageIndex * numberOfRecPerPage))
                    {
                        if (filteredItems.Skip(pageIndex * numberOfRecPerPage).Take(numberOfRecPerPage).Count() == 0)
                        {
                            //locViewSource.Source = null;
                            locViewSource.Source = filteredItems.Skip((pageIndex * numberOfRecPerPage) - numberOfRecPerPage).Take(numberOfRecPerPage);
                            count = (pageIndex * numberOfRecPerPage) + (filteredItems.Skip(pageIndex * numberOfRecPerPage).Take(numberOfRecPerPage)).Count();
                        }
                        else
                        {
                            //locViewSource.Source = null;
                            locViewSource.Source = filteredItems.Skip(pageIndex * numberOfRecPerPage).Take(numberOfRecPerPage);
                            count = (pageIndex * numberOfRecPerPage) + (filteredItems.Skip(pageIndex * numberOfRecPerPage).Take(numberOfRecPerPage)).Count();
                            pageIndex++;
                        }

                        lblpageInformation.Content = count + " of " + filteredItems.Count;
                    }

                    else
                    {
                        btnNext.IsEnabled = false;
                        btnLast.IsEnabled = false;
                    }

                    break;
                case (int)PagingMode.Previous:
                    btnNext.IsEnabled = true;
                    btnLast.IsEnabled = true;
                    if (pageIndex > 1)
                    {
                        pageIndex -= 1;
                       // locViewSource.Source = null;
                        if (pageIndex == 1)
                        {
                            locViewSource.Source = filteredItems.Take(numberOfRecPerPage);
                            count = filteredItems.Take(numberOfRecPerPage).Count();
                            lblpageInformation.Content = count + " of " + filteredItems.Count;
                        }
                        else
                        {
                            locViewSource.Source = filteredItems.Skip(pageIndex * numberOfRecPerPage).Take(numberOfRecPerPage);
                            count = Math.Min(pageIndex * numberOfRecPerPage, filteredItems.Count);
                            lblpageInformation.Content = count + " of " + filteredItems.Count;
                        }
                    }
                    else
                    {
                        btnPrev.IsEnabled = false;
                        btnFirst.IsEnabled = false;
                    }
                    break;

                case (int)PagingMode.First:
                    pageIndex = 2;
                    Navigate((int)PagingMode.Previous);
                    break;
                case (int)PagingMode.Last:
                    pageIndex = (filteredItems.Count / numberOfRecPerPage);
                    Navigate((int)PagingMode.Next);
                    break;

                case (int)PagingMode.PageCountChange:
                    pageIndex = 1;
                    numberOfRecPerPage = Convert.ToInt32(cbNumberOfRecords.SelectedItem);
                   // locViewSource.Source = null;
                    locViewSource.Source = filteredItems.Take(numberOfRecPerPage);
                    count = (filteredItems.Take(numberOfRecPerPage)).Count();
                    lblpageInformation.Content = count + " of " + filteredItems.Count;
                    btnNext.IsEnabled = true;
                    btnLast.IsEnabled = true;
                    btnPrev.IsEnabled = true;
                    btnFirst.IsEnabled = true;
                    break;
            }
        }


        #endregion
    }
}
