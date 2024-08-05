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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_01設定_廠商設定.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_廠商管理 : UserControl
    {


        private Vendor selectedVendor = new Vendor();
        public Vendor SelectedVendor
        {
            get
            {
                return selectedVendor;
            }
            set
            {
                selectedVendor = value;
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

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);



            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "新增廠商",
                Content = new UC_01設定_廠商管理_新增廠商(""),
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)window.ShowDialog();
            if (result == false)
            {
                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                vendorViewSource.Source = db.Vendors.ToList();
                vendorViewSource.View.Refresh();
            }

        }

        // Cancels any input into the new customer form  


        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedVendor == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲刪除的廠商"); return;
            }
            else
            {
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定刪除廠商[" + SelectedVendor.廠商名稱 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },
                };

                msg.Show();
                MessageBoxResult results = msg.Result;

                if (results == MessageBoxResult.OK)
                {
                     
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                    Vendor todeleted = db.Vendors.Where(s => s.廠商編號.Equals(SelectedVendor.廠商編號)).FirstOrDefault();

                    db.Vendors.Remove(todeleted);
                    db.SaveChanges(); 

                    vendorViewSource.Source = db.Vendors.ToList();
                        
                   
                }
            }

        }


        CollectionViewSource vendorViewSource;
        public UC_01設定_廠商管理()
        {
            InitializeComponent();

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource")));
            vendorViewSource.Source = db.Vendors.ToList();
            DataContext = this;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void UpdateCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedVendor == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲修改的廠商"); return;
            }
            else
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);




                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "修改廠商資料",

                    Content = new UC_01設定_廠商管理_新增廠商(SelectedVendor.廠商編號),


                    SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                };

                bool result = (bool)window.ShowDialog();
                if (result == false)
                {
                    db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    vendorViewSource.Source = db.Vendors.ToList();
                    //vendorViewSource.View.Refresh(); 
                }
            }
        }

    }
}
