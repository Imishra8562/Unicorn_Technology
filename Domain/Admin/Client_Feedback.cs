using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{

    [Table("tbl_Client_Feedback")]
    public class Client_Feedback : Base
    {
        [Identifier("Client_Feedback_Id")]
        public int Client_Feedback_Id { get; set; }
        public string Client_Feedback_Code { get; set; }
        public string Client_Name { get; set; }
        public string Client_Organization { get; set; }
        public string Client_Description { get; set; }
        public string Client_Logo { get; set; }
        public decimal? Rating { get; set; }

    }
}
