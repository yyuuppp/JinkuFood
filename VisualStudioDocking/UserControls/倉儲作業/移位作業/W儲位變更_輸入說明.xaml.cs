using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using System.Windows.Shapes;
using VisualStudioDocking.Model;
using VisualStudioDocking.Model.SQLDB;

namespace VisualStudioDocking.UserControls.移位作業
{
    /// <summary>
    /// Interaction logic for Win_04倉儲作業_儲位變更.xaml
    /// </summary>
    public partial class W儲位變更_輸入說明 : Window
    {

        private readonly SQLDB mysql = new SQLDB();

        private DataTable _dt儲位;
        private DataView _dv儲位;
        private ICollectionView _comboView;

        public static string 新儲位 = "";

        public W儲位變更_輸入說明()
        {
            InitializeComponent();
            Loaded += frm輸入位置_Loaded;
        }

        private void frm輸入位置_Loaded(object sender, RoutedEventArgs e)
        {
            Loading儲位名();
            //HookComboBoxFilter();
        }

        private void Loading儲位名()
        {
            try
            {
                DataTable dt儲位 = mysql.GetLocations();
                _dt儲位 = new DataView(dt儲位).ToTable(false, "位置");
                _dv儲位 = _dt儲位.DefaultView;

                cbo儲位編號.ItemsSource = _dv儲位;
                cbo儲位編號.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        //private void HookComboBoxFilter()
        //{
        //    _comboView = CollectionViewSource.GetDefaultView(cbo儲位編號.ItemsSource);

        //    cbo儲位編號.AddHandler(TextBox.TextChangedEvent,
        //        new TextChangedEventHandler((s, e) =>
        //        {
        //            if (_comboView == null) return;

        //            string keyword = cbo儲位編號.Text?.Trim() ?? string.Empty;

        //            _comboView.Filter = obj =>
        //            {
        //                if (string.IsNullOrWhiteSpace(keyword))
        //                    return true;

        //                if (obj is DataRowView row)
        //                {
        //                    string 位置 = row["位置"]?.ToString() ?? "";
        //                    return 位置.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        //                }

        //                return true;
        //            };

        //            _comboView.Refresh();
        //            cbo儲位編號.IsDropDownOpen = true;
        //        }));
        //}

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string selected位置 = "";

                if (cbo儲位編號.SelectedValue != null)
                    selected位置 = cbo儲位編號.SelectedValue.ToString();
                else if (!string.IsNullOrWhiteSpace(cbo儲位編號.Text))
                    selected位置 = cbo儲位編號.Text.Trim();

                if (string.IsNullOrWhiteSpace(selected位置))
                {
                    MessageBox.Show("新位置為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                新儲位 = selected位置;

                DataTable dtTmp = mysql.GetLocationInfo(新儲位);
                if (dtTmp.Rows.Count <= 0)
                {
                    MessageBox.Show($"此儲位不存在![{新儲位}]", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                dtTmp = mysql.GetMaterial("", "", "", "", "", "", 新儲位, "", true);

                // 先不支援疊物料
                if (dtTmp.Rows.Count > 0)
                {
                    MessageBox.Show($"此新位置[{新儲位}]已存在物料!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}