using BespokeFusion;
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
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// UC_00建立出庫單A_選擇物料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01建立需求單_選擇物料 : UserControl, INotifyPropertyChanged
    {
        CollectionViewSource materialinfoViewSource;

        public Boolean resultSelectList = false;
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public ObservableCollection<MaterialInfo> 物料清單 { get; set; } = new ObservableCollection<MaterialInfo>();

        private MaterialInfo _SelectedMaterialInfo = new MaterialInfo();
        public MaterialInfo SelectedMaterialInfo
        {
            get
            {
                return _SelectedMaterialInfo;
            }
            set
            {
                _SelectedMaterialInfo = value;
                NotifyPropertyChanged("SelectedMaterialInfo");
            }
        }

        private double _需求數量 = 0;
        public double 需求數量
        {
            get
            {
                return _需求數量;
            }
            set
            {
                _需求數量 = value;
                NotifyPropertyChanged("需求數量");
            }
        }
         
        public ObservableCollection<StockOutRequestListMaterial> StockOutRequestListMaterialData { get; set; } = new ObservableCollection<StockOutRequestListMaterial>(); 
        public UC_01建立需求單_選擇物料(ObservableCollection<StockOutRequestListMaterial> 已挑選物料)
        {

            try
            {
                InitializeComponent();
                this.DataContext = this;
                materialinfoViewSource = ((CollectionViewSource)(FindResource("materialinfoViewSource")));

                this.StockOutRequestListMaterialData = 已挑選物料;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var list = db.MaterialInfoes.Where(s => s.停用 == false).ToList();
                foreach (var l in list)
                {
                    if (!已挑選物料.Where(s => s.物料編號.Equals(l.物料編號) && s.物料品名.Equals(l.物料品名)).Any())
                    {
                        物料清單.Add(l);
                    }
                }
                materialinfoViewSource.Source = 物料清單;
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<UC_01建立需求單_選擇物料>"+ LogWriter.GetExceptionLineNo(ex));
            }
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                resultSelectList = true;
                var myWindow = Window.GetWindow(this);
                myWindow.Close();
            } catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<AddCommandHandler>" +LogWriter.GetExceptionLineNo(ex));
            }

        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                MaterialInfo a = SelectedMaterialInfo;
                resultSelectList = false;
                var myWindow = Window.GetWindow(this);
                myWindow.Close();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<CancelCommandHandler>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        private void ComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                if (String.IsNullOrEmpty(cbo選擇物料.Text) == false && String.IsNullOrEmpty(cbo選擇品名.Text) == true)
                {
                    String 物料編號 = cbo選擇物料.Text;
                    if (db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號)).Any())
                    {
                        SelectedMaterialInfo = db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號)).FirstOrDefault();
                        cbo選擇物料.SelectedItem = SelectedMaterialInfo;
                    }
                }

                else if (String.IsNullOrEmpty(cbo選擇品名.Text) == false && String.IsNullOrEmpty(cbo選擇物料.Text) == true)
                {
                    String 物料品名 = cbo選擇品名.Text;
                    if (db.MaterialInfoes.Where(s => s.物料品名.Equals(物料品名)).Any())
                    {
                        SelectedMaterialInfo = db.MaterialInfoes.Where(s => s.物料品名.Equals(物料品名)).FirstOrDefault();
                        cbo選擇物料.SelectedItem = SelectedMaterialInfo;
                    }
                }
                else if (SelectedMaterialInfo.物料編號 == null) //初始loading combox的itemsource時, selectedMaterialInfo沒有賦予值
                                                            //在此自動賦予值  雖然方法不是很好 但目前想不出別的方法  
                {
                    String 物料編號 = cbo選擇物料.Text;
                    if (db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號)).Any())
                    {
                        SelectedMaterialInfo = db.MaterialInfoes.Where(s => s.物料編號.Equals(物料編號)).FirstOrDefault();
                        //cbo選擇物料.SelectedItem = SelectedMaterialInfo;
                    }
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<ComboBox_TextChanged>" + LogWriter.GetExceptionLineNo(ex));
            }
            
        }
    }
}
