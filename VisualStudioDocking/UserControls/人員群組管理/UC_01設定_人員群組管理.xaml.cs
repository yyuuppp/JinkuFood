using BespokeFusion;
using EntityFramework.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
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

namespace VisualStudioDocking.UserControls.人員群組管理
{
    /// <summary>
    /// UC_01設定_人員群組管理.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_人員群組管理 : UserControl, INotifyPropertyChanged
    {

        
        private String selectedEmployeeGroup = "";
        public String SelectedEmployeeGroup
        {
            get
            {
                return selectedEmployeeGroup;
            }
            set
            {
                selectedEmployeeGroup = value;
                NotifyPropertyChanged("SelectedEmployeeGroup");

            }
        }

        public ObservableCollection<String> EmployeeGroupData { get; set; }
            = new ObservableCollection<String>();

        //PrivilegeData

        public ObservableCollection<Privilege> PrivilegeData { get; set; }
          = new ObservableCollection<Privilege>();

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        public UC_01設定_人員群組管理()
        {
            InitializeComponent();
            this.DataContext = this;

            Update群組(); 

        }

        private void Update群組()
        {
            EmployeeGroupData.Clear(); 

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var groupNames = db.EmployeeGroups
                    .Select(x => x.群組名稱)
                    .Distinct()
                    .ToList();
            foreach (var a in groupNames)
            {
                this.EmployeeGroupData.Add(a);
            }
            SelectedEmployeeGroup = EmployeeGroupData.FirstOrDefault();

        }

        private void ListView群組_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           
            
            if (String.IsNullOrEmpty(SelectedEmployeeGroup)) { return;  }

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            String 所選群組  = ((String)SelectedEmployeeGroup);

            List<EmployeeGroup> db群組 = db.EmployeeGroups.Where(s => s.群組名稱.Equals(所選群組)).ToList();

            if (db群組 == null) return;
             
            PrivilegeData.Clear();
            
            foreach(var g in db群組)
            {
                bool b = (bool)g.啟用狀態;
                PrivilegeData.Add(new Privilege { IsChecked = b, Name = g.功能名稱});
            }
            //foreach (PropertyInfo propertyInfo in db群組.GetType().GetProperties())
            //{
            //    String ColumnName = propertyInfo.Name; 
            //    // do stuff here
            //    if (!ColumnName.Equals("群組名稱"))
            //    {
                   
            //        bool b =  (bool)( propertyInfo.GetValue(db群組));  
            //        PrivilegeData.Add(new Privilege { IsChecked = b, Name = propertyInfo.Name });
            //    }
            //}            
        }

        public class Privilege:  INotifyPropertyChanged
        {
            private string _Name; 
            public string Name {
                get
                {
                    return _Name;
                }
                set
                {
                    _Name = value;
                    NotifyPropertyChanged("Name");

                }
            }
            private bool _isChecked; 
            public bool IsChecked {
                get
                {
                    return _isChecked;
                }
                set
                {
                    _isChecked = value;
                    NotifyPropertyChanged("IsChecked");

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


            public ObservableCollection<Privilege> Items { get; set; }


        }

        private void UpdateGroupCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //EmployeeGroup 群組 = ((EmployeeGroup)SelectedEmployeeGroup);

            //EmployeeGroup db群組 =  db.EmployeeGroups.Where(s=>s.群組名稱.Equals(群組.群組名稱)).FirstOrDefault();

            
            foreach (var p in PrivilegeData)
            {
                var c = db.EmployeeGroups.Where(s => s.群組名稱.Equals(SelectedEmployeeGroup) && s.功能名稱.Equals(p.Name)).FirstOrDefault();
                c.啟用狀態 = p.IsChecked;
                //Type type = db群組.GetType();
                //PropertyInfo prop = type.GetProperty(p.Name);
                //db群組.GetType().GetProperty(p.Name).SetValue(db群組, p.IsChecked, null);
            }

            db.SaveChangesAsync();

            MaterialMessageBox.Show("已更新!");
            return;

        }

        private void DeleteGroupCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            
            if (String.IsNullOrEmpty(SelectedEmployeeGroup)) { return; }

            String 群組名稱 = SelectedEmployeeGroup; 

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (db.Employees.Where(s=>s.權限.Equals(群組名稱)).Any())
            {
                MaterialMessageBox.ShowWarning("此群組尚有員工使用!!");
                return; 
            }
            Boolean existed = db.EmployeeGroups.Where(s => s.群組名稱.Equals(群組名稱)).Any();  
        
            if (existed)
            {
                List<EmployeeGroup> a = db.EmployeeGroups.Where(s => s.群組名稱.Equals(群組名稱)).ToList();
                db.EmployeeGroups.RemoveRange(a); 
            }
                         
            db.SaveChanges();
            Update群組();

            MaterialMessageBox.Show("已刪除!");
            return;
        }


        private void AddGroupCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            var window = new WN_01_設定_人員群組管理_新增();

            if (window.ShowDialog() == true)
            {
                Update群組(); 
            };

        }
    }
}
