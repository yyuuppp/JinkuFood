using BespokeFusion;
using Prism.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security;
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
    /// UC_01設定_人員管理_新增員工.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_人員管理_新增員工 : UserControl
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        public ObservableCollection<String> 權限列表 { get; set; } 

        String 工號 = "";

        private Employee employee = new Employee();
        public Employee Employee
        {
            get
            {
                return employee;
            }
            set
            {
                employee = value;
                NotifyPropertyChanged();
            }
        }

        private SecureString _SecurePassword; 
        public SecureString SecurePassword { 
            get { return _SecurePassword; }  
            set { _SecurePassword = value; NotifyPropertyChanged(); } }


        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public UC_01設定_人員管理_新增員工(String 工號)
        {
            var groups = db.EmployeeGroups.Select(s=>s.群組名稱).Distinct().ToList();
            權限列表 = new ObservableCollection<String>(); 
            foreach (var group in groups)
            {
                權限列表.Add(group.ToString()); 
            }; 
            

            InitializeComponent();
            this.工號 = 工號;
            DataContext = this;
            if (!String.IsNullOrEmpty(工號))
            {
                Employee = db.Employees.Where(s => s.工號.Equals(工號)).FirstOrDefault();
                LocalPasswordBox.Password = Employee.密碼; 
                工號TextBox.IsReadOnly = true; 工號TextBox.IsEnabled = false; 
                姓名TextBox.IsReadOnly = true; 姓名TextBox.IsEnabled = false;
                //2023.07.15
                //工號TextBox.Background = new Brush(Color.FromRgb(10, 10, 10));  //From RGB 

            }
            else
            {
                Employee = new Employee();
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

         
        }


        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(Employee.工號))
                {
                    MaterialMessageBox.ShowError("工號為空!");
                    return;
                }

                if (String.IsNullOrEmpty(工號) == false) //要修改
                {
                    db.SaveChanges();
                }
                else
                {
                    if (db.Employees.Where(s => s.工號.Equals(Employee.工號)).Any())
                    {
                        MaterialMessageBox.ShowError("此工號已存在!");
                        return;
                    }
                    db.Employees.Add(Employee);
                    db.SaveChanges();

                    MaterialMessageBox.Show("新增成功!");
                } 

                var myWindow = Window.GetWindow(this);
                myWindow.Close();

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.Close();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PasswordBox passwordBox = sender as PasswordBox;
            Employee.密碼 = passwordBox.Password.ToString(); 
        }
    }
}
