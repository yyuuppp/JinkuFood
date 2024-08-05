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
using System.Windows.Navigation;
using System.Windows.Shapes;
 
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.UserCnontrolVM;
using VisualStudioDocking.ViewModel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;
using EntityFramework.Extensions;
using System.Configuration;
using Telerik.Windows.Controls.MaterialControls;
using System.Linq.Dynamic;
using Spire.Pdf.Exporting.XPS.Schema;

namespace VisualStudioDocking.UserControls.新建出庫單
{
    /// <summary>
    /// UC_00建立出庫單_A.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00建立出庫單A : UserControl, INotifyPropertyChanged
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
        private Visibility _CancelButtonVisibility = Visibility.Collapsed;
        public Visibility CancelButtonVisibility
        {
            get
            {
                return _CancelButtonVisibility;
            }
            set
            {
                _CancelButtonVisibility = value;
                NotifyPropertyChanged("CancelButtonVisibility");
            }
        }
        //CollectionViewSource PalletCollectionViewSource;
        //ICollectionView PalletCollectionView; 
        public UC_00建立出庫單A()
        {
            InitializeComponent();
        }
        public UC_00建立出庫單A(PaneViewModel pane)
        {
            InitializeComponent();
            DataContext = this;

            mode = 模式.創建;
            this.pane = pane;
            this.windowviewmodel = pane.WindowViewModel;

            LoadingData();

        }

