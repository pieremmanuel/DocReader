using DocReader;
using Spire.Pdf;

public class PdfReader : IDocumentReader
{
    public void Read(string filePath)
    {
        PdfDocument document = new PdfDocument();
        document.LoadFromFile(filePath);
        Console.WriteLine(document.Pages[0].ExtractText());
    }
}
