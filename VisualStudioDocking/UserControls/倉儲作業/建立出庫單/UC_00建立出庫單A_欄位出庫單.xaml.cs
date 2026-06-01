using Prism.Commands;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單A_欄位出庫單.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單A_欄位出庫單 : UserControl, INotifyPropertyChanged
    {
        CollectionViewSource customerViewSource;

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public ObservableCollection<Customer> CustomerData { get; set; }
       = new ObservableCollection<Customer>();

        //private StockOutList _StockOutList;
        //public StockOutList StockOutList
        //{
        //    get { return _StockOutList; }
        //    set
        //    {
        //        _StockOutList = value;
        //        NotifyPropertyChanged(nameof(StockOutList));
        //    }
        //}



        public StockOutList StockOutList
        {
            get { 
                return (StockOutList)GetValue(StockOutListProperty); 
            }
            set { 
                SetValue(StockOutListProperty, value);
                NotifyPropertyChanged("StockOutList");
            }
        }

        // Using a DependencyProperty as the backing store for StockOutList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutListProperty =
            DependencyProperty.Register("StockOutList", typeof(StockOutList), typeof(UC_00建立出庫單A_欄位出庫單) );


        public UC_00建立出庫單A_欄位出庫單()
        {
            InitializeComponent();
            this.DataContext = this;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //List<Customer> list = db.Customers.ToList();
            //foreach (var l in list)
            //{
            //    CustomerData.Add(l);
            //}

            customerViewSource = ((CollectionViewSource)(FindResource("customerViewSource")));
            db.Customers.Load(); 
            customerViewSource.Source = db.Customers.Local; 
          
            
            foreach(var c in db.Customers.Local)
            {
                CustomerData.Add(c);
            }
           
         
        }

        private void ApplyNoCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            StockOutList.單號 = EF.Get單號序號(單號種類.STKOT);
        }

      
        private void Cmb_KeyUp(object sender, KeyEventArgs e)
        {
            /*
            if (sender is ComboBox)
            {
                if (((ComboBox)sender).Name.Equals("cbo客戶名"))
                {

                    //cbo客戶名.SelectionChanged -= cbo客戶名_SelectionChanged;

                    CollectionView itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView(cbo客戶名.ItemsSource);

                    itemsViewOriginal.Filter = ((o) =>
                    {
                        return true;
                    });
                    itemsViewOriginal.Refresh();

                    itemsViewOriginal = (CollectionView)CollectionViewSource.GetDefaultView(cbo客戶名.ItemsSource);

                    itemsViewOriginal.Filter = ((o) =>
                    {
                        if (String.IsNullOrEmpty(cbo客戶名.Text)) return true;
                        else
                        {
                            if (((Customer)o).客戶名.Contains(cbo客戶名.Text)) return true;
                            else return false;
                        }
                    });


                    itemsViewOriginal.Refresh();

                    //cbo客戶名.SelectionChanged += cbo客戶名_SelectionChanged;

                }
            }*/
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Customer c = (sender as ComboBox).SelectedItem as Customer;

            if (c == null) return; 
            
            if (!c.客戶名.Equals(cbo客戶名.Text))
            {
                cbo客戶名.Text = c.客戶名; 
            }
        }

        private void cbo客戶名_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Customer c = (sender as ComboBox).SelectedItem as Customer;
            if (c == null) return;
            if (!c.客戶編號.Equals(cbo客戶編號.Text))
            {
                cbo客戶編號.Text = c.客戶編號;
            }
        }
    }
}
