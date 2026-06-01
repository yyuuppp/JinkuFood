using BespokeFusion;
using System;
using System.Collections.Generic;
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
using VisualStudioDocking.UserControls.儲位管理.後退式料架;

namespace VisualStudioDocking.UserControls.客戶管理
{
    /// <summary>
    /// UC_01設定_客戶設定.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_客戶管理 : UserControl
    {
        private Customer selectedCustomer = new Customer();
        public Customer SelectedCustomer
        {
            get
            {
                return selectedCustomer;
            }
            set
            {
                selectedCustomer = value;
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

        CollectionViewSource customerViewSource;
        public UC_01設定_客戶管理()
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));
            var a = db.Customers.OrderBy(s=>s.客戶編號).ToList(); 
            customerViewSource.Source = db.Customers.OrderBy(s => s.客戶編號).ToList();
            DataContext = this;
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);



            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "新增客戶",
                Content = new UC_01設定_客戶管理_新增客戶(""),
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)window.ShowDialog();
            if (result == false)
            {
                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                customerViewSource.Source = db.Customers.OrderBy(s => s.客戶編號).ToList();
                customerViewSource.View.Refresh();
            }
        }

        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (SelectedCustomer == null)
                {
                    MessageBox.Show("尚未選擇欲刪除的客戶"); return;
                }
                else
                {
                    MessageBoxResult dr = MessageBox.Show("確定刪除客戶[" + SelectedCustomer.客戶名 + "]?", "警告!", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    if (dr == MessageBoxResult.Yes)
                    {

                        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                        Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                        Customer todeleted = db.Customers.Where(s => s.客戶編號.Equals(SelectedCustomer.客戶編號)).FirstOrDefault();

                        db.Customers.Remove(todeleted);
                        db.SaveChanges();

                        customerViewSource.Source = db.Customers.OrderBy(s => s.客戶編號).ToList();

                    }
                }
            } catch(Exception ex)
            {
                MessageBox.Show(ex.Message); 
            }
        }

        private void ImportCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定要上傳客戶檔案? " },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },
            };

            msg.Show();
            MessageBoxResult results = msg.Result;

            if (results == MessageBoxResult.Cancel) return;

            msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "先將舊客戶全部刪除?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "刪除" },
                BtnCancel = { Content = "保留" },
            };

            msg.Show();
            if (results == MessageBoxResult.OK)
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var customers = db.Customers.ToList();
                db.Customers.RemoveRange(customers);

                db.SaveChanges();
                customerViewSource.Source = null;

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
                var window = new WN_01設定_客戶管理_導入檔案(filename);
                window.LoadingSuccessEvent += RefreshCustomerTable;
                window.ShowDialog();

                NotifyPropertyChanged("View");
            }
            
             
        }
        public void RefreshCustomerTable(object sender, EventArgs e)
        {
             

            App.Current.Dispatcher.Invoke(delegate {
                UpdateView();
                //Navigate((int)PagingMode.First);
            });

        }
        private void UpdateView()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));     
            var temp = db.Customers.ToList();
            customerViewSource.Source = db.Customers.OrderBy(s=>s.客戶編號).ToList();
            
        }
        private void UpdateCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedCustomer == null)
            {
                MessageBox.Show("尚未選擇欲修改的客戶"); return;
            }
            else
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);




                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "修改客戶資料",

                    Content = new UC_01設定_客戶管理_新增客戶(SelectedCustomer.客戶編號),


                    SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                };

                bool result = (bool)window.ShowDialog();
                if (result == false)
                {
                    db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    customerViewSource.Source = db.Customers.OrderBy(s=>s.客戶編號).ToList();
                    //vendorViewSource.View.Refresh(); 
                }
            }
        }
    }
}
