using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for U日出入明細.xaml
    /// </summary>
    public partial class U日出入明細 : UserControl
    {
        
        SQLDB mysql = new SQLDB();
        private DataTable dt出入庫統計 = null;
        private DataTable dt客戶名 = null;

        public U日出入明細()
        {
            InitializeComponent();
            Loaded += frm日出入明細_Load;
        }

        private void frm日出入明細_Load(object sender, RoutedEventArgs e)
        {
            dtpicker記帳日起.SelectedDate = DateTime.Today.AddDays(-30);
            dtpicker記帳日迄.SelectedDate = DateTime.Today;

            btn產生日出入明細_日期排列.Visibility = Visibility.Collapsed;

            if (Assembly.GetExecutingAssembly().GetName().Name.Equals("Taijinn"))
            {                
                MyStaticValues.login_公司別 = 登入公司別.Taijinn;
                btn產生日出入明細_日期排列.Visibility = Visibility.Visible;
            }

            Loading客戶名();
            Loading物料編號();
        }

        private void Loading客戶名()
        {
            dt客戶名 = mysql.GetCustomerInfo();

            cbo客戶編號.ItemsSource = null;
            cbo客戶編號.DisplayMemberPath = "客戶編號";
            cbo客戶編號.SelectedValuePath = "客戶編號";
            cbo客戶編號.ItemsSource = dt客戶名.DefaultView.ToTable(true, "客戶編號", "客戶名").DefaultView;
            cbo客戶編號.SelectedIndex = -1;
            //cbo客戶編號.Text = "";

            CollectionView view = (CollectionView)CollectionViewSource.GetDefaultView(cbo客戶編號.ItemsSource);
            if (view != null)
            {
                //view.Filter = CustomerFilter;
            }
        }

        private bool CustomerFilter(object item)
        {
            if (string.IsNullOrWhiteSpace(cbo客戶編號.Text))
                return true;

            if (item is DataRowView row)
            {
                string 客戶編號 = row["客戶編號"]?.ToString() ?? "";
                string 客戶名 = row["客戶名"]?.ToString() ?? "";
                return 客戶編號.IndexOf(cbo客戶編號.Text, StringComparison.OrdinalIgnoreCase) >= 0
                    || 客戶名.IndexOf(cbo客戶編號.Text, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return true;
        }

        private void Loading物料編號()
        {
            string 客戶編號 = "";
            if (cbo客戶編號.SelectedValue != null)
                客戶編號 = cbo客戶編號.SelectedValue.ToString();

            DataTable dtMaterialInfo = mysql.GetContractGoods(
                HelpFul_Enum.GetDescript(CONTRACT_STATUS.CREATED),
                客戶編號);

            DataTable tmp = dtMaterialInfo.DefaultView.ToTable(true, "物料編號", "物料品名");

            cbo物料編號.ItemsSource = null;
            cbo物料編號.DisplayMemberPath = "物料編號";
            cbo物料編號.SelectedValuePath = "物料編號";
            cbo物料編號.ItemsSource = tmp.DefaultView;
            cbo物料編號.SelectedIndex = -1;
            cbo物料編號.Text = "";

            CollectionView view = (CollectionView)CollectionViewSource.GetDefaultView(cbo物料編號.ItemsSource);
            if (view != null)
            {
                //view.Filter = MaterialFilter;
            }
        }

        private bool MaterialFilter(object item)
        {
            if (string.IsNullOrWhiteSpace(cbo物料編號.Text))
                return true;

            if (item is DataRowView row)
            {
                string 物料編號 = row["物料編號"]?.ToString() ?? "";
                string 物料品名 = row["物料品名"]?.ToString() ?? "";
                return 物料編號.IndexOf(cbo物料編號.Text, StringComparison.OrdinalIgnoreCase) >= 0
                    || 物料品名.IndexOf(cbo物料編號.Text, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            return true;
        }

        private void cbo客戶編號_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Loading物料編號();
        }

        private void btn搜尋_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入客戶編號!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue?.ToString() ?? "";
                string 物料編號 = cbo物料編號.SelectedValue?.ToString() ?? "";

                if (!dtpicker記帳日起.SelectedDate.HasValue || !dtpicker記帳日迄.SelectedDate.HasValue)
                {
                    MessageBox.Show("請選擇記帳日期區間!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime 記帳日起 = new DateTime(
                    dtpicker記帳日起.SelectedDate.Value.Year,
                    dtpicker記帳日起.SelectedDate.Value.Month,
                    dtpicker記帳日起.SelectedDate.Value.Day,
                    0, 0, 0);

                DateTime 記帳日迄 = new DateTime(
                    dtpicker記帳日迄.SelectedDate.Value.Year,
                    dtpicker記帳日迄.SelectedDate.Value.Month,
                    dtpicker記帳日迄.SelectedDate.Value.Day,
                    23, 59, 59);

                dt出入庫統計 = mysql.GetStorageStatisticsGroupBy物料(
                    客戶編號, "", "", 物料編號, 記帳日起, 記帳日迄);

                grid出入庫統計.ItemsSource = null;
                grid出入庫統計.ItemsSource = dt出入庫統計.DefaultView;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private static void LoadingHeaders(Worksheet sheet, string 客戶編號, string 記帳日起訖, SQLDB mysql)
        {
            DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);

            if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA)
            {
                sheet.Range["H1"].Text = "昌祝實業有限公司 A倉";
                sheet.Range["H2"].Text = "TEL:04-8893666   FAX:04-8890700";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuB)
            {
                sheet.Range["H1"].Text = "昌祝實業有限公司 B倉";
                sheet.Range["H2"].Text = "TEL:04-8893666   FAX:04-8890600";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
            {
                sheet.Range["H1"].Text = "昌祝實業有限公司 C倉";
                sheet.Range["H2"].Text = "TEL:04-8893666   FAX:04-8890500";
            }
            else if (MyStaticValues.login_公司別 == 登入公司別.GinXian)
            {
                sheet.Range["H1"].Text = "盈榮冷凍實業有限公司";
                sheet.Range["H2"].Text = "TEL:(05)3702-906 ";
            }

            sheet.Range["C5"].Text = dt客戶資料.Rows[0]["客戶名"].ToString();
            sheet.Range["L5"].Text = 記帳日起訖;
            sheet.Range["C6"].Text = dt客戶資料.Rows[0]["電話"].ToString();
            sheet.Range["L6"].Text = dt客戶資料.Rows[0]["傳真"].ToString();
            sheet.Range["C7"].Text = DateTime.Now.ToString("yyyy/MM/dd");
            sheet.Range["L7"].Text = dt客戶資料.Rows[0]["統一編號"].ToString();
        }

        public static void 產生日出入明細(string 客戶編號, DataTable dt出入庫統計,
            SQLDB mysql, string 記帳日起迄, int 依日期排列)
        {
            try
            {
                string pth日出入明細範本 = mysql.GetEnvFolderPath() + SQLDB.日出入明細範本名稱;
                if (依日期排列 == 1)
                    pth日出入明細範本 = mysql.GetEnvFolderPath() + SQLDB.日出入明細範本名稱_依日期排列;

                Workbook workbook = new Workbook();
                workbook.LoadFromFile(pth日出入明細範本);
                Worksheet sheet = workbook.Worksheets[0];

                LoadingHeaders(sheet, 客戶編號, 記帳日起迄, mysql);

                int excelRow = 11;
                int 總入庫數量 = 0;
                int 總入庫板數 = 0;
                int 總出庫數量 = 0;
                int 總出庫板數 = 0;
                int 總結存量 = 0;
                int 總結存板數 = 0;

                int lastColumn = sheet.LastColumn;
                int firstColumn = sheet.FirstColumn;

                for (int i = 0; i < dt出入庫統計.Rows.Count; i++)
                {
                    int 入庫貨品數量 = int.Parse(dt出入庫統計.Rows[i]["入庫貨品數量"].ToString());
                    int 入庫板數 = int.Parse(dt出入庫統計.Rows[i]["入庫板數"].ToString());
                    int 出庫貨品數量 = int.Parse(dt出入庫統計.Rows[i]["出庫貨品數量"].ToString());
                    int 出庫板數 = int.Parse(dt出入庫統計.Rows[i]["出庫板數"].ToString());
                    int 本日結存數量 = int.Parse(dt出入庫統計.Rows[i]["本日結存數量"].ToString());
                    int 本日結存板量 = int.Parse(dt出入庫統計.Rows[i]["本日結存板量"].ToString());

                    if (入庫貨品數量 == 0 && 入庫板數 == 0 &&
                        出庫貨品數量 == 0 && 出庫板數 == 0 &&
                        本日結存數量 == 0 && 本日結存板量 == 0)
                        continue;

                    if (Assembly.GetExecutingAssembly().GetName().Name.Equals("JAHer"))
                    {
                        if (入庫貨品數量 == 0 && 入庫板數 == 0 &&
                            出庫貨品數量 == 0 && 出庫板數 == 0)
                            continue;
                    }

                    sheet.InsertRow(excelRow + 1, 1);

                    CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                    CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                    sheet.Copy(originDataRang, targetDataRang, true);
                    targetDataRang.Clear(ExcelClearOptions.ClearContent);

                    if (依日期排列 == 0)
                    {
                        sheet.Range["D" + excelRow].Text = DateTime.Parse(dt出入庫統計.Rows[i]["記帳日"].ToString()).ToString("yyyy/MM/dd");
                        sheet.Range["A" + excelRow].Text = dt出入庫統計.Rows[i]["物料編號"].ToString();
                        sheet.Range["B" + excelRow].Text = dt出入庫統計.Rows[i]["物料名稱"].ToString();
                    }
                    else
                    {
                        sheet.Range["A" + excelRow].Text = DateTime.Parse(dt出入庫統計.Rows[i]["記帳日"].ToString()).ToString("yyyy/MM/dd");
                        sheet.Range["B" + excelRow].Text = dt出入庫統計.Rows[i]["物料編號"].ToString();
                        sheet.Range["D" + excelRow].Text = dt出入庫統計.Rows[i]["物料名稱"].ToString();
                    }

                    sheet.Range["G" + excelRow].NumberValue = double.Parse(dt出入庫統計.Rows[i]["入庫貨品數量"].ToString());
                    sheet.Range["H" + excelRow].NumberValue = double.Parse(dt出入庫統計.Rows[i]["入庫板數"].ToString());
                    sheet.Range["K" + excelRow].NumberValue = double.Parse(dt出入庫統計.Rows[i]["出庫貨品數量"].ToString());
                    sheet.Range["L" + excelRow].NumberValue = double.Parse(dt出入庫統計.Rows[i]["出庫板數"].ToString());
                    sheet.Range["N" + excelRow].NumberValue = double.Parse(dt出入庫統計.Rows[i]["本日結存數量"].ToString());
                    sheet.Range["O" + excelRow].NumberValue = double.Parse(dt出入庫統計.Rows[i]["本日結存板量"].ToString());

                    總入庫數量 += (int)double.Parse(dt出入庫統計.Rows[i]["入庫貨品數量"].ToString());
                    總入庫板數 += (int)double.Parse(dt出入庫統計.Rows[i]["入庫板數"].ToString());
                    總出庫數量 += (int)double.Parse(dt出入庫統計.Rows[i]["出庫貨品數量"].ToString());
                    總出庫板數 += (int)double.Parse(dt出入庫統計.Rows[i]["出庫板數"].ToString());
                    總結存量 += (int)double.Parse(dt出入庫統計.Rows[i]["本日結存數量"].ToString());
                    總結存板數 += (int)double.Parse(dt出入庫統計.Rows[i]["本日結存板量"].ToString());

                    excelRow += 1;
                }

                excelRow += 1;
                sheet.Range["G" + excelRow].NumberValue = 總入庫數量;
                sheet.Range["H" + excelRow].NumberValue = 總入庫板數;
                sheet.Range["K" + excelRow].NumberValue = 總出庫數量;
                sheet.Range["L" + excelRow].NumberValue = 總出庫板數;

                string saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-日出入明細.xlsx";
                workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                Process.Start(new ProcessStartInfo(saveFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn產生日出入明細_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入客戶名!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (dt出入庫統計 == null)
                {
                    MessageBox.Show("尚未執行搜尋!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
                string 記帳日起訖 = dtpicker記帳日起.SelectedDate?.ToString("yyyy/MM/dd") + "~" +
                                 dtpicker記帳日迄.SelectedDate?.ToString("yyyy/MM/dd");

                產生日出入明細(客戶編號, dt出入庫統計, mysql, 記帳日起訖, 0);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn產生入庫明細_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入客戶名!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
                string 物料編號 = cbo物料編號.SelectedValue == null ? "" : cbo物料編號.SelectedValue.ToString();
                string pth入庫明細範本 = mysql.GetEnvFolderPath() + SQLDB.入庫明細範本名稱;

                Workbook workbook = new Workbook();
                workbook.LoadFromFile(pth入庫明細範本);
                Worksheet sheet = workbook.Worksheets[0];

                if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA)
                    sheet.Range["A1"].Text = "昌祝實業有限公司 A倉  《日入出明細》";
                else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuB)
                    sheet.Range["A1"].Text = "昌祝實業有限公司 B倉  《日入出明細》";
                else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
                    sheet.Range["A1"].Text = "昌祝實業有限公司 C倉  《日入出明細》";
                else if (MyStaticValues.login_公司別 == 登入公司別.GinXian)
                    sheet.Range["A1"].Text = "盈榮冷凍實業有限公司  《日入出明細》";

                DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);

                sheet.Range["B4"].Text = dt客戶資料.Rows[0]["客戶名"].ToString();
                sheet.Range["B5"].Text = dtpicker記帳日起.SelectedDate?.ToString("yyyy/MM/dd") + "~" +
                                       dtpicker記帳日迄.SelectedDate?.ToString("yyyy/MM/dd");

                DateTime 記帳日起 = new DateTime(
                    dtpicker記帳日起.SelectedDate.Value.Year,
                    dtpicker記帳日起.SelectedDate.Value.Month,
                    dtpicker記帳日起.SelectedDate.Value.Day,
                    0, 0, 0);

                DateTime 記帳日迄 = new DateTime(
                    dtpicker記帳日迄.SelectedDate.Value.Year,
                    dtpicker記帳日迄.SelectedDate.Value.Month,
                    dtpicker記帳日迄.SelectedDate.Value.Day,
                    23, 59, 59);

                DataTable dtTmp = mysql.GetStockInListPalletHistory日出入明細(
                    "",
                    HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED),
                    客戶編號,
                    記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                    記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"),
                    "",
                    "",
                    物料編號);

                DataView dv = dtTmp.DefaultView;
                dtTmp.DefaultView.Sort = "入庫日期 asc";
                DataTable dt入庫明細 = dv.ToTable();

                int excelRow = 8;

                for (int i = 0; i < dt入庫明細.Rows.Count; i++)
                {
                    int lastColumn = sheet.LastColumn;
                    int firstColumn = sheet.FirstColumn;
                    sheet.InsertRow(excelRow + 1, 1);

                    CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                    CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                    sheet.Copy(originDataRang, targetDataRang, true);
                    targetDataRang.Clear(ExcelClearOptions.ClearContent);

                    sheet.Range["A" + excelRow].Text = DateTime.Parse(dt入庫明細.Rows[i]["入庫日期"].ToString()).ToString("yyyy/MM/dd");
                    sheet.Range["B" + excelRow].Text = dt客戶資料.Rows[0]["客戶名"].ToString();
                    sheet.Range["C" + excelRow].Text = dt入庫明細.Rows[i]["單號"].ToString();
                    sheet.Range["D" + excelRow].Text = dt入庫明細.Rows[i]["物料編號"].ToString();
                    sheet.Range["E" + excelRow].Text = dt入庫明細.Rows[i]["物料品名"].ToString();
                    sheet.Range["F" + excelRow].NumberValue = double.Parse(dt入庫明細.Rows[i]["數量"].ToString());

                    sheet.Range["A" + excelRow + ":F" + excelRow].Style.Font.Size = 12;
                    excelRow += 1;
                }

                sheet.Range[excelRow, 1, excelRow, 15].Clear(ExcelClearOptions.ClearAll);

                string saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-入庫明細.xlsx";
                workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                Process.Start(new ProcessStartInfo(saveFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn產生出庫明細_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入客戶名!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
                string 物料編號 = cbo物料編號.SelectedValue == null ? "" : cbo物料編號.SelectedValue.ToString();
                string pth出庫明細範本 = mysql.GetEnvFolderPath() + SQLDB.出庫明細範本名稱;

                Workbook workbook = new Workbook();
                workbook.LoadFromFile(pth出庫明細範本);
                Worksheet sheet = workbook.Worksheets[0];

                if (MyStaticValues.login_公司別 == 登入公司別.TsunChuA)
                    sheet.Range["A1"].Text = "昌祝實業有限公司 A倉 《日入出明細》";
                else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuB)
                    sheet.Range["A1"].Text = "昌祝實業有限公司 B倉 《日入出明細》";
                else if (MyStaticValues.login_公司別 == 登入公司別.TsunChuC)
                    sheet.Range["A1"].Text = "昌祝實業有限公司 C倉 《日入出明細》";
                else if (MyStaticValues.login_公司別 == 登入公司別.GinXian)
                    sheet.Range["A1"].Text = "盈榮冷凍實業有限公司 《日入出明細》";

                DataTable dt客戶資料 = mysql.GetCustomerInfo(客戶編號);

                sheet.Range["B4"].Text = dt客戶資料.Rows[0]["客戶名"].ToString();
                sheet.Range["B5"].Text = dtpicker記帳日起.SelectedDate?.ToString("yyyy/MM/dd") + "~" +
                                       dtpicker記帳日迄.SelectedDate?.ToString("yyyy/MM/dd");

                DateTime 記帳日起 = new DateTime(
                    dtpicker記帳日起.SelectedDate.Value.Year,
                    dtpicker記帳日起.SelectedDate.Value.Month,
                    dtpicker記帳日起.SelectedDate.Value.Day,
                    0, 0, 0);

                DateTime 記帳日迄 = new DateTime(
                    dtpicker記帳日迄.SelectedDate.Value.Year,
                    dtpicker記帳日迄.SelectedDate.Value.Month,
                    dtpicker記帳日迄.SelectedDate.Value.Day,
                    23, 59, 59);

                DataTable dtTmp = mysql.GetStockOutListPalletHistory日出入明細(
                    "",
                    客戶編號,
                    HelpFul_Enum.GetDescript(STOCK_STATUS.FINISHED),
                    記帳日起.ToString("yyyy-MM-dd HH:mm:ss"),
                    記帳日迄.ToString("yyyy-MM-dd HH:mm:ss"),
                    "",
                    物料編號);

                DataView dv = dtTmp.DefaultView;
                dtTmp.DefaultView.Sort = "出庫日期 asc";
                DataTable dt出庫明細 = dv.ToTable();

                int excelRow = 8;
                int 總出庫數量 = 0;

                for (int i = 0; i < dt出庫明細.Rows.Count; i++)
                {
                    int lastColumn = sheet.LastColumn;
                    int firstColumn = sheet.FirstColumn;
                    sheet.InsertRow(excelRow + 1, 1);

                    CellRange originDataRang = sheet.Range[excelRow, firstColumn, excelRow, lastColumn];
                    CellRange targetDataRang = sheet.Range[excelRow + 1, firstColumn, excelRow + 1, lastColumn];
                    sheet.Copy(originDataRang, targetDataRang, true);
                    targetDataRang.Clear(ExcelClearOptions.ClearContent);

                    sheet.Range["A" + excelRow].Text = DateTime.Parse(dt出庫明細.Rows[i]["出庫日期"].ToString()).ToString("yyyy/MM/dd");
                    sheet.Range["B" + excelRow].Text = dt客戶資料.Rows[0]["客戶名"].ToString();
                    sheet.Range["C" + excelRow].Text = dt出庫明細.Rows[i]["單號"].ToString();
                    sheet.Range["D" + excelRow].Text = dt出庫明細.Rows[i]["物料編號"].ToString();
                    sheet.Range["E" + excelRow].Text = dt出庫明細.Rows[i]["物料品名"].ToString();
                    sheet.Range["F" + excelRow].NumberValue = double.Parse(dt出庫明細.Rows[i]["數量"].ToString());

                    sheet.Range["A" + excelRow + ":F" + excelRow].Style.Font.Size = 12;

                    總出庫數量 += (int)double.Parse(dt出庫明細.Rows[i]["數量"].ToString());
                    excelRow += 1;
                }

                sheet.Range[excelRow, 1, excelRow, 15].Clear(ExcelClearOptions.ClearAll);

                string saveFile = mysql.GetEnvFolderPath() + DateTime.Now.ToString("yyyyMMddHHmmss") + "-出庫明細.xlsx";
                workbook.SaveToFile(saveFile, ExcelVersion.Version2016);
                Process.Start(new ProcessStartInfo(saveFile) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn產生日出入明細_日期排列_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo客戶編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未輸入客戶名!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (dt出入庫統計 == null)
                {
                    MessageBox.Show("尚未執行搜尋!", "警告!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string 客戶編號 = cbo客戶編號.SelectedValue.ToString();
                string 記帳日起訖 = dtpicker記帳日起.SelectedDate?.ToString("yyyy/MM/dd") + "~" +
                                 dtpicker記帳日迄.SelectedDate?.ToString("yyyy/MM/dd");

                dt出入庫統計.DefaultView.Sort = "記帳日 asc";
                DataTable dtTmp = dt出入庫統計.DefaultView.ToTable(true);

                產生日出入明細(客戶編號, dtTmp, mysql, 記帳日起訖, 1);
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void grid出入庫統計_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            e.Column.MinWidth = 100;
        }
    }
}
