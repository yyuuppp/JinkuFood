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

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_01設定_廠商管理_新增廠商.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_廠商管理_新增廠商 : UserControl
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        String 廠商編號 = "";

        private Vendor vendor = new Vendor();
        public Vendor Vendor
        {
            get
            {
                return vendor;
            }
            set
            {
                vendor = value;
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


        //CollectionViewSource vendorViewSource;
        //vendorViewSource

        public UC_01設定_廠商管理_新增廠商(String 廠商編號)
        {
            InitializeComponent();
            this.廠商編號 = 廠商編號;
            DataContext = this;
            if (!String.IsNullOrEmpty(廠商編號))
            {
                Vendor = db.Vendors.Where(s => s.廠商編號.Equals(廠商編號)).FirstOrDefault();

                廠商編號TextBox.IsReadOnly = true;


            }
            else
            {
                Vendor = new Vendor();
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            // 請勿在設計階段載入您的資料。
            // if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            // {
            // 	//請在此載入資料並將結果指派給 CollectionViewSource。
            // 	System.Windows.Data.CollectionViewSource myCollectionViewSource = (System.Windows.Data.CollectionViewSource)this.Resources["Resource Key for CollectionViewSource"];
            // 	myCollectionViewSource.Source = your data
            // }
            //vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource")));
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(Vendor.廠商編號))
                {
                    MaterialMessageBox.ShowError("廠商編號為空!");
                    return;
                }

                if (String.IsNullOrEmpty(廠商編號) == false) //要修改
                {
                    db.SaveChanges();
                }
                else
                {
                    if (db.Vendors.Where(s => s.廠商名稱.Equals(Vendor.廠商編號)).Any())
                    {
                        MaterialMessageBox.ShowError("此廠商編號已存在!");
                        return;
                    }
                    db.Vendors.Add(Vendor);
                    db.SaveChanges();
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
    }
}
