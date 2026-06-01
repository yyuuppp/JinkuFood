using BespokeFusion;
using Spire.Xls;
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
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.UserControls.建立入庫單;
using VisualStudioDocking.UserControls.新建出庫單;

namespace VisualStudioDocking.UserControls.入庫單狀態
{
    /// <summary>
    /// WN_00入庫單狀態_勾選輸入製令單.xaml 的互動邏輯
    /// </summary>
    public partial class WN_00入庫單狀態_勾選輸入製令單 : Window, INotifyPropertyChanged
    {

        public List<String> 勾選製令單號 { get; set; }
      = new List<String>();

        public TreeViewItem root
        {
            get { return (TreeViewItem)GetValue(TreeViewItemProperty); }
            set
            {
                SetValue(TreeViewItemProperty, value);
                NotifyPropertyChanged("TreeViewItem");
            }
        }

        // Using a DependencyProperty as the backing store for StockOutList.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TreeViewItemProperty =
            DependencyProperty.Register("TreeViewItem", typeof(TreeViewItem), typeof(WN_00入庫單狀態_勾選輸入製令單));

        public event PropertyChangedEventHandler PropertyChanged;
        private void NotifyPropertyChanged([CallerMemberName] String propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        public WN_00入庫單狀態_勾選輸入製令單(String 檔案名)
        {
            InitializeComponent();
            LoadingData(檔案名);
        }
        private void LoadingData(String 檔案名)
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            root = new TreeViewItem("製令單")
            {
                IsChecked = false,
                Name = "製令單",
            };
            List<訂單> orders = new List<訂單>();
            using (Spire.Xls.Workbook workbook = new Spire.Xls.Workbook())
            {

                workbook.LoadFromFile(檔案名);
                foreach (Spire.Xls.Worksheet myWorksheet in workbook.Worksheets)
                {
                    

                    int totalRows = myWorksheet.Rows.Count();
                    int totalColumns = myWorksheet.Columns.Count();
                    String 舊訂單單號 = "";

                    for (int rowNum = 5; rowNum < totalRows; rowNum++) //selet starting row here
                    {
                        int beginCol = 0;
                        String 訂單單號 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                            Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;
                        String 客戶編號 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                           Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;
                        String 客戶簡稱 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                           Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;
                        String 型號 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                           Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;
                        String 品名 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                           Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;

                        String 規格 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                          Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;

                        String 數量 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                           Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;


                        String 總數 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                          Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;
                        String 單位 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                          Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;
                        String 指送客戶名稱 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                         Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));
                        beginCol++;
                        String 顏色 = myWorksheet.Rows[rowNum].Cells[beginCol].Value == null ? "" :
                         Tools.Utf8Encoder.GetString(Tools.Utf8Encoder.GetBytes(myWorksheet.Rows[rowNum].Cells[beginCol].Value.ToString().Trim()));

                        訂單 order = new 訂單
                        {
                            訂單單號 = 訂單單號,
                            客戶編號 = 客戶編號,
                            客戶簡稱 = 客戶簡稱,
                            型號 = 型號,
                            品名 = 品名,
                            數量 = decimal.Parse(數量),
                            總數 = decimal.Parse(總數),
                            單位 = 單位,
                            指送客戶名稱 = 指送客戶名稱,
                            規格 = 規格,
                            顏色 = 顏色
                        };
                        if (String.IsNullOrEmpty(訂單單號) == true) continue;

                        orders.Add(order);


                    }
                }

                var customer_list = orders.GroupBy(s => new { s.訂單單號,  s.客戶編號, s.客戶簡稱 , s.指送客戶名稱 }).Select(g => new
                {
                    訂單單號 = g.Key.訂單單號,
                    客戶編號 = g.Key.客戶編號,
                    客戶名稱 = g.Key.客戶簡稱,
                    指送客戶名稱 = g.Key.指送客戶名稱
                }).OrderBy(s=>s.訂單單號);

                foreach(var c in customer_list)
                {
                    String Name = "訂單單號=[" + c.訂單單號 + "],客戶編號=[" + c.客戶編號 + "],客戶名稱=[" + c.客戶名稱 + "],指送客戶名稱=[" + c.指送客戶名稱 + "]";
                    TreeViewItem child = new TreeViewItem(Name)
                    {
                        IsChecked = false,
                    };

                    root.Children.Add(child);
                }
            }

            this.DataContext = root; 
        }

        private void selectFinishCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            foreach (var c in root.Children)
            {
                if (c.IsChecked == true)
                {
                    String[] arrays = c.Name.Split(',');
                    String 訂單單號 = arrays[0].Replace("訂單單號=[", "").Replace("]", ""); 
                    勾選製令單號.Add(訂單單號);
                }
            }

            this.DialogResult = true;
            this.Close();
        }

        private void selectAllCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            foreach (var c in root.Children)
            {
                c.IsChecked = true; 
            }
        }

        private void selectNoneCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            foreach (var c in root.Children)
            {
                c.IsChecked = false;
            }

        }

        private void cancelCommandHandler(object sender, ExecutedRoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close(); 
        }
    }
}
