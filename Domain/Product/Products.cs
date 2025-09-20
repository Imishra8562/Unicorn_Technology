using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Products")]
    public class Products:Base
    {
        [Identifier("Products_Id")]
        public int Products_Id { get; set; }
        public string Products_Code { get; set; }
        public string Products_Name { get; set; }
        public string Products_Icon { get; set; }
        public string Products_Images { get; set; }
        public string Alt_Products_Images { get; set; }
        public string Products_Description { get; set; }

    }
}
