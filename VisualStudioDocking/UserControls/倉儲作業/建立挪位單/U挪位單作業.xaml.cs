using BespokeFusion;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;
using VisualStudioDocking.UserControls.新建出庫單;
using VisualStudioDocking.ViewModel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// UC02_查詢庫存.xaml 的互動邏輯
    /// </summary>
    public partial class U挪位單作業 : UserControl, INotifyPropertyChanged
    {
        CollectionViewSource materialViewSource;

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<MaterialExt> MaterialData { get; }
          = new ObservableCollection<MaterialExt>();

        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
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
        public U挪位單作業()
        {
            InitializeComponent();
            materialViewSource = ((CollectionViewSource)(FindResource("materialViewSource")));
            this.DataContext = this;
            gridSearchField.DataContext = SearchViewModel;
        }
        int mode = 0; // 0:new 1:modify 
        String 單號 = "";
        public U挪位單作業(String 單號)
        {
            InitializeComponent();
            materialViewSource = ((CollectionViewSource)(FindResource("materialViewSource")));
            this.DataContext = this;
            gridSearchField.DataContext = SearchViewModel;
            mode = 1;
            this.單號 = 單號;
        }
        ExpressionStarter<Material> predicate_material;

        private void SearchCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            UpdateSearch();
        }


        public void UpdateSearch()
        {
            MaterialData.Clear();

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());


            predicate_material = PredicateBuilder.True<Material>();
            Boolean predicateMaterial = false;


            if (!String.IsNullOrEmpty(SearchViewModel.入庫編號))
            {
                predicate_material = predicate_material.And(p => p.入庫編號.Contains(SearchViewModel.入庫編號));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料編號))
            {
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料編號.Contains(SearchViewModel.物料編號));
            }

            if (!String.IsNullOrEmpty(SearchViewModel.物料品名))
            {
                predicateMaterial = true;
                predicate_material = predicate_material.And(p => p.物料品名.Contains(SearchViewModel.物料品名));
            }
            if (!String.IsNullOrEmpty(SearchViewModel.客戶編號))
            {
                predicate_material = predicate_material.And(p => p.客戶編號.Contains(SearchViewModel.客戶編號));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.客戶名稱))
            {
                predicate_material = predicate_material.And(p => p.客戶名稱.Contains(SearchViewModel.客戶名稱));
                predicateMaterial = true;
            }
            if (!String.IsNullOrEmpty(SearchViewModel.管制碼))
            {
                predicate_material = predicate_material.And(p => p.管制碼.Contains(SearchViewModel.管制碼));
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.備註))
            {
                predicate_material = predicate_material.And(p => p.備註1.Contains(SearchViewModel.備註));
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

            if (!String.IsNullOrEmpty(SearchViewModel.入庫日期起))
            {

                DateTime dateTime;

                if (DateTime.TryParse(SearchViewModel.入庫日期起 + " 00:00:00", out dateTime) == false)
                {
                    MaterialMessageBox.ShowError(@"入庫日期起格式不正確");
                    return;
                }
                predicate_material = predicate_material.And(p => p.入庫日期 >= dateTime);
                predicateMaterial = true;
            }

            if (!String.IsNullOrEmpty(SearchViewModel.入庫日期迄))
            {
                DateTime dateTime;
                if (DateTime.TryParse(SearchViewModel.入庫日期迄 + " 23:59:59", out dateTime) == false)
                {
                    MaterialMessageBox.ShowError(@"入庫日期迄格式不正確");
                    return;
                }
                predicate_material = predicate_material.And(p => p.入庫日期 <= dateTime);
                predicateMaterial = true;
            }

            predicate_material = predicate_material.And(p => p.數量 > 0);
            predicateMaterial = true;
            List<Material> filteredMaterials = db.Materials.Where(predicate_material).ToList();


            if (filteredMaterials.Count <= 0)
            {
                MaterialMessageBox.Show("無庫存");
            }

            foreach (var l in filteredMaterials)
            {
                MaterialExt material = new MaterialExt()
                {
                    入庫編號 = l.入庫編號,
                    物料編號 = l.物料編號,
                    物料品名 = l.物料品名,
                    位置 = l.位置,
                    變更後儲位 = "",
                    客戶編號 = l.客戶編號,
                    客戶名稱 = l.客戶名稱,
                    數量 = l.數量,
                    總重 = l.總重,
                    單位 = l.單位,
                    收貨日期 = l.收貨日期,
                    入庫日期 = l.入庫日期,
                    製造日期 = l.製造日期,
                    有效期限 = l.有效期限,
                    到期通知 = l.到期通知,
                    說明 = l.說明,
                    備註1 = l.備註1,
                    備註2 = l.備註2,

                    管制碼 = l.管制碼,
                    租賃棧板 = l.租賃棧板,
                    規格 = l.規格
                };
                String 已取消 = HelpFul_Enum.GetDescript(ORDER_STATUS.CANCELED);
                ChgLocList a = db.ChgLocLists.Where(s => s.入庫編號.Equals(material.入庫編號) && !s.狀態.Equals(已取消)).FirstOrDefault();
                if (a != null)
                {
                    material.變更後儲位 = a.變更後位置;
                }
                material.出庫中數量 = 0;
                MaterialData.Add(material);
            }
            materialViewSource.Source = MaterialData;
        }

        //2023.07.15 
        private void ChangeLocCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
            List<Material> materials = new List<Material>();


            string 所選儲位 = "";
            string 說明 = "";
            using (var db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {

                String 已結束 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);
                String 已取消 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED);


                foreach (var a in MaterialData)
                {
                    if (a.IsChecked == true)
                    {
                        if (db.ChgLocLists.Where(s => s.入庫編號.Equals(a.入庫編號) && !s.狀態.Equals(已結束) && !s.狀態.Equals(已取消)).Any())
                        {
                            MaterialMessageBox.ShowError("入庫編號[" + a.入庫編號 + "]已在挪位清單中!");
                            return;
                        }
                        materials.Add(a);

                    }
                }

                if (materials.Count == 0)
                {
                    MaterialMessageBox.ShowError("尚未選擇欲移位的庫存");
                    return;
                }
                if (materials.Count > 1)
                {
                    MaterialMessageBox.ShowError("挪位只能選一個棧板一個新儲位");
                    return;
                }



                
                if (MyStaticValues.支援後退式)
                {
                    UC_03選擇_儲位_後退式料架 my選擇儲位 = new UC_03選擇_儲位_後退式料架();

                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "選擇新儲位",
                        Content = my選擇儲位,
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        所選儲位 = my選擇儲位.所選儲位;
                        說明 = my選擇儲位.說明;
                    }
                }
                else
                {
                    UC_03選擇_儲位 my選擇儲位 = new UC_03選擇_儲位();

                    Window window = new Window
                    {
                        Icon = BitmapFrame.Create(iconUri),
                        Title = "選擇新儲位",
                        Content = my選擇儲位,
                        SizeToContent = SizeToContent.WidthAndHeight,
                        WindowStartupLocation = WindowStartupLocation.CenterScreen, //, ResizeMode= ResizeMode.NoResize   

                    };

                    bool result = (bool)window.ShowDialog();
                    if (result == true)
                    {
                        所選儲位 = my選擇儲位.所選儲位;
                        說明 = my選擇儲位.說明;
                    }
                }

                if (String.IsNullOrEmpty(所選儲位) == true)
                {
                    MaterialMessageBox.ShowError("此儲位為空");
                    return;
                }
            }
            String 單號 = EF.Get單號序號(單號種類.CHG_LOC);

            using (var db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                if (db.Locs.Where(s => s.位置.Equals(所選儲位)).Any() == false)
                {
                    MaterialMessageBox.ShowError("此儲位不存在![" + 所選儲位 + "]");
                    return;
                }

                if (db.Materials.Where(s => s.數量 > 0 && s.位置.Equals(所選儲位)).Any())
                {
                    MaterialMessageBox.ShowError("此儲位已有物料");
                    return;

                }
                foreach (var a in materials)
                {
                    if (a.位置.Equals(所選儲位))
                    {
                        MaterialMessageBox.ShowError("入庫編號[" + a.入庫編號 + "]無變動儲位!");
                        return;
                    }

                }

                foreach (var a in MaterialData)//改view data 
                {
                    if (a.IsChecked == true)
                    {
                        a.變更後儲位 = 所選儲位;
                    }
                }
                foreach (var a in materials)
                {

                    var m = db.Materials.Where(s => s.入庫編號.Equals(a.入庫編號)).FirstOrDefault();
                    if (m != null)
                    {
                        ChgLocList his = new ChgLocList()
                        {
                            識別元 = Guid.NewGuid().ToString(),
                            作業別 = HelpFul_Enum.GetDescript(RCMD.CHG_LOC),
                            入庫編號 = a.入庫編號,
                            單號 = 單號,
                            //執行人員 = MyLogin.LoginUserName,
                            派送人員 = MyLogin.LoginUserName,
                            執行日期 = DateTime.Now,
                            客戶編號 = m.客戶編號,
                            客戶名稱 = m.客戶名稱,
                            數量 = m.數量,

                            入庫日期 = m.入庫日期,
                            備註1 = m.備註1,
                            備註2 = m.備註2,
                            備註3 = m.說明,
                            管制碼 = m.管制碼,
                            規格 = m.規格,

                            派送日期 = DateTime.Now,
                            物料品名 = m.物料品名,
                            物料編號 = m.物料編號,
                            說明 = 說明,
                            變更前位置 = m.位置,
                            變更後位置 = 所選儲位,
                            狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.INITIAL)
                        };

                        db.ChgLocLists.Add(his);

                    }
                }

                db.SaveChanges();
                MaterialMessageBox.Show("成功!");
                // UpdateSearch(); 

            }
        }

        private void SendChangeLocCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {

        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            foreach (var item in MaterialData)
            {
                item.IsChecked = true;
            }

        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            foreach (var item in MaterialData)
            {
                item.IsChecked = false;
            }

        }
    }
}
