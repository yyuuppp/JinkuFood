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
    /// Interaction logic for Win背景執行進度表.xaml
    /// </summary>
    public partial class Win背景執行進度表 : Window
    {
         
        public int records_count = 0;
        public int current_record = 0;

        public BackgroundWorker bw;

        public string 目前工作項目;

        public Win背景執行進度表()
        {
            try
            {
                InitializeComponent();
                initProgressBar();
                initBackgroundWorker();
                this.progressBar1.Value = 0;
                this.Loaded += frm背景執行進度表_Load;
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

        private void frm背景執行進度表_Load(object sender, RoutedEventArgs e)
        {
            this.resultLabel.Text = "";
        }

        private void initBackgroundWorker()
        {
            try
            {
                bw = new BackgroundWorker();
                bw.WorkerReportsProgress = true;
                // bw.WorkerSupportsCancellation = true;

                bw.RunWorkerCompleted += Bw_RunWorkerCompleted;
                bw.ProgressChanged += bw_ProgressChanged;
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }

        private void Bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.Close();
        }

        private void bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            try
            {
                progressBar1.Value = e.ProgressPercentage;
                resultLabel.Text = "正在處理[" + 目前工作項目 + "],筆數(" + current_record + "/" + records_count + ")";
            }
            catch (Exception ex)
            {
                LogWriter.ShowErrMsg(ex);
            }
        }
    }
}