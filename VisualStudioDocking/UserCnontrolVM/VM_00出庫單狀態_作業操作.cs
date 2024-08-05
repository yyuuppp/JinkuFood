using Prism.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static VisualStudioDocking.UserCnontrolVM.VM_00建立出庫單B;
using System.Windows.Input;
using VisualStudioDocking.Model;
using BespokeFusion;
using System.Windows;
using VisualStudioDocking.Model.SQLDB;
using System.Windows.Media.Imaging;
using VisualStudioDocking.UserControls;

namespace VisualStudioDocking.UserCnontrolVM
{
    public partial class VM_00出庫單狀態 : INotifyPropertyChanged
    {
        private ICommand _SendCommand;
        public ICommand SendCommand { get { return new DelegateCommand<StockOutList>(OnSendListCommand); } }

        private ICommand _ModifyCommand;
        public ICommand ModifyCommand { get { return new DelegateCommand<StockOutList>(OnModifyListCommand); } }

        private ICommand _CopyCommand;
        public ICommand CopyCommand
        {
            get { return new DelegateCommand<StockOutList>(OnCopyListCommand); }
        }
        private ICommand _DirectCommand;
        public ICommand DirectCommand
        {
            get { return new DelegateCommand<StockOutList>(OnDirectListCommand); }
        }

        public void OnSendListCommand(object parameter)
        {
            StockOutList SelectedList = (StockOutList)parameter;
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定派送此出庫單[" + SelectedList.單號 + "]至PDA?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },

            };

            msg.Show();
            MessageBoxResult results = msg.Result;

            if (results == MessageBoxResult.Cancel) return;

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

            Boolean finditfalse = false;
            List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(CurrentList.單號)).ToList();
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

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
            foreach (var p in pallets)
            {
                p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.SEND_PDA);
            }

            db.SaveChanges();
            UpdateViewSource();

        }


        public void OnCopyListCommand(object parameter)
        {
            StockOutList SelectedList = (StockOutList)parameter;
            
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定複製此出庫單[\" + SelectedList.單號 + \"]?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },
            };

            msg.Show();
            MessageBoxResult results = msg.Result;
            if (results == MessageBoxResult.Cancel) return;


            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            StockOutList toCopy = db.StockOutLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
            List<StockOutListMaterial> toCopyMaterials = db.StockOutListMaterials.Where(s => s.單號.Equals(SelectedList.單號)).ToList();
            List<StockOutListPallet> toCopyPallets = db.StockOutListPallets.Where(s => s.單號.Equals(SelectedList.單號)).ToList();

            StockOutList k1 = new StockOutList();
            MyClone.CloneDifferentClass(toCopy, k1);
            k1.單號 = EF.Get單號序號(單號種類.STKOT);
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


        public void OnModifyListCommand(object parameter)
        {
            StockOutList SelectedList = (StockOutList)parameter;

            if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
            {
                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "填寫出庫物料細項",
                    Content = new UC_00建立出庫單B(SelectedList.單號),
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


        public void OnDirectListCommand(object parameter)
        {
            StockOutList SelectedList = (StockOutList)parameter;
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定直接派送此出庫單[\" + SelectedList.單號 + \"]?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },
            };

            msg.Show();
            MessageBoxResult results = msg.Result;
            if (results == MessageBoxResult.Cancel) return;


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
            foreach (StockOutListPallet p in pallets)
            {
                p.狀態 = HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT);                
            }


            String message = 出庫單出庫(CurrentList, db);

            db.SaveChanges();
            MaterialMessageBox.Show(message + " 已直接出庫!");
        }
        public String 出庫單出庫(StockOutList list, TaiJinnEntities db)
        {
            try
            {
                String msg = "";
                List<StockOutListPallet> pallets = db.StockOutListPallets.Where(s => s.單號.Equals(list.單號)).ToList();
                foreach (StockOutListPallet p in pallets)
                {
                    if (p.狀態.Equals(HelpFul_Enum.GetDescript(PROGRESS_STATUS.STOCK_OUT)))
                    {
                        Material m = db.Materials.Where(s => s.入庫編號.Equals(p.入庫編號)).FirstOrDefault();
                        m.數量 = 0;                                                
                        msg += "<" + p.入庫編號 + ">";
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


    }
}
