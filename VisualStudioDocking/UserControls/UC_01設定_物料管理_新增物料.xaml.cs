using BespokeFusion;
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
    /// UC_01設定_物料管理_新增物料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_物料管理_新增物料 : UserControl
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        String 物料編號 = "";

        private MaterialInfo materialinfo = new MaterialInfo();
        public MaterialInfo MaterialInfo
        {
            get
            {
                return materialinfo;
            }
            set
            {
                materialinfo = value;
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
        public UC_01設定_物料管理_新增物料()
        {
            InitializeComponent();
            DataContext = this;
        }
        public UC_01設定_物料管理_新增物料(String 物料編號, String 客戶編號="")
        {
            InitializeComponent();
            this.物料編號 = 物料編號;
            DataContext = this; 

            if (!String.IsNullOrEmpty(物料編號) && !String.IsNullOrEmpty(客戶編號))
            {
                MaterialInfo = db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號) && s.客戶編號.Equals( 客戶編號)).FirstOrDefault();
                物料編號TextBox.IsReadOnly = true;
               
            }
            else if (!String.IsNullOrEmpty(物料編號))
            {
                MaterialInfo = db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號)).FirstOrDefault();
                物料編號TextBox.IsReadOnly = true;
            }
            else
            {
                MaterialInfo = new MaterialInfo();
            }
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(MaterialInfo.物料編號))
                {
                    MaterialMessageBox.ShowError("物料編號為空!");
                    return;
                }
                if (String.IsNullOrEmpty(物料編號) == false) //要修改
                {
                    db.SaveChanges();
                }
                else
                {
                    if (MyStaticValues.my物料編號種類 == 物料編號種類.FROM_SELF_DEFINED)
                    {
                        if (db.MaterialInfoes.Where(s => s.物料編號.Equals(MaterialInfo.物料編號)).Any())
                        {
                            MaterialMessageBox.ShowError("此物料編號已存在!");
                            return;
                        }
                        db.MaterialInfoes.Add(MaterialInfo);
                        db.SaveChanges();
                    } else
                    {
                        if (db.MaterialInfoes.Where(s => s.物料編號.Equals(MaterialInfo.物料編號) && s.客戶編號.Equals(MaterialInfo.客戶編號)).Any())
                        {
                            MaterialMessageBox.ShowError("此客戶編號下的物料編號已存在!");
                            return;
                        }
                        db.MaterialInfoes.Add(MaterialInfo);
                        db.SaveChanges();
                    }
                }
                 
                var myWindow = Window.GetWindow(this);
                myWindow.Close();

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            var myWindow = Window.GetWindow(this);
            myWindow.Close();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }
    }
}
