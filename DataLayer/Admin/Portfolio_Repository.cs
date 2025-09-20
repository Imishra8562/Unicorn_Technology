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

    public class Portfolio_Repository : BaseRepository<Portfolio>
    {
        public IList<Portfolio_Business> ListPortfolio(int? Portfolio_Id, int? Product_Id)
        {
            IList<Portfolio_Business> List_Obj = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Portfolio");
                DataSet dataSet = new DataSet();

                var PortfolioId = sqlCommand.CreateParameter();
                PortfolioId.ParameterName = "Portfolio_Id";
                PortfolioId.Value = Portfolio_Id;
                sqlCommand.Parameters.Add(PortfolioId);

                var ProductId = sqlCommand.CreateParameter();
                ProductId.ParameterName = "Product_Id";
                ProductId.Value = Product_Id;
                sqlCommand.Parameters.Add(ProductId);

                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Portfolio_Business>(ds.Tables[0]);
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
