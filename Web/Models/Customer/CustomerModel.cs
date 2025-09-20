
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Models
{
    public class CustomerModel
    {
        public Customer_Demo_Business CustomerDemo_Business_Obj { get; set; }
        public Customer_Demo CustomerDemo_Obj { get; set; }
        public IList<Customer_Demo_Business> List_CustomerDemo_Obj { get; set; }

        public Product Product_Obj { get; set; }
        public IList<Product> List_Product_Obj { get; set; }

        public Customer_Enquiry CustomerEnquiry_Obj { get; set; }
        public IList<Customer_Enquiry> List_CustomerEnquiry_Obj { get; set; }


        public Customer_Comment_Business CustomerComment_Business_Obj { get; set; }
        public Customer_Comment CustomerComment_Obj { get; set; }
        public IList<Customer_Comment_Business> List_CustomerComment_Obj { get; set; }

    }
}