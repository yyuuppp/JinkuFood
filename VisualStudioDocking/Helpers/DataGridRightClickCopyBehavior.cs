using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace VisualStudioDocking.Helpers
{
    public static class DataGridRightClickCopyBehavior
    {
        public static readonly DependencyProperty EnableRightClickCopyProperty =
            DependencyProperty.RegisterAttached(
                "EnableRightClickCopy",
                typeof(bool),
                typeof(DataGridRightClickCopyBehavior),
                new PropertyMetadata(false, OnEnableRightClickCopyChanged));

        public static void SetEnableRightClickCopy(DependencyObject element, bool value)
        {
            element.SetValue(EnableRightClickCopyProperty, value);
        }

        public static bool GetEnableRightClickCopy(DependencyObject element)
        {
            return (bool)element.GetValue(EnableRightClickCopyProperty);
        }

        private static void OnEnableRightClickCopyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not DataGrid grid) return;

            if ((bool)e.NewValue)
            {
                grid.PreviewMouseRightButtonDown += Grid_PreviewMouseRightButtonDown;
            }
            else
            {
                grid.PreviewMouseRightButtonDown -= Grid_PreviewMouseRightButtonDown;
            }
        }

        private static void Grid_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is not DataGrid grid) return;

            var cell = FindParent<DataGridCell>(e.OriginalSource as DependencyObject);
            if (cell == null) return;

            cell.Focus();

            var row = FindParent<DataGridRow>(cell);
            if (row != null)
                grid.SelectedItem = row.Item;

            string text = GetCellText(cell);
            if (string.IsNullOrWhiteSpace(text)) return;

            ContextMenu menu = new ContextMenu();

            MenuItem copyItem = new MenuItem
            {
                Header = "複製"
            };

            copyItem.Click += (s, args) =>
            {
                Clipboard.SetText(text);
                MessageBox.Show($"已複製：{text}", "複製成功", MessageBoxButton.OK, MessageBoxImage.Information);
            };

            menu.Items.Add(copyItem);

            cell.ContextMenu = menu;
            menu.IsOpen = true;

            e.Handled = true;
        }

        private static string GetCellText(DataGridCell cell)
        {
            if (cell.Content is TextBlock tb)
                return tb.Text;

            if (cell.Content is ContentPresenter cp)
            {
                cp.ApplyTemplate();

                TextBlock textBlock = FindVisualChild<TextBlock>(cp);
                if (textBlock != null)
                    return textBlock.Text;
            }

            return cell.Content?.ToString() ?? "";
        }

        private static T FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            while (child != null)
            {
                if (child is T parent)
                    return parent;

                child = VisualTreeHelper.GetParent(child);
            }

            return null;
        }

        private static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            if (obj == null) return null;

            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);

                if (child is T result)
                    return result;

                T childResult = FindVisualChild<T>(child);
                if (childResult != null)
                    return childResult;
            }

            return null;
        }
    }
}