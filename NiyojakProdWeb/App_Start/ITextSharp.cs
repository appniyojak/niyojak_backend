using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using BAL;
using DAL;
using System.Data;
using System.Globalization;
using System.Text;

/// <summary>
/// Event Handler Class for iTextSharp
/// </summary>

namespace NiyojakProdWeb
{
    public class ITextEvents : PdfPageEventHelper
    {
        public static string Title = "";
        public static string[] ReportParams;
        public ITextEvents()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        BaseClass bc = new BaseClass();
        // This is the contentbyte object of the writer
        PdfContentByte cb;

        // we will put the final number of pages in a template
        PdfTemplate headerTemplate, footerTemplate;

        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;

        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;

        #region Fields
        private string _header;
        #endregion

        #region Properties
        public string Header
        {
            get { return _header; }
            set { _header = value; }
        }
        #endregion

        #region Methods

        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                headerTemplate = cb.CreateTemplate(100, 100);
                footerTemplate = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
                throw de;
            }
            catch (System.IO.IOException ioe)
            {
                throw ioe;
            }
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            Font bfNormal15 = new Font(Font.FontFamily.HELVETICA, 15, Font.NORMAL, BaseColor.BLACK);
            Font bfBold15 = new Font(Font.FontFamily.HELVETICA, 15, Font.BOLD, BaseColor.BLACK);
            Font bfItalic15 = new Font(Font.FontFamily.HELVETICA, 15, Font.ITALIC, BaseColor.BLACK);
            Font bfNormal10 = new Font(Font.FontFamily.HELVETICA, 10, Font.NORMAL, BaseColor.BLACK);
            Font bfNormal8 = new Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, BaseColor.BLACK);
            Font bfNormal5 = new Font(Font.FontFamily.HELVETICA, 4.5f, Font.NORMAL, BaseColor.BLACK);
            Font bfBold10 = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD, BaseColor.BLACK);
            Font bfBold8 = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.BLACK);
            Font bfBold5 = new Font(Font.FontFamily.HELVETICA, 4.5f, Font.BOLD, BaseColor.BLACK);
            Font bfItalic10 = new Font(Font.FontFamily.HELVETICA, 10, Font.ITALIC, BaseColor.BLACK);
            base.OnEndPage(writer, document);

            //switch (Title)
            //{
                
              
            //}
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            base.OnCloseDocument(writer, document);

            //headerTemplate.BeginText();
            //headerTemplate.SetFontAndSize(bf, 12);
            //headerTemplate.SetTextMatrix(0, 0);
            //headerTemplate.ShowText((writer.PageNumber - 1).ToString());
            //headerTemplate.EndText();

            footerTemplate.BeginText();
            footerTemplate.SetFontAndSize(bf, 8);
            footerTemplate.SetTextMatrix(0, 0);
            footerTemplate.ShowText((writer.PageNumber).ToString());
            footerTemplate.EndText();
        }

        #endregion
    }

    /// <summary>
    /// PDF Generator Class for iTextSharp
    /// </summary>
    public class ITextSharp
    {
        public static string GeneratePDF(string title, string[] reportParams, bool isSend = false)
        {
            BaseClass bc = new BaseClass();
            ITextEvents.Title = title;
            ITextEvents.ReportParams = reportParams;
            string PdfPath = @"~/Temp/";
            if (!Directory.Exists(HttpContext.Current.Server.MapPath(PdfPath)))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath(PdfPath));
            string FileName = bc.UserDetails.UserID + "_" + title + (isSend ? "" : "_" + DateTime.Now.Ticks.ToString().Substring(7)) + ".pdf";

            IEnumerable<string> TempFiles = Directory.EnumerateFiles(HttpContext.Current.Server.MapPath(PdfPath), bc.UserDetails.UserID.ToString() + "_" + title + "_*.pdf");
            foreach (string file in TempFiles)
            {
                File.Delete(file);
            }
            PdfPath = HttpContext.Current.Server.MapPath(PdfPath + FileName);

            Font bfNormal15 = new Font(Font.FontFamily.HELVETICA, 15, Font.NORMAL, BaseColor.BLACK);
            Font bfNormal12 = new Font(Font.FontFamily.HELVETICA, 12, Font.NORMAL, BaseColor.BLACK);
            Font bfBold15 = new Font(Font.FontFamily.HELVETICA, 15, Font.BOLD, BaseColor.BLACK);
            Font bfItalic15 = new Font(Font.FontFamily.HELVETICA, 15, Font.ITALIC, BaseColor.BLACK);
            Font bfUL15 = new Font(Font.FontFamily.HELVETICA, 15, Font.UNDERLINE, BaseColor.BLACK);
            Font bfUL12 = new Font(Font.FontFamily.HELVETICA, 12, Font.UNDERLINE, BaseColor.BLACK);
            Font bfBold12 = new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD, BaseColor.BLACK);
            Font bfNormal10 = new Font(Font.FontFamily.HELVETICA, 10, Font.NORMAL, BaseColor.BLACK);
            Font bfBold10 = new Font(Font.FontFamily.HELVETICA, 10, Font.BOLD, BaseColor.BLACK);
            Font bfItalic10 = new Font(Font.FontFamily.HELVETICA, 10, Font.ITALIC, BaseColor.BLACK);
            Font bfUL10 = new Font(Font.FontFamily.HELVETICA, 10, Font.UNDERLINE, BaseColor.BLACK);
            Font bfUL6 = new Font(Font.FontFamily.HELVETICA, 6, Font.UNDERLINE, BaseColor.BLACK);
            Font bfNormal8 = new Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, BaseColor.BLACK);
            Font bfNormal5 = new Font(Font.FontFamily.HELVETICA, 4.5f, Font.NORMAL, BaseColor.BLACK);
            Font bfNormal7 = new Font(Font.FontFamily.HELVETICA, 7, Font.NORMAL, BaseColor.BLACK);
            Font bfNormal6 = new Font(Font.FontFamily.HELVETICA, 6, Font.NORMAL, BaseColor.BLACK);
            Font bfBold8 = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.BLACK);
            Font bfBold5 = new Font(Font.FontFamily.HELVETICA, 4.5f, Font.BOLD, BaseColor.BLACK);
            Font bfBold8White = new Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.WHITE);

            Font bfItalic8 = new Font(Font.FontFamily.HELVETICA, 8, Font.ITALIC, BaseColor.BLACK);
            Font bfUL8 = new Font(Font.FontFamily.HELVETICA, 8, Font.UNDERLINE, BaseColor.BLACK);
            Font bfItalic7 = new Font(Font.FontFamily.HELVETICA, 7, Font.ITALIC, BaseColor.BLACK);
            Font bfNormal8Error = new Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, BaseColor.RED);

            //switch (title)
            //{

               
            //}

            return FileName;
        }
    }
}