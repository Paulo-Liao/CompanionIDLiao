using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore.Sqlite;
using System.Windows.Forms;
using System.Data;
using Microsoft.Toolkit.Uwp.Notifications;
using System.Configuration;

//I used SQLite so that I could make a local DB File that doesn't need any additional downloads.

namespace CompanionIDLiao
{
    internal class PrintedIDProgram
    {
        //Connection String that sets the File Name as PrintedDB and sets the Mode as Read, Write, or Create.
        //private static String conStr = @"Data Source = file:PrintedDB.db;Mode = ReadWriteCreate";
        private static String conStr = "Data Source=10.1.1.189;Initial Catalog=LIVE8;User ID=sa;Password=#Fl00d(0ntr0L;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        //private static String conStr = ConfigurationManager.ConnectionStrings["LIVE8"].ConnectionString;

        //Creates Table and consequently the DB File.
        public void Create() {
            String createTableDB = "CREATE TABLE IF NOT EXISTS psIDInfo (PK_PrintedIDTable INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "FK_psPatRegisters INTEGER NOT NULL, " +
                "patid INTEGER NOT NULL, " +
                "bedno TEXT NOT NULL, " +
                "ptName TEXT NOT NULL, " +
                "infname TEXT, " +
                "registrydate NUMERIC NOT NULL, " +
                "pattrantype TEXT NOT NULL, " +
                "registrystatus TEXT NOT NULL, " +
                "whenPrinted NUMERIC NOT NULL);";
            try
            {
                //Allegedly automatically closes the connection if it's set at using().
                using (SqliteConnection con = new SqliteConnection(conStr))
                {
                    //Opens the connection to the SQLite DB
                    con.Open();

                    //Executes the SQLite Query
                    using (SqliteCommand com = new SqliteCommand(createTableDB, con)) {
                        com.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
            //SqliteConnection con = new SqliteConnection(conStr);
        }

        //Grabs the data of Printed ID's from the DB File.
        public DataTable? PrintedIDList(DateTime startdate, DateTime enddate) {
            try {
                Create();
                String selectPrinted = "SELECT FK_psPatRegisters, " +
                    "patid AS [Patient ID], " +
                    "ptName AS [Patient Name], " +
                    "infname AS [Companion Name], " +
                    "bedno AS [Room Number], " +
                    "registrystatus,  strftime('%Y-%m-%d %I:%M:%S %p',whenPrinted) AS [Date Printed] " +
                    "FROM psIDInfo " +
                    "WHERE whenPrinted BETWEEN '" + startdate.ToString("yyyy-MM-dd HH:mm:ss") + "' AND '" + enddate.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                DataTable dataTable = new DataTable();

                using (SqliteConnection con = new SqliteConnection(conStr)) {
                    con.Open();
                    using (SqliteCommand com = new SqliteCommand(selectPrinted, con)) {
                        dataTable.Load(com.ExecuteReader());
                    }
                }
                return dataTable;
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        //Grabs the data of Active/Inpatient Printed ID's from the DB File
        public DataTable? ActivePrintedIDList(DateTime startdate, DateTime enddate)
        {
            try
            {
                Create();
                String selectPrinted = "SELECT FK_psPatRegisters, " +
                    "patid AS [Patient ID], " +
                    "ptName AS [Patient Name], " +
                    "infname AS [Companion Name], " +
                    "bedno AS [Room Number], " +
                    "registrystatus,  strftime('%Y-%m-%d %I:%M:%S %p',whenPrinted) AS [Date Printed] " +
                    "FROM psIDInfo " +
                    "WHERE (whenPrinted BETWEEN '" + startdate.ToString("yyyy-MM-dd HH:mm:ss") + "' AND '" + enddate.ToString("yyyy-MM-dd HH:mm:ss") +
                    "') AND (pattrantype = 'I') AND (registrystatus = 'A')";
                DataTable dataTable = new DataTable();

                using (SqliteConnection con = new SqliteConnection(conStr))
                {
                    con.Open();
                    using (SqliteCommand com = new SqliteCommand(selectPrinted, con))
                    {
                        dataTable.Load(com.ExecuteReader());
                    }
                }
                return dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        //Updates the DB File so that the pattrantype and registrystatus are synchronized with the SQL Server.
        public void UpdatedPrinted() {
            try { 
                Create();
                String selectPrinted = "SELECT FK_psPatRegisters FROM psIDInfo";
                DataTable localDB = new DataTable();

                using (SqliteConnection con = new SqliteConnection(conStr))
                {
                    con.Open();
                    using (SqliteCommand com = new SqliteCommand(selectPrinted, con))
                    {
                        localDB.Load(com.ExecuteReader());
                    }
                }

                String updatePrinted = "UPDATE psIDInfo SET pattrantype = @pattrantype, " +
                    "registrystatus = @registrystatus " +
                    "WHERE FK_psPatRegisters = @FK_psPatRegisters";
                DataTable serverDB = new DataTable();
                GetInfo gi = new GetInfo();

                if (localDB.Rows.Count > 0)
                {
                    for (int i = 0; i < localDB.Rows.Count; i++)
                    {
                        serverDB = gi.GetPatStatus(Int32.Parse(localDB.Rows[i][0].ToString()));
                        if (serverDB.Rows.Count > 0)
                        {
                            using (SqliteConnection con = new SqliteConnection(conStr)) {  
                                con.Open();
                                using (SqliteCommand com = new SqliteCommand(updatePrinted, con))
                                {
                                    com.Parameters.AddWithValue("@pattrantype", serverDB.Rows[0][2].ToString());
                                    com.Parameters.AddWithValue("@registrystatus", serverDB.Rows[0][1].ToString());
                                    com.Parameters.AddWithValue("@FK_psPatRegisters", Int32.Parse(serverDB.Rows[0][0].ToString()));
                                    com.ExecuteNonQuery();
                                }
                            }
                            
                        }
                        serverDB.Clear();
                    }
                }
                localDB.Clear();
            } 
            catch (Exception ex) { 
                MessageBox.Show(ex.Message); 
            }
        }

        //Inserts data to DB File if an ID is printed.
        public void InsertPrintedID(int FK_psPatRegisters, int hospno, String bedno, String ptName, String? infname, DateTime registrydate, String pattrantype, String registrystatus) {
            try {
                Create();

                using (SqliteConnection con = new SqliteConnection(conStr))
                {
                    con.Open();
                    int countIfExist = 0;

                    String ifExist = "SELECT COUNT(FK_psPatRegisters) FROM psIDInfo WHERE FK_psPatRegisters = " + FK_psPatRegisters;
                    using (SqliteCommand com = new SqliteCommand(ifExist, con)) {
                        countIfExist = Convert.ToInt32(com.ExecuteScalar());
                    }

                    if (countIfExist <= 0)
                    {
                        String insertPrinted = "INSERT INTO psIDInfo " +
                            "(FK_psPatRegisters, hospno, bedno, ptName, infname, registrydate, pattrantype, registrystatus, whenPrinted) " +
                            "VALUES (@FK_psPatRegisters, @hospno, @bedno, @ptName, @infname, @registrydate, @pattrantype, @registrystatus, @whenPrinted)";
                        using (SqliteCommand com = new SqliteCommand(insertPrinted, con))
                        {
                            com.Parameters.AddWithValue("@FK_psPatRegisters", FK_psPatRegisters);
                            com.Parameters.AddWithValue("@hospno", hospno);
                            com.Parameters.AddWithValue("@bedno", bedno);
                            com.Parameters.AddWithValue("@ptName", ptName);
                            com.Parameters.AddWithValue("@infname", infname);
                            com.Parameters.AddWithValue("@registrydate", registrydate);
                            com.Parameters.AddWithValue("@pattrantype", pattrantype);
                            com.Parameters.AddWithValue("@registrystatus", registrystatus);
                            com.Parameters.AddWithValue("@whenPrinted", DateTime.Now);
                            com.ExecuteNonQuery();
                        }
                    }
                }
            } 
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
