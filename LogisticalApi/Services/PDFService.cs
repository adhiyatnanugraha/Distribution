using DinkToPdf;
using DinkToPdf.Contracts;

namespace LogisticalApi.Services
{
    public class PDFService
    {
        private readonly IConverter _converter;

        public PDFService(IConverter converter)
        {
            _converter = converter ?? throw new ArgumentNullException(nameof(converter));
        }

        public byte[] GeneratePdfFromHtml(string htmlContent, string printby, string title = "Document")
        {
            if (string.IsNullOrWhiteSpace(htmlContent))
                throw new ArgumentException("HTML content must not be empty.", nameof(htmlContent));

            var doc = new HtmlToPdfDocument
            {
                GlobalSettings = new GlobalSettings
                {
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Portrait,
                    Margins = new MarginSettings { Top = 5, Bottom = 10, Left = 2, Right = 2 },
                    DocumentTitle = title
                }
            };

            doc.Objects.Add(new ObjectSettings
            {
                HtmlContent = htmlContent,
                WebSettings = { DefaultEncoding = "utf-8" },
                HeaderSettings = new HeaderSettings
                {

                },
                FooterSettings = new FooterSettings
                {
                    FontName = "Arial",
                    FontSize = 9,
                    Line = false,
                    Left = printby,
                    Right = "Page [page] of [toPage]",
                    Spacing = 2
                }
            });

            return _converter.Convert(doc);
        }
    }
}
