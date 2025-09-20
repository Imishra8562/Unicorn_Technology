using System;


namespace Domain
{
 
    [Table("tbl_Customer_Demo")]
    public class Customer_Demo : Base
    {
        [Identifier("Customer_Demo_Id")]
        public int Customer_Demo_Id { get; set; }
        public string Customer_Demo_No { get; set; }
        public string Customer_Demo_Code { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
        public string Customer_Mobile_No { get; set; }
        public int FK_Product_Id { get; set; }
        public DateTime? Demo_Date { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
        public bool Is_Final_Submit { get; set; }

    }
}
