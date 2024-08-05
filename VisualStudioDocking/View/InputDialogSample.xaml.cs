using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace VisualStudioDocking.View
{
    /// <summary>
    /// InputDialogSample.xaml 的互動邏輯
    /// </summary>
    public partial class InputPasswordDialog : Window
    {
        Boolean showMsgOnly = true;
        String correctAnswer = ""; 
        public InputPasswordDialog(string question, string correctAnswer = "", String title="")
        {
            Uri iconUri = new Uri("pack://application:,,,/Images/icons/24.ico", UriKind.RelativeOrAbsolute);
            this.Icon = BitmapFrame.Create(iconUri); 
            this.Title = title; 

            InitializeComponent();
            lblQuestion.Content = question;            
            this.correctAnswer = correctAnswer; 
            if (String.IsNullOrEmpty(correctAnswer) == false) showMsgOnly = false; 
        }

        private void btnDialogOk_Click(object sender, RoutedEventArgs e)
        {
            if (showMsgOnly == true)
            {                
               this.DialogResult = true; 

            } else
            {
                if (LocalPasswordBox.Password.ToString().Equals(correctAnswer))
                    this.DialogResult = true;
                else
                {
                    System.Windows.Forms.MessageBox.Show("輸入錯誤!", "通知",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);                  
                }
            }            
        }

        private void Window_ContentRendered(object sender, EventArgs e)
        {
            LocalPasswordBox.SelectAll();
            LocalPasswordBox.Focus();
        }

        public string Answer
        {
            get { return LocalPasswordBox.Password.ToString(); }
        }
    }
}
