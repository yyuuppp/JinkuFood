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
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VisualStudioDocking.ViewModel;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單A_欄位物料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單A_欄位物料 : UserControl, INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        //public ObservableCollection<StockOutListMaterial> StockOutListMaterialData {
        //    set;  get; 
        //}
        //= new ObservableCollection<StockOutListMaterial>();


        //public ObservableCollection<StockOutListMaterial> TotalMaterialData
        //{
        //    set; get;
        //}
        //= new ObservableCollection<StockOutListMaterial>();

        //private ObservableCollection<StockOutListPallet> _TotalPalletData
        //  = new ObservableCollection<StockOutListPallet>();
        //public ObservableCollection<StockOutListPallet> TotalPalletData
        //{
        //    set { _TotalPalletData = value; NotifyPropertyChanged(nameof(TotalPalletData)); }
        //    get { return _TotalPalletData; }
        //}



 

        public ObservableCollection<StockOutListPallet> StockOutListSingleMaterialPalletData
        {
            get { return (ObservableCollection<StockOutListPallet>)GetValue(StockOutListSingleMaterialPalletDataProperty); }
            set
            {
                SetValue(StockOutListSingleMaterialPalletDataProperty, value);

            }
        }

        // Using a DependencyProperty as the backing store for StockOutListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutListSingleMaterialPalletDataProperty =
            DependencyProperty.Register("StockOutListSingleMaterialPalletData", typeof(ObservableCollection<StockOutListPallet>), typeof(UC_00建立出庫單A_欄位物料), new PropertyMetadata(new ObservableCollection<StockOutListPallet>()));




        //private StockOutListMaterial selectedMaterial = new StockOutListMaterial();
        //public StockOutListMaterial SelectedMaterial
        //{
        //    get
        //    {
        //        return selectedMaterial;
        //    }
        //    set
        //    {
        //        selectedMaterial = value;
        //        NotifyPropertyChanged("SelectedMaterial");
        //    }
        //}



        public StockInList ChosenList
        {
            get { return (StockInList)GetValue(ChosenListProperty); }
            set { SetValue(ChosenListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ChosenList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ChosenListProperty =
            DependencyProperty.Register("ChosenList", typeof(StockInList), typeof(UC_00建立出庫單A_欄位物料));//, new PropertyMetadata(0)

        public StockOutListMaterial SelectedMaterial
        {
            get { return (StockOutListMaterial)GetValue(SelectedMaterialProperty); }
            set
            {
                SetValue(SelectedMaterialProperty, value);
            }
        }

        // Using a DependencyProperty as the backing store for SelectedMaterial.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedMaterialProperty =
            DependencyProperty.Register("SelectedMaterial", typeof(StockOutListMaterial), typeof(UC_00建立出庫單A_欄位物料));//, new PropertyMetadata(0)

        public ObservableCollection<StockOutListPallet> StockOutListPalletData
        {
            get { return (ObservableCollection<StockOutListPallet>)GetValue(StockOutListPalletDataProperty); }
            set { SetValue(StockOutListPalletDataProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutListPalletDataProperty =
            DependencyProperty.Register("StockOutListPalletData", typeof(ObservableCollection<StockOutListPallet>), typeof(UC_00建立出庫單A_欄位物料));

        public ObservableCollection<StockOutListMaterial> StockOutListMaterialData
        {
            get { return (ObservableCollection<StockOutListMaterial>)GetValue(StockOutListMaterialDataProperty); }
            set { SetValue(StockOutListMaterialDataProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutListMaterialDataProperty =
            DependencyProperty.Register("StockOutListMaterialData", typeof(ObservableCollection<StockOutListMaterial>), typeof(UC_00建立出庫單A_欄位物料));

        public StockOutList StockOutList
        {
            get { return (StockOutList)GetValue(StockOutListProperty); }
            set { SetValue(StockOutListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutListProperty =
            DependencyProperty.Register("StockOutList", typeof(StockOutList), typeof(UC_00建立出庫單A_欄位物料));

        //OpenSelectListCommand 
        private ICommand _OpenChoosePalletCommand;

        public ICommand OpenChoosePalletCommand
        {
            get { return new DelegateCommand<object>(onOpenChoosePalletCommand); }
        }
        private ICommand _DeleteMaterialCommand;

        public ICommand DeleteMaterialCommand
        {
            get { return new DelegateCommand<object>(onDeleteMaterialCommand); }
        }
        public UC_00建立出庫單A_欄位物料()
        {
            InitializeComponent();
            DataContext = this;
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

        }


       
        private void onOpenChoosePalletCommand(object context)
        {
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            SearchViewModel searchViewModel = new SearchViewModel();
            searchViewModel.單號 = "";// ChosenList == null ? "" : ChosenList.單號;
            searchViewModel.出庫單號 = "";// StockOutList.單號;
            searchViewModel.客戶編號 = StockOutList.客戶編號;
            searchViewModel.管制碼 = StockOutList.管制碼; 
            searchViewModel.物料編號 = ((StockOutListMaterial)stockOutListMaterialDataGrid.SelectedItem).物料編號;//  SelectedMaterial.物料編號; 
            UC_00建立出庫單A_挑選庫存 u =
                new UC_00建立出庫單A_挑選庫存(searchViewModel,
                StockOutListSingleMaterialPalletData);

            Binding myBinding = new Binding("MyDataProperty");
            myBinding.Source = this;
            myBinding.Path = new PropertyPath("SelectedMaterial");
            myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            myBinding.Mode = BindingMode.TwoWay;
            //myBinding.Path = "StockOutListPalletData; 
            u.SetBinding(UC_00建立出庫單A_挑選庫存.SelectedMaterialProperty, myBinding);


            StockOutListSingleMaterialPalletData.Clear();
            foreach (var t in StockOutListPalletData)
            {
                if (t.序號 == SelectedMaterial.序號)
                    StockOutListSingleMaterialPalletData.Add((StockOutListPallet)t.Clone());
            }

            //Binding myBinding2 = new Binding("MyDataProperty2");
            //myBinding2.Source = this;
            //myBinding2.Path = new PropertyPath("StockOutListPalletDataSingleMaterial");
            //myBinding2.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            //myBinding2.Mode = BindingMode.TwoWay; //只有source update target 
            ////myBinding.Path = "StockOutListPalletData; 
            //u.SetBinding(UC_00建立出庫單A_挑選庫存.StockOutListPalletDataProperty, myBinding2);

            Binding myBinding3 = new Binding("MyDataProperty3");
            myBinding3.Source = this;
            myBinding3.Path = new PropertyPath("StockOutList");
            myBinding3.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            myBinding3.Mode = BindingMode.TwoWay;

            u.SetBinding(UC_00建立出庫單A_挑選庫存.StockOutListProperty, myBinding3);


            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "選擇庫存物料出庫",
                Content = u,
                SizeToContent = SizeToContent.WidthAndHeight,
              
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
            };
            u.OnRequestClose += (s, e) => window.Close();

            window.ShowDialog();
            if (u.resultSelectList == true)
            {
                var list = StockOutListPalletData.Where(s => s.序號 == SelectedMaterial.序號).ToList();
                foreach (var l in list)
                {
                    StockOutListPalletData.Remove(l);
                }

                StockOutListSingleMaterialPalletData.Clear();
                foreach (var item in u.StockOutListPalletDataTemporary)
                {
                    item.Str數量 = item.數量.ToString();
                    StockOutListPalletData.Add(item);
                    StockOutListSingleMaterialPalletData.Add(item);
                }                
                
                SelectedMaterial.數量 = (double)StockOutListPalletData.Where(s => s.序號 == SelectedMaterial.序號).Sum(s => s.數量);

            }
        }


        private void onDeleteMaterialCommand(object context)
        {
            if (context == null) return; 
            StockOutListMaterial tmp = (StockOutListMaterial)context;

            StockOutListMaterial toRemoved = StockOutListMaterialData.Where(s => s.物料編號.Equals(tmp.物料編號)).FirstOrDefault(); 
            if (toRemoved != null) {
                StockOutListMaterialData.Remove(tmp);
            }

            List<StockOutListPallet> toRemoveds = StockOutListPalletData.Where(s=>s.序號 == tmp.序號 && s.物料編號.Equals(tmp.物料編號)).ToList();
            foreach (var item in toRemoveds)
            {
                StockOutListPalletData.Remove(item); 
            }

            List<StockOutListPallet> toRemoveds2 = StockOutListSingleMaterialPalletData.Where(s => s.序號 == tmp.序號 && s.物料編號.Equals(tmp.物料編號)).ToList();
            foreach (var item in toRemoveds)
            {
                StockOutListSingleMaterialPalletData.Remove(item);
            }
             

            int 新序號 = 0; 
            foreach(var a in StockOutListMaterialData)
            {
                新序號++; 
                int 舊序號 = a.序號;
                a.序號 = 新序號;

                var list = StockOutListPalletData.Where(s => s.序號 == 舊序號).ToList(); //.ForEach(s => { s.序號 = 新序號; });  
                foreach(var p in list)
                {
                    p.序號 = 新序號;
                    p.出庫編號 = p.單號 + "_" + p.序號.ToString("00") + "_" + p.次序號.ToString("00"); 
                }
            }

        }
        private void gridMaterialChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedMaterial == null) return;

            if (!String.IsNullOrEmpty(SelectedMaterial.物料編號))
            {
                int 所選序號 = SelectedMaterial.序號;
                切換所選物料(所選序號);
            }
        }
        private void 切換所選物料(int 所選序號)
        {
            StockOutListSingleMaterialPalletData.Clear();

            StockOutListSingleMaterialPalletData.AddRange(StockOutListPalletData.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號==SelectedMaterial.序號).ToList());
  
        }

        private void addMaterial(object sender, RoutedEventArgs e)
        {

        }
    }
}
