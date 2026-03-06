using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace QLKhoaHoc
{
    public class XuatExcel
    {
        public void ExportToExcel(DataGridView dgv, string filePath, string title)
        {

            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

                var vitricot = dgv.Columns.Cast<DataGridViewColumn>()
                                                .Where(col => col.Visible)
                                                .ToList();

                int columnCount = vitricot.Count;
                string lastColumnLetter = Laytencot(columnCount);

                Excel.Range titleRange = worksheet.Range["A1", lastColumnLetter + "1"];
                titleRange.Merge();
                titleRange.Value = title;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                titleRange.Font.Size = 16;
                titleRange.Font.Bold = true;

                for (int i = 0; i < vitricot.Count; i++)
                {
                    worksheet.Cells[2, i + 1] = vitricot[i].HeaderText;
                    Excel.Range headerCell = (Excel.Range)worksheet.Cells[2, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);
                }

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    for (int j = 0; j < vitricot.Count; j++)
                    {
                        object cellValue = dgv.Rows[i].Cells[vitricot[j].Index].Value;

                        if (cellValue is DateTime)
                        {
                            worksheet.Cells[i + 3, j + 1] = ((DateTime)cellValue).ToString("dd/MM/yyyy");
                            worksheet.Cells[i + 3, j + 1].NumberFormat = "dd/MM/yyyy";
                        }
                        else if (cellValue is int || cellValue is long || cellValue is double || cellValue is decimal)
                        {
                            worksheet.Cells[i + 3, j + 1] = cellValue;
                            worksheet.Cells[i + 3, j + 1].NumberFormat = "#,##0";
                        }
                        else if (cellValue is string && vitricot[j].ValueType == typeof(string))
                        {
                            worksheet.Cells[i + 3, j + 1] = "'" + cellValue.ToString();
                        }
                        else
                        {
                            worksheet.Cells[i + 3, j + 1] = cellValue?.ToString();
                        }
                    }
                }

                worksheet.Columns.AutoFit();

                workbook.SaveAs(filePath);
                workbook.Close();
                excelApp.Quit();

                MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string Laytencot(int columnNumber)
        {
            string tencot = "";
            while (columnNumber > 0)
            {
                int remainder = (columnNumber - 1) % 26;
                tencot = (char)(65 + remainder) + tencot;
                columnNumber = (columnNumber - 1) / 26;
            }
            return tencot;
        }

    }
}
