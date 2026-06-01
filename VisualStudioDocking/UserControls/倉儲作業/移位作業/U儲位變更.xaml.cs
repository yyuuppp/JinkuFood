using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Validation;
using System.Drawing.Drawing2D;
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

namespace VisualStudioDocking.UserControls.移位作業
{
    /// <summary>
    /// Interaction logic for U儲位變更.xaml
    /// </summary>
    public partial class U儲位變更 : UserControl
    {

        private readonly SQLDB mysql = new SQLDB();

        private DataTable _dt儲位;
        private DataView _dv儲位;
        private ICollectionView _comboView;

        public U儲位變更()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_儲位變更_Loaded;
        }

        private void frm倉儲作業_儲位變更_Loaded(object sender, RoutedEventArgs e)
        {
            Loading儲位名();
           //HookComboBoxFilter();
        }

        private void Loading儲位名()
        {
            try
            {
                var dt儲位 = mysql.GetLocations();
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

        //    //cbo儲位編號.AddHandler(TextBox.TextChangedEvent,
        //    //    new TextChangedEventHandler((s, e) =>
        //    //    {
        //    //        if (_comboView == null) return;

        //    //        string keyword = cbo儲位編號.Text?.Trim() ?? string.Empty;
        //    //        _comboView.Filter = obj =>
        //    //        {
        //    //            if (string.IsNullOrWhiteSpace(keyword))
        //    //                return true;

        //    //            if (obj is DataRowView row)
        //    //            {
        //    //                string 位置 = row["位置"]?.ToString() ?? "";
        //    //                return 位置.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        //    //            }

        //    //            return true;
        //    //        };

        //    //        _comboView.Refresh();
        //    //        cbo儲位編號.IsDropDownOpen = true;
        //    //    }));
        //}

         

        private DataRowView GetCurrentRow()
        {
            return gridResult.SelectedItem as DataRowView;
        }

        private bool Check資料即時()
        {
            var currentRow = GetCurrentRow();
            if (currentRow == null)
            {
                MessageBox.Show("尚未選擇物料!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            string 入庫編號 = currentRow["入庫編號"]?.ToString();
            string 原位置 = currentRow["位置"]?.ToString();
            int 數量 = int.Parse(currentRow["數量"]?.ToString() ?? "0");

            DataTable dtTmp = mysql.GetMaterial("", "", "", "", "", 入庫編號, 原位置, "", true);
            if (dtTmp.Rows.Count <= 0)
            {
                MessageBox.Show("此入庫編號資料已過時!請更新搜尋!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (int.Parse(dtTmp.Rows[0]["數量"].ToString()) != 數量)
            {
                MessageBox.Show("此入庫編號資料已過時!請更新搜尋!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
            string 已創建 = HelpFul_Enum.GetDescript(MATERIALS_TRANSFER_STATUS.CREATED);

            if (db.MaterialsTransferDetailsViews
                  .Where(s => s.入庫編號.Equals(入庫編號) && s.狀態.Equals(已創建))
                  .Any())
            {
                MessageBox.Show("此入庫編號已經設定庫存移轉,不可挪位!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            string 儲位編號 = "";

            if (cbo儲位編號.SelectedValue != null)
                儲位編號 = cbo儲位編號.SelectedValue.ToString();
            else if (!string.IsNullOrWhiteSpace(cbo儲位編號.Text))
                儲位編號 = cbo儲位編號.Text.Trim();

            UpdateGridResult(儲位編號);
        }

        private void UpdateGridResult(string 儲位編號)
        {
            try
            {
                DataTable dtTmp = mysql.GetMaterial("", "", "", "", "", "", 儲位編號);

                // 隱藏欄位
                string[] hiddenColumns = new[]
                {
                    "總重", "成分", "商品周轉率", "收貨日期", "有效期限", "保存天數"
                };

                foreach (var col in hiddenColumns)
                {
                    if (dtTmp.Columns.Contains(col))
                    {
                        dtTmp.Columns[col].ColumnMapping = MappingType.Hidden;
                    }
                }

                gridResult.ItemsSource = dtTmp.DefaultView;

                // 若你想對入庫日期格式化，建議改成手動建立欄位；
                // 目前 AutoGenerateColumns=true 時，先維持原資料呈現。
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn更改儲位_Click(object sender, RoutedEventArgs e)
        {
            if (!btn變更儲位.IsEnabled) return;
            btn變更儲位.IsEnabled = false;

            try
            {
                
                var currentRow = GetCurrentRow();
                if (currentRow == null)
                {
                    MessageBox.Show("尚未選擇物料!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; 
                }

                string 客戶編號 = currentRow["客戶編號"]?.ToString();
                string 物料編號 = currentRow["物料編號"]?.ToString();
                string 物料品名 = currentRow["物料品名"]?.ToString();
                string 入庫編號 = currentRow["入庫編號"]?.ToString();
                string 合約編號 = currentRow["合約編號"]?.ToString();
                string 合約明細名稱 = currentRow["合約明細名稱"]?.ToString();
                string 紀錄時間 = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string 原位置 = currentRow["位置"]?.ToString();
                double 數量 = double.Parse(currentRow["數量"]?.ToString() ?? "0");

                if (!Check資料即時())
                    return; 

                W儲位變更_輸入說明 f = new W儲位變更_輸入說明();
                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    string 新位置 = W儲位變更_輸入說明.新儲位;

                    DataTable dtTmp = mysql.GetLocationInfo(新位置);
                    if (dtTmp.Rows.Count <= 0)
                    {
                        MessageBox.Show($"此新位置[{新位置}]不存在!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return; 
                    }

                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
                    DateTime 日期 = DateTime.Now;

                    if (db.Materials.Where(s => s.入庫編號.Equals(入庫編號) && s.位置.Equals(原位置)).Any() == false)
                    {
                        MessageBox.Show("入庫編號[" + 入庫編號 + "]不存在於[" + 原位置 + "]!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    
                      
                    

                    ChgLocListHistory history = new ChgLocListHistory()
                    {
                        識別元 = Guid.NewGuid().ToString(), 
                        作業別 = HelpFul_Enum.GetDescript(RCMD.CHG_LOC),
                        單號 = mysql.Get單號序號(單號種類.CHG_LOC),
                        備註1 = "",
                        備註2 = "",
                        備註3 = "",
                        入庫日期 = null,
                        入庫編號 = 入庫編號,
                        執行人員 = MyLogin.LoginUserName,
                        執行日期 = 日期,
                        客戶名稱 = "",
                        物料編號 = 物料編號,
                        物料品名 = 物料品名,
                        客戶編號 = "",
                        數量 = 數量,
                        派送日期 = 日期,
                        派送人員 = MyLogin.LoginUserName,

                        變更前位置 = 原位置,
                        變更後位置 = 新位置,
                        說明 = "",
                        狀態 = HelpFul_Enum.GetDescript(ORDER_STATUS.CLOSED),
                    };

                    db.ChgLocListHistories.Add(history);
                    Material material = db.Materials.Where(s => s.入庫編號.Equals(入庫編號) && s.位置.Equals(原位置)).FirstOrDefault();
                    material.位置 = 新位置;

                    db.SaveChangesAsync(); 

                    MessageBox.Show("變更成功!", "通知", MessageBoxButton.OK, MessageBoxImage.Information);
                    UpdateGridResult(新位置);
                }           
            }
            catch (DbEntityValidationException ex)
            {
                var sb = new StringBuilder();

                foreach (var eve in ex.EntityValidationErrors)
                {
                    sb.AppendLine($"Entity: {eve.Entry.Entity.GetType().Name}, State: {eve.Entry.State}");

                    foreach (var ve in eve.ValidationErrors)
                    {
                        sb.AppendLine($"欄位: {ve.PropertyName}, 錯誤: {ve.ErrorMessage}");
                    }
                }

                MessageBox.Show(sb.ToString());
            }
            catch (Exception ex)
            {
                 
                LogWriter.ShowErrMsg(ex);
            }
            finally
            {               
                btn變更儲位.IsEnabled = true;
            }
        }
    }
}