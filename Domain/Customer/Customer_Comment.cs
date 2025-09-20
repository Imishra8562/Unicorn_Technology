using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Customer_Comment")]
    public class Customer_Comment : Base
    {
        [Identifier("Customer_Comment_Id")]
        public int Customer_Comment_Id { get; set; }
        public string Customer_Comment_Code { get; set; }
        public int FK_Blog_Id { get; set; }
        public int FK_Status_Id { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
    }
}
