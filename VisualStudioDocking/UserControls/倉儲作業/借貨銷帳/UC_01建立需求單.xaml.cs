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
using VisualStudioDocking.UserControls.新建出庫單;
using VisualStudioDocking.Model.SQLDB;
using Newtonsoft.Json;
using System.Diagnostics.Eventing.Reader;
using System.Windows.Media.TextFormatting;
namespace VisualStudioDocking.UserControls.借貨銷帳
{
    /// <summary>
    /// Interaction logic for UC_01建立需求單.xaml
    /// </summary>
    public partial class UC_01建立需求單 : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        private StockOutRequestListMaterial selectedStockOutRequestListMaterial;
        public StockOutRequestListMaterial SelectedStockOutRequestListMaterial
        {
            get { return selectedStockOutRequestListMaterial; }
            set
            {
                selectedStockOutRequestListMaterial = value;
                NotifyPropertyChanged(nameof(SelectedStockOutRequestListMaterial));
            }
        }


        private StockOutRequestList stockOutRequestList;
        public StockOutRequestList StockOutRequestList
        {
            get { return stockOutRequestList; }
            set
            {
                stockOutRequestList = value;
                NotifyPropertyChanged(nameof(StockOutRequestList));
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

        private ObservableCollection<StockOutRequestListMaterial> _StockOutRequestListMaterialData
            = new ObservableCollection<StockOutRequestListMaterial>();
        public ObservableCollection<StockOutRequestListMaterial> StockOutRequestListMaterialData
        {
            get { return _StockOutRequestListMaterialData; }
            set
            {
                _StockOutRequestListMaterialData = value;
                NotifyPropertyChanged(nameof(StockOutRequestListMaterialData));
            }
        }
        private ObservableCollection<StockOutRequestListPallet> _StockOutRequestListPalletData
            = new ObservableCollection<StockOutRequestListPallet>();
        public ObservableCollection<StockOutRequestListPallet> StockOutRequestListPalletData
        {
            set
            {
                _StockOutRequestListPalletData = value;
                NotifyPropertyChanged(nameof(StockOutRequestListPalletData));
            }
            get { return _StockOutRequestListPalletData; }
        }

        public List<StockOutRequestListPallet> OriginalStockOutRequestListPalletData = new List<StockOutRequestListPallet>();

        private ObservableCollection<StockOutRequestListPallet> _StockOutRequestListSingleMaterialPalletData
           = new ObservableCollection<StockOutRequestListPallet>();
        public ObservableCollection<StockOutRequestListPallet> StockOutRequestListSingleMaterialPalletData
        {
            set
            {
                _StockOutRequestListSingleMaterialPalletData = value;
                NotifyPropertyChanged(nameof(StockOutRequestListSingleMaterialPalletData));
            }
            get { return _StockOutRequestListSingleMaterialPalletData; }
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
        public UC_01建立需求單()
        {
            InitializeComponent();
        }
        public UC_01建立需求單(PaneViewModel pane)
        {
            InitializeComponent();
            DataContext = this;

            mode = 模式.創建;
            this.pane = pane;
            this.windowviewmodel = pane.WindowViewModel;

            LoadingData();
        }
        public UC_01建立需求單(String 單號)
        {
            try
            {
                InitializeComponent();
                DataContext = this;
                mode = 模式.更改;
                CancelButtonVisibility = Visibility.Visible;

                //update
                if (db.StockOutRequestLists.Where(s => s.單號.Equals(單號)).Any())
                {
                    StockOutRequestList tmpStockOutRequestList = db.StockOutRequestLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();

                    StockOutRequestList = MyClone.Clone(tmpStockOutRequestList);

                    List<StockOutRequestListMaterial> mats = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(StockOutRequestList.單號)).ToList();
                    foreach (var m in mats)
                    {
                        StockOutRequestListMaterial tm = new StockOutRequestListMaterial();
                        tm = MyClone.Clone(m);
                        StockOutRequestListMaterialData.Add(tm);
                    }
                    if (mats.Count > 0)
                    {
                        SelectedStockOutRequestListMaterial = StockOutRequestListMaterialData.FirstOrDefault();

                    }
                    List<StockOutRequestListPallet> pats = db.StockOutRequestListPallets.Where(s => s.單號.Equals(StockOutRequestList.單號)).ToList();
                    foreach (var m in pats)
                    {
                        var tm = MyClone.Clone(m);
                        tm.Str數量 = m.數量.ToString();
                        StockOutRequestListPalletData.Add(tm);
                        OriginalStockOutRequestListPalletData.Add(tm);
                    }
                    if (StockOutRequestList.管制碼 != null)
                    {
                        String[] splits = StockOutRequestList.管制碼.Split(',');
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
                        StockOutRequestListSingleMaterialPalletData.Clear();
                        StockOutRequestListSingleMaterialPalletData.AddRange(StockOutRequestListPalletData.Where(s => s.序號 == SelectedStockOutRequestListMaterial.序號).ToList());
                    }
                }
            }catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<UC_01建立需求單>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        private void LoadingData()
        {
            try
            {
                SelectedStockInList = null;
                SelectedStockOutRequestListMaterial = null;
                StockOutRequestList = new StockOutRequestList()
                {
                    單號 = "", // EF.Get單號序號(單號種類.STKOT), 
                    創建人員 = MyLogin.LoginUserName,
                    狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL),
                    //管制碼 = HelpFul_Enum.GetDescript(出庫單種類.FROM_STKIN_LIST)
                };

                StockOutRequestListSingleMaterialPalletData.Clear();
                StockOutRequestListMaterialData.Clear();
                StockOutRequestListPalletData.Clear();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<LoadingData>" + LogWriter.GetExceptionLineNo(ex));
            }

        }
        //private void PalletFilter(object sender, FilterEventArgs e)
        //{
        //    //var obj = e.Item as StockOutRequestListPallet;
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

        private void Process原本有後來被刪掉的()  
        {
            try
            {
                foreach (var v in OriginalStockOutRequestListPalletData)
                {
                    String 需求編號 = v.需求編號;
                    String 客戶編號 = stockOutRequestList.客戶編號;
                    String 入庫編號 = v.入庫編號;

                    //後來被刪掉了
                    if (StockOutRequestListPalletData.Where(s => s.需求編號.Equals(需求編號) && s.入庫編號.Equals(入庫編號)).Any() == false)
                    {
                        //修正物料
                        var 借貨物料 = db.Materials.Where(s => s.借貨單編號.Equals(需求編號) && s.入庫編號.Equals(入庫編號)).ToList();


                        借貨物料.ForEach(s => s.借貨單編號 = "");
                        借貨物料.ForEach(s => s.借貨客戶編號 = "");
                        借貨物料.ForEach(s => s.借貨客戶名稱 = "");


                        var 鎖貨物料 = db.Materials.Where(s => s.鎖貨單編號.Equals(需求編號) && s.入庫編號.Equals(入庫編號)).ToList();
                        鎖貨物料.ForEach(s => s.鎖貨單編號 = "");
                        鎖貨物料.ForEach(s => s.客戶編號 = "");
                        鎖貨物料.ForEach(s => s.客戶名稱 = "");


                        var toRemovedPallets = db.StockOutRequestListPallets.Where(s => s.需求編號.Equals(需求編號) && s.入庫編號.Equals(入庫編號)).ToList();

                        //A不鎖貨了  直接刪
                        //db.StockOutRequestLists.RemoveRange(toRemovedList);
                        //db.StockOutRequestListMaterials.RemoveRange(toRemovedMaterials);
                        db.StockOutRequestListPallets.RemoveRange(toRemovedPallets);

                        //B不借貨了 前面刪掉B 這裡更新A 
                        var requestAlist = db.StockOutRequestListPallets.Where(s => s.借貨單編號.Equals(需求編號) && s.入庫編號.Equals(入庫編號)).ToList();

                        requestAlist.ForEach(s => s.借貨單編號 = "");
                        requestAlist.ForEach(s => s.借貨單客戶名稱 = "");
                        requestAlist.ForEach(s => s.借貨單客戶編號 = "");

                    }

                }

            }catch(Exception ex)
            {
                MaterialMessageBox.ShowError("<Process原本有後來被刪掉的>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        
        //確定要建立需求單的時候 才能更新Material 註記的借貨資料 
        public void OnAddListCommand(object parameter)
        {
            try
            {
                String 列印單號;

                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                if (StockOutRequestListPalletData.Count <= 0)
                {
                    
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "無出庫棧板!確定刪除此需求單[" + StockOutRequestList.單號 + "]?" },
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
                    else
                    {
                        String 單號 = StockOutRequestList.單號;
                        String 客戶編號 = StockOutRequestList.客戶編號;

                        
                        //處理物料 
                        Process原本有後來被刪掉的();

                        var toRemovedMaterial = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(單號) ).ToList();
                        if (toRemovedMaterial.Count>0)
                            db.StockOutRequestListMaterials.RemoveRange(toRemovedMaterial);

                        var toRemovedList = db.StockOutRequestLists.Where(s => s.單號.Equals(StockOutRequestList.單號)).FirstOrDefault();
                        if (toRemovedList != null)
                            db.StockOutRequestLists.Remove(toRemovedList);

                      
                        /*
                        var toRemovedList = db.StockOutRequestLists.Where(s => s.單號.Equals(單號)).ToList();
                        var toRemovedMaterials = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(單號)).ToList();
                        var toRemovedPallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(單號)).ToList();

                        //A不鎖貨了  直接刪
                        db.StockOutRequestLists.RemoveRange(toRemovedList);
                        db.StockOutRequestListMaterials.RemoveRange(toRemovedMaterials);
                        db.StockOutRequestListPallets.RemoveRange(toRemovedPallets);

                        //B不借貨了 前面刪掉B 這裡更新A 
                        var requestBlist = OriginalStockOutRequestListPalletData.Where(s => s.單號.Equals(單號)).ToList();
                        foreach (var requestB in requestBlist)
                        {
                            String 需求編號 = requestB.需求編號;

                            var requestAlist = db.StockOutRequestListPallets.Where(s => s.借貨單編號.Equals(需求編號)).ToList();
                            requestAlist.ForEach(s => s.借貨單編號 = "");
                            requestAlist.ForEach(s => s.借貨單客戶名稱 = "");
                            requestAlist.ForEach(s => s.借貨單客戶編號 = "");
                        }
                        */



                        db.SaveChanges();

                        var myWindow = Window.GetWindow(this);
                        //myWindow.DialogResult = true;
                        myWindow.Close();
                    }
                    return;
                }


                

                //如果有物料數量0的調整一下  


                var itemsToRemove = StockOutRequestListMaterialData.Where(l => l.數量 <= 0).ToList();
                if (itemsToRemove.Count > 0)
                {
                    MaterialMessageBox.ShowError("物料編號[" + itemsToRemove.First().物料編號 + "]數量需大於0!"); return;
                }

                var itemsToRemove2 = StockOutRequestListPalletData.Where(l => l.數量 <= 0).ToList();
                if (itemsToRemove2.Count > 0)
                {
                    MaterialMessageBox.ShowError("出庫編號[" + itemsToRemove2.First().需求編號 + "]數量需大於0!"); return;
                }

                String 暫存中 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.TEMPORARY);
                String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                //處理StockOutRequestListPalletData裡的資料 
                //檢查庫存數量夠不夠
                var a = StockOutRequestListPalletData.Where(s=>s.狀態.Equals(暫存中)).GroupBy(s => s.入庫編號).Select(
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
                            MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]數量為[" + s.總數 + "], 不夠需求數量[" + 數量 + "]!"); return;
                        }
                    }
                    else
                    {
                        isReturn = true;
                        MaterialMessageBox.ShowError("入庫編號[" + 入庫編號 + "]庫存為空!"); return;
                    }

                });
 
