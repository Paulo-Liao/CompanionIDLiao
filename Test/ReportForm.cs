using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO.Pipelines;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompanionIDLiao
{
    public partial class ReportForm : Form
    {
        private static DataSet1TableAdapters.PrintedIDTableAdapter ids = new CompanionIDLiao.DataSet1TableAdapters.PrintedIDTableAdapter();
        private PrintedIDProgram pip = new PrintedIDProgram();
        private DataTable patTbl = new DataTable();
        private String prntr;
        private int regNo;
        public ReportForm(int regNo, String prntr)
        {
            InitializeComponent();
            this.regNo = regNo;
            this.prntr = prntr;
            PrintDocument pd = new PrintDocument();
            reportViewerFront.Dock = DockStyle.Fill;
            reportViewerFront.SetDisplayMode(DisplayMode.PrintLayout);
            Controls.Add(reportViewerFront);
            this.Text = prntr;
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            GetInfo getInfo = new GetInfo();
            patTbl = getInfo.GetPatientInfo(regNo);
            Report.LoadFront(reportViewerFront.LocalReport, regNo);
            //Report.LoadBack(reportViewerBack.LocalReport);
            reportViewerFront.RefreshReport();
            //base.OnLoad(e);
        }
        private void reportViewerFront_PrintingBegin(object sender, ReportPrintEventArgs e)
        {
            e.Cancel = true;
            Report.PrintToPrinter(reportViewerFront.LocalReport, 
                //reportViewerBack.LocalReport, 
                e.PrinterSettings.PrinterName, regNo);
            /*if (!(ids.IfPatExists(regNo) > 0))
            {
                ids.InsertPrintedID(
                    regNo,
                    patTbl.Rows[0][1].ToString(),
                    patTbl.Rows[0][0].ToString(),
                    patTbl.Rows[0][2].ToString(),
                    DateTime.Parse(patTbl.Rows[0][6].ToString()),
                    patTbl.Rows[0][10].ToString(),
                    patTbl.Rows[0][9].ToString()
                    );
            }*/
            pip.InsertPrintedID(regNo,
                int.Parse(patTbl.Rows[0][11].ToString()),
                patTbl.Rows[0][1].ToString(),
                patTbl.Rows[0][0].ToString(),
                patTbl.Rows[0][2].ToString(),
                DateTime.Parse(patTbl.Rows[0][6].ToString()),
                patTbl.Rows[0][10].ToString(),
                patTbl.Rows[0][9].ToString()
                );
        }
    }
}
