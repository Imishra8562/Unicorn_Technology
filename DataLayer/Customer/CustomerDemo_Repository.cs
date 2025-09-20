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

    public class CustomerDemo_Repository : BaseRepository<Customer_Demo>
    {
        public IList<Customer_Demo_Business> ListCustomerDemo(int? Customer_Demo_Id, int? Product_Id)
        {
            IList<Customer_Demo_Business> List_Obj = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Customer_Demo");
                DataSet dataSet = new DataSet();

                var Customer_DemoId = sqlCommand.CreateParameter();
                Customer_DemoId.ParameterName = "Customer_Demo_Id";
                Customer_DemoId.Value = Customer_Demo_Id;
                sqlCommand.Parameters.Add(Customer_DemoId);

                var ProductId = sqlCommand.CreateParameter();
                ProductId.ParameterName = "Product_Id";
                ProductId.Value = Product_Id;
                sqlCommand.Parameters.Add(ProductId);

                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Customer_Demo_Business>(ds.Tables[0]);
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
