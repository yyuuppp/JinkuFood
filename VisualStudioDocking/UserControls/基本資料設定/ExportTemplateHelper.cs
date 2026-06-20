using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using VisualStudioDocking.Model;

namespace VisualStudioDocking.UserControls.基本資料設定
{
    public static class ExportTemplateHelper
    {
        public static void ExportByTemplate(Window owner, DataTable sourceTable, string sourceTableName)
        {
            if (sourceTable == null || sourceTable.Rows.Count <= 0)
            {
                MessageBox.Show("沒有資料可以匯出!");
                return;
            }

            W選擇列印模板 win = new W選擇列印模板(sourceTableName);
            win.Owner = owner;

            if (win.ShowDialog() != true)
                return;

            List<ExportTemplateColumnInfo> templateColumns = GetTemplateColumns(win.SelectedTemplateId);

            if (templateColumns == null || templateColumns.Count == 0)
            {
                MessageBox.Show("此模板沒有設定任何欄位!");
                return;
            }

            DataTable exportTable = BuildExportTableByTemplate(sourceTable, templateColumns);

            if (exportTable.Columns.Count == 0)
            {
                MessageBox.Show("模板欄位與資料欄位不相符，無法匯出!");
                return;
            }

            ExcelHelpers.ExportToExcel(exportTable, win.SelectedTemplateName);
        }

        public static List<ExportTemplateColumnInfo> GetTemplateColumns(int templateId)
        {
            using (TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString()))
            {
                return db.PrintTemplateColumns
                    .Where(x => x.TemplateId == templateId && x.IsVisible)
                    .OrderBy(x => x.SortOrder)
                    .Select(x => new ExportTemplateColumnInfo
                    {
                        ColumnName = x.ColumnName,
                        DisplayName = x.DisplayName,
                        SortOrder = x.SortOrder
                    })
                    .ToList();
            }
        }

        public static DataTable BuildExportTableByTemplate(DataTable sourceTable, List<ExportTemplateColumnInfo> templateColumns)
        {
            DataTable exportTable = new DataTable();

            foreach (var col in templateColumns)
            {
                if (sourceTable.Columns.Contains(col.ColumnName))
                {
                    string displayName = string.IsNullOrWhiteSpace(col.DisplayName)
                        ? col.ColumnName
                        : col.DisplayName;

                    exportTable.Columns.Add(displayName);
                }
            }

            foreach (DataRow sourceRow in sourceTable.Rows)
            {
                DataRow newRow = exportTable.NewRow();

                foreach (var col in templateColumns)
                {
                    if (sourceTable.Columns.Contains(col.ColumnName))
                    {
                        string displayName = string.IsNullOrWhiteSpace(col.DisplayName)
                            ? col.ColumnName
                            : col.DisplayName;

                        newRow[displayName] = sourceRow[col.ColumnName];
                    }
                }

                exportTable.Rows.Add(newRow);
            }

            return exportTable;
        }
    }
}
