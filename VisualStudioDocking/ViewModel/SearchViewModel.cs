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

        private String _單號;

        public String 單號
        {
            get { return _單號; }
            set { _單號 = value; NotifyPropertyChanged("單號"); }
        }

        private String _出庫單號;

        public String 出庫單號
        {
            get { return _出庫單號; }
            set { _出庫單號 = value; NotifyPropertyChanged("出庫單號"); }

        }
        private String _入庫編號;

        public String 入庫編號
        {
            get { return _入庫編號; }
            set { _入庫編號 = value; NotifyPropertyChanged("入庫編號"); }
        }

        private String _物料編號;

        public String 物料編號
        {
            get { return _物料編號; }
            set { _物料編號 = value; NotifyPropertyChanged("物料編號"); }
        }


        private String _物料品名;

        public String 物料品名
        {
            get { return _物料品名; }
            set { _物料品名 = value; NotifyPropertyChanged("物料品名"); }
        }

        private String _客戶編號;

        public String 客戶編號
        {
            get { return _客戶編號; }
            set { _客戶編號 = value; NotifyPropertyChanged("客戶編號"); }
        }

        private String _客戶名稱;

        public String 客戶名稱
        {
            get { return _客戶名稱; }
            set { _客戶名稱 = value; NotifyPropertyChanged("客戶名稱"); }
        }


        private String _創建人員;

        public String 創建人員
        {
            get { return _創建人員; }
            set { _創建人員 = value; NotifyPropertyChanged("創建人員"); }
        }


        private String _廠商名稱;

        public String 廠商名稱
        {
            get { return _廠商名稱; }
            set { _廠商名稱 = value; NotifyPropertyChanged("廠商名稱"); }
        }

        private String _管制碼;

        public String 管制碼
        {
            get { return _管制碼; }
            set { _管制碼 = value; NotifyPropertyChanged("管制碼"); }
        }


        private String _廠商編號;

        public String 廠商編號
        {
            get { return _廠商編號; }
            set { _廠商編號 = value; NotifyPropertyChanged("廠商編號"); }
        }


        private String _狀態;

        public String 狀態
        {
            get { return _狀態; }
            set { _狀態 = value; NotifyPropertyChanged("狀態"); }
        }

        private String _備註;

        public String 備註
        {
            get { return _備註; }
            set { _備註 = value; NotifyPropertyChanged("備註"); }
        }

        private String _入庫日期起;

        public String 入庫日期起
        {
            get { return _入庫日期起; }
            set { _入庫日期起 = value; NotifyPropertyChanged("入庫日期起"); }
        }
        private String _入庫日期迄;

        public String 入庫日期迄
        {
            get { return _入庫日期迄; }
            set { _入庫日期迄 = value; NotifyPropertyChanged("入庫日期迄");  }
        }


        private String _出庫日期起;

        public String 出庫日期起
        {
            get { return _出庫日期起; }
            set { _出庫日期起 = value; NotifyPropertyChanged("出庫日期起"); }
        }
        private String _出庫日期迄;

        public String 出庫日期迄
        {
            get { return _出庫日期迄; }
            set { _出庫日期迄 = value; NotifyPropertyChanged("出庫日期迄"); }
        }
        private String _位置;
        public String 位置
        {
            get { return _位置; }
            set { _位置 = value; NotifyPropertyChanged("位置"); }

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
