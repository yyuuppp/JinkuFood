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

namespace VisualStudioDocking.UserControls.客戶管理
{
    /// <summary>
    /// UC_01設定_客戶管理_新增客戶.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_客戶管理_新增客戶 : UserControl
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        String 客戶編號 = "";

        private Customer customer = new Customer();
        public Customer Customer
        {
            get
            {
                return customer;
            }
            set
            {
                customer = value;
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

        public UC_01設定_客戶管理_新增客戶(String 客戶編號)
        {
            InitializeComponent();
            this.客戶編號 = 客戶編號;
            DataContext = this;
            if (!String.IsNullOrEmpty(客戶編號))
            {
                Customer = db.Customers.Where(s => s.客戶編號.Equals(客戶編號)).FirstOrDefault();

                客戶編號TextBox.IsReadOnly = true;


            }
            else
            {
                Customer = new Customer();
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

                if (String.IsNullOrEmpty(Customer.客戶編號))
                {
                    MaterialMessageBox.ShowError("客戶編號為空!");
                    return;
                }

                if (String.IsNullOrEmpty(客戶編號) == false) //要修改
                {
                    db.SaveChanges();
                }
                else
                {
                    if (db.Customers.Where(s => s.客戶編號.Equals(Customer.客戶編號)).Any())
                    {
                        MaterialMessageBox.ShowError("此客戶編號已存在!");
                        return;
                    }
                    db.Customers.Add(Customer);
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
