using BespokeFusion;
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

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// UC_00建立出庫單A_欄位出庫單.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01建立需求單_欄位需求單 : UserControl, INotifyPropertyChanged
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

        //private StockOutRequestList _StockOutRequestList;
        //public StockOutRequestList StockOutRequestList
        //{
        //    get { return _StockOutRequestList; }
        //    set
        //    {
        //        _StockOutRequestList = value;
        //        NotifyPropertyChanged(nameof(StockOutRequestList));
        //    }
        //}



        public StockOutRequestList StockOutRequestList
        {
            get
            {
                return (StockOutRequestList)GetValue(StockOutRequestListProperty);
            }
            set
            {
                SetValue(StockOutRequestListProperty, value);
                NotifyPropertyChanged("StockOutRequestList");
            }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListProperty =
            DependencyProperty.Register("StockOutRequestList", typeof(StockOutRequestList), typeof(UC_01建立需求單_欄位需求單));


        public UC_01建立需求單_欄位需求單()
        {
            try
            {
                InitializeComponent();
                this.DataContext = this;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    //List<Customer> list = db.Customers.ToList();
                    //foreach (var l in list)
                    //{
                    //    CustomerData.Add(l);
                    //}
                    db.Customers.Load();

                    foreach (var c in db.Customers.Local)
                    {
                        CustomerData.Add(c);
                    }
                }

                cbo客戶編號.SelectedIndex = -1; 
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(
                        ex.InnerException?.InnerException?.Message
                        ?? ex.InnerException?.Message
                        ?? ex.Message);
                //MaterialMessageBox.ShowError("<UC_01建立需求單_欄位需求單>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        private void ApplyNoCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                StockOutRequestList.單號 = EF.Get單號序號(單號種類.REQUEST);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<ApplyNoCommandHandler>" + LogWriter.GetExceptionLineNo(ex));
            }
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

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //cbo客戶編號.SelectedIndex = -1; 
        }

        //private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    //try
        //    //{
        //    //    Customer c = (sender as ComboBox).SelectedItem as Customer;

        //    //    if (c == null) return;

        //    //    if (!c.客戶名.Equals(cbo客戶名.Text))
        //    //    {
        //    //        cbo客戶名.Text = c.客戶名;
        //    //    }
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    MaterialMessageBox.ShowError("<cbo客戶編號_SelectionChanged>" + LogWriter.GetExceptionLineNo(ex));
        //    //}
        //}

        //private void cbo客戶名_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    try
        //    {
        //        Customer c = (sender as ComboBox).SelectedItem as Customer;
        //        if (c == null) return;
        //        if (!c.客戶編號.Equals(cbo客戶編號.Text))
        //        {
        //            cbo客戶編號.Text = c.客戶編號;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MaterialMessageBox.ShowError("<cbo客戶名_SelectionChanged>" + LogWriter.GetExceptionLineNo(ex));
        //    }
        //}
    }
}
