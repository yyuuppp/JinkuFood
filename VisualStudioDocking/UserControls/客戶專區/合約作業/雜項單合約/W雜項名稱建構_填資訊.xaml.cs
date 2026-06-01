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

namespace VisualStudioDocking.UserControls.客戶端作業
{
    /// <summary>
    /// Interaction logic for W雜項名稱建構_填資訊.xaml
    /// </summary>
    public partial class W雜項名稱建構_填資訊 : Window
    {



        SQLDB mysql = new SQLDB();
        int mode = 0; // 0:新增 1:修改
        string 雜項編號 = "";
        bool CancelFormClose = false;

        public W雜項名稱建構_填資訊(int mode = 0, string 雜項編號 = "")
        {
            this.mode = mode;
            this.雜項編號 = 雜項編號;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (mode == 0)
                {
                    btn新增.Content = "新增";
                    txt雜項編號.IsEnabled = true;
                    txt雜項編號.IsReadOnly = false;
                }
                else
                {
                    DataTable dt = mysql.GetMiscellaneousItemName(雜項編號);

                    if (dt.Rows.Count <= 0)
                    {
                        MessageBox.Show(
                            "此雜項編號[" + 雜項編號 + "]不存在!",
                            "錯誤!",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    string 雜項名稱 = dt.Rows[0]["雜項名稱"].ToString();

                    btn新增.Content = "確認修改";
                    txt雜項編號.Text = 雜項編號;
                    txt雜項編號.IsEnabled = false;
                    txt雜項編號.IsReadOnly = true;
                    txt雜項名稱.Text = 雜項名稱;
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn新增_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CancelFormClose = false;

                string input雜項編號 = txt雜項編號.Text.Trim();
                string 雜項名稱 = txt雜項名稱.Text.Trim();

                if (string.IsNullOrEmpty(雜項名稱))
                {
                    MessageBox.Show(
                        "尚未輸入雜項名稱",
                        "錯誤",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    CancelFormClose = true;
                    return;
                }

                if (mode == 0)
                {
                    bool bexist = mysql.CheckMiscellaneousItemNameExists(input雜項編號);

                    if (bexist)
                    {
                        MessageBox.Show(
                            "此雜項編號已存在!",
                            "錯誤!",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        CancelFormClose = true;
                        return;
                    }

                    bexist = mysql.CheckMiscellaneousItemNameExists("", 雜項名稱);

                    if (bexist)
                    {
                        MessageBox.Show(
                            "此雜項名稱已存在!",
                            "錯誤!",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        CancelFormClose = true;
                        return;
                    }

                    bool bb = mysql.InsertMiscellaneousItemName(input雜項編號, 雜項名稱);

                    MessageBox.Show(
                        "新增雜項名稱成功!",
                        "通知!",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    mysql.UpdateMiscellaneousItemName(雜項編號, 雜項名稱);

                    MessageBox.Show(
                        "更新雜項名稱成功!",
                        "通知!",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                CancelFormClose = true;
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            CancelFormClose = false;
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = CancelFormClose;
        }
    }
}