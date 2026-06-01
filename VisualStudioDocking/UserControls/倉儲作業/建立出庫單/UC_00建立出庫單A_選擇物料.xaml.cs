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

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單A_選擇物料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單A_選擇物料 : UserControl, INotifyPropertyChanged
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
        //public ObservableCollection<StockOutListMaterial> StockOutListMaterialData
        //{
        //    get { return (ObservableCollection<StockOutListMaterial>)GetValue(StockOutListMaterialDataProperty); }
        //    set { SetValue(StockOutListMaterialDataProperty, value); }
        //}

        //// Using a DependencyProperty as the backing store for StockOutListPalletData.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty StockOutListMaterialDataProperty =
        //    DependencyProperty.Register("StockOutListMaterialData", typeof(ObservableCollection<StockOutListMaterial>), typeof(UC_00建立出庫單A_選擇物料));


        public ObservableCollection<StockOutListMaterial> StockOutListMaterialData { get; set; } = new ObservableCollection<StockOutListMaterial>(); 
        public UC_00建立出庫單A_選擇物料(ObservableCollection<StockOutListMaterial> 已挑選物料)
        {
            
            InitializeComponent();
            this.DataContext = this; 
            materialinfoViewSource = ((CollectionViewSource)(FindResource("materialinfoViewSource")));

            this.StockOutListMaterialData = 已挑選物料; 
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            var list =  db.MaterialInfoes.ToList(); 
            foreach(var l in list)
            {
                if (!已挑選物料.Where(s=>s.物料編號.Equals(l.物料編號) && s.物料品名.Equals(l.物料品名)).Any())
                {
                    物料清單.Add(l);
                }               
            }
            materialinfoViewSource.Source = 物料清單;
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            resultSelectList = true;
            var myWindow = Window.GetWindow(this);
            myWindow.Close();

        }

        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            MaterialInfo a = SelectedMaterialInfo; 
            resultSelectList = false; 
            var myWindow = Window.GetWindow(this);
            myWindow.Close();
        }

        private void ComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (String.IsNullOrEmpty(cbo選擇物料.Text) == false && String.IsNullOrEmpty(cbo選擇品名.Text) == true)
            {
                String 物料編號 = cbo選擇物料.Text; 
                if (db.MaterialInfoes.Where(s=>s.物料編號.Equals(物料編號)).Any())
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
                    cbo選擇物料.SelectedItem= SelectedMaterialInfo; 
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
    }
}
