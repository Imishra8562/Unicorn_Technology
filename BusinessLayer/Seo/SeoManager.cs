
using BusinessLayer.Interface;
using DataLayer;
using Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
   public class SeoManager : ISeoManager
    {
        #region HomePageSeo
        public int SaveHomePageSeo(Home_Page_Seo Object)
        {
            int Id = 0;
            try
            {
                Home_Page_Seo_Repository db = new Home_Page_Seo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public IList<Home_Page_Seo> GetHomePageSeo(int? Home_Page_Seo_Id)
        {
            IList<Home_Page_Seo> ListObj = new List<Home_Page_Seo>();
            try
            {
                Home_Page_Seo_Repository db = new Home_Page_Seo_Repository();
                DataSet ds = db.List(Home_Page_Seo_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Home_Page_Seo>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateHomePageSeo(Home_Page_Seo Object)
        {
            int Id = 0;
            try
            {
                Home_Page_Seo_Repository db = new Home_Page_Seo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteHomePageSeo(int Home_Page_Seo_Id)
        {
            int Id = 0;
            try
            {
                Home_Page_Seo_Repository db = new Home_Page_Seo_Repository();
                Id = db.Delete(Home_Page_Seo_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        #endregion
     
        #region CompanyProfileSeo
        public int SaveCompanyProfileSeo(Company_Profile_Seo Object)
        {
            int Id = 0;
            try
            {
                Company_Profile_Seo_Repository db = new Company_Profile_Seo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public IList<Company_Profile_Seo> GetCompanyProfileSeo(int? Company_Profile_Seo_Id)
        {
            IList<Company_Profile_Seo> ListObj = new List<Company_Profile_Seo>();
            try
            {
                Company_Profile_Seo_Repository db = new Company_Profile_Seo_Repository();
                DataSet ds = db.List(Company_Profile_Seo_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Company_Profile_Seo>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateCompanyProfileSeo(Company_Profile_Seo Object)
        {
            int Id = 0;
            try
            {
                Company_Profile_Seo_Repository db = new Company_Profile_Seo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteCompanyProfileSeo(int Company_Profile_Seo_Id)
        {
            int Id = 0;
            try
            {
                Company_Profile_Seo_Repository db = new Company_Profile_Seo_Repository();
                Id = db.Delete(Company_Profile_Seo_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        #endregion
      
        #region FaqSeo
        public int SaveFaqSeo(Faq_Seo Object)
        {
            int Id = 0;
            try
            {
                Faq_Seo_Repository db = new Faq_Seo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public IList<Faq_Seo> GetFaqSeo(int? Faq_Seo_Id)
        {
            IList<Faq_Seo> ListObj = new List<Faq_Seo>();
            try
            {
                Faq_Seo_Repository db = new Faq_Seo_Repository();
                DataSet ds = db.List(Faq_Seo_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Faq_Seo>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateFaqSeo(Faq_Seo Object)
        {
            int Id = 0;
            try
            {
                Faq_Seo_Repository db = new Faq_Seo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteFaqSeo(int Faq_Seo_Id)
        {
            int Id = 0;
            try
            {
                Faq_Seo_Repository db = new Faq_Seo_Repository();
                Id = db.Delete(Faq_Seo_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        #endregion

        #region Client Seo
        public int SaveClientSeo(Client_Seo Object)
        {
            int Id = 0;
            try
            {
                Client_Seo_Repository db = new Client_Seo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public IList<Client_Seo> GetClientSeo(int? Client_Seo_Id)
        {
            IList<Client_Seo> ListObj = new List<Client_Seo>();
            try
            {
                Client_Seo_Repository db = new Client_Seo_Repository();
                DataSet ds = db.List(Client_Seo_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Client_Seo>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateClientSeo(Client_Seo Object)
        {
            int Id = 0;
            try
            {
                Client_Seo_Repository db = new Client_Seo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteClientSeo(int Client_Seo_Id)
        {
            int Id = 0;
            try
            {
                Client_Seo_Repository db = new Client_Seo_Repository();
                Id = db.Delete(Client_Seo_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        #endregion

        #region Blog Seo
        public int SaveBlogSeo(Blog_Seo Object)
        {
            int Id = 0;
            try
            {
                Blog_Seo_Repository db = new Blog_Seo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public IList<Blog_Seo> GetBlogSeo(int? Blog_Seo_Id)
        {
            IList<Blog_Seo> ListObj = new List<Blog_Seo>();
            try
            {
                Blog_Seo_Repository db = new Blog_Seo_Repository();
                DataSet ds = db.List(Blog_Seo_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Blog_Seo>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateBlogSeo(Blog_Seo Object)
        {
            int Id = 0;
            try
            {
                Blog_Seo_Repository db = new Blog_Seo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteBlogSeo(int Blog_Seo_Id)
        {
            int Id = 0;
            try
            {
                Blog_Seo_Repository db = new Blog_Seo_Repository();
                Id = db.Delete(Blog_Seo_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        #endregion

        #region Contact Seo
        public int SaveContactSeo(Contact_Seo Object)
        {
            int Id = 0;
            try
            {
                Contact_Seo_Repository db = new Contact_Seo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public IList<Contact_Seo> GetContactSeo(int? Contact_Seo_Id)
        {
            IList<Contact_Seo> ListObj = new List<Contact_Seo>();
            try
            {
                Contact_Seo_Repository db = new Contact_Seo_Repository();
                DataSet ds = db.List(Contact_Seo_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Contact_Seo>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateContactSeo(Contact_Seo Object)
        {
            int Id = 0;
            try
            {
                Contact_Seo_Repository db = new Contact_Seo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteContactSeo(int Contact_Seo_Id)
        {
            int Id = 0;
            try
            {
                Contact_Seo_Repository db = new Contact_Seo_Repository();
                Id = db.Delete(Contact_Seo_Id);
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
