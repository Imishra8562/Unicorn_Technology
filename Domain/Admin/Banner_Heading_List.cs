using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Banner_Heading_List")]
    public class Banner_Heading_List : Base
    {
        [Identifier("Banner_Id")]
        public int Banner_Heading_List_Id { get; set; }
        public string Banner_Heading_List_Code { get; set; }
        public int FK_Banner_Id { get; set; }
        public string List_Name { get; set; }
    }
}
