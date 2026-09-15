using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Test
{
    internal class ReportItem
    {
        public String roomNo { get; set; }
        public String patName { get; set; }
        public String station { get; set; }
        public String doctor { get; set; }
        public String rDate { get; set; }
        public String bday { get; set; }
    }
}
