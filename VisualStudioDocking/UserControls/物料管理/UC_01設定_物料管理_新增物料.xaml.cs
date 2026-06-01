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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls.物料管理
{
    /// <summary>
    /// UC_01設定_物料管理_新增物料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_物料管理_新增物料 : System.Windows.Controls.UserControl
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        String 物料編號 = "";

        private MaterialInfo materialinfo = new MaterialInfo();
        private Vendor vendorinfo = new Vendor();
        private Customer customerinfo = new Customer();


        CollectionViewSource vendorViewSource;
        CollectionViewSource customerViewSource;
        public Vendor VendorInfo
        {
            get
            {
                return vendorinfo;
            }
            set
            {
                vendorinfo = value;
                NotifyPropertyChanged();
            }
        }

        public Customer CustomerInfo
        {
            get
            {
                return customerinfo;
            }
            set
            {
                customerinfo = value;
                NotifyPropertyChanged();
            }
        }
        public MaterialInfo MaterialInfo
        {
            get
            {
                return materialinfo;
            }
            set
            {
                materialinfo = value;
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
        public UC_01設定_物料管理_新增物料()
        {
            InitializeComponent();
            DataContext = this;
            vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource")));
            vendorViewSource.Source = db.Vendors.ToList();

            customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));
            customerViewSource.Source = db.Customers.ToList();

        }
        public UC_01設定_物料管理_新增物料(String 物料編號, String 客戶編號="")
        {
            InitializeComponent();
            this.物料編號 = 物料編號;
            DataContext = this;

            vendorViewSource = ((CollectionViewSource)(FindResource("vendorViewSource")));
            vendorViewSource.Source = db.Vendors.ToList();

            customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));
            customerViewSource.Source = db.Customers.ToList();

            if (!String.IsNullOrEmpty(物料編號) && !String.IsNullOrEmpty(客戶編號))
            {
                MaterialInfo = db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號) && s.客戶編號.Equals( 客戶編號)).FirstOrDefault();
                物料編號TextBox.IsReadOnly = true;
               
            }
            else if (!String.IsNullOrEmpty(物料編號))
            {
                MaterialInfo = db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號)).FirstOrDefault();
                物料編號TextBox.IsReadOnly = true;
            }
            else
            {
                MaterialInfo = new MaterialInfo();
            }
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(MaterialInfo.物料編號))
                {
                    MaterialMessageBox.ShowError("物料編號為空!");
                    return;
                }
                if (String.IsNullOrEmpty(物料編號) == false) //非空, 要修改
                {
                    if (db.MaterialInfoes.Where(s => s.物料編號.Equals(MaterialInfo.物料編號)).Any())
                    {
                        //var a = db.MaterialInfoes.Where(s => s.客戶編號.Equals(MaterialInfo.客戶編號) && s.物料編號.Equals(MaterialInfo.物料編號)).FirstOrDefault();
                        String 舊物料品名 = db.Entry(MaterialInfo).OriginalValues["物料品名"]?.ToString() ?? "";
                        String 新物料品名 = MaterialInfo.物料品名; 

                        if (舊物料品名.Trim().Equals(新物料品名) == false)
                        {
                            MessageBoxResult dr = System.Windows.MessageBox.Show(
                              "物料品名有變動, 確認更改物料品名?",
                              "警告!",
                              MessageBoxButton.OKCancel,
                              MessageBoxImage.Warning);

                            if (dr == MessageBoxResult.OK)
                            {
                                MaterialChangeLog log = new MaterialChangeLog();
                                log.客戶編號 = MaterialInfo.客戶編號;
                                log.客戶名稱 = MaterialInfo.客戶名稱;
                                log.物料品名 = 舊物料品名;
                                log.物料編號 = 物料編號;
                                log.備註 = "更改物料品名[" + 舊物料品名 + "]=>[" + 新物料品名 + "]";

                                db.MaterialChangeLogs.Add(log);
                              
                             
                            }

                        }
                        var material = db.MaterialInfoes.Where(s => s.物料編號.Equals(MaterialInfo.物料編號)).FirstOrDefault();
                        //material.供應商名稱 = MaterialInfo.供應商名稱;
                        //material.供應商編號 = MaterialInfo.供應商編號;
                        //material.保存天數 = MaterialInfo.保存天數;
                        //material.原料分類 = MaterialInfo.原料分類;
                        //material.保存天數 = MaterialInfo.保存天數;
                        //material.成分 = MaterialInfo.成分;
                        //material.物料編號延伸1 = MaterialInfo.物料編號延伸1;
                        //material.停用 = MaterialInfo.停用;
                        //material.備註 = MaterialInfo.備註;
                        //material.到期通知 = MaterialInfo.到期通知; 

                        MyClone.CloneDifferentClass(MaterialInfo, material); 
                        db.SaveChanges();

                        System.Windows.MessageBox.Show(
                                 "修改物料編號成功!",
                                 "通知!",
                                 MessageBoxButton.OK,
                                 MessageBoxImage.Information);
                    }
                        
                }
                else
                {
                    if (MyStaticValues.my物料編號種類 == 物料編號種類.FROM_SELF_DEFINED)
                    {
                        if (db.MaterialInfoes.Where(s => s.物料編號.Equals(MaterialInfo.物料編號)).Any())
                        {
                            MaterialMessageBox.ShowError("此物料編號已存在!");
                            return;
                        }
                        MaterialInfo.停用 = false; 
                        db.MaterialInfoes.Add(MaterialInfo);
                        db.SaveChanges();
                    } else
                    {
                        if (db.MaterialInfoes.Where(s => s.物料編號.Equals(MaterialInfo.物料編號) && s.客戶編號.Equals(MaterialInfo.客戶編號)).Any())
                        {
                            MaterialMessageBox.ShowError("此客戶編號下的物料編號已存在!");
                            return;
                        }
                        db.MaterialInfoes.Add(MaterialInfo);
                        db.SaveChanges();
                    }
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

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void 物料編號TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
