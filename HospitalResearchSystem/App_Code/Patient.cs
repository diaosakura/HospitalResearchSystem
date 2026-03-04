using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HospitalResearchSystem.App_Code
{
    public class Patient
    {
        public int PatientID { get; set; }
        public string Name { get; set; }
        public DateTime DOB { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}