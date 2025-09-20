using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
   public class Product_Feature_Business : Product_Feature
    {
        public string Products_Name { get; set; }
        public string Products_Images { get; set; }
        public string Alt_Products_Images { get; set; }
        public string Products_Description { get; set; }
    }
}
