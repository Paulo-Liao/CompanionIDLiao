using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanionIDLiao
{
    class Report
    {
        private static NotifyIcon TrayIcon = new NotifyIcon();
        private static String? ptName = null;
        public static void LoadFront(LocalReport report, int regNo)
        {
            GetInfo getInfo = new GetInfo();
            DataTable patTbl = getInfo.GetPatientInfo(regNo);

            ptName = patTbl.Rows[0][0].ToString();

            ReportParameter[] param = new[]
            {
                new ReportParameter("roomNo", patTbl.Rows[0][1].ToString()),
                new ReportParameter("patName", patTbl.Rows[0][0].ToString()),
                new ReportParameter("station", patTbl.Rows[0][4].ToString()),
                new ReportParameter("patid", patTbl.Rows[0][12].ToString()),
                new ReportParameter("rDate", patTbl.Rows[0][6].ToString()),
                new ReportParameter("doctor", patTbl.Rows[0][5].ToString()),
                new ReportParameter("bday", patTbl.Rows[0][7].ToString())
            };
            using FileStream fs = new FileStream("comid3.rdlc", FileMode.Open, FileAccess.ReadWrite);
            report.LoadReportDefinition(fs);
            report.SetParameters(param);
        }
        /*public static void LoadBack(LocalReport report)
        {
            GetInfo getInfo = new GetInfo();
            using FileStream fs = new FileStream("comidback1wenn.rdlc", FileMode.Open, FileAccess.Read);
            report.LoadReportDefinition(fs);
        }*/

        public static void PrintToPrinter(LocalReport reportFront, 
            //LocalReport reportBack, 
            string prntr, int regNo)
        {
            PageSettings pageSettings = new PageSettings();
            pageSettings.PaperSize = reportFront.GetDefaultPageSettings().PaperSize;
            pageSettings.Landscape = reportFront.GetDefaultPageSettings().IsLandscape;
            pageSettings.Margins = reportFront.GetDefaultPageSettings().Margins;
            pageSettings.PrinterSettings.PrinterName = prntr;

            GetInfo getInfo = new GetInfo();
            DataTable patTbl = getInfo.GetPatientInfo(regNo);

            Print(reportFront, 
                //reportBack, 
                pageSettings);

            PrintedIDProgram pip = new PrintedIDProgram();
            //Inserts data of printed ID into local DB File.
            pip.InsertPrintedID(regNo,
                int.Parse(patTbl.Rows[0][12].ToString()),
                patTbl.Rows[0][1].ToString(),
                patTbl.Rows[0][0].ToString(),
                patTbl.Rows[0][2].ToString(),
                DateTime.Parse(patTbl.Rows[0][6].ToString()),
                patTbl.Rows[0][10].ToString(),
                patTbl.Rows[0][9].ToString()
                );
        }

        public static void Print(LocalReport reportFront, 
            //LocalReport reportBack, 
            PageSettings pageSettings)
        {
            TrayIcon.Icon = SystemIcons.Information;
            TrayIcon.Text = "TrayIcon";
            TrayIcon.Visible = true;

            string deviceInfo =
                $@"<DeviceInfo>
                    <OutputFormat>EMF</OutputFormat>
                    <PageWidth>{pageSettings.PaperSize.Width * 100}in</PageWidth>
                    <PageHeight>{pageSettings.PaperSize.Height * 100}in</PageHeight>
                    <MarginTop>{pageSettings.Margins.Top * 100}in</MarginTop>
                    <MarginLeft>{pageSettings.Margins.Left * 100}in</MarginLeft>
                    <MarginRight>{pageSettings.Margins.Right * 100}in</MarginRight>
                    <MarginBottom>{pageSettings.Margins.Bottom * 100}in</MarginBottom>
                </DeviceInfo>";
            Warning[] warnings;
            var streams = new List<Stream>();
            var pageIndex = 0;
            reportFront.Render("Image", deviceInfo,
                (name, fileNameExtension, encoding, mimeType, willSeek) =>
                {
                    MemoryStream stream = new MemoryStream();
                    streams.Add(stream);
                    return stream;
                }, out warnings);
            //test
            /*reportBack.Render("Image", deviceInfo,
                (name, fileNameExtension, encoding, mimeType, willSeek) =>
                {
                    MemoryStream stream = new MemoryStream();
                    streams.Add(stream);
                    return stream;
                }, out warnings);
            */
            //
            foreach (Stream stream in streams)
                stream.Position = 0;
            if (streams == null || streams.Count == 0)
                throw new Exception("No stream to print.");

            // Print the report using a PrintDocument
            using (PrintDocument printDocument = new PrintDocument())
            {
                printDocument.DefaultPageSettings = pageSettings;
                printDocument.PrinterSettings.PrinterName = pageSettings.PrinterSettings.PrinterName;
                if (!printDocument.PrinterSettings.IsValid)
                    throw new Exception("Can't find the default printer.");
                else
                {
                    printDocument.PrintPage += (sender, e) =>
                    {
                        Metafile pageImage = new Metafile(streams[pageIndex]);
                        Rectangle adjustedRect = new Rectangle(e.PageBounds.Left - (int)e.PageSettings.HardMarginX, e.PageBounds.Top - (int)e.PageSettings.HardMarginY, e.PageBounds.Width, e.PageBounds.Height);
                        e.Graphics.FillRectangle(Brushes.White, adjustedRect);
                        e.Graphics.DrawImage(pageImage, adjustedRect);
                        pageIndex++;
                        e.HasMorePages = (pageIndex < streams.Count);
                        e.Graphics.DrawRectangle(Pens.Red, adjustedRect);
                    };
                    printDocument.EndPrint += (Sender, e) =>
                    {
                        if (streams != null)
                        {
                            foreach (Stream stream in streams)
                                stream.Close();
                            streams = null;
                        }
                    };

                    printDocument.Print();

                    TrayIcon.BalloonTipIcon = ToolTipIcon.Info;
                    TrayIcon.BalloonTipTitle = "Printed!";

                    if(ptName == null)
                        TrayIcon.BalloonTipText = "ID has been printed!";
                    else
                        TrayIcon.BalloonTipText = ptName + "'s ID has been printed!";

                    TrayIcon.ShowBalloonTip(1000);
                }
            }
        }
    }
}
