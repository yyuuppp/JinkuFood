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
    /// UC_01設定_人員管理.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_人員管理 : UserControl
    {
        private Employee selectedEmployee= new Employee();
        public Employee SelectedEmployee
        {
            get
            {
                return selectedEmployee;
            }
            set
            {
                selectedEmployee = value;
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

        CollectionViewSource employeeViewSource;
        public UC_01設定_人員管理()
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            employeeViewSource = ((CollectionViewSource)(FindResource("employeeViewSource")));
            employeeViewSource.Source = db.Employees.ToList();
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
                Title = "新增員工",
                Content = new UC_01設定_人員管理_新增員工(""),
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)window.ShowDialog();
            if (result == false)
            {
                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                employeeViewSource.Source = db.Employees.ToList();
                employeeViewSource.View.Refresh();
            }

        }


        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedEmployee== null)
            {
                MessageBox.Show("尚未選擇欲刪除的員工"); return;
            }
            else
            {
                MessageBoxResult dr = MessageBox.Show("確定刪除員工[" + SelectedEmployee.姓名 + "]?", "警告!", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (dr == MessageBoxResult.Yes)
                {


                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                    Employee todeleted = db.Employees.Where(s => s.工號.Equals(SelectedEmployee.工號)).FirstOrDefault();

                    db.Employees.Remove(todeleted);
                    db.SaveChanges();

                    employeeViewSource.Source = db.Employees.ToList();


                }
            }
        }

        private void UpdateCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedEmployee == null)
            {
                MessageBox.Show("尚未選擇欲修改的員工"); return;
            }
            else
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);




                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "修改員工資料",

                    Content = new UC_01設定_人員管理_新增員工(SelectedEmployee.工號),


                    SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                };

                bool result = (bool)window.ShowDialog();
                if (result == false)
                {
                    db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    employeeViewSource.Source = db.Employees.ToList();
                    //vendorViewSource.View.Refresh(); 
                }
            }
        }

    }
}
