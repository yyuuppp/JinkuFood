using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
    /// Interaction logic for W入庫單新增物料.xaml
    /// </summary>
    public partial class W入庫單新增物料 : Window
    {

        private string 客戶編號 = "";
        private string 合約編號 = "";

        public W入庫單新增物料()
        {
            InitializeComponent();
            Loaded += frm倉儲作業_入庫單新增物料_Load;
            Closing += frm倉儲作業_入庫單新增物料_Closing;
        }

        public W入庫單新增物料(string 客戶編號, string 合約編號) : this()
        {
            this.客戶編號 = 客戶編號;
            this.合約編號 = 合約編號;
        }

        private DataTable dtMaterialInfo = null;
        private readonly SQLDB mysql = new SQLDB();

        public string 物料編號 = "";
        public int 入庫總數量 = -1;
        public int 入庫總板數 = -1;
        public string 備註 = "";

        private bool canceled = false;

        private void Loading物料編號()
        {
            dtMaterialInfo = mysql.GetContractGoods(
                HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                客戶編號,
                合約編號);

            DataTable tmp = dtMaterialInfo.DefaultView.ToTable(true, "物料編號", "物料品名");

            cbo物料編號.ItemsSource = tmp.DefaultView;
            cbo物料編號.SelectedIndex = -1;
            cbo物料編號.Text = "";
        }

        private void frm倉儲作業_入庫單新增物料_Load(object sender, RoutedEventArgs e)
        {
            Loading物料編號();
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                canceled = false;

                if (string.IsNullOrWhiteSpace(cbo物料編號.Text) || cbo物料編號.SelectedValue == null)
                {
                    MessageBox.Show("物料編號為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt總數量.Text))
                {
                    MessageBox.Show("總數量為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(txt總板數.Text))
                {
                    MessageBox.Show("總板數為空", "錯誤", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                物料編號 = cbo物料編號.SelectedValue.ToString();
                入庫總數量 = int.Parse(txt總數量.Text);
                入庫總板數 = int.Parse(txt總板數.Text);
                備註 = txt備註.Text;

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private bool IsNumber(string text)
        {
            bool res = true;
            try
            {
                if (!string.IsNullOrEmpty(text) && ((text.Length != 1) || (text != "-")))
                {
                    decimal d = decimal.Parse(text, CultureInfo.CurrentCulture);
                }
            }
            catch
            {
                res = false;
            }
            return res;
        }

        private void txt數量_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char ch in e.Text)
            {
                if (!char.IsDigit(ch))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void frm倉儲作業_入庫單新增物料_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }
    }
}