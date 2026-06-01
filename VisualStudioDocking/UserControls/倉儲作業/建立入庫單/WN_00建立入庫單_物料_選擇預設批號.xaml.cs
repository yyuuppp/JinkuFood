using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
 
using System.Data.Entity;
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
using System.Windows.Shapes;

namespace VisualStudioDocking.UserControls.建立入庫單
{
    /// <summary>
    /// Interaction logic for UC_00建立入庫單_物料_選擇預設批號.xaml
    /// </summary>
    public partial class WN_00建立入庫單_物料_選擇預設批號 : Window, INotifyPropertyChanged
    {
        //CollectionViewSource customerViewSource;

        public ObservableCollection<Vendor> 
            VendorData { get; set; }
             = new ObservableCollection<Vendor>();

        private String _日期;
        public String 日期
        {
            get { return _日期; }
            set
            {
                _日期 = value;
                NotifyPropertyChanged(nameof(日期));
            }
        }

        private String _供應商名稱;
        public String 供應商名稱
        {
            get { return _供應商名稱; }
            set
            {
                _供應商名稱 = value;
                NotifyPropertyChanged(nameof(供應商名稱));
            }
        }

        private String _供應商編號;
        public String 供應商編號
        {
            get { return _供應商編號; }
            set
            {
                _供應商編號 = value;
                NotifyPropertyChanged(nameof(供應商編號));
            }
        }

        public String _批號; 
        public String 批號
        {
            get { return _批號; }
            set
            {
                _批號 = value;
                NotifyPropertyChanged(nameof(批號));
            }
        }

        public String _預設批號;
        public String 預設批號
        {
            get { return _預設批號; }
            set
            {
                _預設批號 = value;
                NotifyPropertyChanged(nameof(預設批號));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
       
        public WN_00建立入庫單_物料_選擇預設批號()
        {
            InitializeComponent();
        }

        String 預設供應商編號 = ""; 
        public WN_00建立入庫單_物料_選擇預設批號(String 供應商編號)
        {
            InitializeComponent(); this.預設供應商編號 = 供應商編號; 

        }
        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (String.IsNullOrEmpty(日期))
            {
                MaterialMessageBox.Show("日期為空!"); return; 
            }
            if (String.IsNullOrEmpty(供應商編號))
            {
                MaterialMessageBox.Show("供應商編號為空!"); return;
            }
            if (String.IsNullOrEmpty(cbo供應商名稱.Text))
            {
                MaterialMessageBox.Show("供應商名稱為空!"); return;
            }
            if (String.IsNullOrEmpty(批號))
            {
                MaterialMessageBox.Show("批號為空!"); return;
            }

            DateTime dt = DateTime.Parse(日期); 
            預設批號 = dt.ToString("yyyyMMdd") + "-" +  cbo供應商名稱.Text + "-" + 批號;
            this.DialogResult = true; 
            this.Close(); 
        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.DataContext = this;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));
            db.Vendors.Load();
            //customerViewSource.Source = db.Customers.Local;


            foreach (var c in db.Vendors.Local)
            {
                VendorData.Add(c);
            }

            if (String.IsNullOrEmpty(預設供應商編號) == false)
            {
                供應商編號 = 預設供應商編號;
            }

        }
    }
}