                if (isReturn) return;

               

                ////刪除舊的 再存檔新的 
                //var pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(StockOutRequestList.單號)).ToList();
                //if (pallets != null && pallets.Count > 0) db.StockOutRequestListPallets.RemoveRange(pallets);

                //var materials = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(StockOutRequestList.單號)).ToList();
                //if (materials != null && materials.Count > 0) db.StockOutRequestListMaterials.RemoveRange(materials);


                //var list = db.StockOutRequestLists.Where(s => s.單號.Equals(StockOutRequestList.單號)).FirstOrDefault();
                //if (list != null) db.StockOutRequestLists.Remove(list);

               
                for (int i = 0; i < StockOutRequestListPalletData.Count; i++)
                {
                    if (!StockOutRequestListPalletData[i].狀態.Equals(暫存中)) continue;
                    //只處理 [暫存中] 
                    String 入庫編號 = StockOutRequestListPalletData[i].入庫編號;
                    Material mat = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                    //有剩下
                    Material matsplit1 = new Material();
                    Material matsplit2 = new Material();

                    //需求小於庫存 拆兩份 第2份被新的鎖
                    //1. 此物料沒有被鎖貨, 直接A索貨需要的
                    //2. 此物料已被A鎖貨, 跟A借貨
                    if ((mat.數量 > StockOutRequestListPalletData[i].數量))
                    {
                        
                        //沒有被鎖 
                        if (String.IsNullOrEmpty(mat.鎖貨單編號) == true)
                        {
                            //MyClone.CloneDifferentClass(mat, matsplit1);
                            //MyClone.CloneDifferentClass(mat, matsplit2);

                            string jsonString = JsonConvert.SerializeObject(mat);
                            matsplit1 = JsonConvert.DeserializeObject<Material>(jsonString);
                            matsplit2 = JsonConvert.DeserializeObject<Material>(jsonString);

                            string 入庫根號 = matsplit1.入庫編號.Substring(0, 13);
                            string new_stkin_seriaono_1 = EF.Get入庫編號流水號(入庫根號);
                            string new_stkin_seriaono_2 = EF.Get入庫編號流水號(入庫根號);

                           
                            matsplit1.入庫編號 =   new_stkin_seriaono_1;
                            matsplit2.入庫編號 =   new_stkin_seriaono_2 ;

                            matsplit1.數量 = mat.數量 - StockOutRequestListPalletData[i].數量;//剩下沒被鎖的 

                            matsplit2.數量 = StockOutRequestListPalletData[i].數量;//A鎖貨 
                            matsplit2.鎖貨單編號 = StockOutRequestListPalletData[i].需求編號;
                            matsplit2.客戶編號 = StockOutRequestListPalletData[i].鎖貨單客戶編號.ToString();
                            matsplit2.客戶名稱 = StockOutRequestListPalletData[i].鎖貨單客戶名稱.ToString();

                            StockOutRequestListPalletData[i].入庫編號 = matsplit2.入庫編號;
                            StockOutRequestListPalletData[i].鎖貨單編號 = StockOutRequestListPalletData[i].需求編號;
                        }
                        else  //這份庫存已被A鎖 記得更新A的需求單 
                        {
                            MyClone.CloneDifferentClass(mat, matsplit1);
                            MyClone.CloneDifferentClass(mat, matsplit2);

                            string jsonString = JsonConvert.SerializeObject(mat);
                            matsplit1 = JsonConvert.DeserializeObject<Material>(jsonString);
                            matsplit2 = JsonConvert.DeserializeObject<Material>(jsonString);

                            string 入庫根號 = matsplit1.入庫編號.Substring(0, 13);
                            string new_stkin_seriaono_1 = EF.Get入庫編號流水號(入庫根號);
                            string new_stkin_seriaono_2 = EF.Get入庫編號流水號(入庫根號);


                            matsplit1.入庫編號 = new_stkin_seriaono_1;
                            matsplit2.入庫編號 = new_stkin_seriaono_2;

                            matsplit1.數量 = mat.數量 - StockOutRequestListPalletData[i].數量;//A鎖貨剩的
                            matsplit2.數量 = StockOutRequestListPalletData[i].數量;//B鎖貨  


                            StockOutRequestListPallet requestA = db.StockOutRequestListPallets
                                .Where(s => s.需求編號.Equals(mat.鎖貨單編號) && s.狀態.Equals(未處理)).FirstOrDefault();

                            if (requestA == null)
                            {
                                requestA = requestA; 
                            }
                            string jsonStringRequestA = JsonConvert.SerializeObject(requestA);
                            StockOutRequestListPallet pltSplitA1 = JsonConvert.DeserializeObject<StockOutRequestListPallet>(jsonStringRequestA);
                            StockOutRequestListPallet pltSplitA2 = JsonConvert.DeserializeObject<StockOutRequestListPallet>(jsonStringRequestA);

                            //MyClone.CloneDifferentClass(oldpallet, pltSplit1);
                            //MyClone.CloneDifferentClass(oldpallet, pltSplit2);

                            //A鎖貨單剩的 
                            pltSplitA1.需求編號 = mat.鎖貨單編號 + "_1"; //自己剩的
                            pltSplitA1.入庫編號 = matsplit1.入庫編號;
                            pltSplitA1.數量 = matsplit1.數量;
                            pltSplitA1.鎖貨單編號 = pltSplitA1.需求編號; 

                            pltSplitA2.需求編號 = mat.鎖貨單編號 + "_2";//被借走的
                            pltSplitA2.入庫編號 = matsplit2.入庫編號;
                            pltSplitA2.數量 = matsplit2.數量;
                            pltSplitA2.借貨單編號 = StockOutRequestListPalletData[i].借貨單編號;
                            pltSplitA2.借貨單客戶編號 = StockOutRequestListPalletData[i].借貨單客戶編號;
                            pltSplitA2.借貨單客戶名稱 = StockOutRequestListPalletData[i].借貨單客戶名稱;
                            pltSplitA2.鎖貨單編號 = pltSplitA2.需求編號; 

                            matsplit1.鎖貨單編號 = pltSplitA1.需求編號;
                            matsplit2.鎖貨單編號 = pltSplitA2.需求編號;

                            //B借貨 
                            StockOutRequestListPalletData[i].鎖貨單編號 = matsplit2.鎖貨單編號;
                            StockOutRequestListPalletData[i].入庫編號 = matsplit2.入庫編號;
                            StockOutRequestListPalletData[i].數量 = matsplit2.數量;                            
                            
                            matsplit2.借貨單編號 = StockOutRequestListPalletData[i].借貨單編號;
                            matsplit2.借貨客戶編號 = StockOutRequestListPalletData[i].借貨單客戶編號;
                            matsplit2.借貨客戶名稱 = StockOutRequestListPalletData[i].借貨單客戶名稱;


                            db.StockOutRequestListPallets.Remove(requestA);
                            db.StockOutRequestListPallets.Add(pltSplitA1);
                            db.StockOutRequestListPallets.Add(pltSplitA2);
                        }

                        db.Materials.Remove(mat);
                        db.Materials.Add(matsplit1);
                        db.Materials.Add(matsplit2);
                        
                    }
                    //整份被鎖
                    else if (mat.數量 == StockOutRequestListPalletData[i].數量)
                    {
                        
                        //庫存已被A鎖  B跟A借貨
                        //記得處理A的需求單 
                        if (db.StockOutRequestListPallets.Where(s => 
                            s.鎖貨單編號.Equals(mat.鎖貨單編號) && s.入庫編號.Equals(mat.入庫編號) && s.狀態.Equals(未處理)).Any())
                        {
                            StockOutRequestListPallet palletA = db.StockOutRequestListPallets.Where(s =>
                            s.鎖貨單編號.Equals(mat.鎖貨單編號) && s.入庫編號.Equals(mat.入庫編號) && s.狀態.Equals(未處理)).FirstOrDefault();

                            palletA.借貨單編號 = StockOutRequestListPalletData[i].借貨單編號;
                            palletA.借貨單客戶編號 = StockOutRequestListPalletData[i].借貨單客戶編號;
                            palletA.借貨單客戶名稱 = StockOutRequestListPalletData[i].借貨單客戶名稱;

                            Material matA= db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                            matA.借貨單編號 = StockOutRequestListPalletData[i].借貨單編號;
                            matA.借貨客戶編號 = StockOutRequestList.客戶編號;
                            matA.借貨客戶名稱 = StockOutRequestList.客戶名;

                        }
                        else //原本free, 整份被A鎖
                        {

                            Material matA = db.Materials.Where(s => s.入庫編號.Equals(入庫編號)).FirstOrDefault();
                            matA.鎖貨單編號 = StockOutRequestListPalletData[i].鎖貨單編號;
                            matA.客戶編號 = StockOutRequestList.客戶編號;
                            matA.客戶名稱 = StockOutRequestList.客戶名;
                        }
                    }
                }

