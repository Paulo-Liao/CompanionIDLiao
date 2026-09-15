using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace CompanionIDLiao
{
    //This is to get the information from SQL Server.
    internal class GetInfo
    {
        //Might have to change this later for better security.
        //I put in a filler Data Source, Catalog, and Password.
        private static String conStr = "Data Source=192.168.1.1;Initial Catalog=LiveDB;User ID=sa;Password=password;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        //private static String conStr = ConfigurationManager.ConnectionStrings["LiveDB"].ConnectionString;

        //Gets all inpatient and active data.
        public DataTable GetAllPatients()
        {
            DataTable dt = new DataTable();
            String qry = "select a.registrydate, dbo.udf_GetFullName(a.FK_emdPatients) as ptName, " +
                "b.infname, dbo.udf_GetRelationship(b.infrelationship) as infrelation, " +
                "(select bedno from vwReportInpatientMstrList where PK_psPatRegisters = a.PK_psPatRegisters)crntbedno, " +
                "dbo.udf_GetNurseStation(b.FK_mscNrstation) as nrStation, dbo.udf_GetAttendingDoctors(a.PK_psPatRegisters) as dctrs, " +
                "a.PK_psPatRegisters, d.lastname, d.firstname, d.middlename, d.birthdate, a.hospno, c.patid " +
                "from psPatRegisters as a " +
                "left join psAdmissions as b on a.PK_psPatRegisters = b.FK_psPatRegisters " +
                "left join emdPatients as c on a.FK_emdPatients = c.PK_emdPatients " +
                "left join psPersonaldata as d on a.FK_emdPatients = d.PK_psPersonalData " +
                "where a.pattrantype = 'I' and a.registrystatus = 'A' " +
                "order by a.registrydate desc";
            SqlConnection con = new SqlConnection(conStr);
            //List<Patient> list = new List<Patient>();

            con.Open();
            //SqlCommand sc = new SqlCommand(qry, con);
            //SqlDataReader sdr = sc.ExecuteReader();
            SqlDataAdapter da = new SqlDataAdapter(qry, conStr);
            da.Fill(dt);
            con.Close();
            return dt;
        }

        //Gets specific patients' data.
        public DataTable GetPatientInfo(int regNo)
        {
            DataTable dt = new DataTable();
            String qry = "select dbo.udf_GetFullName(a.FK_emdPatients) as ptName, " +
                "(select bedno from vwReportInpatientMstrList where PK_psPatRegisters = a.PK_psPatRegisters)crntbedno, " +
                "b.infname, dbo.udf_GetRelationship(b.infrelationship) as infrelation, " +
                "dbo.udf_GetNurseStation(b.FK_mscNrstation) as nrStation, " +
                "dbo.udf_GetAttendingDoctors(a.PK_psPatRegisters) as dctrs, " +
                "a.registrydate, d.birthdate, a.PK_psPatRegisters, a.registrystatus, a.pattrantype, a.hospno, c.patid " +
                "from psPatRegisters as a " +
                "left join psAdmissions as b on a.PK_psPatRegisters = b.FK_psPatRegisters " +
                "left join emdPatients as c on a.FK_emdPatients = c.PK_emdPatients " +
                "left join psPersonaldata as d on a.FK_emdPatients = d.PK_psPersonalData " +
                "where a.PK_psPatRegisters = " + regNo;

            SqlConnection con = new SqlConnection(conStr);
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(qry, conStr);
            da.Fill(dt);
            con.Close();
            return dt;
        }

        //Gets Registry Tracking No., Registry Status (If Active, May-Go-Home, etc.), and Patient Transaction Type (If Inpatient, etc.).
        public DataTable GetPatStatus(int regNo) { 
            DataTable dt = new DataTable();
            String qry = "SELECT PK_psPatRegisters, registrystatus, pattrantype " +
                "FROM psPatRegisters WHERE PK_psPatRegisters = " + regNo;
            SqlConnection con = new SqlConnection(conStr);
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(qry,conStr);
            da.Fill(dt);
            con.Close();
            return dt;
        }
    }
}
