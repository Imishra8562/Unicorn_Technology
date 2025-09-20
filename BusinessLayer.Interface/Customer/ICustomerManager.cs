using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interface
{
    public interface ICustomerManager
    {
        #region CustomerDemo

        int SaveCustomerDemo(Customer_Demo Object);
        IList<Customer_Demo_Business> GetCustomerDemo(int? Customer_Demo_Id, int? Product_Id);
        int UpdateCustomerDemo(Customer_Demo Object);
        int DeleteCustomerDemo(int Customer_Demo_Id);

        #endregion

        #region CustomerEnquiry

        int SaveCustomerEnquiry(Customer_Enquiry Object);
        IList<Customer_Enquiry> GetCustomerEnquiry(int? Customer_Enquiry_Id);
        int UpdateCustomerEnquiry(Customer_Enquiry Object);
        int DeleteCustomerEnquiry(int Customer_Enquiry_Id);

        #endregion



        #region CustomerComment
        int SaveCustomerComment(Customer_Comment Object);
        IList<Customer_Comment_Business> GetCustomerComment(int? Customer_Comment_Id, int? Blog_Id, int? Status_Id);
        int UpdateCustomerComment(Customer_Comment Object);
        int DeleteCustomerComment(int Customer_Comment_Id);
        #endregion
    }
}