                var list = db.StockOutRequestLists.Where(s => s.單號.Equals(StockOutRequestList.單號)).FirstOrDefault();
                if (list != null) db.StockOutRequestLists.Remove(list);
                db.StockOutRequestLists.Add(stockOutRequestList); 

                var materials = db.StockOutRequestListMaterials.Where(s => s.單號.Equals(StockOutRequestList.單號)).ToList();
                if (materials != null && materials.Count > 0) db.StockOutRequestListMaterials.RemoveRange(materials);
                db.StockOutRequestListMaterials.AddRange(StockOutRequestListMaterialData);

                //var pallets = db.StockOutRequestListPallets.Where(s => s.單號.Equals(StockOutRequestList.單號)).ToList();
                //if (pallets != null && pallets.Count > 0) db.StockOutRequestListPallets.RemoveRange(pallets);
                //db.StockOutRequestListPallets.AddRange(StockOutRequestListPalletData);

                //var newLists = db.StockOutRequestListPallets.Where(s => s.單號.Equals(StockOutRequestList.單號) && s.狀態.Equals(暫存中)).ToList();
                //newLists.ForEach(s => s.狀態 = 未處理);

             
                for (int i = 0; i < StockOutRequestListPalletData.Count; i++)
                {
                    int id = StockOutRequestListPalletData[i].ID; 
                    string 單號 = StockOutRequestListPalletData[i].單號;
                    string 入庫編號 = StockOutRequestListPalletData[i].入庫編號;
                    string 需求編號 = StockOutRequestListPalletData[i].需求編號; 
                    string 說明 = String.IsNullOrEmpty(StockOutRequestListPalletData[i].說明) ? "" : StockOutRequestListPalletData[i].說明.ToString();
                    if (StockOutRequestListPalletData[i].狀態.Equals(暫存中))
                    {
                        StockOutRequestListPalletData[i].狀態 = 未處理;
                        db.StockOutRequestListPallets.Add(StockOutRequestListPalletData[i]);
                    }
                    else if (StockOutRequestListPalletData[i].狀態.Equals(未處理))
                    {
                        var pallet = db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(入庫編號) && s.ID==id).FirstOrDefault();
                        pallet.說明 = 說明;
                        pallet.序號 = StockOutRequestListPalletData[i].序號;
                        pallet.次序號 = StockOutRequestListPalletData[i].次序號;
                    }
                }
                 

                Process原本有後來被刪掉的(); //這邊只修正Material的資料 

                //if (db.StockOutLists.Where(s=>s.單號.Equals("C250410_05") && String.IsNullOrEmpty(s.客戶名)).Any())
                //{
                //    var aa = -1; 
                //}
                db.SaveChanges();
                
                列印單號 = StockOutRequestList.單號;
                UC_01需求單狀態SplitMain.列印需求單(列印單號);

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
                MaterialMessageBox.ShowError("<OnAddListCommand>" + LogWriter.GetExceptionLineNo(ex));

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
                    EF.Rtrn單號序號(單號種類.STKOT, StockOutRequestList.單號);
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
                MaterialMessageBox.ShowError("<OnCancelListCommand>" + LogWriter.GetExceptionLineNo(ex));

            }
            //EF.R
            //trn單號序號(單號種類.STKOT, StockOutRequestList.單號);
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
            try
            {
                 
                if (String.IsNullOrEmpty(StockOutRequestList.單號))
                {
                    MaterialMessageBox.Show("請先申請單號"); return;
                }
                if (String.IsNullOrEmpty(StockOutRequestList.客戶編號))
                {
                    MaterialMessageBox.Show("請先選擇客戶編號"); return;
                }
                if (String.IsNullOrEmpty(StockOutRequestList.客戶名))
                {
                    MaterialMessageBox.Show("請先選擇客戶名"); return;
                }



                //resultSelectList
                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
                UC_01建立需求單_選擇物料 u = new UC_01建立需求單_選擇物料(StockOutRequestListMaterialData);

                //Binding myBinding = new Binding("MyDataProperty");
                //myBinding.Source = this;
                //myBinding.Path = new PropertyPath("StockOutRequestListMaterialData");
                //myBinding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                //myBinding.Mode = BindingMode.TwoWay;

                //u.SetBinding(UC_00建立出庫單A_選擇物料.StockOutRequestListMaterialDataProperty, myBinding);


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
                    double 需求數量 = u.需求數量;
                    int max序號 = 0;
                    if (StockOutRequestListMaterialData.Count > 0)
                        max序號 = StockOutRequestListMaterialData.Max(s => s.序號);

                    if (StockOutRequestListMaterialData.Where(s => s.物料編號.Equals(m.物料編號)).Any())
                    {
                        MaterialMessageBox.ShowError("此物料已存在!", "通知");
                        return;
                    }
                    if (String.IsNullOrEmpty(m.物料品名) == true && String.IsNullOrEmpty(m.物料編號) == false)
                    {
                        String 物料品名 = db.MaterialInfoes.Where(s => s.物料編號.Equals(m.物料編號)).FirstOrDefault().物料品名;
                        m.物料品名 = 物料品名;
                    }
                    if (String.IsNullOrEmpty(m.物料編號) == true && String.IsNullOrEmpty(m.物料品名) == false)
                    {
                        String 物料編號 = db.MaterialInfoes.Where(s => s.物料品名.Equals(m.物料品名)).FirstOrDefault().物料編號;
                        m.物料編號 = 物料編號;
                    }
                    StockOutRequestListMaterialData.Add(new StockOutRequestListMaterial()
                    {
                        單號 = StockOutRequestList.單號,
                        物料編號 = m.物料編號,
                        物料品名 = m.物料品名,
                        //入庫數量 = m.總數量,
                        //剩餘數量 = 庫存數量,
                        數量 = 需求數量,
                        序號 = max序號 + 1
                    });

                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<onAddMaterialCommand>" + LogWriter.GetExceptionLineNo(ex));
            }
        }
        private void onOpenSelectListCommand(object context)
        {
            try
            {
                if (String.IsNullOrEmpty(StockOutRequestList.單號))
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
                MessageBox.Show("<onOpenSelectListCommand>" + LogWriter.GetExceptionLineNo(ex));
            }
        }

        private void onDeleateAllMaterialCommand(object context)
        {
            try
            {
                StockOutRequestListMaterialData.Clear();
                StockOutRequestListPalletData.Clear();
                StockOutRequestListSingleMaterialPalletData.Clear();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<onDeleateAllMaterialCommand>" + LogWriter.GetExceptionLineNo(ex));
            }

        }



        //選擇入庫單製作於此function處理 
        void wnd_MySelectListEvent(object value)
        {

            try
            {
                SelectedStockInList = (StockInList)value;




                //SelectedStockInList = ((UC_00建立出庫單A_挑選入庫單)u.DataContext).SelectedList;

                String 單號 = SelectedStockInList.單號;

                StockOutRequestList.客戶編號 = SelectedStockInList.客戶編號;
                StockOutRequestList.客戶名 = SelectedStockInList.客戶名稱;

                StockOutRequestListMaterialData.Clear();
                StockOutRequestListPalletData.Clear();


                if (db.StockInLists.Where(s => s.單號.Equals(單號)).Any())
                {
                    loadFromStkIn(單號);
                }
                else if (db.StockInListHistories.Where(s => s.單號.Equals(單號)).Any())
                {
                    loadFromStkInHistory(單號);
                }

                StockOutRequestList.管制碼 = SelectedStockInList.管制碼;
                StockOutRequestList.備註 = SelectedStockInList.備註;

                SelectedStockOutRequestListMaterial = StockOutRequestListMaterialData.First();
                StockOutRequestListSingleMaterialPalletData.Clear();

                StockOutRequestListSingleMaterialPalletData.AddRange(StockOutRequestListPalletData.Where(s => s.單號.Equals(SelectedStockOutRequestListMaterial.單號) && s.序號 == SelectedStockOutRequestListMaterial.序號).ToList());
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError("<wnd_MySelectListEvent>" + LogWriter.GetExceptionLineNo(ex));
            }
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
                        if (db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(mat.入庫編號) && s.狀態.Equals(未處理) && !s.狀態.Equals(已取消)).Any())
                            出庫中數量 = (double)db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(mat.入庫編號) && s.狀態.Equals(未處理) && !s.狀態.Equals(已取消)).Sum(s => s.數量);
                        double 可出庫數量 = (double)mat.數量 - 出庫中數量;

                        ////if (可出庫數量 > 0)
                        //{
                        StockOutRequestListPallet p = new StockOutRequestListPallet()
                        {
                            序號 = 序號,
                            次序號 = 次序號,
                            物料編號 = m.物料編號,
                            物料品名 = mat.物料品名,
                            單號 = StockOutRequestList.單號,
                            位置 = mat.位置,
                            入庫編號 = mat.入庫編號,
                            需求編號 = "",//StockOutRequestList.單號 + "_" + 序號.ToString("00") + "_" + 次序號.ToString("00"),
                            入庫日期 = mat.入庫日期,
                            //客戶編號 = StockOutRequestList.客戶編號,
                            // 客戶名稱 = StockOutRequestList.客戶名, 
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
                        StockOutRequestListPalletData.Add(p);
                        //}
                        庫存總數量 += 可出庫數量;
                    }

                    //if (db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Any())
                    //    庫存總數量 = (double)db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Sum(s => s.數量);


                    //if (庫存總數量 > 0)
                    //{

                    StockOutRequestListMaterialData.Add(new StockOutRequestListMaterial()
                    {
                        單號 = StockOutRequestList.單號,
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
                MessageBox.Show("<loadFromStkIn>" + LogWriter.GetExceptionLineNo(ex));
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
                        if (db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(mat.入庫編號) && !s.狀態.Equals(已出庫) && !s.狀態.Equals(已取消)).Any())
                            出庫中數量 = (double)db.StockOutRequestListPallets.Where(s => s.入庫編號.Equals(mat.入庫編號) && !s.狀態.Equals(已出庫) && !s.狀態.Equals(已取消)).Sum(s => s.數量);
                        double 可出庫數量 = (double)mat.數量 - 出庫中數量;

                        //if (可出庫數量 > 0)
                        //{
                        StockOutRequestListPallet p = new StockOutRequestListPallet()
                        {
                            序號 = 序號,
                            次序號 = 次序號,
                            物料編號 = m.物料編號,
                            物料品名 = mat.物料品名,
                            單號 = StockOutRequestList.單號,
                            位置 = mat.位置,
                            入庫編號 = mat.入庫編號,
                            需求編號 = "",//StockOutRequestList.單號 + "_" + 序號.ToString("00") + "_" + 次序號.ToString("00"),
                            入庫日期 = mat.入庫日期,
                            //客戶編號 = mat.客戶編號,
                            //客戶名稱 = mat.客戶名稱, 
                            數量 = 可出庫數量,
                            Str數量 = 可出庫數量.ToString(),
                            狀態 = 未處理,
                            規格 = mat.規格,
                            備註1 = mat.備註1,
                            備註2 = mat.備註2,
                            備註3 = mat.說明
                        }; ; 
                        if (mat.有效期限 is not null)
                        {
                            p.有效期限 = mat.有效期限;
                        }
                        if (mat.管制碼 is not null)
                        {
                            p.管制碼 = mat.管制碼;
                        }

                        庫存總數量 += 可出庫數量;
                        StockOutRequestListPalletData.Add(p);
                        //}
                    }

                    //if (db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Any())
                    //    庫存總數量 = (double)db.Materials.Where(s => s.入庫編號.Contains(單號) && s.物料編號.Equals(m.物料編號)).Sum(s => s.數量);



                    StockOutRequestListMaterialData.Add(new StockOutRequestListMaterial()
                    {
                        單號 = StockOutRequestList.單號,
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
                MessageBox.Show("<loadFromStkInHistory>" + LogWriter.GetExceptionLineNo(ex));
            }
        }
    }
}
