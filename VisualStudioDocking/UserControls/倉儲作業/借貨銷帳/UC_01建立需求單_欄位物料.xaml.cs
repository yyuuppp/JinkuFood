using BespokeFusion;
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
using VisualStudioDocking.Model;
using VisualStudioDocking.ViewModel;

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// UC_00建立出庫單A_欄位物料.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01建立需求單_欄位物料 : UserControl, INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        //public ObservableCollection<StockOutRequestListMaterial> StockOutRequestListMaterialData {
        //    set;  get; 
        //}
        //= new ObservableCollection<StockOutRequestListMaterial>();


        //public ObservableCollection<StockOutRequestListMaterial> TotalMaterialData
        //{
        //    set; get;
        //}
        //= new ObservableCollection<StockOutRequestListMaterial>();

        //private ObservableCollection<StockOutRequestListPallet> _TotalPalletData
        //  = new ObservableCollection<StockOutRequestListPallet>();
        //public ObservableCollection<StockOutRequestListPallet> TotalPalletData
        //{
        //    set { _TotalPalletData = value; NotifyPropertyChanged(nameof(TotalPalletData)); }
        //    get { return _TotalPalletData; }
        //}



 

        public ObservableCollection<StockOutRequestListPallet> StockOutRequestListSingleMaterialPalletData
        {
            get { return (ObservableCollection<StockOutRequestListPallet>)GetValue(StockOutRequestListSingleMaterialPalletDataProperty); }
            set
            {
                SetValue(StockOutRequestListSingleMaterialPalletDataProperty, value);

            }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListSingleMaterialPalletDataProperty =
            DependencyProperty.Register("StockOutRequestListSingleMaterialPalletData", typeof(ObservableCollection<StockOutRequestListPallet>), typeof(UC_01建立需求單_欄位物料), new PropertyMetadata(new ObservableCollection<StockOutRequestListPallet>()));




        //private StockOutRequestListMaterial selectedMaterial = new StockOutRequestListMaterial();
        //public StockOutRequestListMaterial SelectedMaterial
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
            DependencyProperty.Register("ChosenList", typeof(StockInList), typeof(UC_01建立需求單_欄位物料));//, new PropertyMetadata(0)

        public StockOutRequestListMaterial SelectedMaterial
        {
            get { return (StockOutRequestListMaterial)GetValue(SelectedMaterialProperty); }
            set
            {
                SetValue(SelectedMaterialProperty, value);
            }
        }

        // Using a DependencyProperty as the backing store for SelectedMaterial.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedMaterialProperty =
            DependencyProperty.Register("SelectedMaterial", typeof(StockOutRequestListMaterial), typeof(UC_01建立需求單_欄位物料));//, new PropertyMetadata(0)

        public ObservableCollection<StockOutRequestListPallet> StockOutRequestListPalletData
        {
            get { return (ObservableCollection<StockOutRequestListPallet>)GetValue(StockOutRequestListPalletDataProperty); }
            set { SetValue(StockOutRequestListPalletDataProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListPalletDataProperty =
            DependencyProperty.Register("StockOutRequestListPalletData", typeof(ObservableCollection<StockOutRequestListPallet>), typeof(UC_01建立需求單_欄位物料));

        public ObservableCollection<StockOutRequestListMaterial> StockOutRequestListMaterialData
        {
            get { return (ObservableCollection<StockOutRequestListMaterial>)GetValue(StockOutRequestListMaterialDataProperty); }
            set { SetValue(StockOutRequestListMaterialDataProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestListPalletData.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListMaterialDataProperty =
            DependencyProperty.Register("StockOutRequestListMaterialData", typeof(ObservableCollection<StockOutRequestListMaterial>), typeof(UC_01建立需求單_欄位物料));

        public StockOutRequestList StockOutRequestList
        {
            get { return (StockOutRequestList)GetValue(StockOutRequestListProperty); }
            set { SetValue(StockOutRequestListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListProperty =
            DependencyProperty.Register("StockOutRequestList", typeof(StockOutRequestList), typeof(UC_01建立需求單_欄位物料));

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
        public UC_01建立需求單_欄位物料()
        {
            InitializeComponent();
            DataContext = this;
        }


        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var a = 0; 
        }


       
        private void onOpenChoosePalletCommand(object context)
        {
            try
            {
                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                SearchViewModel searchViewModel = new SearchViewModel();
                searchViewModel.單號 = "";// ChosenList == null ? "" : ChosenList.單號;
                searchViewModel.出庫單號 = "";// StockOutRequestList.單號;
                searchViewModel.客戶編號 = ""; // StockOutRequestList.客戶編號;
                searchViewModel.管制碼 = StockOutRequestList.管制碼;
                searchViewModel.物料編號 = ((StockOutRequestListMaterial)stockOutListMaterialDataGrid.SelectedItem).物料編號;//  SelectedMaterial.物料編號; 


                UC_01建立需求單_挑選庫存 u =
                    new UC_01建立需求單_挑選庫存(searchViewModel,
                    StockOutRequestListSingleMaterialPalletData);
                Binding myBinding = new Binding("MyDataProperty");
                myBinding.Source = this;
                myBinding.Path = new PropertyPath("SelectedMaterial");
                myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                myBinding.Mode = BindingMode.TwoWay;
                //myBinding.Path = "StockOutRequestListPalletData; 
                u.SetBinding(UC_01建立需求單_挑選庫存.SelectedMaterialProperty, myBinding);


                StockOutRequestListSingleMaterialPalletData.Clear();
                foreach (var t in StockOutRequestListPalletData)
                {
                    if (t.序號 == SelectedMaterial.序號)
                        StockOutRequestListSingleMaterialPalletData.Add((StockOutRequestListPallet)t.Clone());
                }

                //Binding myBinding2 = new Binding("MyDataProperty2");
                //myBinding2.Source = this;
                //myBinding2.Path = new PropertyPath("StockOutRequestListPalletDataSingleMaterial");
                //myBinding2.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                //myBinding2.Mode = BindingMode.TwoWay; //只有source update target 
                ////myBinding.Path = "StockOutRequestListPalletData; 
                //u.SetBinding(UC_00建立出庫單A_挑選庫存.StockOutRequestListPalletDataProperty, myBinding2);


                Binding myBinding3 = new Binding("MyDataProperty3");
                myBinding3.Source = this;
                myBinding3.Path = new PropertyPath("StockOutRequestList");
                myBinding3.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                myBinding3.Mode = BindingMode.TwoWay;


                u.SetBinding(UC_01建立需求單_挑選庫存.StockOutRequestListProperty, myBinding3);


                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "選擇庫存物料出庫,需求單號[" + StockOutRequestList.單號 + ",客戶編號=[" + StockOutRequestList.客戶編號 + "],客戶名稱=[" + StockOutRequestList.客戶名 + "]",
                    Content = u,
                    Width = 800,
                    Height = 500,
                    // SizeToContent = SizeToContent.WidthAndHeight,

                    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                };
                u.OnRequestClose += (s, e) => window.Close();

                window.ShowDialog();
                if (u.resultSelectList == true)
                {
                    var list = StockOutRequestListPalletData.Where(s => s.序號 == SelectedMaterial.序號).ToList();
                    foreach (var l in list)
                    {
                        StockOutRequestListPalletData.Remove(l);
                    }

                    StockOutRequestListSingleMaterialPalletData.Clear();
                    foreach (var item in u.StockOutRequestListPalletDataTemporary)
                    {

                        item.Str數量 = item.數量.ToString();
                        StockOutRequestListPalletData.Add(item);
                        StockOutRequestListSingleMaterialPalletData.Add(item);
                    }

                    SelectedMaterial.數量 = (double)StockOutRequestListPalletData.Where(s => s.序號 == SelectedMaterial.序號).Sum(s => s.數量);

                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<onOpenChoosePalletCommand>"+ LogWriter.GetExceptionLineNo(ex));
            }
        }


        private void onDeleteMaterialCommand(object context)
        {
            try
            {
                if (context == null) return;

                StockOutRequestListMaterial tmp = (StockOutRequestListMaterial)context;

                String 暫存中 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.TEMPORARY);
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);

                if (StockOutRequestListPalletData.Where(s => s.序號 == tmp.序號 && (!(s.狀態.Equals(暫存中) || s.狀態.Equals(未處理)))).Any())
                {
                    var palletdata = StockOutRequestListPalletData.Where(s => s.序號 == tmp.序號 && (!(s.狀態.Equals(暫存中) || s.狀態.Equals(未處理)))).FirstOrDefault();
                    MaterialMessageBox.ShowError("入庫編號[" + palletdata.入庫編號 + "]狀態為[" + palletdata.狀態 + "], 不可刪單!");
                    return;
                }

                StockOutRequestListMaterial toRemoved = StockOutRequestListMaterialData.Where(s => s.序號.Equals(tmp.序號)).FirstOrDefault();
                if (toRemoved != null)
                {
                    StockOutRequestListMaterialData.Remove(tmp);
                }

                List<StockOutRequestListPallet> toRemoveds = StockOutRequestListPalletData.Where(s => s.序號 == tmp.序號).ToList();
                foreach (var item in toRemoveds)
                {
                    StockOutRequestListPalletData.Remove(item);
                }

                List<StockOutRequestListPallet> toRemoveds2 = StockOutRequestListSingleMaterialPalletData.Where(s => s.序號 == tmp.序號).ToList();
                foreach (var item in toRemoveds)
                {
                    StockOutRequestListSingleMaterialPalletData.Remove(item);
                }


                int 新序號 = 0;
                foreach (var a in StockOutRequestListMaterialData)
                {
                    新序號++;
                    int 舊序號 = a.序號;
                    a.序號 = 新序號;

                    var list = StockOutRequestListPalletData.Where(s => s.序號 == 舊序號).ToList(); //.ForEach(s => { s.序號 = 新序號; });  
                    foreach (var p in list)
                    {
                        p.序號 = 新序號;
                        //需求編號只要制定了就不變動  
                        //p.需求編號 = p.單號 + "_" + p.序號.ToString("00") + "_" + p.次序號.ToString("00"); 
                    }
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<onDeleteMaterialCommand>"+ LogWriter.GetExceptionLineNo(ex));
            }

        }
        private void gridMaterialChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            try
            {
                if (SelectedMaterial == null) return;

                if (!String.IsNullOrEmpty(SelectedMaterial.物料編號))
                {
                    int 所選序號 = SelectedMaterial.序號;
                    切換所選物料(所選序號);
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<gridMaterialChangeCommandHandler>" + LogWriter.GetExceptionLineNo(ex));
            }
        }
        private void 切換所選物料(int 所選序號)
        {
            try
            {
                StockOutRequestListSingleMaterialPalletData.Clear();

                StockOutRequestListSingleMaterialPalletData.AddRange(StockOutRequestListPalletData.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList());
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<切換所選物料>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        private void addMaterial(object sender, RoutedEventArgs e)
        {

        }
    }
}
