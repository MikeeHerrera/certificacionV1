using iTextSharp.text.pdf.parser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SMStarStaff.Controllers.Mergepdf
{
    public class PageVerticalAnalyzer : IRenderListener
    {

        public PageVerticalAnalyzer() { }

        public List<float> VerticalFlips = new List<float>();

        public void AddVerticalUseSection(float from, float to)
        {
            if (to < from)
            {
                float temp = to;
                to = from;
                from = temp;
            }

            int i = 0;
            int j = 0;

            for (i = 0; i < VerticalFlips.Count; i++)
            {
                float flip = VerticalFlips[i];
                if (flip < from)
                    continue;

                for (j = i; j < VerticalFlips.Count; j++)
                {
                    flip = VerticalFlips[j];
                    if (flip < to)
                        continue;
                    break;
                }
                break;
            } // foreach of the vertical flips

            bool fromOutsideInterval = i % 2 == 0;
            bool toOutsideInterval = j % 2 == 0;

            while (j-- > i)
                VerticalFlips.RemoveAt(j); // This was the problem line with just .Remove(j)
            if (toOutsideInterval)
                VerticalFlips.Insert(i, to);
            if (fromOutsideInterval)
                VerticalFlips.Insert(i, from);
        } // AddVerticalUseSection

        public void BeginTextBlock() { /* Do nothing */  }

        public void EndTextBlock() { /* Do nothing */ }

        public void RenderImage(ImageRenderInfo renderInfo)
        {
            Matrix ctm = renderInfo.GetImageCTM();
            List<float> YCoords = new List<float>(4) { 0, 0, 0, 0 };

            for (int x = 0; x < 2; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    Vector corner = new Vector(x, y, 1).Cross(ctm);
                    YCoords[2 * x + y] = corner[Vector.I2];
                }
            }

            YCoords.Sort();
            AddVerticalUseSection(YCoords[0], YCoords[3]);
        } // RenderImage

        public void RenderText(TextRenderInfo renderInfo)
        {
            LineSegment ascentLine = renderInfo.GetAscentLine();
            LineSegment descentLine = renderInfo.GetDescentLine();
            List<float> YCoords = new List<float>(4) {
      ascentLine.GetStartPoint()[Vector.I2],
      ascentLine.GetEndPoint()[Vector.I2],
      descentLine.GetStartPoint()[Vector.I2],
      descentLine.GetEndPoint()[Vector.I2],
    };

            YCoords.Sort();
            AddVerticalUseSection(YCoords[0], YCoords[3]);
        } // RenderText
    } // PageVericalAnalyzer

}