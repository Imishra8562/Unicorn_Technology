using BusinessLayer.Interface;
using DataLayer;
using Domain;
using System;
using System.Collections.Generic;
using System.Data;

namespace BusinessLayer
{
    public class CustomerManager : ICustomerManager
    {
        #region CustomerDemo

        public int SaveCustomerDemo(Customer_Demo Object)
        {
            int Id = 0;

            try
            {
                CustomerDemo_Repository db = new CustomerDemo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Customer_Demo_Business> GetCustomerDemo(int? Customer_Demo_Id, int? Product_Id)
        {
            IList<Customer_Demo_Business> ListObj = new List<Customer_Demo_Business>();
            try
            {
                CustomerDemo_Repository db = new CustomerDemo_Repository();
                ListObj = db.ListCustomerDemo(Customer_Demo_Id, Product_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }

        public int UpdateCustomerDemo(Customer_Demo Object)
        {
            int Id = 0;

            try
            {
                CustomerDemo_Repository db = new CustomerDemo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteCustomerDemo(int Customer_Demo_Id)
        {
            int Id = 0;

            try
            {
                CustomerDemo_Repository db = new CustomerDemo_Repository();
                Id = db.Delete(Customer_Demo_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        #endregion

        #region CustomerEnquiry

        public int SaveCustomerEnquiry(Customer_Enquiry Object)
        {
            int Id = 0;

            try
            {
                CustomerEnquiry_Repository db = new CustomerEnquiry_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Customer_Enquiry> GetCustomerEnquiry(int? Customer_Enquiry_Id)
        {
            IList<Customer_Enquiry> ListObj = new List<Customer_Enquiry>();
            try
            {
                CustomerEnquiry_Repository db = new CustomerEnquiry_Repository();
                DataSet ds = db.List(Customer_Enquiry_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Customer_Enquiry>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }

        public int UpdateCustomerEnquiry(Customer_Enquiry Object)
        {
            int Id = 0;

            try
            {
                CustomerEnquiry_Repository db = new CustomerEnquiry_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteCustomerEnquiry(int Customer_Enquiry_Id)
        {
            int Id = 0;

            try
            {
                CustomerEnquiry_Repository db = new CustomerEnquiry_Repository();
                Id = db.Delete(Customer_Enquiry_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        #endregion

        #region CustomerComment
        public int SaveCustomerComment(Customer_Comment Object)
        {
            int Id = 0;

            try
            {
                CustomerComment_Repository db = new CustomerComment_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Customer_Comment_Business> GetCustomerComment(int? Customer_Comment_Id, int? Blog_Id, int? Status_Id)
        {
            IList<Customer_Comment_Business> ListObj = new List<Customer_Comment_Business>();
            try
            {
                CustomerComment_Repository db = new CustomerComment_Repository();
                ListObj = db.ListCustomerComment(Customer_Comment_Id, Blog_Id, Status_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateCustomerComment(Customer_Comment Object)
        {
            int Id = 0;

            try
            {
                CustomerComment_Repository db = new CustomerComment_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteCustomerComment(int Customer_Comment_Id)
        {
            int Id = 0;

            try
            {
                CustomerComment_Repository db = new CustomerComment_Repository();
                Id = db.Delete(Customer_Comment_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

    }
}
