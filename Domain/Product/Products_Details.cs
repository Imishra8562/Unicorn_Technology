using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    [Table("tbl_Products_Details")]
    public class Products_Details : Base
    {
        [Identifier("Products_Details_Id")]
        public int Products_Details_Id { get; set; }
        public string Products_Details_Code { get; set; }
        public int FK_Products_Id { get; set; }
        public string Product_Heading { get; set; }
        public string Product_Description { get; set; }
        public string Banner_Images_1 { get; set; }
        public string Alt_Banner_Images { get; set; }
        public string About_Product_1 { get; set; }
        public string About_Product_2 { get; set; }
        public string About_Product_Images_1 { get; set; }
        public string Alt_About_Product_Images_1 { get; set; }
        public string About_Product_Images_2 { get; set; }
        public string Alt_About_Product_Images_2 { get; set; }
        public string Overview_Heading { get; set; }
        public string Overview_Description { get; set; }
        public string Demo_Description { get; set; }
        public string Feature_Heading { get; set; }
        public string Feature_Description_1 { get; set; }
        public string Feature_Description_2 { get; set; }
        public string Feature_Images_1 { get; set; }
        public string Alt_Feature_Images_1 { get; set; }
        public string Feature_Images_2 { get; set; }
        public string Alt_Feature_Images_2 { get; set; }
        public string Feature_Module_Heading { get; set; }
        public string Feature_Module_Description { get; set; }
        public string Seo_Keyword { get; set; }
        public string Seo_Description { get; set; }
        public string Og_Images { get; set; }
        public string Alt_Og_Images { get; set; }
        public string Og_Title { get; set; }
        public string Page_Link { get; set; }
        public string Page_Title { get; set; }
        public string Og_Description { get; set; }
    }
}
