using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using VisualStudioDocking.UserControls.基本資料設定;
namespace VisualStudioDocking.UserControls.轉入庫作業
{
    /// <summary>
    /// Interaction logic for U入庫單歷史.xaml
    /// </summary>
    public partial class U入庫單歷史 : UserControl, INotifyPropertyChanged
    {
        private string _title = "";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value))
                return false;

            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }

        private RCMD mRCMD;
        private readonly SQLDB mysql = new SQLDB();
        private bool onload = false;
        private DataTable dt客戶名;

        public U入庫單歷史(PaneViewModel pane)
        {
            InitializeComponent();
            Loaded += frm倉儲作業_入庫單歷史查詢_Load;
            this.DataContext = this;
            if (pane.Header.Contains(HelpFul_Enum.GetDescript(RCMD.STKIN)))
            {
                mRCMD = RCMD.STKIN;
                this.Title = HelpFul_Enum.GetDescript(RCMD.STKIN) ;
            }
            else
            {
                mRCMD = RCMD.STKOT;
                this.Title = HelpFul_Enum.GetDescript(RCMD.STKOT) ;
            }
        }

        //public U入庫單歷史(RCMD mRCMD) : this()
        //{
        //    this.mRCMD = mRCMD;
        //}

        public void ChangeRCMD(RCMD rcmd)
        {
            this.mRCMD = rcmd;
        }

        private void LoadingData()
        {
            try
            {
                InputMethod.SetIsInputMethodEnabled(this, false);
                //this.Title = Tools.GetDescription(mRCMD) + "查詢";

                dt開始時間.SelectedDate = DateTime.Now.AddDays(-7).Date;
                dt結束時間.SelectedDate = DateTime.Now.Date;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();

            if (dt客戶名 == null || dt客戶名.Rows.Count == 0)
            {
                cbo客戶編號.ItemsSource = null;
                return;
            }

            cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
            cbo客戶編號.SelectedIndex = -1;
        }

        private void frm倉儲作業_入庫單歷史查詢_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadingData();
                Loading客戶名();
                onload = true;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dt開始時間.SelectedDate == null || dt結束時間.SelectedDate == null)
                {
                    MessageBox.Show("請選擇開始與結束時間!", "通知", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TimeSpan difference = dt結束時間.SelectedDate.Value.Date - dt開始時間.SelectedDate.Value.Date;
                int differenceInDays = difference.Days;

                if (differenceInDays < 0)
                {
                    MessageBox.Show("結束時間需大於開始時間!", "通知", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime new記帳日起 = dt開始時間.SelectedDate.Value.Date;
                DateTime new記帳日迄 = dt結束時間.SelectedDate.Value.Date.AddDays(1).AddSeconds(-1);

                string 客戶編號 = cbo客戶編號.SelectedValue == null ? cbo客戶編號.Text.Trim() : cbo客戶編號.SelectedValue.ToString();
                string 入庫單號 = txt入庫單號.Text.Trim();
                string 入庫編號 = txt入庫編號.Text.Trim();
                string 物料編號 = txt物料編號.Text.Trim();

                TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                if (mRCMD == RCMD.STKIN)
                {
                    List<StockInListHistory> list = db.StockInListHistories
                        .Where(s => s.入庫日期 >= new記帳日起 && s.入庫日期 <= new記帳日迄)
                        .ToList();

                    if (!string.IsNullOrEmpty(客戶編號))
                        list = list.Where(s => s.客戶編號.Equals(客戶編號)).ToList();

                    if (!string.IsNullOrEmpty(入庫單號))
                        list = list.Where(s => s.單號.Equals(入庫單號)).ToList();

                    List<StockInListPalletHistory> pallets = db.StockInListPalletHistories
                        .Where(s => s.入庫日期 >= new記帳日起 && s.入庫日期 <= new記帳日迄)
                        .ToList();

                    if (!string.IsNullOrEmpty(物料編號))
                        pallets = pallets.Where(s => s.物料編號.Equals(物料編號)).ToList();

                    if (!string.IsNullOrEmpty(入庫編號))
                        pallets = pallets.Where(s => s.入庫編號.Equals(入庫編號)).ToList();

                    var pallet單號Set = new HashSet<string>(pallets.Select(p => p.單號));
                    list = list.Where(l => pallet單號Set.Contains(l.單號)).ToList();

                    if (list.Count <= 0)
                    {
                        gridResult.ItemsSource = null;
                        MessageBox.Show("查無資料", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        gridResult.ItemsSource = list
                            .Select(s => new
                            {
                                s.單號,
                                s.客戶編號,
                                s.合約編號,
                                s.狀態,
                                s.創建人員,
                                s.收貨日期,
                                s.入庫日期,
                                s.備註
                            })
                            .Distinct()
                            .ToList();
                    }
                }
                else if (mRCMD == RCMD.STKOT)
                {
                    List<StockOutListHistory> list = db.StockOutListHistories
                        .Where(s => s.出庫日期 >= new記帳日起 && s.出庫日期 <= new記帳日迄)
                        .ToList();

                    if (!string.IsNullOrEmpty(客戶編號))
                        list = list.Where(s => s.客戶編號.Equals(客戶編號)).ToList();

                    if (!string.IsNullOrEmpty(入庫單號))
                        list = list.Where(s => s.單號.Equals(入庫單號)).ToList();

                    List<StockOutListPalletHistory> pallets = db.StockOutListPalletHistories
                        .Where(s => s.出庫日期 >= new記帳日起 && s.出庫日期 <= new記帳日迄)
                        .ToList();

                    if (!string.IsNullOrEmpty(物料編號))
                        pallets = pallets.Where(s => s.物料編號.Equals(物料編號)).ToList();

                    if (!string.IsNullOrEmpty(入庫編號))
                        pallets = pallets.Where(s => s.入庫編號.Equals(入庫編號)).ToList();

                    var pallet單號Set = new HashSet<string>(pallets.Select(p => p.單號));
                    list = list.Where(l => pallet單號Set.Contains(l.單號)).ToList();

                    if (list.Count <= 0)
                    {
                        gridResult.ItemsSource = null;
                        MessageBox.Show("查無資料", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        gridResult.ItemsSource = list
                            .Select(s => new
                            {
                                s.單號,
                                s.客戶編號,
                                s.狀態,
                                s.創建人員,
                                s.出庫日期,
                                s.備註
                            })
                            .Distinct()
                            .ToList();
                    }
                }

                UpdateGridDetails();
                UpdateGrid異動();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        //private void btn匯出_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        if (gridResult.ItemsSource == null)
        //        {
        //            MessageBox.Show("目前沒有可匯出的資料", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
        //            return;
        //        }

        //        var sfd = new Microsoft.Win32.SaveFileDialog
        //        {
        //            Filter = "CSV files (*.csv)|*.csv",
        //            FileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "-history.csv"
        //        };

        //        if (sfd.ShowDialog() != true)
        //            return;

        //        ExportDataGridToCsv(gridResult, sfd.FileName);
        //        MessageBox.Show("匯出成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogWriter.ShowErrMsg(ex);
        //    }
        //}

        private void gridResult_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateGridDetails();
            UpdateGrid異動();
        }

        private void UpdateGridDetails()
        {
            try
            {
                var row = gridResult.SelectedItem;
                if (row == null)
                {
                    gridDetails.ItemsSource = null;
                    grid異動.ItemsSource = null;
                    lbl異動紀錄.Text = "異動紀錄:0筆";
                    return;
                }

                string 單號 = GetPropertyValue(row, "單號");
                if (string.IsNullOrWhiteSpace(單號))
                {
                    gridDetails.ItemsSource = null;
                    return;
                }

                if (mRCMD == RCMD.STKIN)
                {
                    DataTable dtDetails = mysql.GetStockInListPalletHistory(單號);
                    gridDetails.ItemsSource = dtDetails.DefaultView;
                }
                else
                {
                    DataTable dtDetails = mysql.GetStockOutListPalletHistory(單號);
                    gridDetails.ItemsSource = dtDetails.DefaultView;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void UpdateGrid異動()
        {
            try
            {
                var row = gridResult.SelectedItem;
                if (row == null)
                {
                    grid異動.ItemsSource = null;
                    lbl異動紀錄.Text = "異動紀錄:0筆";
                    return;
                }

                string 單號 = GetPropertyValue(row, "單號");
                if (string.IsNullOrWhiteSpace(單號))
                {
                    grid異動.ItemsSource = null;
                    lbl異動紀錄.Text = "異動紀錄:0筆";
                    return;
                }

                DataTable dt = mysql.GetChgLogTable(mRCMD, "", null, null, 單號);
                lbl異動紀錄.Text = "異動紀錄:" + dt.Rows.Count + "筆";
                grid異動.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private string GetPropertyValue(object row, string propertyName)
        {
            if (row == null) return "";

            var prop = row.GetType().GetProperty(propertyName);
            if (prop == null) return "";

            var value = prop.GetValue(row, null);
            return value?.ToString() ?? "";
        }

        private void DataGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            string[] dateColumns = { "收貨日期", "入庫日期", "出庫日期", "有效期限", "製造日期" };

            if (dateColumns.Contains(e.PropertyName))
            {
                if (e.Column is DataGridTextColumn textColumn)
                {
                    textColumn.Binding = new Binding(e.PropertyName)
                    {
                        StringFormat = "yyyy/MM/dd"
                    };
                }
            }
        }

        private void ExportDataGridToCsv(DataGrid dataGrid, string filePath)
        {
            var columns = dataGrid.Columns
                .Where(c => c.Visibility == Visibility.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine(string.Join(",", columns.Select(c => CsvEscape(c.Header?.ToString() ?? ""))));

                foreach (var item in dataGrid.ItemsSource)
                {
                    if (item is DataRowView drv)
                    {
                        var values = columns.Select(c =>
                        {
                            string header = c.Header?.ToString() ?? "";
                            string value = drv.Row.Table.Columns.Contains(header) ? drv[header]?.ToString() ?? "" : "";
                            return CsvEscape(value);
                        });
                        writer.WriteLine(string.Join(",", values));
                    }
                    else
                    {
                        var values = columns.Select(c =>
                        {
                            string header = c.Header?.ToString() ?? "";
                            var prop = item.GetType().GetProperty(header);
                            string value = prop?.GetValue(item)?.ToString() ?? "";
                            return CsvEscape(value);
                        });
                        writer.WriteLine(string.Join(",", values));
                    }
                }
            }
        }

        private string CsvEscape(string value)
        {
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
            {
                value = "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        private void btn樣板匯出_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataView view = gridDetails.ItemsSource as DataView;

                if (view == null || view.Count <= 0)
                {
                    MessageBox.Show("沒有明細資料可以匯出!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                DataTable sourceTable = view.ToTable();

                string sourceTableName = mRCMD == RCMD.STKIN
                    ? "StockInListPalletHistory"
                    : "StockOutListPalletHistory";

                W選擇列印模板 win = new W選擇列印模板(sourceTableName);
                win.Owner = Window.GetWindow(this);

                bool? result = win.ShowDialog();

                if (result != true)
                    return;

                List<ExportTemplateColumnInfo> templateColumns = ExportTemplateHelper.GetTemplateColumns(win.SelectedTemplateId);

                if (templateColumns == null || templateColumns.Count == 0)
                {
                    MessageBox.Show("此模板沒有設定任何欄位!", "通知", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DataTable exportTable = ExportTemplateHelper.BuildExportTableByTemplate(sourceTable, templateColumns);

                if (exportTable.Columns.Count == 0)
                {
                    MessageBox.Show("模板欄位與明細資料欄位不相符，無法匯出!", "通知", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                ExcelHelpers.ExportToExcel(exportTable, win.SelectedTemplateName);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}