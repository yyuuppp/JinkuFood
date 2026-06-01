using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
 
using System.Linq;
 
using System.ComponentModel;
using System.Text;
using Spire.Xls.Core.Spreadsheet.Shapes;

namespace VisualStudioDocking.Model
{
    class ProcExcel
    {
        
        public static void AutoFitMergedCells(Spire.Xls.CellRange range, String text )
        {
            double oldHeight = range.Cells[0].RowHeight;

            double oldWidth = range.Cells[0].ColumnWidth;
            double totalWidth = 0; 
            
            //if (range.Cells.Count() == 1)
            //{
            //    range.Cells[0].Style.WrapText = true;
            //    range.Cells[0].AutoFitRows();
            //    return; 
            //}
            
            foreach(var a in range.Cells)
            {
                totalWidth += a.ColumnWidth; 
            }



            range.Cells[0].ColumnWidth = totalWidth;

            range.UnMerge();

            
            //XlsTextBoxShape textbox = sheet.TextBoxes.AddTextBox(range.Cells[0].Row, range.Cells[0].Column, (int)range.Cells[0].RowHeight, (int)range.Cells[0].ColumnWidth) as XlsTextBoxShape;
            //textbox.Text = text;            
            //textbox.HAlignment = CommentHAlignType.Center;            
            //textbox.VAlignment = CommentVAlignType.Center;
            //textbox.InnerTopMargin = 1;
            //textbox.InnerBottomMargin = 1;


            range.Cells[0].Value = text;

            //range.Cells[0].Style.Font.Size = range.Cells[0].Style.Font.Size - 1; 
            range.Cells[0].Style.WrapText = true;
            range.Cells[0].AutoFitRows();

            double newHeight = range.Cells[0].RowHeight; 

//            range.Cells[0].Style.Font.Size = range.Cells[0].Style.Font.Size + 1; 

            range.Merge();
            range.Cells[0].ColumnWidth = oldWidth;

            if (oldHeight > newHeight)
                range.Cells[0].RowHeight = oldHeight; 

            //string fontName = range.Style.Font.FontName;
            //double fontSize = range.Style.Font.Size; 
            //Font font = new Font(fontName, (float)fontSize);
            //float width = Graphics.FromImage(new Bitmap(1, 1)).MeasureString(text, font).Width;


                //double merged_cell_witdh =  range.ColumnWidth ; 

                ////int byteCount = Encoding.UTF8.GetByteCount(text);
                //int 列高 =  (int) (width / merged_cell_witdh);

                //range.AutoFitRows();
                //range.RowHeight = range.RowHeight * 列高;
                //range.IsWrapText = true;

                ////sheet.Range["F" + excelRow].AutoFitRows();
                ////sheet.Range["F" + excelRow].RowHeight = sheet.Range["F" + excelRow].RowHeight * 列高;            
                ////sheet.Range["F" + excelRow ].IsWrapText = true;

        }
    }
}
