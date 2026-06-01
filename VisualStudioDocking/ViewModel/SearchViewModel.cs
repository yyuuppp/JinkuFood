using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace VisualStudioDocking.ViewModel
{
    public class SearchViewModel : INotifyPropertyChanged
    {

        private String _單號 = "";

        public String 單號
        {
            get { return _單號; }
            set { _單號 = value; NotifyPropertyChanged("單號"); }
        }

        private String _出庫單號 = "";

        public String 出庫單號
        {
            get { return _出庫單號; }
            set { _出庫單號 = value; NotifyPropertyChanged("出庫單號"); }

        }
        private String _入庫編號 = "";

        public String 入庫編號
        {
            get { return _入庫編號; }
            set { _入庫編號 = value; NotifyPropertyChanged("入庫編號"); }
        }

        private String _管制碼2 = "";

        public String 管制碼2
        {
            get { return _管制碼2; }
            set { _管制碼2 = value; NotifyPropertyChanged("管制碼2"); }
        }

        private String _物料編號 = "";

        public String 物料編號
        {
            get { return _物料編號; }
            set { _物料編號 = value; NotifyPropertyChanged("物料編號"); }
        }


        private String _物料品名 = "";

        public String 物料品名
        {
            get { return _物料品名; }
            set { _物料品名 = value; NotifyPropertyChanged("物料品名"); }
        }

        private String _客戶編號 = "";

        public String 客戶編號
        {
            get { return _客戶編號; }
            set { _客戶編號 = value; NotifyPropertyChanged("客戶編號"); }
        }

        private String _客戶名稱 = "";

        public String 客戶名稱
        {
            get { return _客戶名稱; }
            set { _客戶名稱 = value; NotifyPropertyChanged("客戶名稱"); }
        }

        private String _鎖貨客戶編號 = "";

        public String 鎖貨客戶編號
        {
            get { return _鎖貨客戶編號; }
            set { _鎖貨客戶編號 = value; NotifyPropertyChanged("鎖貨客戶編號"); }
        }

        private String _鎖貨客戶名稱 = "";

        public String 鎖貨客戶名稱
        {
            get { return _鎖貨客戶名稱; }
            set { _鎖貨客戶名稱 = value; NotifyPropertyChanged("鎖貨客戶名稱"); }
        }

        private String _借貨客戶編號 = "";

        public String 借貨客戶編號
        {
            get { return _借貨客戶編號; }
            set { _借貨客戶編號 = value; NotifyPropertyChanged("借貨客戶編號"); }
        }

        private String _借貨客戶名稱 = "";

        public String 借貨客戶名稱
        {
            get { return _借貨客戶名稱; }
            set { _借貨客戶名稱 = value; NotifyPropertyChanged("借貨客戶名稱"); }
        }

        private String _創建人員 = "";

        public String 創建人員
        {
            get { return _創建人員; }
            set { _創建人員 = value; NotifyPropertyChanged("創建人員"); }
        }


        private String _供應商名稱 = "";

        public String 供應商名稱
        {
            get { return _供應商名稱; }
            set { _供應商名稱 = value; NotifyPropertyChanged("供應商名稱"); }
        }

        private String _管制碼 = "";

        public String 管制碼
        {
            get { return _管制碼; }
            set { _管制碼 = value; NotifyPropertyChanged("管制碼"); }
        }


        private String _供應商編號 = "";

        public String 供應商編號
        {
            get { return _供應商編號; }
            set { _供應商編號 = value; NotifyPropertyChanged("供應商編號"); }
        }


        private String _狀態 = "";

        public String 狀態
        {
            get { return _狀態; }
            set { _狀態 = value; NotifyPropertyChanged("狀態"); }
        }

        private String _備註 = "";

        public String 備註
        {
            get { return _備註; }
            set { _備註 = value; NotifyPropertyChanged("備註"); }
        }


        //需求單備註
        private String _需求單備註 = "";

        public String 需求單備註
        {
            get { return _需求單備註; }
            set { _需求單備註 = value; NotifyPropertyChanged("需求單備註"); }
        }


        private String _物料備註 = "";

        public String 物料備註
        {
            get { return _物料備註; }
            set { _物料備註 = value; NotifyPropertyChanged("物料備註"); }
        }

        private String _入庫日期起 = "";

        public String 入庫日期起
        {
            get { return _入庫日期起; }
            set { _入庫日期起 = value; NotifyPropertyChanged("入庫日期起"); }
        }
        private String _入庫日期迄 = "";

        public String 入庫日期迄
        {
            get { return _入庫日期迄; }
            set { _入庫日期迄 = value; NotifyPropertyChanged("入庫日期迄");  }
        }


        private String _出庫日期起 = "";

        public String 出庫日期起
        {
            get { return _出庫日期起; }
            set { _出庫日期起 = value; NotifyPropertyChanged("出庫日期起"); }
        }
        private String _出庫日期迄 = "";

        public String 出庫日期迄
        {
            get { return _出庫日期迄; }
            set { _出庫日期迄 = value; NotifyPropertyChanged("出庫日期迄"); }
        }
        private String _位置 = "";
        public String 位置
        {
            get { return _位置; }
            set { _位置 = value; NotifyPropertyChanged("位置"); }

        }

        private String _批號 = "";
        public String 批號
        {
            get { return _批號; }
            set { _批號 = value; NotifyPropertyChanged("批號"); }

        }

        private bool _庫存數量大於0; 
        public bool 庫存數量大於0
        {
            get { return _庫存數量大於0; }
            set { _庫存數量大於0 = value; NotifyPropertyChanged("庫存數量大於0"); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

    }
}
