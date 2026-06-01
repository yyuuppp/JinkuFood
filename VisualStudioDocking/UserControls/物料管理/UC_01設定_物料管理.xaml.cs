using BespokeFusion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
 
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Telerik.Windows.Controls.Docking;
using VisualStudioDocking.Model;
using VisualStudioDocking.PBModel;
using VisualStudioDocking.UserControls.客戶管理;

namespace VisualStudioDocking.UserControls.物料管理
{
    /// <summary>
    /// UC_01設定_物料管理.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_物料管理 : UserControl
    {
        
        List<MaterialInfo> materialinfoes = new List<MaterialInfo>();

        private MaterialInfo selectedOne = new MaterialInfo();
        public MaterialInfo SelectedOne
        {
            get
            {
                return selectedOne;
            }
            set
            {
                selectedOne = value;
                NotifyPropertyChanged();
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

        CollectionViewSource materialInfoViewSource;

       
        public UC_01設定_物料管理()
        {
            InitializeComponent();
            Reload(); 
            DataContext = this;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {

            // 請勿在設計階段載入您的資料。
            // if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this))
            // {
            // 	//請在此載入資料並將結果指派給 CollectionViewSource。
            // 	System.Windows.Data.CollectionViewSource myCollectionViewSource = (System.Windows.Data.CollectionViewSource)this.Resources["Resource Key for CollectionViewSource"];
            // 	myCollectionViewSource.Source = your data
            // }
        }

        private void AddCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
             
            Window window = new Window
            {
                Icon = BitmapFrame.Create(iconUri),
                Title = "新增物料",
                Content = new UC_01設定_物料管理_新增物料(""),
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

            };

            bool result = (bool)window.ShowDialog();
            if (result == false)
            {
                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                materialinfoes = db.MaterialInfoes.ToList();
                materialInfoViewSource.Source = materialinfoes;
                materialInfoViewSource.View.Refresh();
            }

        }

        private void DeleteCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedOne == null)
            {
                System.Windows.Forms.MessageBox.Show("尚未選擇欲刪除的物料"); return;
            }
            else
            {
                MessageBoxResult dr = System.Windows.MessageBox.Show("確定刪除物料[" + SelectedOne.物料品名 + "]?", "警告!",  MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (dr == MessageBoxResult.Yes)
                {


                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
                    
                    if (MyStaticValues.my物料編號種類 == 物料編號種類.FROM_SELF_DEFINED) {
                        MaterialInfo todeleted = db.MaterialInfoes.Where(s => s.物料編號.Equals(SelectedOne.物料編號)).FirstOrDefault();

                        db.MaterialInfoes.Remove(todeleted);
                        db.SaveChanges();
                    } else
                    {
                        MaterialInfo todeleted = db.MaterialInfoes.Where(s => s.物料編號.Equals(SelectedOne.物料編號) && s.客戶編號.Equals(SelectedOne.客戶編號)).FirstOrDefault();

                        db.MaterialInfoes.Remove(todeleted);
                        db.SaveChanges();

                    }
                    
                    materialinfoes = db.MaterialInfoes.ToList();
                    materialInfoViewSource.Source = materialinfoes;


                }
            }
        }
        private void UpdateCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            if (SelectedOne == null)
            {
                System.Windows.MessageBox.Show("尚未選擇欲修改的物料"); return;
            }
            else
            {
                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                if (MyStaticValues.my物料編號種類 == 物料編號種類.FROM_SELF_DEFINED)
                {
                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "修改物料資料",
                        Content = new UC_01設定_物料管理_新增物料(SelectedOne.物料編號),
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == false)
                    {
                        db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                        materialinfoes = db.MaterialInfoes.ToList();
                        materialInfoViewSource.Source = materialinfoes; 
                        //vendorViewSource.View.Refresh(); 
                    }
                } else
                {
                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "修改物料資料",
                        Content = new UC_01設定_物料管理_新增物料(SelectedOne.物料編號, SelectedOne.客戶編號),
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == false)
                    {
                        db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                        materialinfoes = db.MaterialInfoes.ToList();
                        materialInfoViewSource.Source = materialinfoes;
                        //vendorViewSource.View.Refresh(); 
                    }
                }
            }
        }

        private void AddFromFileCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            CustomMaterialMessageBox msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "確定要上傳物料檔案? " },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "Yes" },
                BtnCancel = { Content = "No" },
            };

            msg.Show();
            MessageBoxResult results = msg.Result;

            if (results == MessageBoxResult.Cancel) return;

            msg = new CustomMaterialMessageBox
            {
                TxtMessage = { Text = "先將舊物料全部刪除?" },
                TxtTitle = { Text = "警告" },
                BtnOk = { Content = "刪除" },
                BtnCancel = { Content = "保留" },
            };

            msg.Show();
            results = msg.Result;
            if (results == MessageBoxResult.OK)
            {
                TaiJinnEntities _db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                var materialinfos = _db.MaterialInfoes.ToList();
                _db.MaterialInfoes.RemoveRange(materialinfos);

                _db.SaveChanges();
                materialInfoViewSource.Source = null;

            }

            System.Windows.Forms.OpenFileDialog dialog = new System.Windows.Forms.OpenFileDialog();
            dialog.Title = "Select file";
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "xls files (*.*)|*.xls;*.xlsx";


            // Show open file dialog box
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                // Open document
                string filename = dialog.FileName;
                var window = new WN_01設定_物料管理_導入檔案(filename);
                window.LoadingSuccessEvent += RefreshMaterialInfoTable;
                window.ShowDialog();

                NotifyPropertyChanged("View");
            }

            /*
            //檢查所有庫存物料 
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            List<Material> materials = db.Materials.ToList();
            foreach(var m in materials)
            {
                String 物料編號 = m.物料編號;
                String 物料品名 = m.物料品名;

                MaterialInfo info = db.MaterialInfoes.Where(s => s.物料品名.Equals(物料品名)).FirstOrDefault();
                if (info!=null && info.物料編號 !=null &&  info.物料編號.Equals(物料編號) == false)
                    m.物料編號 = info.物料編號; 
            }

            List<StockInListPallet> pallets = db.StockInListPallets.ToList();
            foreach(var p in pallets)
            {
                String 物料編號 = p.物料編號;
                String 物料品名 = p.物料品名;

                MaterialInfo info = db.MaterialInfoes.Where(s => s.物料品名.Equals(物料品名)).FirstOrDefault();
                if (info.物料編號.Equals(物料編號) == false)
                    p.物料編號 = info.物料編號;
            }

            List<StockInListMaterial> stkinmaterials = db.StockInListMaterials.ToList();
            foreach (var m in stkinmaterials)
            {
                String 物料編號 = m.物料編號;
                String 物料品名 = m.物料品名;

                MaterialInfo info = db.MaterialInfoes.Where(s => s.物料品名.Equals(物料品名)).FirstOrDefault();
                if (info.物料編號.Equals(物料編號) == false)
                    m.物料編號 = info.物料編號;
            }

            db.SaveChanges(); 
            */
        }
        public void RefreshMaterialInfoTable(object sender, EventArgs e)
        {


            App.Current.Dispatcher.Invoke(delegate {
                UpdateView();
                //Navigate((int)PagingMode.First);
            });

        }
        private void UpdateView()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            materialInfoViewSource = ((CollectionViewSource)(FindResource("materialInfoViewSource")));
            materialInfoViewSource.Source = db.MaterialInfoes.ToList();

        }
        private void ReloadCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            Reload(); 
        }
        private void Reload()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            materialInfoViewSource = ((CollectionViewSource)(FindResource("materialInfoViewSource")));
            materialinfoes = db.MaterialInfoes.ToList();
            materialInfoViewSource.Source = materialinfoes;
        }

        private void CommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
        {

        }

        private void SaveDisabledCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            foreach (var v in materialinfoes)
            {
                var materialinfo = db.MaterialInfoes.Where(s => s.物料編號.Equals(v.物料編號)).FirstOrDefault();
                materialinfo.停用 = v.停用; 
            }
            db.SaveChanges();

            MaterialMessageBox.Show("已儲存停用設定!");
        }
    }
}
