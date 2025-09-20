using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
  public class Product_Overview_Business: Product_Overview
    {
        public string Products_Name { get; set; }
        public string Products_Images { get; set; }
        public string Alt_Products_Images { get; set; }
        public string Products_Description { get; set; }
    }
}
