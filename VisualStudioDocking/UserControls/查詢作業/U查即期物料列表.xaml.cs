using Microsoft.Win32;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Linq;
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

namespace VisualStudioDocking.UserControls
{
    /// <summary>
    /// Interaction logic for U查即期物料列表.xaml
    /// </summary>
    public partial class U查即期物料列表 : UserControl
    {
        public U查即期物料列表()
        {
            InitializeComponent();
        }

        private readonly SQLDB mysql = new SQLDB();
        private bool onload = false;

        public U查即期物料列表(RCMD mRCMD)
        {
            InitializeComponent();
            Loaded += Win即期物料列表_Loaded;
            IsVisibleChanged += Win即期物料列表_IsVisibleChanged;
        }

        private void Win即期物料列表_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                InputMethod.SetIsInputMethodEnabled(this, false);

                LoadingData();
                Loading客戶編號();
                onload = true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Win即期物料列表_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                if (onload)
                {
                    onload = false;
                }
                else
                {
                    if (this.IsVisible)
                    {
                        ClearData();
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void InputControl_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
                    btnSearch_Click(btnSearch, new RoutedEventArgs());
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void ClearData()
        {
            grid物料.ItemsSource = null;
        }

        private void btn清除_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearData();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("沒有輸入客戶編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue.ToString();

                if (string.IsNullOrWhiteSpace(客戶編號))
                {
                    MessageBox.Show("沒有輸入客戶編號!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    List<Material> materials = db.Materials
                        .Where(s => s.客戶編號 == 客戶編號 && s.數量 > 0)
                        .ToList();

                    string 物料編號 = "";
                    if (cbo物料編號.SelectedValue != null)
                    {
                        物料編號 = cbo物料編號.SelectedValue.ToString();
                        if (!string.IsNullOrWhiteSpace(物料編號))
                        {
                            materials = materials
                                .Where(s => s.物料編號 == 物料編號)
                                .ToList();
                        }
                    }

                    DateTime 今日結束時間 = DateTime.Parse(DateTime.Now.Date.ToString("yyyy-MM-dd") + " 23:59:59");

                    if (materials.Where(s => s.有效期限 <= 今日結束時間.AddDays((int)s.到期通知)).Any())
                    {
                        materials = materials
                            .Where(s => s.有效期限 <= 今日結束時間.AddDays((int)s.到期通知))
                            .ToList();

                        if (materials.Count <= 0)
                        {
                            MessageBox.Show("查無物料", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        }

                        grid物料.ItemsSource = materials;
                    }
                    else
                    {
                        MessageBox.Show("查無物料", "通知!", MessageBoxButton.OK, MessageBoxImage.Information);
                        grid物料.ItemsSource = null;
                    }
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading物料編號()
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                    return;

                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    string 客戶編號 = cbo客戶編號.SelectedValue.ToString();

                    var items = db.MaterialInfoes
                        .Where(s => s.客戶編號 == 客戶編號)
                        .Select(s => new MaterialInfoComboItem
                        {
                            物料編號 = s.物料編號,
                            物料品名 = s.物料品名
                        })
                        .Distinct()
                        .ToList();

                    foreach (var item in items)
                    {
                        item.DisplayText = $"{item.物料編號} {item.物料品名}";
                    }

                    cbo物料編號.ItemsSource = items;
                    cbo物料編號.SelectedIndex = -1;
                    cbo物料編號.SelectedValue = null;
                    cbo物料編號.Text = "";
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶編號()
        {
            try
            {
                using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
                {
                    var items = db.Customers
                        .Select(s => new CustomerComboItem
                        {
                            客戶編號 = s.客戶編號,
                            客戶名 = s.客戶名
                        })
                        .ToList();

                    foreach (var item in items)
                    {
                        item.DisplayText = $"{item.客戶編號} {item.客戶名}";
                    }

                    cbo客戶編號.ItemsSource = items;
                    cbo客戶編號.SelectedIndex = -1;
                    cbo客戶編號.SelectedValue = null;
                    cbo客戶編號.Text = "";
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void LoadingData()
        {
            try
            {
                if (ToolsShared.GetRegistData("server_engine") == null)
                {
                    MessageBox.Show("尚定義SQL資料庫", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (ToolsShared.GetRegistData("server_engine").Equals(""))
                {
                    MessageBox.Show("尚定義SQL資料庫", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn輸出報表_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (grid物料.Items.Count <= 0)
                {
                    MessageBox.Show("資料為空!", "警告!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    Title = "Save an excel File"
                };

                if (saveFileDialog.ShowDialog() != true)
                    return;

                ExportDataGridToExcel(saveFileDialog.FileName);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void ExportDataGridToExcel(string filePath)
        {
            try
            {
                Workbook workbook = new Workbook();
                Worksheet sheet = workbook.Worksheets[0];
                sheet.Name = "即期物料列表";

                var items = grid物料.ItemsSource as IEnumerable<Material>;
                if (items == null)
                    return;

                var list = items.ToList();
                if (list.Count == 0)
                    return;

                var props = typeof(Material).GetProperties();

                for (int i = 0; i < props.Length; i++)
                {
                    sheet.Range[1, i + 1].Text = props[i].Name;
                }

                for (int row = 0; row < list.Count; row++)
                {
                    var item = list[row];
                    for (int col = 0; col < props.Length; col++)
                    {
                        object value = props[col].GetValue(item, null);
                        sheet.Range[row + 2, col + 1].Text = value?.ToString() ?? "";
                    }
                }

                sheet.AllocatedRange.AutoFitColumns();
                workbook.SaveToFile(filePath, ExcelVersion.Version2016);

                MessageBox.Show("匯出完成!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Loading物料編號();
        }
        private void grid物料_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (grid物料.CurrentCell == null || grid物料.CurrentCell.Item == null)
                    return;

                string columnName = grid物料.CurrentCell.Column?.SortMemberPath;
                if (string.IsNullOrWhiteSpace(columnName))
                    return;

                object rowItem = grid物料.CurrentCell.Item;
                var prop = rowItem.GetType().GetProperty(columnName);
                if (prop == null)
                    return;

                object value = prop.GetValue(rowItem);
                if (value == null)
                    return;

                Clipboard.SetText(value.ToString());
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }

    public class CustomerComboItem
    {
        public string 客戶編號 { get; set; }
        public string 客戶名 { get; set; }
        public string DisplayText { get; set; }
    }

    public class MaterialInfoComboItem
    {
        public string 物料編號 { get; set; }
        public string 物料品名 { get; set; }
        public string DisplayText { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is MaterialInfoComboItem other)
            {
                return this.物料編號 == other.物料編號 &&
                       this.物料品名 == other.物料品名;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return $"{物料編號}|{物料品名}".GetHashCode();
        }
    }
}
