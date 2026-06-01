using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Controls.Primitives;

namespace VisualStudioDocking.AIFilterCombobox
{
    /// <summary>
    /// 可自動過濾的 ComboBox 元件 for WPF
    /// 當使用者輸入文字時，下拉清單會自動過濾並只顯示包含輸入文字的項目
    /// </summary>
    /// <summary>
    /// 可自動過濾的 ComboBox 元件 for WPF
    /// 當使用者輸入文字時，下拉清單會自動過濾並只顯示包含輸入文字的項目
    /// </summary>
    public class FilterableComboBox : ComboBox
    {
        private bool _isFiltering = false;

        static FilterableComboBox()
        {
            // 註冊依賴屬性的預設值
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(FilterableComboBox),
                new FrameworkPropertyMetadata(typeof(FilterableComboBox)));
        }

        public FilterableComboBox()
        {
            this.IsEditable = true;
            this.IsTextSearchEnabled = false;
            this.StaysOpenOnEdit = true;

            // 註冊事件
            this.PreviewKeyDown += OnPreviewKeyDown;
            this.GotFocus += OnGotFocus;
            this.AddHandler(TextBoxBase.TextChangedEvent, new TextChangedEventHandler(OnTextChanged));
        }

        #region 依賴屬性

        /// <summary>
        /// 過濾後的項目來源
        /// </summary>
        public static readonly DependencyProperty FilteredItemsSourceProperty =
            DependencyProperty.Register(
                "FilteredItemsSource",
                typeof(IEnumerable),
                typeof(FilterableComboBox),
                new PropertyMetadata(null));

        public IEnumerable FilteredItemsSource
        {
            get { return (IEnumerable)GetValue(FilteredItemsSourceProperty); }
            set { SetValue(FilteredItemsSourceProperty, value); }
        }

        /// <summary>
        /// 原始項目來源（用於過濾）
        /// </summary>
        public static readonly DependencyProperty OriginalItemsSourceProperty =
            DependencyProperty.Register(
                "OriginalItemsSource",
                typeof(IEnumerable),
                typeof(FilterableComboBox),
                new PropertyMetadata(null, OnOriginalItemsSourceChanged));

        public IEnumerable OriginalItemsSource
        {
            get { return (IEnumerable)GetValue(OriginalItemsSourceProperty); }
            set { SetValue(OriginalItemsSourceProperty, value); }
        }

        private static void OnOriginalItemsSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var comboBox = d as FilterableComboBox;
            if (comboBox != null && e.NewValue != null)
            {
                comboBox.FilteredItemsSource = e.NewValue as IEnumerable;
                comboBox.ItemsSource = e.NewValue as IEnumerable;
            }
        }

        /// <summary>
        /// 是否啟用過濾功能
        /// </summary>
        public static readonly DependencyProperty EnableFilterProperty =
            DependencyProperty.Register(
                "EnableFilter",
                typeof(bool),
                typeof(FilterableComboBox),
                new PropertyMetadata(true));

        public bool EnableFilter
        {
            get { return (bool)GetValue(EnableFilterProperty); }
            set { SetValue(EnableFilterProperty, value); }
        }

        #endregion

        /// <summary>
        /// 文字改變時的處理
        /// </summary>
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (!EnableFilter || _isFiltering || OriginalItemsSource == null)
                return;

            PerformFilter();
        }

        /// <summary>
        /// 執行過濾
        /// </summary>
        private void PerformFilter()
        {
            _isFiltering = true;

            try
            {
                string filterText = this.Text;
                var originalItems = OriginalItemsSource.Cast<object>().ToList();

                if (string.IsNullOrEmpty(filterText))
                {
                    // 沒有輸入文字，顯示所有項目
                    FilteredItemsSource = originalItems;
                    this.ItemsSource = originalItems;
                }
                else
                {
                    // 過濾包含輸入文字的項目（不區分大小寫）
                    var filteredItems = originalItems
                        .Where(item => item.ToString().IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();

                    FilteredItemsSource = filteredItems;
                    this.ItemsSource = filteredItems;

                    // 自動展開下拉清單
                    if (filteredItems.Count > 0)
                    {
                        this.IsDropDownOpen = true;
                    }
                }
            }
            finally
            {
                _isFiltering = false;
            }
        }

        /// <summary>
        /// 處理按鍵事件
        /// </summary>
        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                this.IsDropDownOpen = false;
                this.Text = string.Empty;
                e.Handled = true;
            }
        }

        /// <summary>
        /// 取得焦點時的處理
        /// </summary>
        private void OnGotFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(this.Text) && !this.IsDropDownOpen)
            {
                this.IsDropDownOpen = true;
            }
        }

        /// <summary>
        /// 重置過濾
        /// </summary>
        public void ResetFilter()
        {
            this.Text = string.Empty;
            if (OriginalItemsSource != null)
            {
                var originalItems = OriginalItemsSource.Cast<object>().ToList();
                FilteredItemsSource = originalItems;
                this.ItemsSource = originalItems;
            }
        }
    }
}
