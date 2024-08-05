using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using VisualStudioDocking.UserControls;

namespace VisualStudioDocking.UserCnontrolVM
{
    public partial class VM_00建立出庫單B : INotifyPropertyChanged
    {

       
        //AddListCommand
        private ICommand _AddListCommand;
        public ICommand AddListCommand
        {
            get { return new DelegateCommand<Object>(OnAddListCommand); }
        }
        public void OnAddListCommand(object parameter)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());    
            //update
            if (db.StockOutLists.Where(s=>s.單號.Equals(StockOutList.單號)).Any())
            {
                db.SaveChanges(); 

            } else
            {
                db.StockOutLists.Add(StockOutList);
                db.StockOutListPallets.AddRange(palletData);
                db.SaveChanges(); 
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
         
        public ObservableCollection<Customer> CustomerData { get; }
         = new ObservableCollection<Customer>();
        public ObservableCollection<StockOutListPallet> SelectedPallets { get; }
         = new ObservableCollection<StockOutListPallet>();

        int mode = 0; //1:創建 2:Update 
        String 單號; 
        public VM_00建立出庫單B(String _單號)
        {
            mode = 2;
            單號 = _單號; 
        }
        public VM_00建立出庫單B()
        {
            mode = 1; 
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var list = db.Customers.ToList(); 
            foreach(var l in list)
            {
                CustomerData.Add(l);
            }


            客戶名稱SelectionChangedCmd = new DelegateCommand<SelectionChangedEventArgs>(客戶名稱SelectionChangedCmdExecuted);

            LoadingData();

        }

    }
}
