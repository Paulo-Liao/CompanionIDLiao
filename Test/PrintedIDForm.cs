using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Printing;
using System.IO.Pipelines;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CompanionIDLiao
{
    public partial class PrintedIDForm : Form
    {
        //Global variable so that the functions can share them and pass data around.
        private String prntr;
        private PrintedIDProgram pip = new PrintedIDProgram();
        public PrintedIDForm(String prntr)
        {
            InitializeComponent();
            this.prntr = prntr;
        }
        private void PrintedIDForm_Load(object sender, EventArgs e)
        {
            //Creates DB File if it doesn't exist.
            pip.Create();
            //Updates Registration Status and Patient Transaction Type from SQL to DB File.
            pip.UpdatedPrinted();

            //Sets first DateTimePicker as Today, 6 AM.
            dateTimePicker1.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 6, 0, 0);
            //Sets first DateTimePicker as Today, 6 PM.
            dateTimePicker2.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 18, 0, 0);
            
            //Populates DataGridView with data from DB File.
            dataGridView1.DataSource = pip.PrintedIDList(dateTimePicker1.Value, dateTimePicker2.Value);

            //ID Section of Table.
            DataGridViewTextBoxColumn ID = new DataGridViewTextBoxColumn();
            ID.Name = "ID";
            ID.HeaderText = "ID";
            ID.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns.Insert(0, ID);
            dataGridView1.Columns[0].Width = 30;

            //Registration Status Section of Table.
            DataGridViewTextBoxColumn longregstatus = new DataGridViewTextBoxColumn();
            longregstatus.Name = "longreg";
            longregstatus.HeaderText = "Registration Status";
            dataGridView1.Columns.Add(longregstatus);

            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                //Populates ID column with numbers 1 to n.
                r.Cells["ID"].Value = r.Index + 1;

                //Converts Registry Status from short char to long string.
                switch (r.Cells["registrystatus"].Value.ToString())
                {
                    case "A":
                        r.Cells["longreg"].Value = "Active";
                        break;
                    case "M":
                        r.Cells["longreg"].Value = "May-Go-Home";
                        break;
                    case "D":
                        r.Cells["longreg"].Value = "Discharged";
                        break;
                    default:
                        r.Cells["longreg"].Value = "N/A";
                        break;
                }
            }

            //Changes Header Text for Registry Tracking No. Column.
            dataGridView1.Columns["FK_psPatRegisters"].HeaderText = "Registry Number";

            //Disables visibility for short char Registration Status because otherwise both it and the long string one is visible.
            dataGridView1.Columns["registrystatus"].Visible = false;
        }

        //Refresh Button that also functions as an Enter button.
        private void button1_Click(object sender, EventArgs e)
        {
            //If the checkbox isn't ticked, it'll show all Printed ID's, otherwise it only shows the ones that are still Active and an Inpatient.
            if (!checkBox1.Checked)
                dataGridView1.DataSource = pip.PrintedIDList(dateTimePicker1.Value, dateTimePicker2.Value);

            else
                dataGridView1.DataSource = pip.ActivePrintedIDList(dateTimePicker1.Value, dateTimePicker2.Value);

            //Does the same as in Form Load.
            foreach (DataGridViewRow r in dataGridView1.Rows)
            {
                r.Cells["ID"].Value = r.Index + 1;
                switch (r.Cells["registrystatus"].Value.ToString())
                {
                    case "A":
                        r.Cells["longreg"].Value = "Active";
                        break;
                    case "M":
                        r.Cells["longreg"].Value = "May-Go-Home";
                        break;
                    case "D":
                        r.Cells["longreg"].Value = "Discharged";
                        break;
                    default:
                        r.Cells["longreg"].Value = "N/A";
                        break;
                }
            }

        }

        //Print button click that passes data to IDInfoForm
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                new IDInfoForm(dataGridView1.SelectedRows[0].Cells["FK_psPatRegisters"].Value.ToString(), prntr).ShowDialog();
            }
            else
                MessageBox.Show("No Row Selected!", "Row Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        //Double-click that passes data to IDInfoForm
        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                if (dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString() != "" && dataGridView1.Rows[e.RowIndex].Cells[7].Value.ToString() != null)
                {
                    new IDInfoForm(dataGridView1.SelectedRows[0].Cells["FK_psPatRegisters"].Value.ToString(), prntr).ShowDialog();
                }
                else
                {
                    MessageBox.Show("No Registry Tracking Number!", "Registry Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
