using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain    
{

    [Table("tbl_Portfolio")]
    public class Portfolio : Base
    {
        [Identifier("Portfolio_Id")]
        public int Portfolio_Id { get; set; }
        public int FK_Product_Id { get; set; }
        public string Portfolio_Code { get; set; }
        public string Portfolio_Name { get; set; }
        public string Portfolio_Image { get; set; }
        public string Description { get; set; }

    }
}
