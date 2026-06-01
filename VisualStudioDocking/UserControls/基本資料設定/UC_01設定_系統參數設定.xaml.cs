using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// Interaction logic for UC_01設定_系統參數設定.xaml
    /// </summary>
    public partial class UC_01設定_系統參數設定 : UserControl, INotifyPropertyChanged
    {
        private bool _PDA支援 = false;
        public bool PDA支援
        {
            get
            {
                return _PDA支援;
            }
            set
            {
                _PDA支援 = value;
                NotifyPropertyChanged();
            }
        }
        //需求單
        private bool _需求單支援 = false;
        public bool 需求單支援
        {
            get
            {
                return _需求單支援;
            }
            set
            {
                _需求單支援 = value;
                NotifyPropertyChanged();
            }
        }
        //出庫單支援
        private bool _出庫單支援 = false;
        public bool 出庫單支援
        {
            get
            {
                return _出庫單支援;
            }
            set
            {
                _出庫單支援 = value;
                NotifyPropertyChanged();
            }
        }
        private bool _製令單支援 = false;
        public bool 製令單支援
        {
            get
            {
                return _製令單支援;
            }
            set
            {
                _製令單支援 = value;
                NotifyPropertyChanged();
            }
        }

        private bool _後退式支援 = false;
        public bool 後退式支援
        {
            get
            {
                return _後退式支援;
            }
            set
            {
                _後退式支援 = value;
                NotifyPropertyChanged();
            }
        }

        private bool _手動新增儲位支援 = false; 
        public bool 手動新增儲位支援
        {
            get
            {
                return _手動新增儲位支援;
            }
            set
            {
                _手動新增儲位支援 = value;
                NotifyPropertyChanged();
            }

        }

        //ck人員群組
        private bool _人員群組支援 = false;
        public bool 人員群組支援
        {
            get
            {
                return _人員群組支援;
            }
            set
            {
                _人員群組支援 = value;
                NotifyPropertyChanged();
            }
        }

        private bool _儲位總表支援 = false;
        public bool 儲位總表支援
        {
            get
            {
                return _儲位總表支援;
            }
            set
            {
                _儲位總表支援 = value;
                NotifyPropertyChanged();
            }
        }


        private bool _客戶支援 = false;
        public bool 客戶支援
        {
            get
            {
                return _客戶支援;
            }
            set
            {
                _客戶支援 = value;
                NotifyPropertyChanged();
            }
        }


        private bool _供應商支援 = false;
        public bool 供應商支援
        {
            get
            {
                return _供應商支援;
            }
            set
            {
                _供應商支援 = value;
                NotifyPropertyChanged();
            }
        }


        private bool _進出庫總表支援 = false;
        public bool 進出庫總表支援
        {
            get
            {
                return _進出庫總表支援;
            }
            set
            {
                _進出庫總表支援 = value;
                NotifyPropertyChanged();
            }
        }


        private bool _挪位支援 = false;
        public bool 挪位支援
        {
            get
            {
                return _挪位支援;
            }
            set
            {
                _挪位支援 = value;
                NotifyPropertyChanged();
            }
        }


        private bool _印表機支援 = false;
        public bool 印表機支援
        {
            get
            {
                return _印表機支援;
            }
            set
            {
                _印表機支援 = value;
                NotifyPropertyChanged();
            }
        }
        //入庫單必填客戶編號
        private bool _入庫單顯示客戶編號 = false;
        public bool 入庫單顯示客戶編號
        {
            get
            {
                return _入庫單顯示客戶編號;
            }
            set
            {
                _入庫單顯示客戶編號 = value;
                NotifyPropertyChanged();
            }
        }
        private bool _入庫單必填客戶編號 = false;
        public bool 入庫單必填客戶編號
        {
            get
            {
                return _入庫單必填客戶編號;
            }
            set
            {
                _入庫單必填客戶編號 = value;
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

        public UC_01設定_系統參數設定()
        {
            InitializeComponent();
            this.DataContext = this;

            if (ToolsShared.GetRegistData("PDA_Support") != null)
            {
                String str = ToolsShared.GetRegistData("PDA_Support");
                if (String.IsNullOrEmpty(str) == false)
                    PDA支援 = bool.Parse(str);                
                    
            }
            if (ToolsShared.GetRegistData("需求單_Support") != null)
            {
                String str = ToolsShared.GetRegistData("需求單_Support");
                if (String.IsNullOrEmpty(str) == false)
                    需求單支援 = bool.Parse(str);

            }

            if (ToolsShared.GetRegistData("出庫單_Support") != null)
            {
                String str = ToolsShared.GetRegistData("出庫單_Support");
                if (String.IsNullOrEmpty(str) == false)
                    出庫單支援 = bool.Parse(str);

            }

            if (ToolsShared.GetRegistData("製令單_Support") != null)
            {
                String str = ToolsShared.GetRegistData("製令單_Support");
                if (String.IsNullOrEmpty(str) == false)
                    製令單支援 = bool.Parse(str);

            }
            if (ToolsShared.GetRegistData("後退式_Support") != null)
            {
                String str = ToolsShared.GetRegistData("後退式_Support");
                if (String.IsNullOrEmpty(str) == false)
                    後退式支援 = bool.Parse(str);

            }
            //手動新增儲位支援
            if (ToolsShared.GetRegistData("手動新增儲位支援_Support") != null)
            {
                String str = ToolsShared.GetRegistData("手動新增儲位支援_Support");
                if (String.IsNullOrEmpty(str) == false)
                    手動新增儲位支援 = bool.Parse(str);

            }
            if (ToolsShared.GetRegistData("人員群組_Support") != null)
            {
                String str = ToolsShared.GetRegistData("人員群組_Support");
                if (String.IsNullOrEmpty(str) == false)
                    人員群組支援 = bool.Parse(str);

            }

            if (ToolsShared.GetRegistData("儲位總表_Support") != null)
            {
                String str = ToolsShared.GetRegistData("儲位總表_Support");
                if (String.IsNullOrEmpty(str) == false)
                    儲位總表支援 = bool.Parse(str);

            }

            if (ToolsShared.GetRegistData("客戶_Support") != null)
            {
                String str = ToolsShared.GetRegistData("客戶_Support");
                if (String.IsNullOrEmpty(str) == false)
                    客戶支援 = bool.Parse(str);

            }


            if (ToolsShared.GetRegistData("供應商_Support") != null)
            {
                String str = ToolsShared.GetRegistData("供應商_Support");
                if (String.IsNullOrEmpty(str) == false)
                    供應商支援 = bool.Parse(str);

            }

            if (ToolsShared.GetRegistData("進出庫總表_Support") != null)
            {
                String str = ToolsShared.GetRegistData("進出庫總表_Support");
                if (String.IsNullOrEmpty(str) == false)
                    進出庫總表支援 = bool.Parse(str);

            }

            if (ToolsShared.GetRegistData("挪位_Support") != null)
            {
                String str = ToolsShared.GetRegistData("挪位_Support");
                if (String.IsNullOrEmpty(str) == false)
                    挪位支援 = bool.Parse(str);

            }

            if (ToolsShared.GetRegistData("印表機_Support") != null)
            {
                String str = ToolsShared.GetRegistData("印表機_Support");
                if (String.IsNullOrEmpty(str) == false)
                    印表機支援 = bool.Parse(str);
            }
            if (ToolsShared.GetRegistData("入庫單顯示客戶編號_Support") != null)
            {
                String str = ToolsShared.GetRegistData("入庫單顯示客戶編號_Support");
                if (String.IsNullOrEmpty(str) == false)
                    入庫單顯示客戶編號 = bool.Parse(str);
            }
            //入庫單必填客戶編號
            if (ToolsShared.GetRegistData("入庫單必填客戶編號_Support") != null)
            {
                String str = ToolsShared.GetRegistData("入庫單必填客戶編號_Support");
                if (String.IsNullOrEmpty(str) == false)
                    入庫單必填客戶編號 = bool.Parse(str);
            }
        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            
        }

        private void OkCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            ToolsShared.WTRegedit("PDA_Support", PDA支援.ToString()); 
            ToolsShared.WTRegedit("需求單_Support", 需求單支援.ToString());
            ToolsShared.WTRegedit("出庫單_Support", 出庫單支援.ToString());
            ToolsShared.WTRegedit("製令單_Support", 製令單支援.ToString());
            ToolsShared.WTRegedit("後退式_Support", 後退式支援.ToString());
            ToolsShared.WTRegedit("手動新增儲位支援_Support", 手動新增儲位支援.ToString());
            ToolsShared.WTRegedit("人員群組_Support", 人員群組支援.ToString());

            ToolsShared.WTRegedit("儲位總表_Support", 儲位總表支援.ToString());
            ToolsShared.WTRegedit("進出庫總表_Support", 進出庫總表支援.ToString());
            ToolsShared.WTRegedit("客戶_Support", 客戶支援.ToString());
            ToolsShared.WTRegedit("供應商_Support", 供應商支援.ToString());
            ToolsShared.WTRegedit("挪位_Support", 挪位支援.ToString());
            ToolsShared.WTRegedit("印表機_Support", 印表機支援.ToString());
            ToolsShared.WTRegedit("入庫單顯示客戶編號_Support", 入庫單顯示客戶編號.ToString());
            ToolsShared.WTRegedit("入庫單必填客戶編號_Support", 入庫單必填客戶編號.ToString());

            System.Windows.Forms.MessageBox.Show("更新成功!請重啟程式!", "通知",
                 System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);

        }
    }
}