        public UC_00建立出庫單A(String 單號)
        {
            InitializeComponent();
            DataContext = this;
            mode = 模式.更改;
            CancelButtonVisibility = Visibility.Visible;

            //update
            if (db.StockOutLists.Where(s => s.單號.Equals(單號)).Any())
            {
                StockOutList tmpStockOutList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();

                StockOutList = MyClone.Clone(tmpStockOutList); 

                List<StockOutListMaterial> mats = db.StockOutListMaterials.Where(s => s.單號.Equals(StockOutList.單號)).ToList();
                foreach (var m in mats)
                {
                   StockOutListMaterial tm = new StockOutListMaterial(); 
                   tm = MyClone.Clone(m);
                    StockOutListMaterialData.Add(tm);
                }
                if (mats.Count > 0)
                {
                    SelectedStockOutListMaterial = StockOutListMaterialData.FirstOrDefault();

                }
                List<StockOutListPallet> pats = db.StockOutListPallets.Where(s => s.單號.Equals(StockOutList.單號)).ToList();
                foreach (var m in pats)
                {
                    var tm = MyClone.Clone(m); 
                    tm.Str數量 = m.數量.ToString();
                    StockOutListPalletData.Add(tm);
                }
                if (StockOutList.管制碼 != null)
                {
                    String[] splits = StockOutList.管制碼.Split(',');
                    if (splits.Length > 0)
                    {
                        if (splits[0].Equals(HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)) && SelectedStockInList == null)
                        {
                            String 入庫單號 = splits[1];
                            if (db.StockInLists.Where(s => s.單號.Equals(入庫單號)).Any())
                            {
                                SelectedStockInList = db.StockInLists.Where(s => s.單號.Equals(入庫單號)).FirstOrDefault();
                            }
                            else if (db.StockInListHistories.Where(s => s.單號.Equals(入庫單號)).Any())
                            {
                                SelectedStockInList = new StockInList();
                                StockInListHistory history = db.StockInListHistories.Where(s => s.單號.Equals(入庫單號)).FirstOrDefault();
                                MyStaticValues.CopyPropertiesTo<StockInListHistory, StockInList>(history, SelectedStockInList);
                            }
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
                //管制碼 = HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)
            };

            StockOutListSingleMaterialPalletData.Clear();
            StockOutListMaterialData.Clear();
            StockOutListPalletData.Clear();

        }
        //private void PalletFilter(object sender, FilterEventArgs e)
        //{
        //    //var obj = e.Item as StockOutListPallet;
        //    //if (obj != null)
        //    //{
        //    //    if (obj.序號 == SelectedMaterial)
        //    //        e.Accepted = true;
        //    //    else
        //    //        e.Accepted = false;
        //    //}
        //}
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
                if (StockOutListPalletData.Count <= 0)
                {
                    MaterialMessageBox.ShowError("無出庫棧板!"); return;
                }

             


                //如果有物料數量0的調整一下  


                var itemsToRemove = StockOutListMaterialData.Where(l => l.數量 <= 0).ToList();
                if (itemsToRemove.Count > 0)
                {
                    MaterialMessageBox.ShowError("物料編號[" + itemsToRemove.First().物料編號 + "]數量需大於0!"); return;
                }

                var itemsToRemove2 = StockOutListPalletData.Where(l => l.數量 <= 0).ToList();
                if (itemsToRemove2.Count > 0)
                {
                    MaterialMessageBox.ShowError("出庫編號[" + itemsToRemove2.First().出庫編號 + "]數量需大於0!"); return;
                }


                var a = StockOutListPalletData.GroupBy(s => s.入庫編號).Select(
                g => new
                {
                    入庫編號 = g.Key,
                    總數 = g.Sum(s => s.數量)
                });

                Boolean isReturn = false; 
                a.ForEach(s =>
                {
                    String 入庫編號 = s.入庫編號;
                    if (db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).Any())
                    {
                        String str數量 = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault().數量.ToString();
                        decimal 數量 = decimal.Parse(str數量);
                        if (數量 < decimal.Parse(s.總數.ToString()))
                        {
                            isReturn = true; 
                            MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]數量為[" + s.總數 + "], 不夠出庫數量[" + 數量 + "]!"); return;
                        }
                    }
                    else
                    {
                        isReturn = true; 
                        MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]庫存為空!"); return;
                    }

                });

                if (isReturn) return;


                var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(StockOutList.單號)).ToList();
                if (pallets != null && pallets.Count > 0) db.StockOutListPallets.RemoveRange(pallets);

                var materials = db.StockOutListMaterials.Where(s => s.單號.Equals(StockOutList.單號)).ToList();
                if (materials != null && materials.Count > 0) db.StockOutListMaterials.RemoveRange(materials);


                var list = db.StockOutLists.Where(s => s.單號.Equals(StockOutList.單號)).FirstOrDefault();
                if (list != null) db.StockOutLists.Remove(list);



                if (SelectedStockInList != null && String.IsNullOrEmpty(SelectedStockInList.單號))
                {
                    //StockOutList.管制碼 = HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST) + "," + SelectedStockInList.單號;
                }
                else
                {
                    //StockOutList.管制碼 = HelpFul_Enum.GetDescript(出庫單種類.FROM_MATERIAL_SELECTED);
                }


                db.SaveChanges(); 

                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                db.StockOutLists.Add(StockOutList);                 
                db.StockOutListMaterials.AddRange(StockOutListMaterialData);
                db.StockOutListPallets.AddRange(StockOutListPalletData);
                db.SaveChanges();

                //update
                if (mode == 模式.更改)
                {
                    var myWindow = Window.GetWindow(this);
                    myWindow.DialogResult = true;
                    myWindow.Close();
                }
                else
                {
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
            try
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
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);

            }
            //EF.R
            //trn單號序號(單號種類.STKOT, StockOutList.單號);
            //Window.GetWindow(this).Close();
        }



        private ICommand _deleteStockInListCommand;
        public ICommand DeleteStockInListCommand
        {
            get { return new DelegateCommand<Object>(OnDeleteStockInListCommand); }
        }

        public void OnDeleteStockInListCommand(object parameter)
        {
            this.SelectedStockInList = null;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }



        private ICommand _DeleateAllMaterialCommand;

        public ICommand DeleateAllMaterialCommand
        {
            get { return new DelegateCommand<object>(onDeleateAllMaterialCommand); }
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
            if (String.IsNullOrEmpty(StockOutList.單號))
            {
                MaterialMessageBox.Show("請先申請單號"); return;
            }

            //resultSelectList
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
            UC_00建立出庫單A_選擇物料 u = new UC_00建立出庫單A_選擇物料(StockOutListMaterialData);

            //Binding myBinding = new Binding("MyDataProperty");
            //myBinding.Source = this;
            //myBinding.Path = new PropertyPath("StockOutListMaterialData");
            //myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
            //myBinding.Mode = BindingMode.TwoWay;

            //u.SetBinding(UC_00建立出庫單A_選擇物料.StockOutListMaterialDataProperty, myBinding);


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

                if (StockOutListMaterialData.Where(s => s.物料編號.Equals(m.物料編號)).Any())
                {
                    MaterialMessageBox.ShowError("此物料已存在!", "通知");
                    return;
                }
                if ( String.IsNullOrEmpty(m.物料品名 ) == true && String.IsNullOrEmpty(m.物料編號) == false )
                {
                    String 物料品名 = db.MaterialInfoes.Where(s => s.物料編號.Equals(m.物料編號)).FirstOrDefault().物料品名;
                    m.物料品名 = 物料品名; 
                }
                if (String.IsNullOrEmpty(m.物料編號) == true && String.IsNullOrEmpty(m.物料品名) == false)
                {
                    String 物料編號 = db.MaterialInfoes.Where(s => s.物料品名.Equals(m.物料品名)).FirstOrDefault().物料編號;
                    m.物料編號 = 物料編號;
                }
                StockOutListMaterialData.Add(new StockOutListMaterial()
                {
                    單號 = StockOutList.單號,
                    物料編號 = m.物料編號,
                    物料品名 = m.物料品名,
                    //入庫數量 = m.總數量,
                    //剩餘數量 = 庫存數量,
                    數量 = 0,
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
                 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void onDeleateAllMaterialCommand(object context)
        {
            StockOutListMaterialData.Clear();
            StockOutListPalletData.Clear(); 
            StockOutListSingleMaterialPalletData.Clear();

        }

        //選擇入庫單製作於此function處理 
        void wnd_MySelectListEvent(object value)
        {
            SelectedStockInList = (StockInList)value;


            

            //SelectedStockInList = ((UC_00建立出庫單A_挑選入庫單)u.DataContext).SelectedList;

            String 單號 = SelectedStockInList.單號;

            StockOutList.客戶編號 = SelectedStockInList.客戶編號;
            StockOutList.客戶名 = SelectedStockInList.客戶名稱;

            StockOutListMaterialData.Clear();
            StockOutListPalletData.Clear();


            if (db.StockInLists.Where(s => s.單號.Equals(單號)).Any())
            {
                loadFromStkIn(單號);
            }
            else if (db.StockInListHistories.Where(s => s.單號.Equals(單號)).Any())
            {
                loadFromStkInHistory(單號);
            }

            StockOutList.管制碼 = SelectedStockInList.管制碼;
            StockOutList.備註 = SelectedStockInList.備註; 

            SelectedStockOutListMaterial = StockOutListMaterialData.First();
            StockOutListSingleMaterialPalletData.Clear();

            StockOutListSingleMaterialPalletData.AddRange(StockOutListPalletData.Where(s => s.單號.Equals(SelectedStockOutListMaterial.單號) && s.序號 == SelectedStockOutListMaterial.序號).ToList());

        }


        public void loadFromStkIn(String 單號)
        {


            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                StockInList list = db.StockInLists.Where(s => s.單號.Equals(單號)).FirstOrDefault(); 
                List<StockInListMaterial> stkin_materials = db.StockInListMaterials.Where(s => s.單號.Equals(單號)).ToList();


                int 序號 = 0;


                foreach (var m in stkin_materials)
                {
                    double 庫存總數量 = 0;
                    序號++;

                    List<Material> mats = db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).ToList();

                    int 次序號 = 0;
                    String 規格 = ""; 
                    foreach (var mat in mats)
                    {
                        次序號++;

                        規格 = mat.規格; 

                        String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);
                        String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                        double 出庫中數量 = 0; 
                        if (db.StockOutListPallets.Where(s => s.入庫編號.Equals(mat.入庫編號) && s.狀態.Equals(未處理) && !s.狀態.Equals(已取消)).Any())
                            出庫中數量 = (double) db.StockOutListPallets.Where(s=>s.入庫編號.Equals(mat.入庫編號) && s.狀態.Equals(未處理) && !s.狀態.Equals(已取消)).Sum(s => s.數量);
                        double 可出庫數量 = (double)mat.數量 - 出庫中數量;

                        ////if (可出庫數量 > 0)
                        //{
                            StockOutListPallet p = new StockOutListPallet()
                            {
                                序號 = 序號,
                                次序號 = 次序號,
                                物料編號 = m.物料編號,
                                物料品名 = mat.物料品名,
                                單號 = StockOutList.單號,
                                位置 = mat.位置,
                                入庫編號 = mat.入庫編號,
                                出庫編號 = StockOutList.單號 + "_" + 序號.ToString("00") + "_" + 次序號.ToString("00"),
                                入庫日期 = mat.入庫日期,
                                客戶編號 = mat.客戶編號,
                                數量 = 可出庫數量,
                                有效期限 = mat.有效期限,
                                管制碼 = mat.管制碼,
                                Str數量 = (可出庫數量).ToString(),
                                狀態 = 未處理,
                                規格 = mat.規格,
                                備註1 = mat.備註1,
                                備註2 = mat.備註2,
                                備註3 = mat.說明,
                            };
                            if (mat.有效期限 is not null)
                            {
                                p.有效期限 = mat.有效期限;
                            }
                            if (mat.管制碼 is not null)
                            {
                                p.管制碼 = mat.管制碼;
                            }
                            StockOutListPalletData.Add(p);
                        //}
                        庫存總數量 += 可出庫數量; 
                    }

                    //if (db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Any())
                    //    庫存總數量 = (double)db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Sum(s => s.數量);


                    //if (庫存總數量 > 0)
                    //{

                        StockOutListMaterialData.Add(new StockOutListMaterial()
                        {
                            單號 = StockOutList.單號,
                            物料編號 = m.物料編號,
                            物料品名 = m.物料品名,                          
                            數量 = 庫存總數量,
                            序號 = 序號,
                            備註 = 規格,
                            管制碼 = list.管制碼
                        });
                    //}
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public void loadFromStkInHistory(String 單號)
        {

            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                //入庫單已經進入歷史 從歷史資料撈出來做出庫單 
                StockInListHistory list = db.StockInListHistories.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                List<StockInListMaterialHistory> stkin_materials = db.StockInListMaterialHistories.Where(s => s.單號.Equals(單號)).ToList();


                int 序號 = 0;

                String 規格 = ""; 

                foreach (var m in stkin_materials)
                {
                    double 庫存總數量 = 0;
                    序號++;

                    List<Material> mats = db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).ToList();

                    int 次序號 = 0;
                    foreach (var mat in mats)
                    {
                        次序號++;

                        規格 = mat.規格; 
                        String 已出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);
                        String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                        double 出庫中數量 = 0;
                        if (db.StockOutListPallets.Where(s => s.入庫編號.Equals(mat.入庫編號) && !s.狀態.Equals(已出庫) && !s.狀態.Equals(已取消)).Any())
                            出庫中數量 = (double)db.StockOutListPallets.Where(s => s.入庫編號.Equals(mat.入庫編號) && !s.狀態.Equals(已出庫) && !s.狀態.Equals(已取消)).Sum(s => s.數量);
                        double 可出庫數量 = (double)mat.數量 - 出庫中數量;

                        //if (可出庫數量 > 0)
                        //{
                            StockOutListPallet p = new StockOutListPallet()
                            {
                                序號 = 序號,
                                次序號 = 次序號,
                                物料編號 = m.物料編號,
                                物料品名 = mat.物料品名,
                                單號 = StockOutList.單號,
                                位置 = mat.位置,
                                入庫編號 = mat.入庫編號,
                                出庫編號 = StockOutList.單號 + "_" + 序號.ToString("00") + "_" + 次序號.ToString("00"),
                                入庫日期 = mat.入庫日期,
                                客戶編號 = mat.客戶編號,
                                數量 = 可出庫數量,
                                Str數量 = 可出庫數量.ToString(),
                                狀態 = 未處理,
                                規格 = mat.規格,
                                備註1 = mat.備註1,
                                備註2 = mat.備註2,
                                備註3 = mat.說明
                            };
                            if (mat.有效期限 is not null)
                            {
                                p.有效期限 = mat.有效期限;
                            }
                            if (mat.管制碼 is not null)
                            {
                                p.管制碼 = mat.管制碼;
                            }

                            庫存總數量 += 可出庫數量;
                            StockOutListPalletData.Add(p);
                        //}
                    }
                    
                    //if (db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Any())
                    //    庫存總數量 = (double)db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Sum(s => s.數量);



                    StockOutListMaterialData.Add(new StockOutListMaterial()
                    {
                        單號 = StockOutList.單號,
                        物料編號 = m.物料編號,
                        物料品名 = m.物料品名,
                        //入庫數量 = m.總數量,
                        //剩餘數量 = 庫存數量,
                        數量 = 庫存總數量,
                        序號 = 序號,
                        管制碼 = list.管制碼, 
                        備註 = 規格 
                    });

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
