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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VisualStudioDocking.UserControls.建立入庫單
{
    /// <summary>
    /// UC_00建立入庫單_T2.xaml 的互動邏輯
    /// </summary>
    /// 

    public abstract class ObservableBase : INotifyPropertyChanged
    {
        public void Set<TValue>(ref TValue field, TValue newValue,
                                [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<TValue>.Default
                                        .Equals(field, default(TValue)) ||
                                                !field.Equals(newValue))
            {
                field = newValue;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
    public class StockInListMaterial_T : ObservableBase
    {

        public string 物料編號 { get; set; }
        public string 物料品名 { get; set; }


        private String _狀態;
        public String 狀態
        {
            get => _狀態;
            set => Set(ref _狀態, value);
        }

        private int _數量;
        public int 數量
        {
            get => _數量;
            set => Set(ref _數量, value);
        }

        private String _入庫編號;
        public String 入庫編號
        {
            get => _入庫編號;
            set => Set(ref _入庫編號, value);
        }

   
    }
    public partial class UC_00建立入庫單_T2 : UserControl
    {
        public ObservableCollection<StockInListMaterial_T> MyCollection { get; }
        = new ObservableCollection<StockInListMaterial_T>();
       
        public UC_00建立入庫單_T2()
        {
            InitializeComponent();
            this.DataContext = this;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());   
            List<StockInListMaterial> list=  db.StockInListMaterials.Where(s => s.單號.Equals("I230418_0001")).ToList(); 

            foreach(var l in list)
            {
                MyCollection.Add(new StockInListMaterial_T
                {
                     入庫編號 = l.物料編號,
                     數量 = (int) l.總數量 
                });
            }
           

            gridPallet.ItemsSource = MyCollection.ToList();
            //gridPallet.BeginningEdit += (sender, args) => args.Cancel = args.EditingEventArgs.OriginalSource is Border;
        }

        private void gridMaterial_BeginningEdit(object sender, DataGridBeginningEditEventArgs e)
        {
            //e.Cancel = e.EditingEventArgs.OriginalSource is Border; 
        }
    }
}
