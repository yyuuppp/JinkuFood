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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W雜項單合約建立_細項.xaml
    /// </summary>
    public partial class W雜項單合約建立_細項 : Window
    {
         
        SQLDB mysql = new SQLDB();
        string 已完成雜項 = "";
        int mode = 0;

        string 欲修正之雜項編號 = "";
        string 欲修正之金額 = "";

        public string 雜項編號 = "";
        public string 雜項名稱 = "";
        public decimal 單價 = 0;

        bool cancel = false;

        public W雜項單合約建立_細項(int mode = 0, string 已完成雜項 = "")
        {
            this.mode = mode;
            this.已完成雜項 = 已完成雜項;

            if (mode == 1)
            {
                string[] splits = 已完成雜項.Split(',');
                欲修正之雜項編號 = splits[0];
                欲修正之金額 = splits.Length > 1 ? splits[1] : "";
            }

            InitializeComponent();
        }

        public W雜項單合約建立_細項()
        {
            InitializeComponent();
        }

        public void Loading雜項編號()
        {
            DataTable dbMiscellaneousItemName = mysql.GetMiscellaneousItemName();

            string condition = "";
            if (mode == 0)
            {
                condition = "雜項編號 NOT like ''";

                if (!string.IsNullOrEmpty(已完成雜項))
                {
                    string[] splits = 已完成雜項.Split(',');

                    for (int i = 0; i < splits.Length; i++)
                    {
                        if (!string.IsNullOrEmpty(splits[i]))
                        {
                            condition += " AND 雜項編號 NOT like '" + splits[i].Replace("'", "''") + "'";
                        }
                    }
                }
            }
            else
            {
                condition = "";
            }

            dbMiscellaneousItemName.DefaultView.RowFilter = condition;

            if (!dbMiscellaneousItemName.Columns.Contains("Combined"))
            {
                dbMiscellaneousItemName.Columns.Add("Combined", typeof(string), "雜項編號 + '-' + 雜項名稱");
            }

            cbo雜項編號.ItemsSource = dbMiscellaneousItemName.DefaultView.ToTable().DefaultView;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Loading雜項編號();

                if (mode == 1)
                {
                    cbo雜項編號.SelectedValue = 欲修正之雜項編號;
                    cbo雜項編號.IsEnabled = false;
                    txt單價.Text = 欲修正之金額;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btm確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbo雜項編號.SelectedValue == null)
                {
                    MessageBox.Show("尚未選擇雜項編號", "錯誤",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    cancel = true;
                    return;
                }

                雜項編號 = cbo雜項編號.SelectedValue.ToString();

                var row = cbo雜項編號.SelectedItem as DataRowView;
                if (row != null)
                {
                    雜項名稱 = row["雜項名稱"]?.ToString() ?? "";
                }
                else
                {
                    雜項名稱 = cbo雜項編號.Text.Replace(雜項編號 + "-", "");
                }

                cancel = false;

                if (decimal.TryParse(txt單價.Text, out 單價) == false)
                {
                    MessageBox.Show("單價非數字", "錯誤",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    cancel = true;
                    return;
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            cancel = false;
            DialogResult = false;
            Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = cancel;
        }

        private void txt單價_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string text = ((TextBox)sender).Text + e.Text;
            e.Handled = !IsNumber(text);
        }

        private void txt單價_TextChanged(object sender, TextChangedEventArgs e)
        {
            // 保留事件位置，若你之後要加即時驗證可放這裡
        }

        public static bool IsNumber(string text)
        {
            bool res = true;
            try
            {
                if (!string.IsNullOrEmpty(text) && ((text.Length != 1) || (text != "-")))
                {
                    Decimal d = decimal.Parse(text, CultureInfo.CurrentCulture);
                }
            }
            catch
            {
                res = false;
            }
            return res;
        }
    }
}