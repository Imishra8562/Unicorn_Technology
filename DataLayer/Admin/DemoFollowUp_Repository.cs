using Domain;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;

namespace DataLayer
{
  
    public class DemoFollowUp_Repository : BaseRepository<Demo_Follow_Up>
    {
        public IList<Demo_Follow_Up_Business> ListDemoFollowUp(int? Demo_Follow_Up_Id, int? Customer_Demo_Id)
        {
            IList<Demo_Follow_Up_Business> List_Obj = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Demo_Follow_Up");
                DataSet dataSet = new DataSet();

                var Demo_Follow_UpId = sqlCommand.CreateParameter();
                Demo_Follow_UpId.ParameterName = "Demo_Follow_Up_Id";
                Demo_Follow_UpId.Value = Demo_Follow_Up_Id;
                sqlCommand.Parameters.Add(Demo_Follow_UpId);

                var Customer_DemoId = sqlCommand.CreateParameter();
                Customer_DemoId.ParameterName = "Customer_Demo_Id";
                Customer_DemoId.Value = Customer_Demo_Id;
                sqlCommand.Parameters.Add(Customer_DemoId);



                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Demo_Follow_Up_Business>(ds.Tables[0]);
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
