using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PDFMergePro.Services
{
    public class PdfMergeService
    {
        public async Task<byte[]> MergeAsync(List<IFormFile> files)
        {
            var outputDocument = new PdfDocument();

            foreach (var file in files)
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                var inputDocument = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
                foreach (var page in inputDocument.Pages)
                {
                    outputDocument.AddPage(page);
                }
            }

            using var outputStream = new MemoryStream();
            outputDocument.Save(outputStream);
            return outputStream.ToArray();
        }
    }
}
