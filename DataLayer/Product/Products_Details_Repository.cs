using Domain;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
  public  class Products_Details_Repository : BaseRepository<Products_Details>
    {
        public IList<Products_Details_Business> ListProductsDetails(int? Products_Details_Id, int? Products_Id , string Page_Link)
        {
            IList<Products_Details_Business> List_Obj = null;
            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Products_Details");
                sqlCommand.CommandTimeout = 120;
                DataSet dataSet = new DataSet();

                var P1 = sqlCommand.CreateParameter();
                P1.ParameterName = "Products_Details_Id";
                P1.Value = Products_Details_Id;
                sqlCommand.Parameters.Add(P1);

                var P2 = sqlCommand.CreateParameter();
                P2.ParameterName = "Products_Id";
                P2.Value = Products_Id;
                sqlCommand.Parameters.Add(P2);

                var P3 = sqlCommand.CreateParameter();
                P3.ParameterName = "Page_Link";
                P3.Value = Page_Link;
                sqlCommand.Parameters.Add(P3);
                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Products_Details_Business>(ds.Tables[0]);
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
