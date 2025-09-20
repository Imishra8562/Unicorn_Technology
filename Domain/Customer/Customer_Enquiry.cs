using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Customer_Enquiry")]
    public class Customer_Enquiry : Base
    {
        [Identifier("Customer_Enquiry_Id")]
        public int Customer_Enquiry_Id { get; set; }
        public string Customer_Enquiry_No { get; set; }
        public string Customer_Enquiry_Code { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
        public string Customer_Mobile_No { get; set; }
        public int FK_Product_Id { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
        public bool Is_Final_Submit { get; set; }
    }
}
