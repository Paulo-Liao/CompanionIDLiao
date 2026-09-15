using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace CompanionIDLiao
{
    /*public class Patient
    {
        public required String regDate {  get; set; }
        public required String ptName { get; set; }
        public required String infName { get; set; }
        public required String infRel {  get; set; }
        public required String bedNo { get; set; }
        public required String nrStn { get; set; }
        public required String dctr {  get; set; }
        public int RegNo { get; set; }
        public required String ptLast { get; set; }
        public required String ptFrst { get; set; }
        public required String ptMid { get; set; }
        public required String ptBday { get; set; }
        public required String hospNo { get; set; }

    }*/
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.  
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}