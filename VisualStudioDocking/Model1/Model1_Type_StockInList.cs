using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking
{
    using PropertyChanged;
    using System;
    using System.Collections.ObjectModel;
    using System.ComponentModel;

    [AddINotifyPropertyChangedInterface]
    public partial class StockInList
    {
        //// 你原本用的客户列表（不确定实际名称，先举例）
        //public ICollectionView CustomersView { get; }

        private Customer _selected客戶;
        public Customer Selected客戶
        {
            get => _selected客戶;
            set
            {
                if (_selected客戶 != value && value != null)
                {
                    _selected客戶 = value;
                    //OnMyPropertyChanged(nameof(Selected客戶));

                    //// 如果你还有单独的 字串 客戶編號 / 客戶名稱 属性，可以一起同步
                    //客戶編號 = value != null ? value.客戶編號 : string.Empty;
                    //客戶名稱 = value != null ? value.客戶名 : string.Empty;
                    //OnMyPropertyChanged(nameof(客戶編號));
                    //OnMyPropertyChanged(nameof(客戶名稱));
                }
            }
        }

        //public event PropertyChangedEventHandler MyPropertyChanged;
        //protected void OnMyPropertyChanged(string name)
        //    => MyPropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }    
}
