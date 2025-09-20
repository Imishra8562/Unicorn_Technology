using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Demo_Follow_Up_Business : Demo_Follow_Up
    {
        public string Customer_Demo_No { get; set; }
        public string Customer_Demo_Code { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
        public string Customer_Mobile_No { get; set; }
        public int FK_Product_Id { get; set; }
        public DateTime? Demo_Date { get; set; }
        public string Message { get; set; }
        public bool Is_Final_Submit { get; set; }
    }
}
