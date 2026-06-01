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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
 
using VisualStudioDocking;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.UserCnontrolVM;
using VisualStudioDocking.UserControls.新建出庫單;
using VisualStudioDocking.ViewModel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單A2.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單A2 : UserControl, INotifyPropertyChanged
    {

        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        private StockOutListMaterial selectedStockOutListMaterial;
        public StockOutListMaterial SelectedStockOutListMaterial
        {
            get { return selectedStockOutListMaterial; }
            set
            {
                selectedStockOutListMaterial = value;
                NotifyPropertyChanged(nameof(SelectedStockOutListMaterial));
            }
        }


        private StockOutList stockOutList;
        public StockOutList StockOutList
        {
            get { return stockOutList; }
            set
            {
                stockOutList = value;
                NotifyPropertyChanged(nameof(StockOutList));
            }
        }

        private StockInList selectedStockInList;
        public StockInList SelectedStockInList
        {
            get { return selectedStockInList; }
            set
            {
                selectedStockInList = value;
                NotifyPropertyChanged(nameof(SelectedStockInList));
            }
        }

        private ObservableCollection<StockOutListMaterial> _StockOutListMaterialData
            = new ObservableCollection<StockOutListMaterial>();
        public ObservableCollection<StockOutListMaterial> StockOutListMaterialData
        {
            get { return _StockOutListMaterialData; }
            set
            {
                _StockOutListMaterialData = value;
                NotifyPropertyChanged(nameof(StockOutListMaterialData));
            }
        }
        private ObservableCollection<StockOutListPallet> _StockOutListPalletData
            = new ObservableCollection<StockOutListPallet>();
        public ObservableCollection<StockOutListPallet> StockOutListPalletData
        {
            set
            {
                _StockOutListPalletData = value;
                NotifyPropertyChanged(nameof(StockOutListPalletData));
            }
            get { return _StockOutListPalletData; }
        }

        private ObservableCollection<StockOutListPallet> _StockOutListSingleMaterialPalletData
           = new ObservableCollection<StockOutListPallet>();
        public ObservableCollection<StockOutListPallet> StockOutListSingleMaterialPalletData
        {
            set
            {
                _StockOutListSingleMaterialPalletData = value;
                NotifyPropertyChanged(nameof(StockOutListSingleMaterialPalletData));
            }
            get { return _StockOutListSingleMaterialPalletData; }
        }


        MainWindowViewModel windowviewmodel;
        PaneViewModel pane;
        模式 mode = 模式.創建;
        enum 模式
        {
            創建 = 1,
            更改 = 2
        }
        //CollectionViewSource PalletCollectionViewSource;
        //ICollectionView PalletCollectionView; 
        public UC_00建立出庫單A2()
        {
            InitializeComponent();
        }
        public UC_00建立出庫單A2(PaneViewModel pane)
        {
            InitializeComponent();
            DataContext = this;

            mode = 模式.創建;
            this.pane = pane;
            this.windowviewmodel = pane.WindowViewModel;

            LoadingData();

        }

        public UC_00建立出庫單A2(String 單號)
        {
            InitializeComponent();
            DataContext = this;
            mode = 模式.更改;

            btnCancelList.Visibility = Visibility.Visible;
            //update
            if (db.StockOutLists.Where(s => s.單號.Equals(單號)).Any())
            {
                StockOutList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();

                var mats = db.StockOutListMaterials.Where(s => s.單號.Equals(StockOutList.單號)).ToList();
                foreach (var m in mats)
                {
                    StockOutListMaterialData.Add(m);
                }
                if (mats.Count > 0)
                {
                    SelectedStockOutListMaterial = StockOutListMaterialData.FirstOrDefault();

                }
                var pats = db.StockOutListPallets.Where(s => s.單號.Equals(StockOutList.單號)).ToList();
                foreach (var m in pats)
                {
                    m.Str數量 = m.數量.ToString();
                    StockOutListPalletData.Add(m);
                }
                String[] splits = StockOutList.管制碼.Split(',');
                if (splits.Length > 0)
                {
                    if (splits[0].Equals(HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)) && SelectedStockInList == null)
                    {
                        String 入庫單號 = splits[1];
                        if (db.StockInLists.Where(s => s.單號.Equals(入庫單號)).Any())
                            SelectedStockInList = db.StockInLists.Where(s => s.單號.Equals(入庫單號)).FirstOrDefault();
                        else if (db.StockInListHistories.Where(s => s.單號.Equals(入庫單號)).Any())
                        {
                            SelectedStockInList = new StockInList();
                            StockInListHistory history = db.StockInListHistories.Where(s => s.單號.Equals(入庫單號)).FirstOrDefault();
                            MyStaticValues.CopyPropertiesTo<StockInListHistory, StockInList>(history, SelectedStockInList);
                        }
                    }
                }

                if (mats.Count > 0)
                {
                    StockOutListSingleMaterialPalletData.Clear();
                    StockOutListSingleMaterialPalletData.AddRange(StockOutListPalletData.Where(s => s.序號 == SelectedStockOutListMaterial.序號).ToList());
                }
            }

        }

        private void LoadingData()
        {
            SelectedStockInList = null;
            SelectedStockOutListMaterial = null;
            StockOutList = new StockOutList()
            {
                單號 = "", // EF.Get單號序號(單號種類.STKOT), 
                創建人員 = MyLogin.LoginUserName,
                狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL),
                管制碼 = HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)
            };

            StockOutListMaterialData.Clear();
            StockOutListPalletData.Clear();

        }
        private void PalletFilter(object sender, FilterEventArgs e)
        {
            //var obj = e.Item as StockOutListPallet;
            //if (obj != null)
            //{
            //    if (obj.序號 == SelectedMaterial)
            //        e.Accepted = true;
            //    else
            //        e.Accepted = false;
            //}
        }
        //private void changed(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs args)
        //{
        //    //You get notified here two times.
        //    MessageBox.Show("Changed"); 
        //}
        private ICommand _AddListCommand;
        public ICommand AddListCommand
        {
            get { return new DelegateCommand<Object>(OnAddListCommand); }
        }
        public void OnAddListCommand(object parameter)
        {
            try
            {


                if (StockOutList.管制碼.Contains(HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)) && StockOutList.管制碼.IndexOf(",") <= 0)
                {
                    StockOutList.管制碼 = StockOutList.管制碼 + "," + SelectedStockInList.單號;
                }
                //update
                if (db.StockOutLists.Where(s => s.單號.Equals(StockOutList.單號)).Any())
                {
                    db.SaveChanges();

                    var myWindow = Window.GetWindow(this);
                    myWindow.DialogResult = true;
                    myWindow.Close();

                    //LoadingData();

                }
                else
                {
                    db.StockOutLists.Add(StockOutList);
                    foreach (var l in StockOutListMaterialData)
                    {
                        if (l.總數量 > 0)
                        {
                            db.StockOutListMaterials.Add(l);
                            //var pallets = StockOutListPalletData.Where(s=>s.序號 == l.序號).ToList();
                            //nt 次序號 = 1;
                            //foreach (var p in pallets)
                            {
                                //p.單號 = StockOutList.單號;
                                //p.次序號 = 次序號; 次序號++;
                                //p.出庫編號 = StockOutList.單號 + "_" + p.次序號.ToString("000");
                            }
                        }
                    }


                    db.StockOutListPallets.AddRange(StockOutListPalletData);
                    db.SaveChanges();

                    MaterialMessageBox.Show("建檔成功!", "通知");

                    LoadingData();
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);

            }
        }

        private ICommand _CancelListCommand;
        public ICommand CancelListCommand
        {
            get { return new DelegateCommand<Object>(OnCancelListCommand); }
        }

        public void OnCancelListCommand(object parameter)
        {
            if (mode == 模式.創建)
            {
                EF.Rtrn單號序號(單號種類.STKOT, StockOutList.單號);
                if (pane != null && windowviewmodel != null)
                    windowviewmodel.RemovePane(pane);
            }
            else
            {
                var myWindow = Window.GetWindow(this);
                myWindow.DialogResult = false;
                myWindow.Close();
            }
            //EF.Rtrn單號序號(單號種類.STKOT, StockOutList.單號);
            //Window.GetWindow(this).Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }




        //OpenSelectListCommand 
        private ICommand _OpenSelectListCommand;

        public ICommand OpenSelectListCommand
        {
            get { return new DelegateCommand<object>(onOpenSelectListCommand); }
        }
        //OpenSelectListCommand 
        private ICommand _AddMaterialCommand;

        public ICommand AddMaterialCommand
        {
            get { return new DelegateCommand<object>(onAddMaterialCommand); }
        }
        private void onAddMaterialCommand(object context)
        {
            //resultSelectList
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
            UC_00建立出庫單A_選擇物料 u = new UC_00建立出庫單A_選擇物料(StockOutListMaterialData);
            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "挑選物料",
                Content = u,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };
            window.ShowDialog();
            if (u.resultSelectList == true)
            {
                MaterialInfo m = u.SelectedMaterialInfo;
                int max序號 = 0;
                if (StockOutListMaterialData.Count > 0)
                    max序號 = StockOutListMaterialData.Max(s => s.序號);
                StockOutListMaterialData.Add(new StockOutListMaterial()
                {
                    單號 = StockOutList.單號,
                    物料編號 = m.物料編號,
                    物料品名 = m.物料品名,
                    //入庫數量 = m.總數量,
                    //剩餘數量 = 庫存數量,
                    總數量 = 0,
                    序號 = max序號 + 1
                });

            }
        }
        private void onOpenSelectListCommand(object context)
        {
            try
            {
                if (String.IsNullOrEmpty(StockOutList.單號))
                {
                    MaterialMessageBox.Show("請先申請單號"); return;
                }
                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
                UC_00建立出庫單A_挑選入庫單 u = new UC_00建立出庫單A_挑選入庫單();
                u.MySelectListEvent += wnd_MySelectListEvent;
                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "選擇入庫單來製作出庫",
                    Content = u,
                    SizeToContent = SizeToContent.WidthAndHeight,
                    Width = 500,

                    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                };
                u.OnRequestClose += (s, e) => window.Close();
                window.ShowDialog();

                if (u.resultSelectList)
                {
                    StockOutListPalletData.Clear();
                }
                //if (((UC_00建立出庫單A_挑選入庫單)u.DataContext).resultSelectList == true)
                //{
                //    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void wnd_MySelectListEvent(object value)
        {
            SelectedStockInList = (StockInList)value;


            // TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            //SelectedStockInList = ((UC_00建立出庫單A_挑選入庫單)u.DataContext).SelectedList;


            StockOutList.客戶編號 = SelectedStockInList.客戶編號;
            StockOutList.客戶名 = SelectedStockInList.客戶名稱;

            StockOutListMaterialData.Clear();

            List<StockInListMaterial> stkin_materials = db.StockInListMaterials.Where(s => s.單號.Equals(SelectedStockInList.單號)).ToList();
            foreach (var m in stkin_materials)
            {
                double 庫存數量 = 0;
                if (db.Materials.Where(s => s.入庫編號.Contains(m.單號) && s.物料編號.Equals(m.物料編號)).Any())
                {
                    庫存數量 = (double)db.Materials.Where(s => s.入庫編號.Contains(m.單號) && s.物料編號.Equals(m.物料編號)).Sum(s => s.數量);
                }
                StockOutListMaterialData.Add(new StockOutListMaterial()
                {
                    單號 = StockOutList.單號,
                    物料編號 = m.物料編號,
                    物料品名 = m.物料品名,
                    //入庫數量 = m.總數量,
                    //剩餘數量 = 庫存數量,
                    總數量 = 0,
                    序號 = m.序號
                });

            }


        }


    }


}
