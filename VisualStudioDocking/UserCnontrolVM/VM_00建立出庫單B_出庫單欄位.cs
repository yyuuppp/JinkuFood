using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.Model;
using System.Windows;

namespace VisualStudioDocking.UserCnontrolVM
{
    public partial class VM_00建立出庫單B : INotifyPropertyChanged
    {
        CollectionViewSource customerViewSource;


        StockOutList stkOutList = new StockOutList();
        public StockOutList StockOutList
        {
            get
            {
                return stkOutList;
            }
            set
            {
                stkOutList = value;
                NotifyPropertyChanged("StockOutList");
            }
        }

        public ICommand 客戶名稱SelectionChangedCmd { get; }
        public void 客戶名稱SelectionChangedCmdExecuted(SelectionChangedEventArgs e)
        {
            // e parameter is null     if you use <i:InvokeCommandAction>
            // e parameter is NOT null if you use <prism:InvokeCommandAction>            
        }

        private void LoadingData()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            // customerViewSource = ((CollectionViewSource)(Application.Current.FindResource("customerViewSource")));
            //db.Customers.Load();
            //customerViewSource.Source = db.Customers.Local;

            if (mode == 1)
            { //創建 
                StockOutList.單號 = EF.Get單號序號(Model.單號種類.STKOT);
                StockOutList.創建人員 = MyLogin.LoginUserName;
                StockOutList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);
            }
            else if (mode == 2)  
            {
                StockOutList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                
                var list  = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();
                foreach(var l in list)
                {
                    palletData.Add(l);  
                }                
            }
        }
    }
}
