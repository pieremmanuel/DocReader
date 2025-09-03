
using DocReader;

public class DocumentViewer
{
    public void OpenDocument(string filePath, string fileType)
    {
        IDocumentReader reader = DocumentReaderFactory.GetReader(fileType);
        reader.Read(filePath);
    }
}
