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

namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// UC_00建立出庫單A_挑選庫存.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01建立需求單_挑選庫存 : UserControl, INotifyPropertyChanged
    {

        //int _模式 = 0; //0:新建 1:修改  
        //private int 模式
        //{
        //    get { return _模式; }
        //    set
        //    {
        //        _模式 = value;
        //        NotifyPropertyChanged("模式");
        //    }
        //}
        //private string _需求單客戶編號;
        //public string 需求單客戶編號
        //{
        //    get { return _需求單客戶編號; } 
        //    set {
        //        _需求單客戶編號 = value; 
        //        NotifyPropertyChanged("需求單客戶編號");
        //    }
        //}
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

        public ObservableCollection<MaterialExt> MaterialData { get; set; }
            = new ObservableCollection<MaterialExt>();

        // Using a DependencyProperty as the backing store for StockOutRequestListPalletData.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty MaterialDataProperty =
        //    DependencyProperty.Register("MaterialData", typeof(ObservableCollection<MaterialExt>), typeof(UC_01建立需求單_挑選庫存));


        public StockOutRequestListMaterial SelectedMaterial
        {
            get { return (StockOutRequestListMaterial)GetValue(SelectedMaterialProperty); }
            set { SetValue(SelectedMaterialProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SelectedMaterial.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedMaterialProperty =
            DependencyProperty.Register("SelectedMaterial", typeof(StockOutRequestListMaterial), typeof(UC_01建立需求單_挑選庫存));//, new PropertyMetadata(0)


        //只存在挑選庫存 不需成為dependency 因為有可能取消作業 所以不可以直接加到 StockOutRequestListPalletData
        public ObservableCollection<StockOutRequestListPallet> StockOutRequestListPalletDataTemporary
        { get; set; } = new ObservableCollection<StockOutRequestListPallet>();

        // Using a DependencyProperty as the backing store for StockOutRequestListPalletData.  This enables animation, styling, binding, etc...
        //public static readonly DependencyProperty StockOutRequestListPalletDataProperty =
        //    DependencyProperty.Register("StockOutRequestListPalletData", typeof(ObservableCollection<StockOutRequestListPallet>), typeof(UC_00建立出庫單A_挑選庫存));

        public StockOutRequestList StockOutRequestList
        {
            get { return (StockOutRequestList)GetValue(StockOutRequestListProperty); }
            set { SetValue(StockOutRequestListProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StockOutRequestList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StockOutRequestListProperty =
            DependencyProperty.Register("StockOutRequestList", typeof(StockOutRequestList), typeof(UC_01建立需求單_挑選庫存));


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

        private double _總出貨數量 = 0;
        public double 總出貨數量
        {
            get
            {
                return _總出貨數量;
            }
            set
            {
                _總出貨數量 = value;
                NotifyPropertyChanged("總出貨數量");
            }
        }

       
        private void 更新總數量標籤()
        {
            try
            {
                總出貨數量 = 0;
                foreach (var l in StockOutRequestListPalletDataTemporary)
                {

                    總出貨數量 += (double)l.數量;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        //已經MaterialEx跑完了 才跑這段 開始處理 stockoutrequestlist 
        public void On數量更改(object parameter)
        {
            try
            {
                if (SelectedMaterial == null) return;

                //if (fromCheckBox) { fromCheckBox = false; return; }
                var values = (object[])parameter;
                var material = (MaterialExt)values[0]; //SelectedItem 
                string 出庫數量 = material.Str出庫數量;// (String)values[1];//出庫數量  //數量TextBox 


                Boolean findit = false;
                double result = 0;
                if (double.TryParse(出庫數量, out result) == false) return;
                if (result == 0)
                {
                    if (material.IsChecked) material.IsChecked = false;
                    var l = StockOutRequestListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                    if (l != null)
                    {
                        StockOutRequestListPalletDataTemporary.Remove(l);
                        //更新總數量標籤(); 
                        return;
                    }

                }
                else
                {
                    if (material.IsChecked == false) material.IsChecked = true;
                }

                //出庫數量非0 
                if (StockOutRequestListPalletDataTemporary != null)
                {
                    var l = StockOutRequestListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                    if (l != null)
                    {
                        StockOutRequestListPalletDataTemporary.Remove(l);
                        //l.數量 = result;
                        //更新總數量標籤();
                        //return;
                    }
                }
                Process借貨(material);

                更新總數量標籤();
            }catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<On數量更改>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        Boolean fromCheckBox = false;
        public void On勾選更改(MaterialExt material)//人按了勾選勾勾, 電腦自動輸入Str出庫數量, 然後在MaterialEx裡當作
                                                //手動輸入tb的數值去檢查 
        {
            try
            {
                if (SelectedMaterial == null) return;
                fromCheckBox = true;
                if (material.IsChecked == true)
                {
                    material.Str出庫數量 = (((decimal)material.數量)).ToString();// (((decimal)material.數量 - (decimal)material.出庫中數量)).ToString();
                                                                           //if (material.出庫數量 <= 0)
                                                                           //{
                                                                           //    material.IsChecked = false;
                                                                           //    MaterialMessageBox.ShowError("無數量可出貨");
                                                                           //    return;
                                                                           //}

                    //if (StockOutRequestListPalletDataTemporary != null)
                    //{
                    //    var l = StockOutRequestListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                    //    if (l != null)
                    //    {
                    //        StockOutRequestListPalletDataTemporary.Remove(l);
                    //        //l.數量 = material.出庫數量;                         
                    //        //return;
                    //    }
                    //}

                    //f ((material.數量 - material.出庫數量) >0) 

                    //Process借貨(material);

                }
                else if (material.IsChecked == false)
                {
                    material.Str出庫數量 = "0";

                    Boolean findit = false;

                    var l = StockOutRequestListPalletDataTemporary.Where(s => s.入庫編號.Equals(material.入庫編號)).FirstOrDefault();
                    if (l != null)
                    {
                        StockOutRequestListPalletDataTemporary.Remove(l); material.Str出庫數量 = "0"; return;
                    }

                }


                //更新總數量標籤(); 
                更新總數量標籤();
            } catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<On勾選更改>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        private void Process借貨(MaterialExt material)
        {
            try
            {
                if (material.借貨數量 == 0 && material.出庫數量 > 0)
                {
                    StockOutRequestListPallet pallet = new StockOutRequestListPallet()
                    {
                        單號 = SelectedMaterial.單號,
                        序號 = SelectedMaterial.序號,
                        需求編號 = SelectedMaterial.單號, //for Temp 
                        入庫編號 = material.入庫編號,
                        物料編號 = material.物料編號,
                        物料品名 = material.物料品名,
                        位置 = material.位置,
                        單位 = material.單位,
                        規格 = material.規格,
                        鎖貨單編號 = SelectedMaterial.單號, //for Temp 
                        鎖貨單客戶編號 = StockOutRequestList.客戶編號,
                        鎖貨單客戶名稱 = StockOutRequestList.客戶名,
                        借貨單編號 = "", //方便偵測此單是借貨單
                        借貨單客戶編號 = "",
                        借貨單客戶名稱 = "",
                        入庫日期 = material.入庫日期,
                        收貨日期 = material.收貨日期,
                        數量 = material.出庫數量,
                        管制碼 = material.管制碼,
                        備註1 = material.備註1,
                        備註2 = material.備註2,
                        備註3 = material.說明,
                        批號 = material.批號,
                        狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.TEMPORARY)
                    };
                    StockOutRequestListPalletDataTemporary.Add(pallet);
                    //material.鎖貨單編號 = pallet.需求編號;
                }

                //再處理需要借貨的數量  
                else if (material.借貨數量 > 0)
                {

                    StockOutRequestListPallet bpallet = new StockOutRequestListPallet()
                    {
                        單號 = SelectedMaterial.單號,
                        序號 = SelectedMaterial.序號,
                        需求編號 = SelectedMaterial.單號,//暫時使用 應該是單號+序號+子序號 
                        入庫編號 = material.入庫編號,
                        物料編號 = material.物料編號,
                        物料品名 = material.物料品名,
                        位置 = material.位置,
                        單位 = material.單位,
                        規格 = material.規格,
                        鎖貨單編號 = material.鎖貨單編號,
                        鎖貨單客戶編號 = material.客戶編號,
                        鎖貨單客戶名稱 = material.客戶名稱,
                        借貨單編號 = SelectedMaterial.單號,//暫時使用 應該是單號+序號+子序號 
                        借貨單客戶編號 = StockOutRequestList.客戶編號,
                        借貨單客戶名稱 = StockOutRequestList.客戶名,
                        入庫日期 = material.入庫日期,
                        收貨日期 = material.收貨日期,
                        數量 = material.借貨數量,
                        管制碼 = material.管制碼,
                        批號 = material.批號,
                        備註1 = material.備註1,
                        備註2 = material.備註2,
                        備註3 = material.說明,
                        狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.TEMPORARY)
                    };
                    StockOutRequestListPalletDataTemporary.Add(bpallet);
                    //material.借貨單編號 = bpallet.需求編號;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<Process借貨>" + LogWriter.GetExceptionLineNo(ex));
            }
        }
        public UC_01建立需求單_挑選庫存()
        {
            InitializeComponent();
            DataContext = this;
            更新總數量標籤();
        }


        public UC_01建立需求單_挑選庫存(SearchViewModel searchViewModel,
            ObservableCollection<StockOutRequestListPallet> PalleData)
        {
            try
            {
                InitializeComponent();
                DataContext = this;

                this.SearchViewModel = searchViewModel;
                // this.需求單單號 = 需求單單號; 
                //原本在serchViewModel裡面塞所選的StockInList資料 但是決定不用使用了  
                StockOutRequestListPalletDataTemporary.Clear();
                StockOutRequestListPalletDataTemporary.AddRange(PalleData);

                更新總數量標籤();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<UC_01建立需求單_挑選庫存>" + LogWriter.GetExceptionLineNo(ex));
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
            try
            {
                int i = 1;

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                單號種類 a = 單號種類.REQUEST_PLT;
                String kind = HelpFul_Enum.GetDescript(單號種類.REQUEST_PLT);
                SerialNo sno = db.SerialNoes.Where(s => s.種類.Equals(kind)).FirstOrDefault();
                string 流水號 = sno.序號;
                int i流水號 = int.Parse(流水號);

                foreach (var p in StockOutRequestListPalletDataTemporary)
                {
                    if (p.序號.Equals(SelectedMaterial.序號))
                    {
                        p.次序號 = i;
                        if (String.IsNullOrEmpty(p.需求編號) || p.需求編號.Equals(p.單號))
                        {
                            p.需求編號 = p.單號 + "_" + i流水號.ToString("000"); // p.序號.ToString("00") + "_" + i.ToString("00");
                            i++; i流水號++;
                            if (i流水號 > 999) i流水號 = 000;
                        }
                        if (!String.IsNullOrEmpty(p.借貨單編號) && p.借貨單編號.Equals(StockOutRequestList.單號)) //暫用的
                        {
                            p.借貨單編號 = p.需求編號;
                        }
                        if (!String.IsNullOrEmpty(p.鎖貨單編號) && p.鎖貨單編號.Equals(StockOutRequestList.單號)) //暫用的
                        {
                            p.鎖貨單編號 = p.需求編號;
                        }
                    }
                }

                sno.序號 = i流水號.ToString("000");
                db.SaveChangesAsync();

                if (StockOutRequestListPalletDataTemporary.Count <= 0)
                {
                    MaterialMessageBox.ShowError("尚未選擇庫存物料數量");
                    return;
                }

                resultSelectList = true;
                OnRequestClose(this, new EventArgs());
            }catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<onConfirmCommand>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        public event EventHandler OnRequestClose;


        private void onCancelCommand(object context)
        {
            
            resultSelectList = false;
            OnRequestClose(this, new EventArgs());
            //CloseWindowTrigger = true;
        }

        Boolean onLoadingData = false;
        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                //按Search的時候 先把之前要出庫的舊資料show出來 
                //if (StockOutRequestListPalletDataTemporary != null && StockOutRequestListPalletDataTemporary.Count > 0)
                {
                    SearchMaterials(SearchViewModel);

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                    foreach (var a in MaterialData)
                    {
                        a.IsLoading = true;
                        //此物料正在編輯出庫中
                        if (StockOutRequestListPalletDataTemporary.Where(s => s.入庫編號.Equals(a.入庫編號)).Any())
                        {
                            if (a.入庫編號.Equals("I250409_04_02_2"))
                            {
                                var pp = 0;
                            }

                            StockOutRequestListPallet l = StockOutRequestListPalletDataTemporary.Where(s => s.入庫編號.Equals(a.入庫編號)).FirstOrDefault();
                            a.目前正在編輯的單號 = StockOutRequestList.單號;

                            a.客戶編號 = l.鎖貨單客戶編號;
                            a.客戶名稱 = l.鎖貨單客戶名稱;
                            a.鎖貨單編號 = l.鎖貨單編號;
                            a.借貨單編號 = l.借貨單編號;
                            a.借貨客戶編號 = l.借貨單客戶編號;
                            a.借貨客戶名稱 = l.借貨單客戶名稱;
                            a.批號 = l.批號;
                            a.單位 = l.單位;
                            if (String.IsNullOrEmpty(a.借貨單編號))
                            { a.出庫數量 = (double)l.數量; a.借貨數量 = 0; }
                            else
                            { a.借貨數量 = (double)l.數量; a.出庫數量 = a.借貨數量; }

                            a.Str出庫數量 = a.出庫數量.ToString();

                        }
                        ////此物料已被其他單
                        //else if (db.StockOutRequestListPallets.Where(s=>s.入庫編號.Equals(a.入庫編號) && s.狀態.Equals(未處理)).Any())
                        //{
                        //    StockOutRequestListPallet l = db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(a.入庫編號)).FirstOrDefault();
                        //    a.目前正在編輯的單號 = StockOutRequestList.單號;

                        //    a.客戶編號 = l.鎖貨單客戶編號;
                        //    a.客戶名稱 = l.鎖貨單客戶名稱;
                        //    a.鎖貨單編號 = l.鎖貨單編號;
                        //    a.借貨單編號 = l.借貨單編號;
                        //    a.借貨客戶編號 = l.借貨單客戶編號;
                        //    a.借貨客戶名稱 = l.借貨單客戶名稱;

                        //    if (String.IsNullOrEmpty(a.借貨單編號))
                        //    { a.出庫數量 = (double)l.數量; a.借貨數量 = 0; }
                        //    else
                        //    { a.借貨數量 = (double)l.數量; a.出庫數量 = 0; }

                        //    a.Str出庫數量 = a.出庫數量.ToString();

                        //}
                        //else
                        //{

                        //    a.鎖貨單編號 = ""; 
                        //    a.客戶編號 = "";
                        //    a.客戶名稱 = "";
                        //    a.借貨單編號 = "";
                        //    a.借貨客戶名稱 = "";
                        //    a.借貨客戶編號 = "";
                        //    a.借貨數量 = 0;
                        //    a.出庫數量 = 0;
                        //    a.Str出庫數量 = a.出庫數量.ToString();
                        //}
                        a.IsLoading = false;
                    }

                }
            }catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<SearchCommandHandler>" + LogWriter.GetExceptionLineNo(ex));
            }
             
        }
        /*
        private void LoadingMaterialData(StockOutRequestListPallet l, MaterialExt a)
        {
            
           
            a.目前正在編輯的單號 = StockOutRequestList.單號;

            a.客戶編號 = l.鎖貨單客戶編號;
            a.客戶名稱 = "";

           

            if (l.單號.Equals(StockOutRequestList.單號) ) //這一張單子是我的 
            {
                a.出庫數量 = (double)l.數量;
                if (a.出庫數量 > 0)//有出庫才有鎖貨
                {
                    a.客戶編號 = l.鎖貨單客戶編號;
                    a.客戶名稱 = l.鎖貨單客戶名稱;
                } else
                {
                    a.客戶編號 = "";
                    a.客戶名稱 = "";
                }

               
            } else //這一張單子不是我的 
            {
                a.出庫數量 = 0;
                a.客戶名稱 = l.鎖貨客戶名稱;
                a.客戶編號 = l.鎖貨客戶編號;
            }

            if (!String.IsNullOrEmpty(l.借貨需求編號) || !String.IsNullOrEmpty(l.借貨客戶編號))
            {

                a.客戶名稱 = l.鎖貨客戶名稱;
                a.客戶編號 = l.鎖貨客戶編號;
                a.借貨客戶名稱 = l.借貨客戶名稱;
                a.借貨客戶編號 = l.借貨客戶編號;
                a.借貨數量 = l.數量 == null ? 0 : (double)l.數量;
            }
            else if (!String.IsNullOrEmpty(l.單號))
            {
                //a.需求單號 = l.單號;
                a.借貨客戶名稱 = "";
                a.借貨客戶編號 = "";
                a.借貨數量 = 0;
            }

            a.Str出庫數量 = a.出庫數量.ToString();
            if (a.出庫數量 > 0)
                a.IsChecked = true;
        } 
        */
        private void SearchMaterials(SearchViewModel SearchViewModel)
        {
            try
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
                    predicate_material = predicate_material.And(p => p.管制碼.Contains(SearchViewModel.管制碼));
                    predicateMaterial = true;
                }
                if (!String.IsNullOrEmpty(SearchViewModel.批號))
                {
                    predicate_material = predicate_material.And(p => p.批號.Contains(SearchViewModel.批號));
                    predicateMaterial = true;
                }

                predicate_material = predicate_material.And(p => p.數量 > 0);
                predicateMaterial = true;

                List<Material> filteredMaterials = db.Materials.Where(predicate_material).ToList();

                if (filteredMaterials.Count <= 0)
                {
                    MaterialMessageBox.Show("無庫存");
                    return;
                }
                foreach (var f in filteredMaterials)
                {
                    MaterialExt material = new MaterialExt()
                    {
                        目前正在編輯的單號 = StockOutRequestList.單號,
                        入庫編號 = f.入庫編號,
                        物料編號 = f.物料編號,
                        物料品名 = f.物料品名,
                        位置 = f.位置,
                        鎖貨單編號 = f.鎖貨單編號,
                        客戶編號 = f.客戶編號,
                        客戶名稱 = f.客戶名稱,
                        借貨單編號 = f.借貨單編號,
                        借貨客戶名稱 = f.借貨客戶名稱,
                        借貨客戶編號 = f.借貨客戶編號,
                        數量 = f.數量,
                        總重 = f.總重,
                        單位 = f.單位,
                        規格 = f.規格,
                        批號 = f.批號,
                        收貨日期 = f.收貨日期,
                        入庫日期 = f.入庫日期,
                        製造日期 = f.製造日期,
                        有效期限 = f.有效期限,
                        到期通知 = f.到期通知,
                        說明 = f.說明,
                        備註1 = f.備註1,
                        備註2 = f.備註2,
                        管制碼 = f.管制碼,
                        租賃棧板 = f.租賃棧板,

                    };



                    String 單號 = StockOutRequestList.單號;


                    String tmp = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                    //if (db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(f.入庫編號) && s.狀態.Equals(tmp)).Any()) {
                    //    StockOutRequestListPallet p = db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(f.入庫編號) && s.狀態.Equals(tmp)).FirstOrDefault(); 
                    //    if (p.借貨客戶編號.)
                    //    material.出庫中數量 = 0;// (double)((decimal)db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp) && s.單號.Equals(單號) == false).Sum(s => s.數量));
                    //} else
                    //    material.出庫中數量 = 0;

                    //if (db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp) ).Any())
                    //{
                    //    if (db.StockOutRequestListPallets.Where(s => s.單號.Equals(SearchViewModel.出庫單號) && s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp)).Any())
                    //    {
                    //        decimal 須扣除量 =  ((decimal)db.StockOutRequestListPallets.Where(s => s.單號.Equals(SearchViewModel.出庫單號) && s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp)).Sum(s => s.數量));
                    //        //material.出庫數量 = (double)  ((decimal) db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(l.入庫編號) && s.狀態.Equals(tmp)).Sum(s => s.數量) - 須扣除量);
                    //        material.出庫數量 = material.數量 - 
                    //    }
                    //}
                    MaterialData.Add(material);
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<SearchMaterials>" + LogWriter.GetExceptionLineNo(ex));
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
            bool isLoading = false;
            public bool IsLoading
            {
                get { return isLoading; }
                set
                {
                    isLoading = value;
                    NotifyPropertyChanged("IsLoading");
                }
            }

            public String _目前正在編輯的單號;
            public String 目前正在編輯的單號
            {
                //目前正在編輯的單號
                get { return _目前正在編輯的單號; }
                set
                {
                    _目前正在編輯的單號 = value;
                    NotifyPropertyChanged("目前正在編輯的單號");
                }
            }


            public double _借貨數量;
            public double 借貨數量
            {
                get { return _借貨數量; }
                set
                {
                    _借貨數量 = value;
                    NotifyPropertyChanged("借貨數量");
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
                    try
                    {
                        if (String.IsNullOrEmpty(value))
                        {
                            出庫數量 = 0; _Str出庫數量 = ""; NotifyPropertyChanged("Str出庫數量");
                        }
                        else if (decimal.TryParse(value, out decimal a))
                        {
                            //沒有被綁貨 或 修改單子 
                            //只要有被借貨 都不能修改  只能刪除 所以這裡不用討論借貨狀況 
                            if (String.IsNullOrEmpty(客戶編號) || (String.IsNullOrEmpty(鎖貨單編號) == false && 鎖貨單編號.Contains(目前正在編輯的單號)))
                            {
                                if (((decimal)a > (decimal)(數量)))
                                {
                                    System.Windows.Forms.MessageBox.Show("[出庫數量]須小於或等於[數量].");
                                    Str出庫數量 = 數量.ToString();
                                    NotifyPropertyChanged("Str出庫數量");
                                    return;
                                }
                                else
                                {
                                    出庫數量 = (double)a;
                                    _Str出庫數量 = a.ToString();
                                    NotifyPropertyChanged("Str出庫數量");
                                }
                            }
                            else //有被綁貨 需借貨
                            {
                                if (((decimal)a > (decimal)(數量)))
                                {
                                    System.Windows.Forms.MessageBox.Show("[借貨數量]須小於或等於[數量].");
                                    return;
                                }
                                else
                                {
                                    if (IsLoading == false)//表示真的是來借貨的 非loading舊資料時被傳呼
                                    {
                                        CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                                        {
                                            TxtMessage = { Text = "欲借貨此庫存?共借貨[" + a.ToString() + "]件" },
                                            TxtTitle = { Text = "警告" },
                                            BtnOk = { Content = "Yes" },
                                            BtnCancel = { Content = "No" },
                                        };

                                        msg.Show();
                                        MessageBoxResult results = msg.Result;
                                        if (results == MessageBoxResult.Cancel)
                                        {
                                            return;
                                        }
                                    }

                                    出庫數量 = (double)a;
                                    _Str出庫數量 = value;
                                    借貨數量 = (double)a;

                                    NotifyPropertyChanged("借貨數量");
                                    NotifyPropertyChanged("Str出庫數量");
                                    return;

                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("<Str出庫數量>" + LogWriter.GetExceptionLineNo(ex));
                    }
                }
            }


            //所有出庫單中的總量 
            //double _出庫中數量;  
            //public double 出庫中數量
            //{
            //    get { return _出庫中數量; }
            //    set
            //    {
            //        _出庫中數量 = value;
            //        NotifyPropertyChanged("出庫中數量");
            //    }
            //}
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


}
