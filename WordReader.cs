using DocReader;
using Spire.Doc;

public class WordReader : IDocumentReader
{
    public void Read(string filePath)
    {
        Document document = new Document();
        document.LoadFromFile(filePath);
        Console.WriteLine(document.GetText());
    }
}
