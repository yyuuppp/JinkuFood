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
using VisualStudioDocking.Model;
using VisualStudioDocking.View;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_03_選擇儲位.xaml 的互動邏輯
    /// </summary>
    public partial class UC_03選擇_儲位 : UserControl, INotifyPropertyChanged
    {


        private String _所選儲位 = "";
        public String 所選儲位
        {
            get
            {
                return _所選儲位;
            }
            set
            {
                _所選儲位 = value;
                NotifyPropertyChanged("所選儲位");
            }
        }

        private String _說明 = ""; 
        public String 說明
        {
            get
            {
                return _說明; 
            }
            set
            {
                _說明= value;
                NotifyPropertyChanged("說明");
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

         
        CollectionViewSource palletViewSource;
        CollectionViewSource locViewSource;

        StockInListPallet pallet = null;
        StockInListMaterial material = null;
        ChgLocList chgList = null; 

        public ChgLocList ChgList()
        {
            return chgList; 
        }
        public StockInListMaterial Material()
        { return material; }    
        public StockInListPallet Pallet() { return pallet; } 

        //for 入庫使用 
        public UC_03選擇_儲位(StockInListPallet pallet)
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            palletViewSource = ((CollectionViewSource)(FindResource("palletViewSource")));
            palletViewSource.Source = db.StockInListPallets.Where(s => s.物料編號.Equals(pallet.物料編號)).ToList();

            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
            locViewSource.Source = db.Locs.ToList();

            DataContext = this;
            this.pallet = pallet;
        }

        public UC_03選擇_儲位(StockInListMaterial material)
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            palletViewSource = ((CollectionViewSource)(FindResource("palletViewSource")));
            palletViewSource.Source = db.StockInListPallets.Where(s => s.物料編號.Equals(material.物料編號)).ToList();

            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
            locViewSource.Source = db.Locs.ToList();

            DataContext = this;
            this.material = material;
            
        }

        //for 挪位作業使用 
        public UC_03選擇_儲位(ChgLocList list)
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
            locViewSource.Source = db.Locs.ToList();

            DataContext = this;

            sp庫存位置.Visibility = Visibility.Collapsed;
            sp說明.Visibility = Visibility.Visible;
            所選儲位 = list.變更後位置;
            說明 = list.說明; 
        }
        public UC_03選擇_儲位()
        {
            InitializeComponent();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            locViewSource = ((CollectionViewSource)(FindResource("locViewSource")));
            locViewSource.Source = db.Locs.ToList();

            DataContext = this;

            sp庫存位置.Visibility = Visibility.Collapsed;
            sp說明.Visibility = Visibility.Visible;             
        }
       

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (String.IsNullOrEmpty(所選儲位))
                {
                    MaterialMessageBox.ShowError(@"尚未選擇儲位");
                    return;
                }

                if (pallet != null)
                {
                    pallet.位置 = 所選儲位;
                }

                if (material != null)
                {
                    material.預設儲位位置 = 所選儲位;
                }
                if (chgList != null)
                {
                    chgList.說明 = 說明;
                    chgList.變更後位置 = 所選儲位;
                }

                var myWindow = Window.GetWindow(this);
                myWindow.DialogResult = true;
                myWindow.Close();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void ButtonCancel_Click(object sender, RoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.DialogResult = false;
            myWindow.Close();
        }

        private void ButtonNo_Click(object sender, RoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.DialogResult = true;
            所選儲位 = "";
            if (pallet != null)
            {
                pallet.位置 = 所選儲位;
            }
            myWindow.Close();
        }
    }
}
