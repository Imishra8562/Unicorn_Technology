using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Software_Feature_Module")]
    public class Software_Feature_Module : Base
    {
        [Identifier("Software_Feature_Module_Id")]
        public int Software_Feature_Module_Id { get; set; }
        public string Software_Feature_Module_Code { get; set; }
        public int FK_Products_Id { get; set; }
        public string Software_Feature_Module_Heading { get; set; }
        public string Software_Feature_Module_Icon { get; set; }
    }
}
