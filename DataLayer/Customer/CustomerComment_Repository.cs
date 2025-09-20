using Domain;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace DataLayer
{
    public class CustomerComment_Repository : BaseRepository<Customer_Comment>
    {
        public IList<Customer_Comment_Business> ListCustomerComment(int? Customer_Comment_Id, int? Blog_Id, int? Status_Id)
        {
            IList<Customer_Comment_Business> List_Obj = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Customer_Comment");
                DataSet dataSet = new DataSet();

                var Customer_CommentId = sqlCommand.CreateParameter();
                Customer_CommentId.ParameterName = "Customer_Comment_Id";
                Customer_CommentId.Value = Customer_Comment_Id;
                sqlCommand.Parameters.Add(Customer_CommentId);

                var BlogId = sqlCommand.CreateParameter();
                BlogId.ParameterName = "Blog_Id";
                BlogId.Value = Blog_Id;
                sqlCommand.Parameters.Add(BlogId);

                var StatusId = sqlCommand.CreateParameter();
                StatusId.ParameterName = "Status_Id";
                StatusId.Value = Status_Id;
                sqlCommand.Parameters.Add(StatusId);

                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Customer_Comment_Business>(ds.Tables[0]);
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
