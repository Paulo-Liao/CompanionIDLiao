using Microsoft.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompanionIDLiao
{

    public partial class IDInfoForm : Form
    {
        //Initializes ReportViewer for Front and Back.
        private readonly ReportViewer reportViewerFront = new ReportViewer();
        private readonly ReportViewer reportViewerBack = new ReportViewer();
        private int regNo;
        private DataTable patTbl = new DataTable();
        private String prntr;

        public IDInfoForm(String regNo, String prntr)
        {
            InitializeComponent();
            this.regNo = int.Parse(regNo);
            this.prntr = prntr;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            //GetInfo.cs that gets the information from the SQL Server
            GetInfo getInfo = new GetInfo();
            //Loads up the patTbl DataTable so that it can pass the data to other forms.
            patTbl = getInfo.GetPatientInfo(regNo);

            //ptName
            textBox1.Text = patTbl.Rows[0][0].ToString();
            //crntbedno
            textBox2.Text = patTbl.Rows[0][1].ToString();
            //infname
            textBox3.Text = patTbl.Rows[0][2].ToString();
            //infrelation
            textBox4.Text = patTbl.Rows[0][3].ToString();
            //nrStation
            textBox5.Text = patTbl.Rows[0][4].ToString();
            //dctrs
            textBox6.Text = patTbl.Rows[0][5].ToString();
            //registrydate
            //patTbl.Rows[0][6].ToString()
            //birthdate
            //patTbl.Rows[0][7].ToString()
            //PK_psPatRegisters
            //patTbl.Rows[0][8].ToString()
            //registrystatus
            //patTbl.Rows[0][9].ToString()
            //pattrantype
            //patTbl.Rows[0][10].ToString()
            //hospno
            //patTbl.Rows[0][11].ToString()
            //patid
            textBox7.Text = patTbl.Rows[0][12].ToString();
        }

        //Preview button to show Report.
        private void button1_Click(object sender, EventArgs e)
        {
            new ReportForm(regNo, prntr).ShowDialog();
        }

        //Direct to printing. Uses the prntr to know which printer to use.
        private void button2_Click(object sender, EventArgs e)
        {
            //Initializes and loads data unto comid3.rdlc
            Report.LoadFront(reportViewerFront.LocalReport, regNo);

            //Initializes comidback1wenn.rdlc
            //Report.LoadBack(reportViewerBack.LocalReport);
            //^^ Took this out for a bit.

            //Brings both together and tries to use Duplex (printer setting that prints both front and back.
            Report.PrintToPrinter(reportViewerFront.LocalReport,
                //reportViewerBack.LocalReport, 
                prntr, regNo);
        }
    }
}
