
using DocReader;
using System.Reflection.PortableExecutable;

public static class DocumentReaderFactory
{
    public static IDocumentReader GetReader(string fileType)
    {
        switch (fileType.ToLower())
        {
            case "pdf":
                return new PdfReader();
            case "word":
                return new WordReader();
            case "excel":
                return new ExcelReader();
            default:
                throw new NotSupportedException($"File type '{fileType}' is not supported.");
        }
    }
}
