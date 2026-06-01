using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace VisualStudioDocking.UserControls.修改作業
{
    /// <summary>
    /// Interaction logic for Win輸入數量.xaml
    /// </summary>
    public partial class Win輸入數量 : Window
    {

        public static int 愈更新數量 = 0;

        private int 庫存數量 = -1;
        private int 原始數量 = -1;
        private bool canceled = false;

        public Win輸入數量(int 庫存數量, int 原始數量)
        {
            this.庫存數量 = 庫存數量;
            this.原始數量 = 原始數量;
            InitializeComponent();
        }

        public Win輸入數量()
        {
            InitializeComponent();
        }

        private void btn確認_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                canceled = false;

                if (string.IsNullOrWhiteSpace(txt輸入數量.Text))
                {
                    MessageBox.Show("數量格式錯誤!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (!int.TryParse(txt輸入數量.Text.Trim(), out 愈更新數量))
                {
                    MessageBox.Show("數量格式錯誤!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if (愈更新數量 <= 0)
                {
                    MessageBox.Show("數量格式錯誤,需為正整數!", "警告", MessageBoxButton.OK, MessageBoxImage.Warning);
                    canceled = true;
                    return;
                }

                if ((原始數量 != -1) && (庫存數量 < (愈更新數量 - 原始數量)))
                {
                    MessageBox.Show(
                        $"庫存數量[{庫存數量}]不夠! 愈更新出庫數量=[{愈更新數量}],原始出庫數量=[{原始數量}]",
                        "警告",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    canceled = true;
                    return;
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                // 如果你原本專案有 LogWriter，就改回 LogWriter.ShowErrMsg(ex);
                MessageBox.Show(ex.Message, "錯誤", MessageBoxButton.OK, MessageBoxImage.Error);
                canceled = true;
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            canceled = false;
            DialogResult = false;
            Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = canceled;
        }

        private void txt輸入數量_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextInteger(((TextBox)sender).Text, e.Text);
        }

        private void txt輸入數量_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string pasteText = e.DataObject.GetData(typeof(string)) as string ?? "";
                TextBox tb = sender as TextBox;

                if (tb != null && !IsTextInteger(tb.Text, pasteText))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private bool IsTextInteger(string currentText, string newText)
        {
            string fullText = currentText + newText;
            return Regex.IsMatch(fullText, @"^\d*$");
        }
    }
}