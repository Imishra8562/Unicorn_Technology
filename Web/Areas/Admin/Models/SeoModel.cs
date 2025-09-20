using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Areas.Admin.Models
{
    public class SeoModel
    {
        #region HomePageSeo
        public Home_Page_Seo Home_Page_Seo_Obj { get; set; }
        public IList<Home_Page_Seo> List_Home_Page_Seo_Obj { get; set; }
        public HttpPostedFileBase Home_Page_Seo_Og_Image { get; set; }

        #endregion

        #region Company_Profile_Seo
        public Company_Profile_Seo Company_Profile_Seo_Obj { get; set; }
        public IList<Company_Profile_Seo> List_Company_Profile_Seo_Obj { get; set; }
        public HttpPostedFileBase Company_Profile_Seo_Images { get; set; }

        #endregion

        #region FaqSeo
        public Faq_Seo Faq_Seo_Obj { get; set; }
        public IList<Faq_Seo> List_Faq_Seo_Obj { get; set; }
        public HttpPostedFileBase Faq_Seo_Images { get; set; }

        #endregion

        #region ClientSeo
        public HttpPostedFileBase Client_Seo_Og_Image { get; set; }
        public Client_Seo Client_Seo_Obj { get; set; }
        public IList<Client_Seo> List_Client_Seo_Obj { get; set; }
        #endregion

        #region BlogSeo
        public HttpPostedFileBase Blog_Seo_Og_Image { get; set; }
        public Blog_Seo Blog_Seo_Obj { get; set; }
        public IList<Blog_Seo> List_Blog_Seo_Obj { get; set; }
        #endregion

        #region ContactSeo
        public HttpPostedFileBase Contact_Seo_Og_Image { get; set; }
        public Contact_Seo Contact_Seo_Obj { get; set; }
        public IList<Contact_Seo> List_Contact_Seo_Obj { get; set; }
        #endregion
    }
}