using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Enquiry_Follow_Up_Business: Enquiry_Follow_Up
    {
        public string Customer_Enquiry_No { get; set; }
        public string Customer_Enquiry_Code { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
        public string Customer_Mobile_No { get; set; }
        public string Message { get; set; }
        public bool Is_Final_Submit { get; set; }
    }
}
