using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.Model;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace VisualStudioDocking.UserControls.建立入庫單
{
    /// <summary>
    /// UC_00建立入庫單_T.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立入庫單_T : UserControl, INotifyPropertyChanged
    {

        
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


        StockInList stkInList = new StockInList();
        public  StockInList StockInList
        {
            get
            {
                return stkInList;
            }
            set
            {
                stkInList = value;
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

        String _單號;
        public String 單號
        {
            get
            {
                return _單號;
            }
            set
            {
                _單號 = value;
               // OnPropertyChanged("單號");
            }
        }
        public UC_00建立入庫單_T()
        {
            InitializeComponent();
         //   tb入庫單號.DataContext = StockInList;
            this.DataContext = this;
            LoadingData(); 
        }

        //public event PropertyChangedEventHandler PropertyChanged;
        ////// Create the OnPropertyChanged method to raise the event
        //protected void OnPropertyChanged(string name)
        //{
        //    PropertyChangedEventHandler handler = PropertyChanged;
        //    if (handler != null)
        //    {
        //        handler(this, new PropertyChangedEventArgs(name));
        //    }
        //}

 

        private void tb入庫單號_Loaded(object sender, RoutedEventArgs e)
        {
          
        }
        private void LoadingData()
        {
            if (String.IsNullOrEmpty(單號))
            {
                SQLDB mysql = new SQLDB();
                單號 = mysql.Get單號序號(單號種類.STKIN);


                StockInList a = new StockInList();
                a.單號 = 單號;
                a.備註 = "已創建";
                a.創建人員 = ""; // MyLogin.LoginUserName;
                a.客戶名稱 = "";
                a.客戶編號 = "";

                StockInList = a;
                db.StockInLists.Add(stkInList);


                db.SaveChanges();


            }
            else
            {

                this.tb入庫單號.Text = 單號;
            }
        }
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            

        }
    }
}
