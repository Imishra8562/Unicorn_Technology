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

    public class Gallery_Repository : BaseRepository<Gallery>
    {
        public IList<Gallery_Business> ListGallery(int? Gallery_Id, int? Portfolio_Id)
        {
            IList<Gallery_Business> List_Obj = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Gallery");
                DataSet dataSet = new DataSet();

                var GalleryId = sqlCommand.CreateParameter();
                GalleryId.ParameterName = "Gallery_Id";
                GalleryId.Value = Gallery_Id;
                sqlCommand.Parameters.Add(GalleryId);

                var PortfolioId = sqlCommand.CreateParameter();
                PortfolioId.ParameterName = "Portfolio_Id";
                PortfolioId.Value = Portfolio_Id;
                sqlCommand.Parameters.Add(PortfolioId);



                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Gallery_Business>(ds.Tables[0]);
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
