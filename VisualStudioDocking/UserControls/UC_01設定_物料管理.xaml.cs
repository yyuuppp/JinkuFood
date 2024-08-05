using System;
using System.Collections.Generic;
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

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC_01設定_物料管理.xaml 的互動邏輯
    /// </summary>
    public partial class UC_01設定_物料管理 : UserControl
    {
        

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
                materialInfoViewSource.Source = db.MaterialInfoes.ToList();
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

                    materialInfoViewSource.Source = db.MaterialInfoes.ToList();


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
                        materialInfoViewSource.Source = db.MaterialInfoes.ToList();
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
                        materialInfoViewSource.Source = db.MaterialInfoes.ToList();
                        //vendorViewSource.View.Refresh(); 
                    }
                }
            }
        }

        private void AddFromFileCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            Window window = new Window
            {
                Name = "ProgressBarWindow" , 
                Icon = BitmapFrame.Create(iconUri),
                Title = "選擇檔案上傳",
                Content = new VisualStudioDocking.UserControlTools.UC_ProgressBar(),                              
                SizeToContent = SizeToContent.WidthAndHeight,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   
            };

            //bool result = (bool)
            bool result = (bool)window.ShowDialog(); 
            if (result == false)
            {
                db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                materialInfoViewSource.Source = db.MaterialInfoes.ToList();
                //vendorViewSource.View.Refresh(); 
            }
        }

        private void ReloadCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            Reload(); 
        }
        private void Reload()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            materialInfoViewSource = ((CollectionViewSource)(FindResource("materialInfoViewSource")));
            materialInfoViewSource.Source = db.MaterialInfoes.ToList();
        }
    }
}
