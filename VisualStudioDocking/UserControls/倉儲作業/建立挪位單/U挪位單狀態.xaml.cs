using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telerik.Windows.Controls.MaskedInput.Validation;
using VisualStudioDocking;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.UserControls.建立入庫單;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_入庫作業.xaml 的互動邏輯
    /// </summary>
    public partial class U挪位單狀態 : UserControl, INotifyPropertyChanged
    {
        TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        CollectionViewSource chgLocViewSource;

        public ObservableCollection<ChgLocList> ChgLocListData { get; }
     = new ObservableCollection<ChgLocList>();

        private ChgLocList selectedList = new ChgLocList();
        public ChgLocList SelectedList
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


        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        public U挪位單狀態()
        {
            InitializeComponent();
            chgLocViewSource = ((CollectionViewSource)(FindResource("ChgLocListViewSource")));

            this.DataContext = this;
            UpdateViewSource();

        }

        private void UpdateViewSource()
        {
            ChgLocListData.Clear();
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            var tmp = db.ChgLocLists; 

            if (tmp !=null && db.ChgLocLists.Any())
            {
                foreach (var a in db.ChgLocLists.ToList())
                {
                    ChgLocListData.Add(a);
                }
            }

            //chgLocViewSource.Source = db.ChgLocLists.Local.ToList();
        }

        private void UserControl_Loaded(object sender, object e)
        {

        }

        private void ModifyCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.ChgLocLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲修改的挪位單[" + tag單號 + "]已不存在");
                    return;
                }
                if (SelectedList != null && String.IsNullOrEmpty(SelectedList.單號) == false)
                {
                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "修改挪位單資訊",
                        Content = new U挪位單作業(SelectedList.單號),
                        //SizeToContent = SizeToContent.WidthAndHeight,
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
                    MaterialMessageBox.ShowError(@"請選擇挪位單");

                }
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }

        private void SendCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.ChgLocLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲派送PDA的挪位單[" + tag單號 + "]已不存在");
                    return;
                }
                

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定派送此挪位單[" + SelectedList.單號 + "]至PDA?" },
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

                 
                ChgLocList CurrentList = db.ChgLocLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("挪位單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }
                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可派送!");
                    return;
                }

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.DELIVERED);

                db.SaveChanges();
                UpdateViewSource();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }


        private void CancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                //[Description("已創建")]        可以取消           
                //[Description("已派送")]        可以取消            
                //[Description("部分已執行")]    不可取消           
                //[Description("全部已執行")]    不可取消

                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.ChgLocLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲取消的挪位單[" + tag單號 + "]已不存在");
                    return;
                }

                

                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定取消此挪位單[" + SelectedList.單號 + "]?" },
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

                 
                ChgLocList CurrentList = db.ChgLocLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();

                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("挪位單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }

                CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);

                //db.SaveChanges();

                //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                ChgLocListHistory hist = new ChgLocListHistory();
                MyClone.CloneDifferentClass(CurrentList, hist);
                db.ChgLocListHistories.Add(hist);

                db.ChgLocLists.Remove(CurrentList);
                db.SaveChanges();

                UpdateViewSource();


            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }


        private void DirectCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.ChgLocLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲直接執行的挪位單[" + tag單號 + "]已不存在");
                    return;
                }

              
                CustomMaterialMessageBox msg = new CustomMaterialMessageBox
                {
                    TxtMessage = { Text = "確定直接執行此挪位單[" + SelectedList.單號 + "]?" },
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

                
                ChgLocList CurrentList = db.ChgLocLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("挪位單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }
                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL) + "]才可直接挪位!");
                    return;
                }

                CurrentList.狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);

                Material m = db.Materials.Where(s => s.入庫編號.Equals(CurrentList.入庫編號)).FirstOrDefault();
                m.位置 = CurrentList.變更後位置;


                // MaterialMessageBox.Show(message + " 已直接入庫!");

                //db.SaveChanges();

                //db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                ChgLocListHistory hist = new ChgLocListHistory();
                MyClone.CloneDifferentClass(CurrentList, hist);
                db.ChgLocListHistories.Add(hist);
                db.ChgLocLists.Remove(CurrentList);


                db.SaveChanges();


                UpdateViewSource();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }
        }



        private void btnUpdateView_Click(object sender, RoutedEventArgs e)
        {
            UpdateViewSource();
        }

        private void gridListChangeCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

        }

        private void btn選擇位置_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedList is null) return;

            if (String.IsNullOrEmpty(SelectedList.單號))
            {
                MaterialMessageBox.ShowError("請先選擇單號");
                return;
            }

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

            UC_03選擇_儲位 my選擇儲位 = new UC_03選擇_儲位(SelectedList);

            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "選擇儲位",
                Content = my選擇儲位,
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
            };

            bool result = (bool)window.ShowDialog();
            if (result == true)
            {
                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                if (db.Locs.Where(s => s.位置.Equals(my選擇儲位.所選儲位)).Any())
                {
                    SelectedList.變更後位置 = my選擇儲位.所選儲位;
                    SelectedList.說明 = my選擇儲位.說明;
                    var chglist = db.ChgLocLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                    if (chglist != null)
                    {
                        chglist.變更後位置 = my選擇儲位.所選儲位;
                        chglist.說明 = my選擇儲位.說明;
                    }
                    db.SaveChanges();
                }
                else
                {
                    MaterialMessageBox.ShowError("此儲位不存在![" + my選擇儲位.所選儲位 + "]");
                    return;
                }
            }



        }

        private void btnCancelAll_Click(object sender, RoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            String 已取消 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);
            foreach (var c in ChgLocListData)
            {
                var a = db.ChgLocLists.Where(s => s.單號.Equals(c.單號) && s.狀態.Equals(已取消) == false).FirstOrDefault();

                if (a != null)
                {
                    a.狀態 = 已取消;
                    ChgLocListHistory hist = new ChgLocListHistory();
                    MyClone.CloneDifferentClass(a, hist);
                    db.ChgLocListHistories.Add(hist);
                    db.ChgLocLists.Remove(a);
                }
            }
            db.SaveChanges();
            UpdateViewSource();
        }

        private void CloseCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            try
            {
                var tag單號 = e.Parameter as string;
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                SelectedList = db.ChgLocLists.Where(s => s.單號.Equals(tag單號)).FirstOrDefault();

                if (SelectedList == null)
                {
                    MaterialMessageBox.ShowError("欲關閉的挪位單[" + tag單號 + "]已不存在");
                    return;
                }
                

                
                ChgLocList CurrentList = db.ChgLocLists.Where(s => s.單號.Equals(SelectedList.單號)).FirstOrDefault();
                if (CurrentList == null)
                {
                    MaterialMessageBox.ShowError("挪位單[" + SelectedList.單號 + "]已不存在, 請重新整理");
                    return;
                }
                if (!CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED)) && 
                    !CurrentList.狀態.Equals(HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED)))
                {
                    MaterialMessageBox.ShowError("狀態為[" + HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED) + "]或["+
                        HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED)  + "]才可結束此單!");
                    return;
                }

                ChgLocListHistory hist = new ChgLocListHistory();
                MyClone.CloneDifferentClass(CurrentList, hist);
                db.ChgLocListHistories.Add(hist);
                db.ChgLocLists.Remove(CurrentList);

                db.SaveChanges();


                UpdateViewSource();
            }
            catch (Exception ex)
            {
                MaterialMessageBox.ShowError(ex.Message);
            }

        }
    }
}



