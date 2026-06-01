using BespokeFusion;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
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
using System.Windows.Shell;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls.出庫單狀態.SplitVersion
{
    /// <summary>
    /// UC_00出庫單狀態SplitMaterial.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00出庫單狀態SplitMaterial : UserControl, INotifyPropertyChanged
    {
        String 單號 = "";

        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

         
        CollectionViewSource stockOutListPalletViewSource;
        CollectionViewSource stockOutListMaterialViewSource;

        private Boolean _isMaterialsChecked;
        public Boolean isMaterialsChecked
        {
            get
            {
                return _isMaterialsChecked;
            }
            set
            {
                _isMaterialsChecked = value;
                NotifyPropertyChanged("isMaterialsChecked");
            }
        }

        private Boolean _isPalletsChecked;
        public Boolean isPalletsChecked
        {
            get
            {
                return _isPalletsChecked;
            }
            set
            {
                _isPalletsChecked = value;
                NotifyPropertyChanged("isPalletsChecked");
            }
        }

        private StockOutListMaterial selectedMaterial = new StockOutListMaterial();
        public StockOutListMaterial SelectedMaterial
        {
            get
            {
                return selectedMaterial;
            }
            set
            {
                selectedMaterial = value;
                NotifyPropertyChanged("SelectedMaterial");
            }
        }

        private StockOutListPallet selectedPallet = new StockOutListPallet();
        public StockOutListPallet SelectedPallet
        {
            get
            {
                return selectedPallet;
            }
            set
            {
                selectedPallet = value;
                NotifyPropertyChanged("SelectedPallet");
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        public UC_00出庫單狀態SplitMaterial(String 單號)
        {
            InitializeComponent();
            stockOutListMaterialViewSource = ((CollectionViewSource)(FindResource("stockOutListMaterialViewSource")));
            stockOutListPalletViewSource = ((CollectionViewSource)(FindResource("stockOutListPalletViewSource")));

            this.單號 = 單號;
            UpdateViewSource(單號);

            this.DataContext = this;
            //UpdateViewSource();

        }

        //private void 更新清單(String 單號 = "", String 製令單編號 = "")
        //{
        //    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        //    db.StockOutLists.Load();
        //    stockOutListMaterialViewSource.Source = db.StockInListMaterials.Local.ToList();
        //    //stockOutListViewSource.Source = db.StockOutLists.Local.ToList();
        //    //if (String.IsNullOrEmpty(單號) == false)
        //    //{
        //    //    gridStockOutLists.SelectedItem = db.StockOutLists.Local.Where(s => s.單號.Equals(單號)).FirstOrDefault();
        //    //}
        //    //if (String.IsNullOrEmpty(製令單編號) == false)
        //    //{
        //    //    stockOutListViewSource.Source = db.StockOutLists.Local.Where(s => s.管制碼.Contains(製令單編號)).ToList(); ;
        //    //}
        //}

        private void UpdateViewSource(String 單號)
        {
            try
            {
               // StockOutList tmpList = null;
                

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
              //  db.StockOutLists.Load();
 

               // if (tmpList != null)
                {
                    StockOutList SelectedList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (SelectedList != null)
                    {
                        更新物料by切換工單(SelectedList.單號);
                        更新棧板by切換物料(SelectedList.單號, 1);
                    }
                    else
                    {
                        stockOutListMaterialViewSource.Source = null;
                        stockOutListPalletViewSource.Source = null;
                    }
                }

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void 更新物料棧板資料()
        {
            try
            { 
                StockOutListMaterial tmpMaterial = null;
                StockOutListPallet tmpPallet = null; 

            if (SelectedMaterial != null && String.IsNullOrEmpty(SelectedMaterial.單號) == false)
            {
                單號 = SelectedMaterial.單號;
                tmpMaterial = SelectedMaterial;
            }

            if (SelectedPallet != null && String.IsNullOrEmpty(SelectedPallet.單號) == false)
            {
                tmpPallet = SelectedPallet;
            }


            List<StockOutListMaterial> mlists;
            List<StockOutListPallet> plists; 

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            mlists = db.StockOutListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            if (tmpMaterial != null)
            {
                plists = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == tmpMaterial.序號).ToList();
            } else
            {
                plists = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            }
            stockOutListMaterialViewSource.Source = mlists;
            stockOutListPalletViewSource.Source = plists; 

            /*if (db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                stockOutListPalletViewSource.Source = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            else
                stockOutListPalletViewSource.Source = null;
            */

            if (tmpMaterial != null)
            {
                SelectedMaterial = mlists.Where(s => s.單號.Equals(單號) && s.序號 == tmpMaterial.序號).FirstOrDefault();
            }

            if (tmpPallet != null && plists != null)
            {
                SelectedPallet = plists.Where(s => s.單號.Equals(單號) && s.序號 == tmpPallet.序號 &&  s.次序號 == tmpPallet.次序號).FirstOrDefault();
            }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void 更新棧板資料()
        {
           
            StockOutListPallet tmpPallet = null;

          
            if (SelectedPallet != null && String.IsNullOrEmpty(SelectedPallet.單號) == false)
            {
                tmpPallet = SelectedPallet;
            }


           
            List<StockOutListPallet> plists;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

          
            plists = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();

          
            stockOutListPalletViewSource.Source = plists;

           

            if (tmpPallet != null)
            {
                SelectedPallet = plists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
            }

        }
        //選取不同工單 

        private void 更新物料by切換工單(String 單號)
        {
            StockOutListMaterial tmpMaterial= null;

            if (SelectedMaterial != null && String.IsNullOrEmpty(SelectedMaterial.單號) == false)
            {
                單號 = SelectedMaterial.單號; 
                tmpMaterial = SelectedMaterial;
            }


            List<StockOutListMaterial> lists;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            lists = db.StockOutListMaterials.Where(s => s.單號.Equals(單號)).ToList();
            stockOutListMaterialViewSource.Source = lists; 

            /*if (db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                stockOutListPalletViewSource.Source = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            else
                stockOutListPalletViewSource.Source = null;
            */

            if (tmpMaterial != null)
            {
                SelectedMaterial = lists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
            } 

        }
        

        //選取不同物料 
        private void 更新棧板by切換物料(String 單號, int 序號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            if (db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號).Any())
            {
                stockOutListPalletViewSource.Source = null;
                stockOutListPalletViewSource.Source = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 序號).ToList();
            }
            else
                stockOutListPalletViewSource.Source = null;

        }

        //選取不同物料 
        private void gridMaterialChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedMaterial is null))
            {
                String 單號 = SelectedMaterial.單號;
                int 序號 = SelectedMaterial.序號;
                更新棧板by切換物料(單號, 序號);
            }

        }


        //狀態更新為已取消
        private void gridCellPalletCancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag出庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedPallet = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.出庫編號.Equals(tag出庫編號)).FirstOrDefault();

                if (SelectedPallet == null || SelectedPallet.出庫編號 == null)
                {
                    MaterialMessageBox.ShowError(@"取消出庫棧板, 此出庫棧板[" + tag出庫編號 +  "]已不存在!");
                    return;
                }

                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此出庫棧板[" + SelectedPallet.出庫編號 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },
                };


                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;

                 
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("出庫單[" + SelectedPallet.單號 + "]已不存在, 請重新整理");
                    return;
                }

                StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號).FirstOrDefault();
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                StockOutListPallet CurrentPallet = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.出庫編號.Equals(SelectedPallet.出庫編號)).FirstOrDefault();


                if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)))
                {
                    MaterialMessageBox.ShowError("出庫棧板已出庫, 不可取消棧板");
                    return;
                }
                if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
                {
                    MaterialMessageBox.ShowError("出庫棧板早已被取消");
                    return;
                }
                CurrentPallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                CurrentPallet.執行出庫人員 = MyLogin.LoginUserName;

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);

                if (totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號) && s.狀態.Equals(已取消) == false).Any())
                    CurrentMaterial.總數量 = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.物料編號.Equals(SelectedPallet.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                else
                    CurrentMaterial.總數量 = 0;

                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);



                db.SaveChanges();

                更新物料棧板資料();
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                ///更新棧板by切換物料(舊單號, 舊序號);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void gridCellMaterialSendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var praramsArray = (object[]) e.Parameter ;  //(sender as Button).Tag.ToString(); 
                int 序號 = (int)praramsArray[0];  
                string tag物料編號 = (string) praramsArray[1];


                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                SelectedMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.序號 == 序號 &&  s.物料編號.Equals(tag物料編號)).FirstOrDefault();
                if (SelectedMaterial == null)
                {                    
                    MaterialMessageBox.ShowError("尚欲派送PDA的物料[" + tag物料編號 + "],序號[" + 序號 + "]已不存在");
                    return;
                }

                String 舊單號 = SelectedMaterial.單號;
                int 舊序號 = SelectedMaterial.序號;

                if (UC_00出庫單狀態SplitMain.檢查可扣帳(舊單號, SelectedMaterial.物料編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此物料[" + tag物料編號 + "]所有棧板至PDA?" },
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


                 
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }


                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedMaterial.單號)).ToList();
                var PalletList = totalPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();
                foreach (StockOutListPallet p in PalletList)
                {
                    if (String.IsNullOrEmpty(p.位置))
                    {

                        MaterialMessageBox.Show("棧板需設定儲位才可派送");
                        return;
                    }
                    if ((double)p.數量 <= 0)
                    {

                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }


                Boolean findit = false;
                foreach (var p in PalletList)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        p.派送日期 = DateTime.Now;
                        findit = true;
                    }
                }
                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可派送PDA的物料");
                    return;
                }

                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);

                db.SaveChanges();

                更新物料棧板資料(); 
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, 舊序號);

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        //直接出庫 
        private void gridCellMaterialDirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var praramsArray = (object[])e.Parameter;  //(sender as Button).Tag.ToString(); 
                int 序號 = (int)praramsArray[0];
                string tag物料編號 = (string)praramsArray[1];


                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && s.物料編號.Equals(tag物料編號)).FirstOrDefault();
                if (SelectedMaterial == null)
                {                                        
                    MaterialMessageBox.ShowError("欲直接出庫的物料[" + tag物料編號 + "],序號[" + 序號 + "]已不存在");
                    return;
                }

                String 舊單號 = SelectedMaterial.單號;
                int 舊序號 = SelectedMaterial.序號;

                if (UC_00出庫單狀態SplitMain.檢查可扣帳(舊單號, SelectedMaterial.物料編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接出庫此物料[" + tag物料編號 +  "]所有棧板?" },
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

                 
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedMaterial.單號)).ToList();
                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
                var PalletList = totalPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();


                bool findit = false;

                foreach (var p in PalletList)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                    {
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                        findit = true;
                    }
                }

                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可直接出庫的棧板,棧板狀態須為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "]");
                    return;
                }

                findit = false;
                foreach (var p in PalletList)
                {
                    if (String.IsNullOrEmpty(p.位置))
                    {
                        findit = true;
                        MaterialMessageBox.ShowError("棧板位置不可為空");
                        return;
                    }
                    if ((double)p.數量 <= 0)
                    {
                        findit = true;
                        MaterialMessageBox.ShowError("棧板數量不可為0");
                        return;
                    }
                }
                foreach (var p in PalletList)
                {
                    p.執行出庫人員 = MyLogin.LoginUserName;
                    p.出庫日期 = DateTime.Now;
                }


                String message = UC_00出庫單狀態SplitMain.出庫單出庫(CurrentList, PalletList, db);

                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接出庫!");

                更新物料棧板資料();
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, 舊序號);

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void gridCellPalletSendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag出庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedPallet = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.出庫編號.Equals(tag出庫編號)).FirstOrDefault();

                if (SelectedPallet == null || SelectedPallet.出庫編號 == null)
                {
                    MaterialMessageBox.ShowError("欲派送PDA的棧板,出庫棧板["+ tag出庫編號 +  "]已不存在!");
                    return;
                }

                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;

                if (UC_00出庫單狀態SplitMain.檢查可扣帳(舊單號, SelectedPallet.物料編號, SelectedPallet.出庫編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此棧板[" + SelectedPallet.單號 + "]至PDA?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;


                
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號 && s.次序號 == SelectedPallet.次序號).FirstOrDefault();

                if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + pallet.狀態 + "],不可派送PDA!");
                    return;
                }


                if ((double)pallet.數量 <= 0)
                {

                    MaterialMessageBox.ShowError("棧板數量不可為0");
                    return;
                }

                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                pallet.派送日期 = DateTime.Now;

                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);


                db.SaveChanges();


                更新物料棧板資料();
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, 舊序號);
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void gridCellPalletDirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag出庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedPallet = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.出庫編號.Equals(tag出庫編號)).FirstOrDefault();

                if (SelectedPallet == null || SelectedPallet.出庫編號 == null)
                {
                    MaterialMessageBox.ShowError("欲直接出庫的棧板,此出庫棧板["+ tag出庫編號 + "]已不存在!");
                    return;
                }

                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;

                if (UC_00出庫單狀態SplitMain.檢查可扣帳(舊單號, SelectedPallet.物料編號, SelectedPallet.出庫編號) == false) return;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接出庫此棧板[" + SelectedPallet.出庫編號 + "]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;

                
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號).FirstOrDefault();
                var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();


                var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號 && s.次序號 == SelectedPallet.次序號).FirstOrDefault();

                if (String.IsNullOrEmpty(pallet.位置))
                {
                    MaterialMessageBox.ShowError("棧板的儲位為空!不可直接出庫!");
                    return;
                }


                if ((double)(pallet.數量) <= 0)
                {
                    MaterialMessageBox.ShowError("棧板的數量不可為0");
                    return;
                }
                if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                }
                else
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "],才可直接出庫!");
                    return;
                }


                pallet.執行出庫人員 = MyLogin.LoginUserName;
                pallet.出庫日期 = DateTime.Now;

                String message = UC_00出庫單狀態SplitMain.出庫單出庫(CurrentList, totalPallets, db);
                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);
                db.SaveChanges();
                MaterialMessageBox.Show(message + " 已直接出庫!");
                //更新清單(舊單號);
                //新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, 舊序號);
                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

         
        //取消出庫
        private void gridCellPalletCancelStockOutCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag出庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedPallet = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.出庫編號.Equals(tag出庫編號)).FirstOrDefault();

                if (SelectedPallet == null || SelectedPallet.出庫編號 == null)
                {
                    MaterialMessageBox.ShowError("欲直接出庫的棧板,此出庫棧板[" + tag出庫編號 + "]已不存在!");
                    return;
                }

                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;

              
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消出庫此棧板[" + SelectedPallet.出庫編號 + "]?將重新入帳" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;


                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號).FirstOrDefault();
                var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();


                var pallet = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.出庫編號.Equals(SelectedPallet.出庫編號)).FirstOrDefault();

                if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)) == false)
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT) + "],才可取消出庫!");
                    return;
                }
                 
                pallet.執行出庫人員 = ""; // MyLogin.LoginUserName;
                pallet.出庫日期 = null; // DateTime.Now;
                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);

                var mat = db.Materials.Where(s => s.入庫編號.Equals(pallet.入庫編號)).FirstOrDefault();
                mat.數量 += pallet.數量; 

                
                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);
                db.SaveChanges();
                
                MaterialMessageBox.Show(pallet.出庫編號 + " 已取消出庫!");
                //更新清單(舊單號);
                //新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, 舊序號);
                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private Boolean 檢查出庫單棧板正確(TaiJinnEntities db, StockOutList list, List<StockOutListMaterial> materials)
        {
            try
            {
                foreach (var mat in materials)
                {
                    //double 總數量 = (double)mat.總數量;
                    List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == mat.序號).ToList();
                    foreach (var p in pallets)
                    {
                        if ((double)p.數量 <= 0)
                        {
                            MaterialMessageBox.ShowError("棧板的數量不可為0");
                            return false;
                        }
                    }
                    //double pallet總數量 = (double)pallets.Sum(s => s.數量);
                    //if (總數量 != pallet總數量)
                    //{
                    //    MaterialMessageBox.ShowError("物料編號[" + mat.物料編號 + "],出庫物料數量與棧板加總數量不同!");
                    //    return false;
                    //}
                }

                return true;
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
                return false;
            }
        }

        private void gridCellMaterialCancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var praramsArray = (object[])e.Parameter;  //(sender as Button).Tag.ToString(); 
                int 序號 = (int)praramsArray[0];
                string tag物料編號 = (string)praramsArray[1];


                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.序號 == 序號 && s.物料編號.Equals(tag物料編號)).FirstOrDefault();

                if (SelectedMaterial == null || SelectedMaterial.物料編號 == null )
                {                    
                    MaterialMessageBox.ShowError("欲取消的物料[" + tag物料編號 + "],序號[" + 序號 + "]已不存在");
                    return;
                }

                String 舊單號 = SelectedMaterial.單號;
                int 舊序號 = SelectedMaterial.序號;

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此物料[" + tag物料編號 + "]所有棧板?" },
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

                
                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }
                var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
                var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                var CurrentPallets = totalPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();

                bool findit = false;
                String message = "";

                foreach (var p in CurrentPallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)) || p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA)))
                    {
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        p.執行出庫人員 = MyLogin.LoginUserName;
                        findit = true;
                        message += "<" + p.出庫編號 + ">";
                    }
                }

                String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                if (CurrentPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.狀態.Equals(已取消) == false).Any())
                    CurrentMaterial.總數量 = CurrentPallets.Where(s => s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                else
                    CurrentMaterial.總數量 = 0;

                if (findit == false)
                {
                    MaterialMessageBox.ShowError("無可取消的棧板,棧板狀態須為[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "]或[" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA) + "]");
                    return;
                }

                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);

                db.SaveChanges();


                MaterialMessageBox.Show(message + " 已取消!");
                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, 舊序號);
                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
                return;
            }
        }


      
        private void CheckBoxMaterials_Unchecked(object sender, RoutedEventArgs e)
        {
            IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
            if (itemsSource != null)
            {
                foreach (var item in itemsSource)
                {
                    DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (row != null)
                    {
                        CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);
                        ((CheckBox)child).IsChecked = false;
                    }
                }

            }
        }

        private void CheckBoxMaterials_Checked(object sender, RoutedEventArgs e)
        {


            IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
            if (itemsSource != null)
            {
                foreach (var item in itemsSource)
                {
                    DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (row != null)
                    {

                        Boolean isChecked = true;
                        var btns = UC_00出庫單狀態SplitMain.FindVisualChildren<Button>(row);
                        foreach (var b in btns)
                        {
                            if ((b.Name.Contains("出帳") || b.Name.Contains("派送")) && b.IsEnabled == false)
                            {
                                isChecked = false;
                            }
                        }

                        CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);
                        ((CheckBox)child).IsChecked = isChecked;

                    }
                }
            }
        }

        private void CheckBoxPallets_Checked(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < gridPallet.Items.Count; i++)
            {
                DataGridRow row = (DataGridRow)gridPallet.ItemContainerGenerator.ContainerFromIndex(i);
                if (row == null)
                {
                    gridPallet.UpdateLayout();
                    gridPallet.ScrollIntoView(gridPallet.Items[i]);
                    row = (DataGridRow)gridPallet.ItemContainerGenerator.ContainerFromIndex(i);
                }
                if (row != null)
                {

                    Boolean isChecked = true;
                    var btns = UC_00出庫單狀態SplitMain.FindVisualChildren<Button>(row);
                    foreach (var b in btns)
                    {
                        if ((b.Name.Contains("入庫") || b.Name.Contains("派送")) && b.IsEnabled == false)
                        {
                            isChecked = false;
                        }
                    }

                    CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);
                    ((CheckBox)child).IsChecked = isChecked;

                }
            }


        }

        private void CheckBoxPallets_Unchecked(object sender, RoutedEventArgs e)
        {
            IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;
            if (itemsSource != null)
            {
                foreach (var item in itemsSource)
                {
                    DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                    if (row != null)
                    {
                        CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);
                        ((CheckBox)child).IsChecked = false;
                    }
                }

            }

        }

        private void btnSendSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
            //https://www.codeproject.com/Questions/619408/how-to-get-rows-and-cells-of-datagrid-in-wpf
            //https://stackoverflow.com/questions/25229503/findvisualchild-reference-issue/25229554#25229554

            

            try
            {
                Dictionary<String, StockOutListPallet> toSendDic = new Dictionary<string, StockOutListPallet>();
                IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListPallet)row.Item).出庫編號, (StockOutListPallet)row.Item);
                            }
                        }

                    }
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定派送所有勾選的棧板共[" + toSendDic.Count + "]件?" },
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
                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲派送的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板,入庫編號=[" + p.入庫編號 + "], 出庫編號=[" + p.出庫編號 + "]已不存在!");
                            return;
                        }
                        if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + pallet.出庫編號 + "]的狀態為[" + pallet.狀態 + "],不可派送PDA!");
                            return;
                        }
                        if ((double)pallet.數量 <= 0)
                        {

                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + pallet.出庫編號 + "]數量不可為0");
                            return;
                        }

                        if (UC_00出庫單狀態SplitMain.檢查可扣帳(單號, p.物料編號, p.出庫編號) == false) return;

                    }


                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                    List<StockOutListPallet> CurrentPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();

                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }

                    DateTime 派送日期 = DateTime.Now;
                    CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);


                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        pallet.派送日期 = 派送日期;
                    }

                    db.SaveChanges();

                    更新物料棧板資料();
                    //更新清單(單號);
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, CurrentMaterial.序號);

                }

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void btnDirectSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
           
            try
            {
                Dictionary<String, StockOutListPallet> toSendDic = new Dictionary<string, StockOutListPallet>();

                IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;

                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListPallet)row.Item).出庫編號, (StockOutListPallet)row.Item);
                            }
                        }

                    }
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定直接出庫所有勾選的棧板共[" + toSendDic.Count + "]件?" },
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

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲出庫的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + p.出庫編號 + "]已不存在!");
                            return;
                        }
                        if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + pallet.出庫編號 + "]的狀態為[" + pallet.狀態 + "],不可直接出庫!");
                            return;
                        }
                        if ((double)pallet.數量 <= 0)
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號[" + pallet.出庫編號 + "]數量不可為0");
                            return;
                        }

                        if (UC_00出庫單狀態SplitMain.檢查可扣帳(單號, pallet.物料編號, pallet.出庫編號) == false) return;
                    }

                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();
                    var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();
                    List<StockOutListPallet> CurrentPallets = totalPallets.Where(s => s.單號.Equals(單號)).ToList();

                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }


                    DateTime 出庫日期 = DateTime.Now;



                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                        pallet.出庫日期 = 出庫日期;
                        pallet.執行出庫人員 = MyLogin.LoginUserName;

                    }


                    String message = UC_00出庫單狀態SplitMain.出庫單出庫(CurrentList, CurrentPallets, db);

                    UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);
                    db.SaveChanges();
                    MaterialMessageBox.Show(message + " 已直接出庫!");

                    //更新清單(單號);
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, CurrentMaterial.序號);

                    更新物料棧板資料();

                    isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void btnCancelSelectedPallets_Click(object sender, RoutedEventArgs e)
        {
           

            try
            {

                Dictionary<String, StockOutListPallet> toDoDic = new Dictionary<string, StockOutListPallet>();

                IEnumerable itemsSource = gridPallet.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridPallet.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toDoDic.Add(((StockOutListPallet)row.Item).出庫編號, (StockOutListPallet)row.Item);
                            }
                        }

                    }
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定取消所有勾選的棧板共[" + toDoDic.Count + "]件?" },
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
                    if (toDoDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲取消的棧板!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;

                    String 單號 = "";
                    String 物料編號 = "";

                    foreach (var item in toDoDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.入庫編號.Equals(p.出庫編號)).FirstOrDefault();

                        if (pallet == null)
                        {
                            MaterialMessageBox.ShowError("棧板,出庫編號=[" + p.出庫編號 + "]已不存在!");
                            return;
                        }
                        if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)))
                        {
                            MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]已出庫, 不可取消棧板");
                            return;
                        }
                        if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
                        {
                            MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]已被取消, 不可重複取消棧板");
                            return;
                        }

                    }

                    var totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();
                    List<StockOutListPallet> CurrentPallets = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單[" + CurrentList.單號 + "] 已不存在!");
                        return;
                    }


                    DateTime 入庫日期 = DateTime.Now;

                    foreach (var item in toDoDic)
                    {
                        var p = item.Value;
                        var pallet = CurrentPallets.Where(s => s.單號.Equals(p.單號) && s.出庫編號.Equals(p.出庫編號)).FirstOrDefault();
                        pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        pallet.執行出庫人員 = MyLogin.LoginUserName;
                    }

                    UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);

                    String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);

                    StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                    if (CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                    {
                        if (CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                            CurrentMaterial.總數量 = CurrentPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                        else
                            CurrentMaterial.總數量 = 0;
                    }
                    else
                    {
                        CurrentMaterial.總數量 = 0;

                    }

                    db.SaveChanges();

                    //更新清單(單號);
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, CurrentMaterial.序號);

                    更新物料棧板資料();

                    isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }



        private void btnSendSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
           

            try
            {

                Dictionary<String, StockOutListMaterial> toSendDic = new Dictionary<string, StockOutListMaterial>();

                IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListMaterial)row.Item).物料編號, (StockOutListMaterial)row.Item);
                            }
                        }

                    }
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定派送所有勾選的物料共[" + toSendDic.Count + "]件?" },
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
                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲派送的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    int 最後選擇物料序號 = 0;
                    bool existed = false;

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var material = db.StockOutListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                                if ((double)pallet.數量 <= 0)
                                {
                                    MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]數量不可為0");
                                    return;
                                }
                            }
                        }

                        if (UC_00出庫單狀態SplitMain.檢查可扣帳(單號, 物料編號) == false) return;

                    }

                    if (existed == false)
                    {
                        MaterialMessageBox.ShowError("沒有棧板可派送!");
                        return;
                    }

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        最後選擇物料序號 = p.序號;
                        CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                        StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        List<StockOutListPallet> CurrentPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();

                        if (CurrentList == null)
                        {
                            MaterialMessageBox.ShowError("此單已不存在!");
                            return;
                        }

                        DateTime 派送日期 = DateTime.Now;
                        CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 已派送PDA);

                        CurrentPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.派送日期 = 派送日期);

                    }
                    db.SaveChanges();
                    //更新清單(單號);
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, 最後選擇物料序號);

                    更新物料棧板資料();
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }


        private void btnDirectSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
           
            try
            {

                Dictionary<String, StockOutListMaterial> toSendDic = new Dictionary<string, StockOutListMaterial>();

                IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;

                        if (row != null)
                        {
                            CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListMaterial)row.Item).物料編號, (StockOutListMaterial)row.Item);
                            }
                        }


                    }
                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定出庫所有勾選的物料共[" + toSendDic.Count + "]件?" },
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

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲出庫的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";
                    int 最後選擇物料序號 = 0;
                    bool existed = false;

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        var material = db.StockOutListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        if (UC_00出庫單狀態SplitMain.檢查可扣帳(單號, 物料編號) == false) return;

                        var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                                if ((double)pallet.數量 <= 0)
                                {
                                    MaterialMessageBox.ShowError("棧板, 出庫編號=[" + pallet.出庫編號 + "]數量不可為0");
                                    return;
                                }
                            }
                        }
                    }

                    if (existed == false)
                    {
                        MaterialMessageBox.ShowError("沒有棧板可出庫!");
                        return;
                    }


                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }


                    List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        最後選擇物料序號 = p.序號;
                        StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        DateTime 出庫日期 = DateTime.Now;

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已派送PDA = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
                        String 預定出庫 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT);
                        String 執行出庫人員 = MyLogin.LoginUserName;

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 預定出庫);

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.出庫日期 = 出庫日期);

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                           .ToList().ForEach(i => i.執行出庫人員 = 執行出庫人員);

                    }

                    String message = UC_00出庫單狀態SplitMain.出庫單出庫(CurrentList, totalPallets, db);
                    UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);
                    db.SaveChanges();
                    MaterialMessageBox.Show(message + " 已直接出庫!");

                    //更新清單(單號);
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, 最後選擇物料序號);

                    更新物料棧板資料();

                    isMaterialsChecked = false; isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void btnCancelSelectedMaterials_Click(object sender, RoutedEventArgs e)
        {
           

            try
            {

                Dictionary<String, StockOutListMaterial> toSendDic = new Dictionary<string, StockOutListMaterial>();

                IEnumerable itemsSource = gridMaterial.ItemsSource as IEnumerable;
                if (itemsSource != null)
                {
                    foreach (var item in itemsSource)
                    {
                        DataGridRow row = gridMaterial.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                        if (row != null)
                        {
                            CheckBox child = UC_00出庫單狀態SplitMain.FindVisualChild<CheckBox>(row);

                            if (((CheckBox)child).IsChecked == true)
                            {
                                toSendDic.Add(((StockOutListMaterial)row.Item).物料編號, (StockOutListMaterial)row.Item);
                            }
                        }
                    }

                    CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                    {
                        TxtMessage = { Text = "確定取消所有勾選的物料共[" + toSendDic.Count + "]件?" },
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

                    if (toSendDic.Count <= 0)
                    {
                        MaterialMessageBox.ShowWarning("尚未選擇欲取消的物料!"); return;
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    StockOutList CurrentList;
                    String 單號 = "";
                    String 物料編號 = "";

                    int 最後選擇物料序號 = 0;
                    bool existed = false;

                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;
                        最後選擇物料序號 = p.序號;
                        var material = db.StockOutListMaterials.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).FirstOrDefault();

                        if (material == null)
                        {
                            MaterialMessageBox.ShowError("物料[" + p.物料編號 + "]已不存在!");
                            return;
                        }

                        var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(p.單號) && s.物料編號.Equals(p.物料編號)).ToList();

                        foreach (var pallet in pallets)
                        {
                            if (pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                            {
                                existed = true;
                            }
                        }
                    }

                    if (existed == false)
                    {
                        MaterialMessageBox.ShowError("沒有棧板可取消!");
                        return;
                    }


                    CurrentList = db.StockOutLists.Where(s => s.單號.Equals(單號)).FirstOrDefault();
                    if (CurrentList == null)
                    {
                        MaterialMessageBox.ShowError("此單已不存在!");
                        return;
                    }

                    List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(單號)).ToList();


                    foreach (var item in toSendDic)
                    {
                        var p = item.Value;
                        單號 = p.單號;
                        物料編號 = p.物料編號;

                        StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(單號) && s.物料編號.Equals(物料編號)).FirstOrDefault();

                        DateTime 入庫日期 = DateTime.Now;

                        String 未處理 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                        String 已取消 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
                        String 執行出庫人員 = MyLogin.LoginUserName;

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                            .ToList().ForEach(i => i.狀態 = 已取消);

                        totalPallets.Where(w => w.單號.Equals(p.單號) && w.物料編號.Equals(物料編號) && w.狀態.Equals(未處理))
                           .ToList().ForEach(i => i.執行出庫人員 = 執行出庫人員);

                        if (totalPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                        {
                            if (totalPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Any())
                                CurrentMaterial.總數量 = totalPallets.Where(s => s.單號.Equals(CurrentMaterial.單號) && s.物料編號.Equals(CurrentMaterial.物料編號) && s.狀態.Equals(已取消) == false).Sum(s => s.數量);
                            else
                                CurrentMaterial.總數量 = 0;
                        }
                        else
                        {
                            CurrentMaterial.總數量 = 0;

                        }

                    }


                    
                    UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);
                    db.SaveChanges();


                    //更新清單(單號);
                    //更新物料by切換工單(單號);
                    //更新棧板by切換物料(單號, 最後選擇物料序號);

                    更新物料棧板資料();


                    isMaterialsChecked = false; isPalletsChecked = false;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void gridCellPalletCancelSendPDACommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag出庫編號 = e.Parameter as string;// (sender as Button).Tag.ToString();
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedPallet = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.出庫編號.Equals(tag出庫編號)).FirstOrDefault();

                if (SelectedPallet == null || SelectedPallet.出庫編號 == null )
                {
                    MaterialMessageBox.ShowError(@"選擇欲取消派送PDA的棧板,此出庫棧板[" + tag出庫編號 + "]已不存在!");  
                    return;
                }
                String 舊單號 = SelectedPallet.單號;
                int 舊序號 = SelectedPallet.序號;



                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消派送此棧板[" + SelectedPallet.單號 + "]至PDA?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },

                };

                msg.Show();
                MessageBoxResult results = msg.Result;
                if (results == MessageBoxResult.Cancel) return;


                
                List<StockOutListPallet> totalPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號)).ToList();

                StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("此單已不存在!");
                    return;
                }

                var pallet = totalPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號 && s.次序號 == SelectedPallet.次序號).FirstOrDefault();

                if (!pallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA)))
                {
                    MaterialMessageBox.ShowError("棧板的狀態為[" + pallet.狀態 + "],不可取消派送PDA!");
                    return;
                }

                pallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL);
                pallet.派送日期 = null;

                UC_00出庫單狀態SplitMain.調整訂單狀態(totalPallets, CurrentList);


                db.SaveChanges();



                //更新清單(舊單號);
                //更新物料by切換工單(舊單號);
                //更新棧板by切換物料(舊單號, 舊序號);

                更新物料棧板資料();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void btnRefreshPallets_Click(object sender, RoutedEventArgs e)
        {
            更新物料棧板資料();
        }
    }


}
