using BespokeFusion;
using System;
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
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.UserControls.建立入庫單;
using VisualStudioDocking.UserControls.新建出庫單;
namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_00出庫單狀態_單號列表.xaml 的互動邏輯
    /// </summary>
    public partial class UC_00出庫單狀態_單號列表 : UserControl
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

        CollectionViewSource stockOutListViewSource;
        CollectionViewSource stockOutListPalletViewSource;
        CollectionViewSource stockOutListMaterialViewSource;

        private StockOutList selectedList = new StockOutList();
        public StockOutList SelectedList
        {
            get
            {
                return selectedList;
            }
            set
            {
                selectedList = value;
                NotifyPropertyChanged("SelectedList");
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
        public UC_00出庫單狀態_單號列表()
        {
            InitializeComponent();
            stockOutListMaterialViewSource = ((CollectionViewSource)(FindResource("stockOutListMaterialViewSource")));
            stockOutListPalletViewSource = ((CollectionViewSource)(FindResource("stockOutListPalletViewSource")));
            stockOutListViewSource = ((CollectionViewSource)(FindResource("stockOutListViewSource")));
            this.DataContext = this;
            UpdateViewSource();
        }
        private void 更新清單()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            db.StockOutLists.Load();
            stockOutListViewSource.Source = db.StockOutLists.Local.ToList();

        }
        private void UpdateViewSource()
        {
            try
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                db.StockOutLists.Load();
                stockOutListViewSource.Source = db.StockOutLists.Local.ToList();
                StockOutList list = db.StockOutLists.Local.FirstOrDefault();
                if (list != null)
                {
                    更新物料by切換工單(list.單號);
                    更新棧板by切換物料(list.單號, 1);
                }
                else
                {
                    stockOutListMaterialViewSource.Source = null;
                    stockOutListPalletViewSource.Source = null;
                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }
        private void UserControl_Loaded(object sender, object e)
        {

        }
        private void ModifyCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
            {
                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "填寫出庫物料細項",
                    Content = new UC_00建立出庫單A(SelectedList.單號),
                    SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                };

                bool result = (bool)window.ShowDialog();
                if (result == true)
                {
                    UpdateViewSource();
                }
            }
            else
            {
                MaterialMessageBox.ShowError(@"請選擇出庫單");

            }
        }
        private void SendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError(@"尚未選擇欲派送PDA的出庫單");
                return;
            }

            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定派送此出庫單[" + SelectedList.單號 + "]至PDA?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },

            };

            msg.Show();
            MessageBoxResult results = msg.Result;

            if (results == MessageBoxResult.Cancel
                )
            {
                return;
            }

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

            if (CurrentList == null)
            {
                MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                return;
            }
            if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
            {
                MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可派送!");
                return;
            }

            // StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

            //List<StockOutListPallet> toDoPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

            Boolean finditfalse = false;
            List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
            foreach (StockOutListPallet p in pallets)
            {
                if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    finditfalse = true;
                }
            }

            if (finditfalse)
            {
                MaterialMessageBox.Show("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單派送");
                return;
            }

            finditfalse = false;
            foreach (StockOutListPallet p in pallets)
            {
                if (String.IsNullOrEmpty(p.位置))
                {
                    finditfalse = true;
                    MaterialMessageBox.Show("棧板需設定儲位才可派送");
                    return;
                }
                if ((double)p.數量 <= 0)
                {
                    finditfalse = true;
                    MaterialMessageBox.ShowError("棧板數量不可為0");
                    return;
                }
            }



            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            //StockOutList toSend = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
            //CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.SEND);

            foreach (var p in pallets)
            {
                p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
            }

            db.SaveChanges();
            UpdateViewSource();

        }

        private void CopyCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError(@"尚未選擇欲複製的出庫單");
                return;
            }
            else
            {
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定複製此出庫單[\" + SelectedList.單號 + \"]?" },
                    TxtTitle = { Text = "警告" },
                    BtnOk = { Content = "Yes" },
                    BtnCancel = { Content = "No" },
                };

                msg.Show();
                MessageBoxResult results = msg.Result;

                if (results == MessageBoxResult.OK)
                {


                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                    StockOutList toCopy = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                    List<StockOutListMaterial> toCopyMaterials = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
                    List<StockOutListPallet> toCopyPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

                    StockOutList k1 = new StockOutList();
                    MyClone.CloneDifferentClass(toCopy, k1);
                    k1.單號 = EF.Get單號序號(單號種類.STKIN);
                    db.StockOutLists.Add(k1);

                    foreach (StockOutListMaterial m in toCopyMaterials)
                    {
                        StockOutListMaterial k = new StockOutListMaterial();
                        MyClone.CloneDifferentClass(m, k);
                        k.單號 = k1.單號;
                        db.StockOutListMaterials.Add(k);
                    }

                    foreach (StockOutListPallet m in toCopyPallets)
                    {
                        StockOutListPallet k = new StockOutListPallet();
                        MyClone.CloneDifferentClass(m, k);
                        k.單號 = k1.單號;
                        db.StockOutListPallets.Add(k);
                    }
                    db.SaveChanges();
                    UpdateViewSource();

                }
            }

        }

        //選取不同工單 
        private void 更新物料by切換工單(String 單號)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            //stockOutListViewSource.Source = db.StockOutListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            stockOutListMaterialViewSource.Source = db.StockOutListMaterials.Where(s => s.單號.Equals(單號)).ToList();

            if (db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).Any())
                stockOutListPalletViewSource.Source = db.StockOutListPallets.Where(s => s.單號.Equals(單號) && s.序號 == 1).ToList();
            else
                stockOutListPalletViewSource.Source = null;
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
        //選取不同工單 
        private void gridListChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (!(SelectedList is null))
            {
                String 單號 = SelectedList.單號;
                更新物料by切換工單(單號);

            }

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
        private void CancelPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedPallet == null)
            {
                MaterialMessageBox.ShowError(@"尚未選擇欲取消的出庫棧板");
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

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();
            StockOutListMaterial CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號).FirstOrDefault();
            StockOutListPallet CurrentPallet = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.出庫編號.Equals(SelectedPallet.出庫編號)).FirstOrDefault();


            if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_IN)))
            {
                MaterialMessageBox.ShowError("出庫棧板已出庫, 不可取消棧板");
                return;
            }
            if (CurrentPallet.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
            {
                MaterialMessageBox.ShowError("出庫棧板已被取消");
                return;
            }
            CurrentPallet.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED);
            調整訂單狀態(db, CurrentList);

            db.SaveChanges();

            更新清單();
            更新物料by切換工單(舊單號);
            更新棧板by切換物料(舊單號, 舊序號);



        }
        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            //[Description("已創建")]        可以取消           
            //[Description("已派送")]        可以取消            
            //[Description("部分已執行")]    不可取消           
            //[Description("全部已執行")]    不可取消
            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError(@"尚未選擇欲取消的出庫單");
                return;
            }

            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定取消此出庫單[" + SelectedList.單號 + "]?" },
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

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();




            if (CurrentList == null)
            {
                MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                return;
            }


            if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
            {
                MaterialMessageBox.ShowError("出庫單狀態非已創建, 不可整單取消, 請取消棧板");
                return;
            }

            StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

            List<StockOutListPallet> toDoPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

            foreach (var p in toDoPallets)
            {
                if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單取消");
                    return;
                }
            }




            toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);


            (from x in db.StockOutListPallets
             where x.單號.Equals(SelectedList.單號)
             select x).ToList().ForEach(xx => xx.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));

            db.SaveChanges();

            db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList _CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
            List<StockOutListMaterial> _MaterialList = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
            List<StockOutListPallet> _PalletList = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

            StockOutListHistory _ListHist = new StockOutListHistory(); MyClone.CloneDifferentClass(_CurrentList, _ListHist);
            db.StockOutListHistories.Add(_ListHist);

            foreach (StockOutListMaterial mat in _MaterialList)
            {
                StockOutListMaterialHistory _MatHist = new StockOutListMaterialHistory();
                MyClone.CloneDifferentClass(mat, _MatHist);
                db.StockOutListMaterialHistories.Add(_MatHist);
            }
            foreach (StockOutListPallet pat in _PalletList)
            {
                StockOutListPalletHistory _PatHist = new StockOutListPalletHistory();
                MyClone.CloneDifferentClass(pat, _PatHist);
                db.StockOutListPalletHistories.Add(_PatHist);
            }

            db.StockOutLists.Remove(_CurrentList);
            db.StockOutListMaterials.RemoveRange(_MaterialList);
            db.StockOutListPallets.RemoveRange(_PalletList);


            db.SaveChanges();

            UpdateViewSource();




        }


        private void DirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲派送的出庫單");
                return;
            }

            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定直接出庫此出庫單[" + SelectedList.單號 + "]?" },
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

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
            if (CurrentList == null)
            {
                MaterialMessageBox.ShowError("出庫單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                return;
            }
            if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
            {
                MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可直接出庫!");
                return;
            }

            StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

            List<StockOutListPallet> toDoPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

            Boolean finditfalse = false;
            List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
            foreach (StockOutListPallet p in pallets)
            {
                if (!p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    finditfalse = true;
                }
            }

            if (finditfalse)
            {
                MaterialMessageBox.Show("全部棧板狀態需為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL) + "才可整單直接出庫");
                return;
            }

            finditfalse = false;
            foreach (StockOutListPallet p in pallets)
            {
                if (String.IsNullOrEmpty(p.位置))
                {
                    finditfalse = true;
                    MaterialMessageBox.Show("棧板需設定儲位才可整單直接出庫");
                    return;
                }
                if ((double)p.數量 <= 0)
                {
                    finditfalse = true;
                    MaterialMessageBox.ShowError("棧板數量不可為0");
                    return;
                }
            }



            foreach (StockOutListPallet p in pallets)
            {
                p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN);

            }


            String message = 出庫單出庫(CurrentList, db);
            調整訂單狀態(db, CurrentList);
            db.SaveChanges();
            MaterialMessageBox.Show(message + " 已直接出庫!");
            UpdateViewSource();

        }

        public String 出庫單出庫(StockOutList list, TaiJinnEntities db)
        {
            try
            {
                String msg = "";
                List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(list.單號)).ToList();
                foreach (StockOutListPallet p in pallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_OUT)))
                    {
                        var mat = db.Materials.Where(s => s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();
                        mat.數量 -= p.數量; 
                      
                        p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);
                        msg += "<" + p.出庫編號 + ">";                        
                    }
                }

                return msg;

            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);

            }
            return "";

        }

        private void CloseCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedList == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲結束的出庫單");
                return;
            }

            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定結束此出庫單[" + SelectedList.單號 + "]" },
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

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            StockOutList toDoList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

            List<StockOutListPallet> toDoPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

            foreach (var p in toDoPallets)
            {
                if (!(p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)) || p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED))))
                {
                    MaterialMessageBox.ShowError("棧板[" + p.出庫編號 + "]的狀態須為" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT) + "或" + HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED));
                    return;
                }
            }

            toDoList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);


            //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList _CurrentList = toDoList; // db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
            List<StockOutListMaterial> _MaterialList = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
            List<StockOutListPallet> _PalletList = toDoPallets; // db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

            StockOutListHistory _ListHist = new StockOutListHistory(); MyClone.CloneDifferentClass(_CurrentList, _ListHist);
            db.StockOutListHistories.Add(_ListHist);

            foreach (StockOutListMaterial mat in _MaterialList)
            {
                StockOutListMaterialHistory _MatHist = new StockOutListMaterialHistory();
                MyClone.CloneDifferentClass(mat, _MatHist);
                db.StockOutListMaterialHistories.Add(_MatHist);
            }
            foreach (StockOutListPallet pat in _PalletList)
            {
                StockOutListPalletHistory _PatHist = new StockOutListPalletHistory();
                MyClone.CloneDifferentClass(pat, _PatHist);
                db.StockOutListPalletHistories.Add(_PatHist);
            }

            db.StockOutLists.Remove(_CurrentList);
            db.StockOutListMaterials.RemoveRange(_MaterialList);
            db.StockOutListPallets.RemoveRange(_PalletList);

            db.SaveChanges();

            UpdateViewSource();
        }

        private void btnUpdateView_Click(object sender, RoutedEventArgs e)
        {
            UpdateViewSource();
        }

        private void MenuItem_OnClick(object sender, RoutedEventArgs e)
        {
            ApplicationCommands.Copy.Execute(null, gridStockOutLists);
        }

        private void SendMaterialCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedMaterial == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲派送PDA的物料");
                return;
            }

            String 舊單號 = SelectedMaterial.單號;
            int 舊序號 = SelectedMaterial.序號;

            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定派送此物料所有棧板至PDA?" },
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


            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();



            var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
            var PalletList = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();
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
                    findit = true;
                }
            }
            if (findit == false)
            {
                MaterialMessageBox.ShowError("無可派送PDA的物料");
                return;
            }



            db.SaveChanges();

            更新清單();
            更新物料by切換工單(舊單號);
            更新棧板by切換物料(舊單號, 舊序號);


        }

        //直接出庫 
        private void DirectMaterialCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {


            if (SelectedMaterial == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲直接出庫的物料");
                return;
            }
            String 舊單號 = SelectedMaterial.單號;
            int 舊序號 = SelectedMaterial.序號;


            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定直接出庫此物料所有棧板?" },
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

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedMaterial.單號)).FirstOrDefault();


            var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).FirstOrDefault();
            var PalletList = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedMaterial.單號) && s.序號 == SelectedMaterial.序號).ToList();

            bool findit = false;

            foreach (var p in PalletList)
            {
                if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.PRE_STOCK_IN);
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



            String message = 出庫單出庫(CurrentList, db);

            調整訂單狀態(db, CurrentList);
            db.SaveChanges();
            MaterialMessageBox.Show(message + " 已直接出庫!");
            更新清單();
            更新物料by切換工單(舊單號);
            更新棧板by切換物料(舊單號, 舊序號);


        }

        private void SendPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

            if (SelectedPallet == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲派送PDA的棧板");
                return;
            }
            String 舊單號 = SelectedPallet.單號;
            int 舊序號 = SelectedPallet.序號;

            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定派送此棧板[" + SelectedPallet.單號 + "]至PDA?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },

            };

            msg.Show();

            MessageBoxResult results = msg.Result;

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();



            var pallet = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號 && s.次序號 == SelectedPallet.次序號).FirstOrDefault();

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
            db.SaveChanges();
            更新清單();
            更新物料by切換工單(舊單號);
            更新棧板by切換物料(舊單號, 舊序號);

        }

        private void DirectPalletCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedPallet == null)
            {
                MaterialMessageBox.ShowError("尚未選擇欲直接出庫的棧板");
                return;
            }

            String 舊單號 = SelectedPallet.單號;
            int 舊序號 = SelectedPallet.序號;
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList CurrentList = db.StockOutLists.Where(s => s.單號.Equals(SelectedPallet.單號)).FirstOrDefault();


            var CurrentMaterial = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedPallet.單號) && s.序號 == SelectedPallet.序號).FirstOrDefault();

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

            String message = 出庫單出庫(CurrentList, db);
            調整訂單狀態(db, CurrentList);
            db.SaveChanges();
            MaterialMessageBox.Show(message + " 已直接出庫!");
            更新清單();
            更新物料by切換工單(舊單號);
            更新棧板by切換物料(舊單號, 舊序號);


        }

        private void 調整訂單狀態(TaiJinnEntities db, StockOutList list)
        {

            var pallets = db.StockOutListPallets.Where(s => s.單號.Equals(list.單號)).ToList();
            Boolean 部分完成 = false;
            Boolean 全部完成 = true;
            foreach (var p in pallets)
            {
                if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)) ||
                    p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.CANCELED)))
                {
                    部分完成 = true;
                }
                else if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.INITIAL)))
                {
                    全部完成 = false;
                }
            }

            if (全部完成 == false && 部分完成 == true) list.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL); //HelpFul_Enum.GetDescript(ORDER_STATUS.PARTIAL_FINISHED);
            if (全部完成) list.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL);// HelpFul_Enum.GetDescript(ORDER_STATUS.ALL_FINISHED);

        }

        private Boolean 檢查出庫單棧板正確(TaiJinnEntities db, StockOutList list, List<StockOutListMaterial> materials)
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
    }
}
