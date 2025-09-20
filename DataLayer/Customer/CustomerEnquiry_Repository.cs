using Domain;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class CustomerEnquiry_Repository : BaseRepository<Customer_Enquiry>
    {
        public IList<Customer_Enquiry_Business> ListCustomerDemo(int? Customer_Enquiry_Id, int? Product_Id)
        {
            IList<Customer_Enquiry_Business> List_Obj = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Customer_Enquiry");
                DataSet dataSet = new DataSet();

                var Customer_EnquiryId = sqlCommand.CreateParameter();
                Customer_EnquiryId.ParameterName = "Customer_Enquiry_Id";
                Customer_EnquiryId.Value = Customer_Enquiry_Id;
                sqlCommand.Parameters.Add(Customer_EnquiryId);

                var ProductId = sqlCommand.CreateParameter();
                ProductId.ParameterName = "Product_Id";
                ProductId.Value = Product_Id;
                sqlCommand.Parameters.Add(ProductId);

                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Customer_Enquiry_Business>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return List_Obj;

        }
    }
   
}
