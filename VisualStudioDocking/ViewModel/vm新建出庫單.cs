using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.ViewModel
{
    public class vm新建出庫單 : INotifyPropertyChanged
    {
        private StockOutList StockOutList;
        private StockInList SelectedStockInList;
        private ObservableCollection<StockOutListMaterial> StockOutListMaterialData;
        private ObservableCollection<StockOutListPallet> _StockOutListPalletData
            = new ObservableCollection<StockOutListPallet>();
        public ObservableCollection<StockOutListPallet> StockOutListPalletData
        {
            set { _StockOutListPalletData = value; 
                NotifyPropertyChanged(nameof(StockOutListPalletData)); }
            get { return _StockOutListPalletData; }
        }

        public vm新建出庫單()
        {
            StockOutList = new StockOutList()
            {
                單號 = EF.Get單號序號(單號種類.STKOT),
                創建人員 = MyLogin.LoginUserName,
                狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)
            };

        }
        #region NotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion

    }
}
