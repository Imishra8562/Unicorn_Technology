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
    public class EnquiryFollowUp_Repository : BaseRepository<Enquiry_Follow_Up>
    {
        public IList<Enquiry_Follow_Up_Business> ListEnquiryFollowUp(int? Enquiry_Follow_Up_Id, int? Customer_Enquiry_Id)
        {
            IList<Enquiry_Follow_Up_Business> List_Obj = null;

            try
            {
                DatabaseProviderFactory factory = new DatabaseProviderFactory();
                Database _db = factory.Create("DefConn");
                DbCommand sqlCommand = _db.GetStoredProcCommand("sp_List_Enquiry_Follow_Up");
                DataSet dataSet = new DataSet();

                var Enquiry_Follow_UpId = sqlCommand.CreateParameter();
                Enquiry_Follow_UpId.ParameterName = "Enquiry_Follow_Up_Id";
                Enquiry_Follow_UpId.Value = Enquiry_Follow_Up_Id;
                sqlCommand.Parameters.Add(Enquiry_Follow_UpId);

                var Customer_EnquiryId = sqlCommand.CreateParameter();
                Customer_EnquiryId.ParameterName = "Customer_Enquiry_Id";
                Customer_EnquiryId.Value = Customer_Enquiry_Id;
                sqlCommand.Parameters.Add(Customer_EnquiryId);



                _db.LoadDataSet(sqlCommand, dataSet, TableName);

                DataSet ds = dataSet;
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    List_Obj = DataBaseUtil.DataTableToList<Enquiry_Follow_Up_Business>(ds.Tables[0]);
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

