using System;
using System.Collections.Generic;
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

namespace VisualStudioDocking.View
{
    /// <summary>
    /// MessageBoxCustom.xaml 的互動邏輯
    /// </summary>
    public partial class MessageBoxCustom : Window
    {
        private void btnCopy_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(txtMessage.Text);
        }
        public static bool? Show(string message, MessageButtons buttons, MessageType type)
        {
            MessageBoxCustom win = new MessageBoxCustom(message, buttons, type);

            Window owner = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(x => x.IsActive);

            if (owner != null && owner != win)
                win.Owner = owner;

            return win.ShowDialog();
        }
        public static bool? Show(string message)
        {
            return Show(
                message,
                MessageButtons.Ok,
                MessageType.Info);
        }
        public static bool? Show(string message, MessageButtons buttons)
        {
            return Show(message,
                buttons,
                MessageType.Info);
        }
        public MessageBoxCustom(string Message, MessageButtons Buttons, MessageType Type)
        {
            InitializeComponent();
            txtMessage.Text = Message;
            switch (Type)
            {

                case MessageType.Info:
                    txtTitle.Text = "Info";
                    break;
                case MessageType.Confirmation:
                    txtTitle.Text = "Confirmation";
                    break;
                case MessageType.Success:
                    {
                        txtTitle.Text = "Success";
                    }
                    break;
                case MessageType.Warning:
                    txtTitle.Text = "Warning";
                    break;
                case MessageType.Error:
                    {
                        txtTitle.Text = "Error";
                    }
                    break;
            }
            btnOk.Visibility = Visibility.Collapsed;
            btnCancel.Visibility = Visibility.Collapsed;
            btnYes.Visibility = Visibility.Collapsed;
            btnNo.Visibility = Visibility.Collapsed;

            switch (Buttons)
            {
                case MessageButtons.OkCancel:
                    btnOk.Visibility = Visibility.Visible;
                    btnCancel.Visibility = Visibility.Visible;
                    break;

                case MessageButtons.YesNo:
                    btnYes.Visibility = Visibility.Visible;
                    btnNo.Visibility = Visibility.Visible;
                    break;

                case MessageButtons.Ok:
                    btnOk.Visibility = Visibility.Visible;
                    break;
            }
        }
       
        private void btnYes_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void btnNo_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
    public enum MessageType
    {
        Info,
        Confirmation,
        Success,
        Warning,
        Error,
    }
    public enum MessageButtons
    {
        OkCancel,
        YesNo,
        Ok,
    }
}
