using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    
    [Table("tbl_Tutorial_Video")]
    public class Tutorial_Video : Base
    {
        [Identifier("Tutorial_Video_Id")]
        public int Tutorial_Video_Id { get; set; }
        public string Tutorial_Video_Code { get; set; }
        public string Tutorial_Video_Name { get; set; }
        public string Tutorial_Video_Link { get; set; }
        public string Description { get; set; }

    }
}
