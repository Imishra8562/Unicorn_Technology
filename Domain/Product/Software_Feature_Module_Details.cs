using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Software_Feature_Module_Details")]
    public class Software_Feature_Module_Details : Base
    {
        [Identifier("Software_Feature_Module_Details_Id")]
        public int Software_Feature_Module_Details_Id { get; set; }
        public string Software_Feature_Module_Details_Code { get; set; }
        public int FK_Software_Feature_Module_Id { get; set; }
        public string Feature_Name{ get; set; }

    }
}
