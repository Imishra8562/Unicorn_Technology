using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Home_Page_Seo")]
    public class Home_Page_Seo : Base
    {
        [Identifier("Home_Page_Seo_Id")]
        public int Home_Page_Seo_Id { get; set; }
        public string Home_Page_Seo_Code { get; set; }
        public string Page_Title { get; set; }
        public string Keyword { get; set; }
        public string Description { get; set; }
        public string Og_Title { get; set; }
        public string Og_Image { get; set; }
        public string Alt_Og_Image { get; set; }
        public string Og_Description { get; set; }
    }
}
