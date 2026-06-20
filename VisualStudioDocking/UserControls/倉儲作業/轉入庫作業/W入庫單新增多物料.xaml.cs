using System;
using System.Collections.Generic;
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

namespace VisualStudioDocking.UserControls.轉入庫作業
{
    /// <summary>
    /// Interaction logic for W入庫單新增多物料.xaml
    /// </summary>
    public partial class W入庫單新增多物料 : Window
    {


        private string 單號 = "";
        private string 客戶編號 = "";
        private string 合約編號 = "";
        private readonly SQLDB mysql = new SQLDB();
        private bool canceled = false;
        private DataTable _table;

        public W入庫單新增多物料()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_入庫單新增多物料_Load;
            Closing += W倉儲作業_入庫單新增多物料_Closing;
        }

        public W入庫單新增多物料(string 單號, string 客戶編號, string 合約編號) : this()
        {
            this.單號 = 單號;
            this.客戶編號 = 客戶編號;
            this.合約編號 = 合約編號;
        }

        private void SetupGrid()
        {
            _table = new DataTable();

            _table.Columns.Add("序號", typeof(int));
            _table.Columns.Add(MaterialType.MaterialId);
            _table.Columns.Add(MaterialType.Name);
            _table.Columns.Add("總數量", typeof(int));
            _table.Columns.Add("總板數", typeof(int));
            _table.Columns.Add("備註");

            grid貨品.ItemsSource = _table.DefaultView;
        }

        private void frm倉儲作業_入庫單新增多物料_Load(object sender, RoutedEventArgs e)
        {
            SetupGrid();
        }

        private void btn加入物料_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(客戶編號))
                {
                    MessageBox.Show("客戶編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(合約編號))
                {
                    MessageBox.Show("合約編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var f = new W入庫單新增物料(客戶編號, 合約編號);
                bool? dr = f.ShowDialog();

                if (dr == true)
                {
                    TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());

                    bool existed = db.MaterialInfoes.Any(s => s.物料編號.Equals(f.物料編號) && s.客戶編號.Equals(客戶編號));
                    if (!existed)
                    {
                        MessageBox.Show("物料編號已不存在於物料建構![" + f.物料編號 + "]", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string 物料編號 = f.物料編號;
                    string 物料品名 = db.MaterialInfoes
                        .Where(s => s.物料編號.Equals(f.物料編號) && s.客戶編號.Equals(客戶編號))
                        .Select(s => s.物料品名)
                        .FirstOrDefault();

                    int 總數量 = f.入庫總數量;
                    int 總板數 = f.入庫總板數;
                    string 備註 = f.備註;

                    _table.Rows.Add(_table.Rows.Count + 1, 物料編號, 物料品名, 總數量, 總板數, 備註);
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn刪除物料_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (grid貨品.SelectedItem == null)
                {
                    MessageBox.Show("尚未選擇欲刪除的物料!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                DataRowView row = grid貨品.SelectedItem as DataRowView;
                if (row == null) return;

                row.Row.Delete();
                _table.AcceptChanges();

                for (int i = 0; i < _table.Rows.Count; i++)
                {
                    _table.Rows[i]["序號"] = i + 1;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn確定_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;

            if (string.IsNullOrWhiteSpace(單號))
            {
                MessageBox.Show("入庫單編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(客戶編號))
            {
                MessageBox.Show("客戶編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(合約編號))
            {
                MessageBox.Show("合約編號為空!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (_table == null || _table.Rows.Count <= 0)
            {
                MessageBox.Show("尚未加入物料!", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                canceled = true;
                return;
            }

            if (!btn確定.IsEnabled)
                return;

            btn確定.IsEnabled = false;

            try
            {
                mysql.GetLocationTableLockKey();
                mysql.Initialize();
                mysql.SetTransType(SQLDB.TransactionType.Enabled);
                mysql.BeginTransaction();

                try
                {
                    DataTable dtTmp = mysql.GetStockInListMaterial(單號);

                    int max = 0;
                    if (dtTmp != null && dtTmp.Rows.Count > 0)
                    {
                        max = Convert.ToInt32(dtTmp.AsEnumerable().Max(row => row["序號"]));
                    }

                    for (int i = 0; i < _table.Rows.Count; i++)
                    {
                        string 物料編號 = _table.Rows[i]["物料編號"].ToString();
                        string 物料品名 = _table.Rows[i]["物料品名"].ToString();
                        int 總數量 = Convert.ToInt32(_table.Rows[i]["總數量"]);
                        int 總板數 = Convert.ToInt32(_table.Rows[i]["總板數"]);
                        string 備註 = _table.Rows[i]["備註"]?.ToString() ?? "";

                        mysql.InsertStockInListMaterial(
                            單號,
                            (i + max + 1).ToString(),
                            物料編號,
                            物料品名,
                            總數量,
                            總板數,
                            備註);
                    }

                    mysql.CommitTransaction();
                    btn確定.IsEnabled = true;

                    DialogResult = true;
                    Close();
                }
                catch (Exception ex)
                {
                    mysql.RollbackTransaction();
                    LogWriter.ShowErrMsg(ex);
                    canceled = true;
                }
                finally
                {
                    mysql.SetTransType(SQLDB.TransactionType.Disabled);
                    mysql.Finalize();
                    mysql.ReleaseLocationTableLockKey();
                    btn確定.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
                canceled = true;
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }

        private void W倉儲作業_入庫單新增多物料_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }
    }
}