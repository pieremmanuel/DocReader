DocumentViewer viewer = new DocumentViewer();

viewer.OpenDocument("C:\\Users\\E114899\\Documents\\DocReader\\report.pdf", "pdf");
viewer.OpenDocument("C:\\Users\\E114899\\Documents\\DocReader\\summary.docx", "word");
viewer.OpenDocument("C:\\Users\\E114899\\Documents\\DocReader\\data.xlsx", "excel");

Console.ReadLine();

