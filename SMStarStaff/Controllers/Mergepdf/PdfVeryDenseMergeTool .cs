using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace SMStarStaff.Controllers.Mergepdf
{
    public class PdfVeryDenseMergeTool
    {
        private Rectangle PageSize;
        private float TopMargin;
        private float BottomMargin;
        private float Gap;
        private Document Document = null;
        private PdfWriter Writer = null;
        private float YPosition = 0;

        public PdfVeryDenseMergeTool(Rectangle size, float top, float bottom, float gap)
        {
            this.PageSize = size;
            this.TopMargin = top;
            this.BottomMargin = bottom;
            this.Gap = gap;
        } // PdfVeryDenseMergeTool

        public void Merge(MemoryStream outputStream, List<PdfReader> inputs)
        {
            try
            {
                this.OpenDocument(outputStream);

                foreach (PdfReader reader in inputs)
                {
                    this.Merge(reader);
                } // foreach of the PDF files to merge
            }
            finally
            {
             //   this.CloseDocument();
            } // try-catch-finally
        } // Merge

        public void OpenDocument(MemoryStream outputStream)
        {
            this.Document = new Document(PageSize, 36, 36, this.TopMargin, this.BottomMargin);
            this.Writer = PdfWriter.GetInstance(Document, outputStream);

            this.Document.Open();
            this.NewPage();
        } // OpenDocument

        public void CloseDocument()
        {
            try
            {
                this.Document.Close();
            }
            finally
            {
                this.Document = null;
                this.Writer = null;
                this.YPosition = 0;
            } // try-finally
        } // CloseDocument

        public void NewPage()
        {
            this.Document.NewPage();
            this.YPosition = PageSize.GetTop(this.TopMargin);
        } // Merge

        public void Merge(PdfReader reader)
        {
            PdfReaderContentParser parser = new PdfReaderContentParser(reader);

            for (int pageIndex = 1; pageIndex <= reader.NumberOfPages; pageIndex++)
            {
                this.Merge(reader, parser, pageIndex);
            } // foreach of the pages of the current PDF
        } // Merge

        public void Merge(PdfReader reader, PdfReaderContentParser parser, int pageIndex)
        {
            PdfImportedPage importedPage = Writer.GetImportedPage(reader, pageIndex);
            PdfContentByte directContent = Writer.DirectContent;

            PageVerticalAnalyzer finder = parser.ProcessContent(pageIndex, new PageVerticalAnalyzer());

            if (finder.VerticalFlips.Count < 2)
                return;

            Rectangle pageSizeToImport = reader.GetPageSize(pageIndex);

            int startFlip = finder.VerticalFlips.Count - 1;
            bool first = true;

            while (startFlip > 0)
            {
                if (!first)
                    this.NewPage();

                float freeSpace = this.YPosition - PageSize.GetBottom(BottomMargin);
                int endFlip = startFlip + 1;

                while ((endFlip > 1) && (finder.VerticalFlips[startFlip] - finder.VerticalFlips[endFlip - 2] < freeSpace))
                    endFlip -= 2;

                if (endFlip < startFlip)
                {
                    float height = finder.VerticalFlips[startFlip] - finder.VerticalFlips[endFlip];

                    directContent.SaveState();
                    directContent.Rectangle(0, this.YPosition - height, pageSizeToImport.Width, height);
                    directContent.Clip();
                    directContent.NewPath();

                    this.Writer.DirectContent.AddTemplate(importedPage, 0, this.YPosition - (finder.VerticalFlips[startFlip] - pageSizeToImport.Bottom));

                    directContent.RestoreState();
                    this.YPosition -= height + this.Gap;
                    startFlip = endFlip - 1;
                }
                else if (!first)
                {
                    throw new ArgumentException(string.Format("Page {0} content too large", pageIndex));
                } // if

                first = false;
            } // while
        } // Merge
    } // PdfVeryDenseMergeTool

}