using BespokeFusion;
using LinqKit;
using Prism.Commands;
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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
 
using VisualStudioDocking.Model;
using VisualStudioDocking.ViewModel;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單A_挑選庫存.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單A_挑選庫存 : UserControl, INotifyPropertyChanged
    {
        //預定出貨數量
        private double _出貨中數量 = 0;
        public double 出貨中數量
        {
            get
            {
                return _出貨中數量;
            }
            set
            {
                _出貨中數量 = value;
                NotifyPropertyChanged("出貨中數量");
            }
        }

        SearchViewModel svm = new SearchViewModel();
        public SearchViewModel SearchViewModel
        {
            get
            {
                return svm;
            }
            set
            {
                svm = value;
                NotifyPropertyChanged("SearchViewModel");
            }
        }

        #region propertychanged 
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        #endregion

        public ObservableCollection<MaterialExt> MaterialData { get; }
            = new ObservableCollection<MaterialExt>();
        // public ObservableCollection<StockOutListPallet> palletData { get; set; }
        //= new ObservableCollection<StockOutListPallet>();

        public StockOutListMaterial SelectedMaterial
        {
            get { return (StockOutListMaterial)GetValue(SelectedMaterialProperty); }
            set { SetValue(SelectedMaterialProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedMaterial.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedMaterialProperty =
            DependencyProperty.Register("SelectedMaterial", typeof(StockOutListMaterial), typeof(UC_00建立出庫單A_挑選庫存));//, new PropertyMetadata(0)


        //只存在挑選庫存 不需成為dependency 因為有可能取消作業 所以不可以直接加到 StockOutListPalletData
        public ObservableCollection<StockOutListPallet> StockOutListPalletDataTemporary
        { get; set; } = new ObservableCollection<StockOutListPallet>();

        // Using a DependencyProperty as the backing store for StockOutListPalletData.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty StockOutListPalletDataProperty =
        //    DependencyProperty.Register("StockOutListPalletData", typeof(ObservableCollection<StockOutListPallet>), typeof(UC_00建立出庫單A_挑選庫存));

        public StockOutList StockOutList
        {
            get { return (StockOutList)GetValue(StockOutListProperty); }
            set { SetValue(StockOutListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutListProperty =
            DependencyProperty.Register("StockOutList", typeof(StockOutList), typeof(UC_00建立出庫單A_挑選庫存));


        private ICommand _checkCommand;
        public ICommand CheckCommand
        {
            get { return new DelegateCommand<MaterialExt>(On勾選更改); }
        }
        private ICommand _數量ChangedCommand;
        public ICommand 數量ChangedCommand
        {
            get { return new DelegateCommand<object>(On數量更改); }
        }

        //private void 更新總數量標籤()
        //{
        //    總出貨數量 = 0;
        //    foreach (var l in StockOutListPalletData)
        //    {

        //        總出貨數量 += (double)l.數量;
        //    }
        //}
        public void On數量更改(object parameter)
        {
            if (SelectedMaterial == null) return;

            if (fromCheckBox) { fromCheckBox = false; return; } 
            var values = (object[])parameter;
            var material = (MaterialExt)values[0]; //SelectedItem 
            string 出庫數量 = (String)values[1];//出庫數量  //數量TextBox 


            Boolean findit = false;
            double result = 0;
            if (double.TryParse(出庫數量, out result) == false) return;
            if (result == 0)
            {
                if (material.IsChecked) material.IsChecked = false;
                var l = StockOutListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                if (l != null)
                {
                    StockOutListPalletDataTemporary.Remove(l);
                    //更新總數量標籤(); 
                    return;
                }

            }
            else
            {
                if (material.IsChecked==false)  material.IsChecked = true;
            }

            if (StockOutListPalletDataTemporary != null)
            {
                var l = StockOutListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                if (l != null)
                {
                    l.數量 = result; 
                    //更新總數量標籤();
                    return;
                }
            }

            StockOutListPallet pallet = new StockOutListPallet()
            {
                單號 = SelectedMaterial.單號,
                序號 = SelectedMaterial.序號,
                入庫編號 = material.入庫編號,
                物料編號 = material.物料編號,
                物料品名 = material.物料品名,
                位置 = material.位置,
                單位 = material.單位,
                客戶編號 = material.客戶編號,
                入庫日期 = material.入庫日期,
                收貨日期 = material.收貨日期,
                數量 = result, 
                管制碼 = material.管制碼, 
                規格 = material.規格, 
                備註1 = material.備註1, 
                備註2 = material.備註2, 
                備註3 = material.說明, 
                狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)
            };
            StockOutListPalletDataTemporary.Add(pallet);
            //更新總數量標籤();
        }

        Boolean fromCheckBox = false; 
        public void On勾選更改(MaterialExt material)
        {
            if (SelectedMaterial == null) return; 
            fromCheckBox = true; 
            if (material.IsChecked == true)
            {
                material.Str出庫數量 = (((decimal)material.數量 - (decimal)material.出庫中數量)).ToString() ;
                if (material.出庫數量 <=0)
                {
                    material.IsChecked = false;
                    MaterialMessageBox.ShowError("無數量可出貨");
                    return; 
                }
                    if (StockOutListPalletDataTemporary != null)
                {
                    var l = StockOutListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                    if (l != null)
                    {
                        l.數量 = material.出庫數量;
                        //更新總數量標籤();
                        return;
                    }
                } //else
                //{
                //    StockOutListPalletData = new ObservableCollection<StockOutListPallet>();
                //}

                StockOutListPallet pallet = new StockOutListPallet()
                {
                    單號 = SelectedMaterial.單號,
                    序號 = SelectedMaterial.序號,
                    入庫編號 = material.入庫編號,
                    物料編號 = material.物料編號,
                    物料品名 = material.物料品名,
                    位置 = material.位置,
                    單位 = material.單位,
                    規格 = material.規格,
                    客戶編號 = material.客戶編號,
                    入庫日期 = material.入庫日期,
                    收貨日期 = material.收貨日期,
                    數量 = material.出庫數量,
                    管制碼 = material.管制碼,
                    備註1 = material.備註1, 
                    備註2 =  material.備註2,
                    備註3 = material.說明,
                    狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)
                };
                StockOutListPalletDataTemporary.Add(pallet);

            }
            else if (material.IsChecked == false)
            {
                material.Str出庫數量 = "0";

                Boolean findit = false;

                var l = StockOutListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                if (l != null)
                {
                    StockOutListPalletDataTemporary.Remove(l); material.Str出庫數量 = "0";  return;
                }

            }


            //更新總數量標籤(); 
            
        }

        public UC_00建立出庫單A_挑選庫存()
        {
            InitializeComponent();
            DataContext = this;

        }

        public UC_00建立出庫單A_挑選庫存(SearchViewModel searchViewModel, ObservableCollection<StockOutListPallet> PalleData)
        {
            InitializeComponent();
            DataContext = this;
            this.SearchViewModel = searchViewModel; 

            //原本在serchViewModel裡面塞所選的StockInList資料 但是決定不用使用了  
            StockOutListPalletDataTemporary.Clear();
            StockOutListPalletDataTemporary.AddRange(PalleData);
        }
        private void SearchMaterials(SearchViewModel SearchViewModel)
        {
            //this is called when the button is clicked

            MaterialData.Clear();

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            var predicate_material = PredicateBuilder.True<Material>();
            Boolean predicateMaterial = false;
 
            if (!String.IsNullOrEmpty(SearchViewModel.單號))
            {
                predicate_material = predicate_material.And(p => p.入庫編號.Contains(SearchViewModel.單號));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料編號))
            {
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料編號 == (SearchViewModel.物料編號));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料品名))
            {
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料品名.Contains(SearchViewModel.物料品名));
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶編號))
            {
                predicate_material = predicate_material.And(p => p.客戶編號 == (SearchViewModel.客戶編號));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱))
            {
                predicate_material = predicate_material.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱));
                predicateMaterial = true;
            }
      
            if (!String.IsNullOrEmpty(SearchViewModel.供應商名稱))
            {
                predicate_material = predicate_material.And(p => p.供應商名稱.Contains(SearchViewModel.供應商名稱));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.位置))
            {
                predicate_material = predicate_material.And(p => p.位置.Contains(SearchViewModel.位置));
                predicateMaterial = true;
            }
            //
            if (!String.IsNullOrEmpty(SearchViewModel.管制碼))
            {
                predicate_material = predicate_material.And(p => p.管制碼 == (SearchViewModel.管制碼));
                predicateMaterial = true;
            }

            predicate_material = predicate_material.And(p => p.數量 > 0);
            predicateMaterial = true;

            List<Material> filteredMaterials = db.Materials.Where(predicate_material).ToList();

            if (filteredMaterials.Count<=0)
            {
                MaterialMessageBox.Show("無庫存");
                return;
            }
            foreach (var l in filteredMaterials)
            {                
                MaterialExt material = new MaterialExt()
                {
                    入庫編號 = l.入庫編號,
                    物料編號 = l.物料編號,
                    物料品名 = l.物料品名,
                    位置 = l.位置,
                    客戶編號 = l.客戶編號,
                    數量 = l.數量,
                    總重 = l.總重,
                    單位 = l.單位,
                    規格 = l.規格,
                    收貨日期 = l.收貨日期,
                    入庫日期 = l.入庫日期,
                    製造日期 = l.製造日期,
                    有效期限 = l.有效期限,
                    到期通知 = l.到期通知,
                    說明 = l.說明,
                    備註1 = l.備註1,
                    備註2 = l.備註2, 
                    管制碼 = l.管制碼,
                    租賃棧板 = l.租賃棧板, 
                    //Str出庫數量 = l.數量.ToString(),  
                    //出庫數量 = (double)l.數量 
                };

                String 單號 = StockOutList.單號; 

                String tmp = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                if (db.StockOutListPallets.Where(s => s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp) && s.單號.Equals(單號) == false).Any())
                    material.出庫中數量 = (double)((decimal)db.StockOutListPallets.Where(s => s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp) && s.單號.Equals(單號) == false).Sum(s => s.數量));
                else
                    material.出庫中數量 = 0; 

                //if (db.StockOutListPallets.Where(s => s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp) ).Any())
                //{
                //    if (db.StockOutListPallets.Where(s => s.單號.Equals(SearchViewModel.出庫單號) && s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp)).Any())
                //    {
                //        decimal 須扣除量 =  ((decimal)db.StockOutListPallets.Where(s => s.單號.Equals(SearchViewModel.出庫單號) && s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp)).Sum(s => s.數量));
                //        //material.出庫數量 = (double)  ((decimal) db.StockOutListPallets.Where(s => s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp)).Sum(s => s.數量) - 須扣除量);
                //        material.出庫數量 = material.數量 - 
                //    }
                //}
                MaterialData.Add(material);
            }
        }

        private ICommand _ConfirmCommand;

        public ICommand ConfirmCommand
        {
            get { return new DelegateCommand<object>(onConfirmCommand); }
        }

        private ICommand _CancelCommand;

        public ICommand CancelCommand
        {
            get { return new DelegateCommand<object>(onCancelCommand); }
        }
        public Boolean resultSelectList = false;
        private void onConfirmCommand(object context)
        {
            int i = 1;          
            foreach (var p in StockOutListPalletDataTemporary)
            {
                if (p.序號.Equals(SelectedMaterial.序號)) {
                    p.次序號 = i;
                    p.出庫編號 = p.單號 + "_" + p.序號.ToString("00") + "_" + i.ToString("00");
                    i++;
                }  
            }

            if (StockOutListPalletDataTemporary.Count <= 0)
            {
                MaterialMessageBox.ShowError("尚未選擇庫存物料數量");
                return;
            }
           
            resultSelectList = true;
            OnRequestClose(this, new EventArgs());
        }

        public event EventHandler OnRequestClose;


        private void onCancelCommand(object context)
        {
            resultSelectList = false;
            OnRequestClose(this, new EventArgs());
            //CloseWindowTrigger = true;
        }

        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            //按Search的時候 先把之前要出庫的舊資料show出來 
            if (StockOutListPalletDataTemporary != null && StockOutListPalletDataTemporary.Count > 0)
            {
                SearchMaterials(SearchViewModel);

                foreach (var l in StockOutListPalletDataTemporary)
                {
                    MaterialExt a = MaterialData.Where(s => s.入庫編號.Equals(l.入庫編號)).FirstOrDefault();
                    if (a != null)
                    {
                        //a.出庫中數量 = a.出庫中數量 - (double)l.數量;
                        a.出庫數量 = (double)l.數量 ;
                        a.Str出庫數量 = a.出庫數量.ToString();
                        if (a.出庫數量 > 0)
                            a.IsChecked = true;
                    }
                }
            }
            else
            {
                SearchMaterials(SearchViewModel);
            }
            //materialViewSource.Source = db.Materials.Where(predicate_material).ToList();
        }
    }

    public class MaterialExt : Material, INotifyPropertyChanged
    {
        bool isChecked = false;

        public bool IsChecked
        {
            get { return isChecked; }
            set
            {
                isChecked = value;
                NotifyPropertyChanged("IsChecked");
            }
        }


        //此筆物料的出庫量 
        public double 出庫數量; /*Nullable<String>*/
        private string _Str出庫數量;
        public String Str出庫數量
        {
            get { return _Str出庫數量; }
            set
            {
                if (decimal.TryParse(value, out decimal a))
                {

                    if ((decimal)a > (decimal)(數量 - 出庫中數量))
                    {
                        System.Windows.Forms.MessageBox.Show("[出庫數量]須小於或等於[數量-出庫中數量].");
                        return;
                    }
                    else
                    {
                        出庫數量 = (double)a;
                        _Str出庫數量 = value; 
                    }
                    NotifyPropertyChanged("Str出庫數量");
                }
            }
        }


        //所有出庫單中的總量 
        double _出庫中數量; /*Nullable<String>*/
        public double 出庫中數量
        {
            get { return _出庫中數量; }
            set
            {
                _出庫中數量 = value;
                NotifyPropertyChanged("出庫中數量");
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }


        //變更前儲位 
        //string _變更前儲位; /*Nullable<String>*/
        //public string 變更前儲位
        //{
        //    get { return _變更前儲位; }
        //    set
        //    {
        //        _變更前儲位 = value;
        //        NotifyPropertyChanged("變更前儲位");
        //    }
        //}

        //變更前儲位 
        string _變更後儲位; /*Nullable<String>*/
        public string 變更後儲位
        {
            get { return _變更後儲位; }
            set
            {
                _變更後儲位 = value;
                NotifyPropertyChanged("變更後儲位");
            }
        }


    }
}
