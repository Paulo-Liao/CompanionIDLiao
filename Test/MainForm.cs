using CompanionIDLiao;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Threading.Tasks;
using System.Drawing.Printing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

//This is the first Form the users see.
namespace CompanionIDLiao
{
    public partial class MainForm : Form
    {
        //Global variable so that the functions can share them and pass data around.
        private DataTable patTbl = new DataTable();
        private String? prntr;
        public MainForm()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            //GetInfo.cs that gets the information from the SQL Server
            GetInfo getInfo = new GetInfo();
            //Loads up the patTbl DataTable so that it can pass the data to other forms.
            patTbl = getInfo.GetAllPatients();
            dataGridView1.DataSource = patTbl;

            //Styling of Grid
            for (int x = 0; x < dataGridView1.ColumnCount; x++)
            {
                dataGridView1.Columns[x].Width = 135;
            }
            dataGridView1.Columns[0].HeaderText = "REGISTRY DATE";
            dataGridView1.Columns[1].HeaderText = "PATIENT NAME";
            dataGridView1.Columns[2].HeaderText = "INFORMANT NAME";
            dataGridView1.Columns[3].HeaderText = "RELATIONSHIP";
            dataGridView1.Columns[4].HeaderText = "ROOM NUMBER";
            dataGridView1.Columns[5].HeaderText = "NURSE STATION";
            dataGridView1.Columns[6].HeaderText = "DOCTOR";
            dataGridView1.Columns[7].HeaderText = "REGISTRATION NUMBER";
            dataGridView1.Columns[8].HeaderText = "LAST NAME";
            dataGridView1.Columns[9].HeaderText = "FIRST NAME";
            dataGridView1.Columns[10].HeaderText = "MIDDLE NAME";
            dataGridView1.Columns[11].HeaderText = "BIRTH DATE";
            dataGridView1.Columns[12].HeaderText = "HOSPITAL NUMBER";
            dataGridView1.Columns[13].HeaderText = "PATIENT I.D.";

            //Gets the default printer from the computer.
            PrintDocument pd = new PrintDocument();
            String dftlPrntr = pd.PrinterSettings.PrinterName;
            //Puts the default printer into prntr String.
            prntr = pd.PrinterSettings.PrinterName;
            //Populates the ComboBox (The dropbox thingamajig).
            foreach (String prntName in PrinterSettings.InstalledPrinters)
            {
                comboBox1.Items.Add(prntName);
                //Sets the index of the dropbox to point to the default printer.
                if (dftlPrntr.Contains(prntName))
                {
                    comboBox1.SelectedIndex = comboBox1.Items.IndexOf(prntName);
                }
            }
        }

        //Exit button.
        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        //View list of Printed ID's.
        private void button4_Click(object sender, EventArgs e)
        {
            new PrintedIDForm(prntr).ShowDialog();
        }

        //Each time user types in the search bar, filters Table to look for Patient or Bed Number.
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            patTbl.DefaultView.RowFilter = "ptName LIKE '%" + textBox1.Text + "%' OR crntbedno LIKE '%" + textBox1.Text + "%'";
        }

        //Refresh Button.
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = null;
            this.Invalidate();
            this.Refresh();
        }

        //Print ID Button, passes info to IDInfoForm.
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                new IDInfoForm(dataGridView1.SelectedRows[0].Cells[7].Value.ToString(), prntr).ShowDialog();
            }
            else
            {
                MessageBox.Show("No Row Selected!", "Row Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Whenever the dropbox is changed, changes Global variable prntr to whatever is selected.
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            prntr = comboBox1.Text;
        }

        //Same as Print ID button, but double clicking the cell/row instead.
        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                if (dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString() != "" && dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString() != null)
                {
                    new IDInfoForm(dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString(), prntr).ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Registry Tracking Number!", "Registry Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
