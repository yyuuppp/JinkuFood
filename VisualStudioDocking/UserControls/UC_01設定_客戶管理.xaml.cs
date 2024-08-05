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

namespace VisualStudioDocking.UserControls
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
            customerViewSource.Source = db.Customers.ToList();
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
                customerViewSource.Source = db.Customers.ToList();
                customerViewSource.View.Refresh();
            }
        }

        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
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

                    customerViewSource.Source = db.Customers.ToList();


                }
            }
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
                    customerViewSource.Source = db.Customers.ToList();
                    //vendorViewSource.View.Refresh(); 
                }
            }
        }
    }
}
