using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Enquiry_Follow_Up")]
    public class Enquiry_Follow_Up : Base
    {
        [Identifier("Enquiry_Follow_Up_Id")]
        public int Enquiry_Follow_Up_Id { get; set; }
        public string Enquiry_Follow_Up_Code { get; set; }
        public int FK_Customer_Enquiry_Id { get; set; }
        public string Enquiry_Follow_Up_By { get; set; }       
        public string Description { get; set; }        
       
    }
}
