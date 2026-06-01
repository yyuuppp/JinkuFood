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

namespace VisualStudioDocking.UserControls.移位作業
{
    /// <summary>
    /// Interaction logic for U儲位變更歷史資料.xaml
    /// </summary>
    public partial class U儲位變更歷史資料 : UserControl
    {


        public U儲位變更歷史資料()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_儲位變更歷史資料_Loaded;
        }

        private void frm倉儲作業_儲位變更歷史資料_Loaded(object sender, RoutedEventArgs e)
        {
            // 原本 WinForms Load 只設定 AutoSizeColumnsMode
            // WPF DataGrid 先維持自動產生欄位，欄寬改在 AutoGeneratingColumn 處理
            gridResult.AutoGeneratingColumn += GridResult_AutoGeneratingColumn;
        }

        private void UpdateGridResult()
        {
            string 入庫編號 = txt入庫編號.Text?.Trim() ?? "";

            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                List<ChgLocListHistory> result;

                if (!string.IsNullOrEmpty(入庫編號))
                {
                    result = db.ChgLocListHistories
                               .Where(s => s.入庫編號.Equals(入庫編號))
                               .ToList();
                }
                else
                {
                    result = db.ChgLocListHistories.ToList();
                }

                gridResult.ItemsSource = result;
            }
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            UpdateGridResult();
        }

        private void GridResult_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "識別元" || e.PropertyName == "數量")
            {
                e.Cancel = true;
                return;
            }

            // 讓欄位平均撐滿
            //e.Column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
        }
    }
}