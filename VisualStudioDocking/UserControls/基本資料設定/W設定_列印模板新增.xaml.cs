using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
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
using System;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace VisualStudioDocking.UserControls.基本資料設定
{
    /// <summary>
    /// Interaction logic for W設定_列印模板新增.xaml
    /// </summary>
    public partial class W設定_列印模板新增 : Window
    {



        private ObservableCollection<ColumnItem> availableColumns =
            new ObservableCollection<ColumnItem>();

        private ObservableCollection<ColumnItem> selectedColumns =
            new ObservableCollection<ColumnItem>();

        private ColumnItem draggedItem;

        public W設定_列印模板新增()
        {
            InitializeComponent();

            lb可用欄位.ItemsSource = availableColumns;
            lb模板欄位.ItemsSource = selectedColumns;
        }

        private TaiJinnEntities CreateDb()
        {
            return new TaiJinnEntities(new Model1_Func().BuildConnectionString());
        }

        private string GetSelectedTableName()
        {
            ComboBoxItem item = cboTable.SelectedItem as ComboBoxItem;

            if (item == null)
                return "";

            return item.Tag.ToString();
        }

        private void cboTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadColumns();
        }

        private void LoadColumns()
        {
            availableColumns.Clear();
            selectedColumns.Clear();

            string tableName = GetSelectedTableName();

            if (string.IsNullOrWhiteSpace(tableName))
                return;

            try
            {
                using (TaiJinnEntities db = CreateDb())
                {
                    string sql = @"
                        SELECT COLUMN_NAME
                        FROM INFORMATION_SCHEMA.COLUMNS
                        WHERE TABLE_SCHEMA = 'dbo'
                        AND TABLE_NAME = @TableName
                        ORDER BY ORDINAL_POSITION";

                    var columns = db.Database.SqlQuery<string>(
                        sql,
                        new SqlParameter("@TableName", tableName))
                        .ToList();

                    foreach (string col in columns)
                    {
                        availableColumns.Add(new ColumnItem
                        {
                            ColumnName = col
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("載入欄位失敗：" + ex.Message);
            }
        }

        private void btn加入_Click(object sender, RoutedEventArgs e)
        {
            AddSelectedColumn();
        }

        private void lb可用欄位_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AddSelectedColumn();
        }

        private void AddSelectedColumn()
        {
            ColumnItem item = lb可用欄位.SelectedItem as ColumnItem;

            if (item == null)
                return;

            bool exists = selectedColumns.Any(x => x.ColumnName == item.ColumnName);

            if (exists)
            {
                MessageBox.Show("此欄位已經加入模板");
                return;
            }

            selectedColumns.Add(new ColumnItem
            {
                ColumnName = item.ColumnName
            });
        }

        private void btn移除_Click(object sender, RoutedEventArgs e)
        {
            ColumnItem item = lb模板欄位.SelectedItem as ColumnItem;

            if (item == null)
                return;

            selectedColumns.Remove(item);
        }

        private void btn上移_Click(object sender, RoutedEventArgs e)
        {
            MoveSelectedColumn(-1);
        }

        private void btn下移_Click(object sender, RoutedEventArgs e)
        {
            MoveSelectedColumn(1);
        }

        private void MoveSelectedColumn(int direction)
        {
            ColumnItem item = lb模板欄位.SelectedItem as ColumnItem;

            if (item == null)
                return;

            int oldIndex = selectedColumns.IndexOf(item);
            int newIndex = oldIndex + direction;

            if (newIndex < 0 || newIndex >= selectedColumns.Count)
                return;

            selectedColumns.Move(oldIndex, newIndex);
            lb模板欄位.SelectedItem = item;
        }

        private void lb模板欄位_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            draggedItem = lb模板欄位.SelectedItem as ColumnItem;

            if (draggedItem != null)
            {
                DragDrop.DoDragDrop(lb模板欄位, draggedItem, DragDropEffects.Move);
            }
        }

        private void lb模板欄位_Drop(object sender, DragEventArgs e)
        {
            ColumnItem targetItem = lb模板欄位.SelectedItem as ColumnItem;

            if (draggedItem == null || targetItem == null || draggedItem == targetItem)
                return;

            int oldIndex = selectedColumns.IndexOf(draggedItem);
            int newIndex = selectedColumns.IndexOf(targetItem);

            if (oldIndex < 0 || newIndex < 0)
                return;

            selectedColumns.Move(oldIndex, newIndex);
        }

        private void btn儲存_Click(object sender, RoutedEventArgs e)
        {
            string templateName = txt模板名稱.Text.Trim();
            string tableName = GetSelectedTableName();

            if (string.IsNullOrWhiteSpace(templateName))
            {
                MessageBox.Show("請輸入模板名稱");
                return;
            }

            if (string.IsNullOrWhiteSpace(tableName))
            {
                MessageBox.Show("請選擇資料表");
                return;
            }

            if (selectedColumns.Count == 0)
            {
                MessageBox.Show("請至少加入一個欄位");
                return;
            }

            try
            {
                using (TaiJinnEntities db = CreateDb())
                {
                    bool nameExists = db.PrintTemplates
                        .Any(x => x.TemplateName == templateName);

                    if (nameExists)
                    {
                        MessageBox.Show("模板名稱已經存在");
                        return;
                    }

                    PrintTemplate template = new PrintTemplate
                    {
                        TemplateName = templateName,
                        SourceTableName = tableName,
                        Remark = txt備註.Text.Trim(),
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        CreatedBy = Environment.UserName
                    };

                    int sort = 1;

                    foreach (ColumnItem col in selectedColumns)
                    {
                        template.PrintTemplateColumns.Add(new PrintTemplateColumn
                        {
                            ColumnName = col.ColumnName,
                            DisplayName = col.ColumnName,
                            SortOrder = sort,
                            ColumnWidth = null,
                            IsVisible = true,
                            CreatedAt = DateTime.Now
                        });

                        sort++;
                    }

                    db.PrintTemplates.Add(template);
                    db.SaveChanges();
                }

                MessageBox.Show("新增模板完成");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("儲存失敗：" + ex.Message);
            }
        }

        private void btn取消_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }

    public class ColumnItem
    {
        public string ColumnName { get; set; }
    }
}