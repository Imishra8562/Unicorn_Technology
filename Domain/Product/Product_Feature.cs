using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Product_Feature")]
    public class Product_Feature : Base
    {
        [Identifier("Product_Feature_Id")]
        public int Product_Feature_Id { get; set; }
        public string Product_Feature_Code { get; set; }
        public int FK_Products_Id { get; set; }
        public string Product_Feature_Description { get; set; }
    }
}
