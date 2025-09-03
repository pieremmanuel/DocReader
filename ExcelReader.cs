using DocReader;
using Spire.Xls;

public class ExcelReader : IDocumentReader
{
    public void Read(string filePath)
    {
        Workbook workbook = new Workbook();
        workbook.LoadFromFile(filePath);
        Worksheet sheet = workbook.Worksheets[0];

        for (int row = 1; row <= sheet.LastRow; row++)
        {
            for (int col = 1; col <= sheet.LastColumn; col++)
            {
                Console.Write($"{sheet[row, col].Text}\t");
            }
            Console.WriteLine();
        }
    }
}
