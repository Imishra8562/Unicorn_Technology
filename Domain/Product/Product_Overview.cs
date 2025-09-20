using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Product_Overview")]
    public class Product_Overview: Base
    {
        [Identifier("Product_Overview_Id")]
        public int Product_Overview_Id { get; set; }
        public string Product_Overview_Code { get; set; }
        public int FK_Products_Id { get; set; }
        public string Product_Overview_Heading { get; set; }
        public string Product_Overview_Description { get; set; }
        public string Product_Overview_Logo { get; set; }
    }
}
