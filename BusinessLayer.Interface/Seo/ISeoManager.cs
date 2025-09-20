using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interface
{
  public interface ISeoManager
    {
        #region HomePageSeo
        int SaveHomePageSeo(Home_Page_Seo Object);
        IList<Home_Page_Seo> GetHomePageSeo(int? Home_Page_Seo_Id);
        int UpdateHomePageSeo(Home_Page_Seo Object);
        int DeleteHomePageSeo(int Home_Page_Seo_Id);

        #endregion

        #region FaqSeo
        int SaveFaqSeo(Faq_Seo Object);
        IList<Faq_Seo> GetFaqSeo(int? Faq_Seo_Id);
        int UpdateFaqSeo(Faq_Seo Object);
        int DeleteFaqSeo(int Faq_Seo_Id);

        #endregion

        #region CompanyProfileSeo
        int SaveCompanyProfileSeo(Company_Profile_Seo Object);
        IList<Company_Profile_Seo> GetCompanyProfileSeo(int? Company_Profile_Seo_Id);
        int UpdateCompanyProfileSeo(Company_Profile_Seo Object);
        int DeleteCompanyProfileSeo(int Company_Profile_Seo_Id);

        #endregion

        #region Client Seo
        int SaveClientSeo(Client_Seo Object);
        IList<Client_Seo> GetClientSeo(int? Client_Seo_Id);
        int UpdateClientSeo(Client_Seo Object);
        int DeleteClientSeo(int Client_Seo_Id);
        #endregion

        #region Blog Seo
        int SaveBlogSeo(Blog_Seo Object);
        IList<Blog_Seo> GetBlogSeo(int? Blog_Seo_Id);
        int UpdateBlogSeo(Blog_Seo Object);
        int DeleteBlogSeo(int Blog_Seo_Id);
        #endregion

        #region Contact Seo
        int SaveContactSeo(Contact_Seo Object);
        IList<Contact_Seo> GetContactSeo(int? Contact_Seo_Id);
        int UpdateContactSeo(Contact_Seo Object);
        int DeleteContactSeo(int Contact_Seo_Id);
        #endregion
    }
}
