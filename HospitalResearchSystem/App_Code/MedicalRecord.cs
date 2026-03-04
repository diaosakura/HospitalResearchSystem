using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HospitalResearchSystem.App_Code
{
    public class MedicalRecord
    {
        public int RecordID { get; set; }
        public int PatientID { get; set; }
        public DateTime UploadTime { get; set; }
        public int UploadedBy { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int FileSize { get; set; }
        public string Description { get; set; }
        public string Diagnosis { get; set; }
        public bool IsDeidentified { get; set; }
        public int? DeidentifiedID { get; set; }

        // 关联属性（可选）
        public Patient PatientInfo { get; set; }
        public User UploadedByUser { get; set; }
    }
}