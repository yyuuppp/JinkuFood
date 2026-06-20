using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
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

using System.Collections.ObjectModel;
using System.Data.Entity;

namespace VisualStudioDocking.UserControls.基本資料設定
{
    /// <summary>
    /// Interaction logic for W設定_列印模板修改.xaml
    /// </summary>


    public partial class W設定_列印模板修改 : Window
    {
        private int templateId;

        private ObservableCollection<ColumnItem> availableColumns =
            new ObservableCollection<ColumnItem>();

        private ObservableCollection<ColumnItem> selectedColumns =
            new ObservableCollection<ColumnItem>();

        private ColumnItem draggedItem;
        private bool isLoading = false;

        public W設定_列印模板修改(int templateId)
        {
            InitializeComponent();

            this.templateId = templateId;

            lb可用欄位.ItemsSource = availableColumns;
            lb模板欄位.ItemsSource = selectedColumns;

            LoadTemplate();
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

        private void SetSelectedTableName(string tableName)
        {
            foreach (ComboBoxItem item in cboTable.Items)
            {
                if (item.Content.ToString() == tableName)
                {
                    cboTable.SelectedItem = item;
                    return;
                }
            }
        }

        private void LoadTemplate()
        {
            try
            {
                isLoading = true;

                using (TaiJinnEntities db = CreateDb())
                {
                    PrintTemplate template = db.PrintTemplates
                        .Include(x => x.PrintTemplateColumns)
                        .FirstOrDefault(x => x.TemplateId == templateId);

                    if (template == null)
                    {
                        MessageBox.Show("找不到模板");
                        this.Close();
                        return;
                    }

                    txt模板名稱.Text = template.TemplateName;
                    txt備註.Text = template.Remark;
                    SetSelectedTableName(template.SourceTableName);

                    LoadColumns();

                    selectedColumns.Clear();

                    var cols = template.PrintTemplateColumns
                        .OrderBy(x => x.SortOrder)
                        .ToList();

                    foreach (PrintTemplateColumn col in cols)
                    {
                        selectedColumns.Add(new ColumnItem
                        {
                            ColumnName = col.ColumnName
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("載入模板失敗：" + ex.Message);
            }
            finally
            {
                isLoading = false;
            }
        }

        private void cboTable_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isLoading)
                return;

            LoadColumns();
            selectedColumns.Clear();
        }

        private void LoadColumns()
        {
            availableColumns.Clear();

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
                        .Any(x => x.TemplateName == templateName &&
                                  x.TemplateId != templateId);

                    if (nameExists)
                    {
                        MessageBox.Show("模板名稱已經存在");
                        return;
                    }

                    PrintTemplate template = db.PrintTemplates
                        .Include(x => x.PrintTemplateColumns)
                        .FirstOrDefault(x => x.TemplateId == templateId);

                    if (template == null)
                    {
                        MessageBox.Show("找不到模板");
                        return;
                    }

                    template.TemplateName = templateName;
                    template.SourceTableName = tableName;
                    template.Remark = txt備註.Text.Trim();
                    template.UpdatedAt = DateTime.Now;
                    template.UpdatedBy = Environment.UserName;

                    db.PrintTemplateColumns.RemoveRange(template.PrintTemplateColumns);

                    int sort = 1;

                    foreach (ColumnItem col in selectedColumns)
                    {
                        db.PrintTemplateColumns.Add(new PrintTemplateColumn
                        {
                            TemplateId = template.TemplateId,
                            ColumnName = col.ColumnName,
                            DisplayName = col.ColumnName,
                            SortOrder = sort,
                            ColumnWidth = null,
                            IsVisible = true,
                            CreatedAt = DateTime.Now
                        });

                        sort++;
                    }

                    db.SaveChanges();
                }

                MessageBox.Show("修改完成");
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
}