using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace VisualStudioDocking.UserControls.General
{
    /// <summary>
    /// Interaction logic for WinBackgroundProgress.xaml
    /// </summary>
    public partial class WinBackgroundProgress : Window
    {
       
        public BackgroundWorker bw;

        public bool b暫停 = false;
        public string sht_name = "";
        public int records_count = 0;
        public int current_record = 0;

        public WinBackgroundProgress()
        {
            try
            {
                InitializeComponent();
                initProgressBar();
                initBackgroundWorker();
                progressBar1.Value = 0;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void initProgressBar()
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;
        }

        private void initBackgroundWorker()
        {
            try
            {
                bw = new BackgroundWorker();
                bw.WorkerReportsProgress = true;
                bw.WorkerSupportsCancellation = true;
                bw.ProgressChanged += bw_ProgressChanged;
                // bw.DoWork += bw_DoWork;
                // bw.RunWorkerCompleted += bw_RunWorkerCompleted;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            try
            {
                progressBar1.Value = e.ProgressPercentage;
                lblMsg.Text = "正在處理[" + sht_name + "],筆數(" + current_record + "/" + records_count + ")";
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            /*
            if (e.Cancelled)
            {
                lblMsg.Text = "取消!";
            }
            else if (e.Error != null)
            {
                lblMsg.Text = "Error: " + e.Error.Message;
            }
            else
            {
                lblMsg.Text = "完成!";
            }
            */
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (bw.IsBusy != true)
                {
                    lblMsg.Text = "開始";
                    progressBar1.Value = 0;
                    bw.RunWorkerAsync();
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn暫停_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (btn暫停.Content.ToString() == "暫停")
                {
                    b暫停 = true;
                    btn暫停.Content = "繼續";
                }
                else if (btn暫停.Content.ToString() == "繼續")
                {
                    b暫停 = false;
                    btn暫停.Content = "暫停";
                }
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (bw != null && bw.WorkerSupportsCancellation)
                {
                    bw.CancelAsync();
                }

                Close();
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}
