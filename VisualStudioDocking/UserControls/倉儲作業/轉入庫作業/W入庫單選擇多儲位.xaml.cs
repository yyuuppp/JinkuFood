using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.轉入庫作業
{
    /// <summary>
    /// Interaction logic for W入庫單選擇多儲位.xaml
    /// </summary>
    public partial class W入庫單選擇多儲位 : Window
    {
        private readonly SQLDB mysql = new SQLDB();

        private int 多儲位數量 = -1;
        private int 物料數量 = -1;

        private DateTime 預設有效期限;
        private DateTime 預設製造日期;
        private string 預設說明 = string.Empty;

        private bool canceled = false;

        private readonly ObservableCollection<多儲位項目> _items = new ObservableCollection<多儲位項目>();

        public Dictionary<string, string> dt位置 = new Dictionary<string, string>();

        public W入庫單選擇多儲位(
            Dictionary<string, string> dt位置,
            DateTime 有效期限,
            DateTime 製造日期,
            string 說明)
        {
            InitializeComponent();

            this.dt位置 = dt位置 ?? new Dictionary<string, string>();
            this.預設有效期限 = 有效期限;
            this.預設製造日期 = 製造日期;
            this.預設說明 = 說明 ?? string.Empty;

            Loaded += W入庫單選擇多儲位_Load;
            Closing += frm入庫單選擇多儲位_FormClosing;
        }

        public W入庫單選擇多儲位(
            int 多儲位數量,
            int 物料數量,
            DateTime 有效期限,
            DateTime 製造日期,
            string 說明)
        {
            InitializeComponent();

            this.多儲位數量 = 多儲位數量;
            this.物料數量 = 物料數量;
            this.預設有效期限 = 有效期限;
            this.預設製造日期 = 製造日期;
            this.預設說明 = 說明 ?? string.Empty;

            Loaded += W入庫單選擇多儲位_Load;
            Closing += frm入庫單選擇多儲位_FormClosing;
        }

        private void W入庫單選擇多儲位_Load(object sender, RoutedEventArgs e)
        {
            try
            {
                _items.Clear();

                if (dt位置 != null && dt位置.Count > 0)
                {
                    int 編號 = 0;

                    foreach (KeyValuePair<string, string> item in dt位置)
                    {
                        編號++;

                        多儲位項目 row = ParseLocationItem(item.Key, item.Value, 編號);
                        _items.Add(row);
                    }
                }
                else
                {
                    for (int i = 0; i < 多儲位數量; i++)
                    {
                        _items.Add(new 多儲位項目
                        {
                            編號 = i + 1,
                            數量 = 物料數量.ToString(),
                            位置 = string.Empty,
                            租棧板 = false,
                            管制碼 = string.Empty,
                            有效期限 = 預設有效期限,
                            製造日期 = 預設製造日期,
                            說明 = 預設說明
                        });
                    }
                }

                grid多儲位.ItemsSource = _items;
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex, "載入多儲位資料失敗");
            }
        }

        private 多儲位項目 ParseLocationItem(string 位置, string rawValue, int 編號)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                throw new Exception($"儲位[{位置}] 的資料內容為空白。");
            }

            // 統一格式：
            // 數量|租棧板(Y/N)|有效期限|製造日期|說明|管制碼
            // 用 | 避免說明內有 - 導致 Split 爆掉
            string[] parts = rawValue.Split(new[] { '|' }, 6);

            if (parts.Length < 6)
            {
                throw new Exception(
                    $"儲位[{位置}] 的資料格式錯誤。\n" +
                    $"原始內容：{rawValue}\n" +
                    $"預期格式：數量|管制碼|租棧板(Y/N)|有效期限|製造日期|說明");
            }

            string 數量 = parts[0]?.Trim() ?? string.Empty;
            string 管制碼 = parts[1] ?? string.Empty;
            string 租棧板字串 = parts[2]?.Trim() ?? "N";
            string 有效期限字串 = parts[3]?.Trim() ?? string.Empty;
            string 製造日期字串 = parts[4]?.Trim() ?? string.Empty;
            string 說明字串 = parts[5] ?? string.Empty;
            

            if (!int.TryParse(數量, out _))
            {
                throw new Exception($"儲位[{位置}] 的數量不是整數：[{數量}]");
            }

            DateTime row有效期限 = 預設有效期限;
            DateTime row製造日期 = 預設製造日期;

            if (!string.IsNullOrWhiteSpace(有效期限字串) &&
                !DateTime.TryParse(有效期限字串, out row有效期限))
            {
                throw new Exception($"儲位[{位置}] 的有效期限格式錯誤：[{有效期限字串}]");
            }

            if (!string.IsNullOrWhiteSpace(製造日期字串) &&
                !DateTime.TryParse(製造日期字串, out row製造日期))
            {
                throw new Exception($"儲位[{位置}] 的製造日期格式錯誤：[{製造日期字串}]");
            }

            return new 多儲位項目
            {
                編號 = 編號,
                數量 = 數量,
                位置 = 位置,
                租棧板 = string.Equals(租棧板字串, "Y", StringComparison.OrdinalIgnoreCase),
                管制碼 = 管制碼,
                有效期限 = row有效期限,
                製造日期 = row製造日期,
                說明 = 說明字串
            };
        }

        private void btn選擇儲位_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!(sender is Button btn) || !(btn.Tag is 多儲位項目 row))
                    return;

                Dictionary<string, string> 已選儲位 = new Dictionary<string, string>();
                string 目前列位置 = row.位置?.Trim() ?? string.Empty;

                foreach (多儲位項目 item in _items)
                {
                    string loc = item.位置?.Trim() ?? string.Empty;

                    if (string.Equals(loc, 目前列位置, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (!string.IsNullOrWhiteSpace(loc) && !已選儲位.ContainsKey(loc))
                    {
                        已選儲位.Add(loc, loc);
                    }
                }

                StockInListPallet pallet = new StockInListPallet();

                Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);

                Window window = new Window
                {
                    Icon = BitmapFrame.Create(iconUri),
                    Title = "選擇_儲位",
                    Content = new UC_03選擇_儲位(pallet),
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    SizeToContent = SizeToContent.WidthAndHeight
                };

                bool? result = window.ShowDialog();
                if (result == true)
                {
                    row.位置 = pallet.位置;
                    //grid多儲位.Items.Refresh();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex, "選擇儲位時發生錯誤");
            }
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                canceled = false;
                Dictionary<string, string> newDt位置 = new Dictionary<string, string>();

                foreach (多儲位項目 item in _items.OrderBy(x => x.編號))
                {
                    string 新位置 = item.位置?.Trim() ?? string.Empty;
                    string 數量 = item.數量?.Trim() ?? string.Empty;
                    string 租棧板字串 = item.租棧板 ? "Y" : "N";
                    string 管制碼 = item.管制碼?.Trim() ?? string.Empty;
                    string 有效期限字串 = item.有效期限.ToString("yyyy/MM/dd");
                    string 製造日期字串 = item.製造日期.ToString("yyyy/MM/dd");
                    string 說明字串 = (item.說明 ?? string.Empty).Trim();

                    if (!int.TryParse(數量, out int qty) || qty < 0)
                    {
                        MessageBox.Show(
                            $"第 {item.編號} 筆的數量不是有效整數：[{數量}]",
                            "錯誤",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        canceled = true;
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(新位置))
                    {
                        MessageBox.Show(
                            $"第 {item.編號} 筆的儲位不可為空白。",
                            "錯誤",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        canceled = true;
                        return;
                    }

                    if (newDt位置.ContainsKey(新位置))
                    {
                        MessageBox.Show(
                            $"儲位重複：[{新位置}]",
                            "錯誤",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        canceled = true;
                        return;
                    }

                    DataTable dt物料 = mysql.GetMaterialDetailView(true, "", "", 新位置, "");
                    if (dt物料 != null && dt物料.Rows.Count > 0)
                    {
                        MessageBox.Show(
                            $"此儲位已有物品：[{新位置}]，無法使用此儲位。",
                            "警告",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        canceled = true;
                        return;
                    }

                    DataTable dtTmp = mysql.GetLocationInfo(新位置);
                    if (dtTmp == null || dtTmp.Rows.Count <= 0)
                    {
                        MessageBox.Show(
                            $"儲位不存在：[{新位置}]",
                            "錯誤",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        canceled = true;
                        return;
                    }

                    // 統一儲存格式：
                    // 數量|租棧板(Y/N)|有效期限|製造日期|說明|管制碼
                    string 儲存字串 = string.Join("|", new[]
                    {
                        數量,
                        租棧板字串,
                        有效期限字串,
                        製造日期字串,
                        說明字串,
                        管制碼
                    });

                    newDt位置.Add(新位置, 儲存字串);
                }

                dt位置 = newDt位置;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowFullException(ex, "確認多儲位資料時發生錯誤");
            }
        }

        private void frm入庫單選擇多儲位_FormClosing(object sender, CancelEventArgs e)
        {
            e.Cancel = canceled;
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }
        private static readonly Regex _numberRegex = new Regex("^[0-9]+$");

        private void txt數量_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_numberRegex.IsMatch(e.Text);
        }

        private void txt數量_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!_numberRegex.IsMatch(text))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

    }

    public class 多儲位項目 : INotifyPropertyChanged
    {
        private int _編號;
        private string _數量;
        private string _位置;
        private bool _租棧板;
        private string _管制碼;
        private DateTime _有效期限;
        private DateTime _製造日期;
        private string _說明;

        public int 編號
        {
            get => _編號;
            set
            {
                _編號 = value;
                OnPropertyChanged(nameof(編號));
            }
        }

        public string 數量
        {
            get => _數量;
            set
            {
                _數量 = value;
                OnPropertyChanged(nameof(數量));
            }
        }

        public string 位置
        {
            get => _位置;
            set
            {
                _位置 = value;
                OnPropertyChanged(nameof(位置));
            }
        }

        public bool 租棧板
        {
            get => _租棧板;
            set
            {
                _租棧板 = value;
                OnPropertyChanged(nameof(租棧板));
            }
        }

        public string 管制碼
        {
            get => _管制碼;
            set
            {
                _管制碼 = value;
                OnPropertyChanged(nameof(管制碼));
            }
        }

        public DateTime 有效期限
        {
            get => _有效期限;
            set
            {
                _有效期限 = value;
                OnPropertyChanged(nameof(有效期限));
            }
        }

        public DateTime 製造日期
        {
            get => _製造日期;
            set
            {
                _製造日期 = value;
                OnPropertyChanged(nameof(製造日期));
            }
        }

        public string 說明
        {
            get => _說明;
            set
            {
                _說明 = value;
                OnPropertyChanged(nameof(說明));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}