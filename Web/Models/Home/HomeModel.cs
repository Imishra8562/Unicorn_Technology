using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Models
{
    public class HomeModel
    {
        #region Customer_Demo
        public Customer_Demo_Business CustomerDemo_Business_Obj { get; set; }
        public Customer_Demo CustomerDemo_Obj { get; set; }
        public IList<Customer_Demo_Business> List_CustomerDemo_Obj { get; set; }

        #endregion

        #region Product
        public Product Product_Obj { get; set; }
        public IList<Product> List_Product_Obj { get; set; }

        #endregion

        #region CustomerEnquiry
        public Customer_Enquiry CustomerEnquiry_Obj { get; set; }
        public IList<Customer_Enquiry> List_CustomerEnquiry_Obj { get; set; }
        #endregion

        #region CustomerComment
        public Customer_Comment_Business CustomerComment_Business_Obj { get; set; }
        public Customer_Comment CustomerComment_Obj { get; set; }
        public IList<Customer_Comment_Business> List_CustomerComment_Obj { get; set; }

        #endregion

        #region Client_Feedback
        public Client_Feedback ClientFeedback_Obj { get; set; }
        public IList<Client_Feedback> List_ClientFeedback_Obj { get; set; }

        #endregion

        #region BlogCategory
        public Blog_Category BlogCategory_Obj { get; set; }
        public IList<Blog_Category> List_BlogCategory_Obj { get; set; }

        #endregion

        #region Status
        public Status Status_Obj { get; set; }
        public IList<Status> List_Status_Obj { get; set; }

        #endregion

        #region Blog
        public Blog_Business Blog_Business_Obj { get; set; }
        public HttpPostedFileBase Blog_Image { get; set; }
        public HttpPostedFileBase Meta_Og_Image { get; set; }
        public Blog Blog_Obj { get; set; }
        public IList<Blog_Business> List_Blog_Obj { get; set; }

        #endregion

        #region BlogFAQ
        public Blog_FAQ Blog_FAQ_Obj { get; set; }
        public Blog_FAQ_Business Blog_FAQ_Business_Obj { get; set; }
        public IList<Blog_FAQ_Business> List_Blog_FAQ_Business_Obj { get; set; }
        public IList<Blog_FAQ> List_Blog_FAQ_Obj { get; set; }

        public IList<Blog_Business> List_Blog_Business_Obj { get; set; }

        #endregion

        #region TutorialVideo
        public Tutorial_Video TutorialVideo_Obj { get; set; }
        public IList<Tutorial_Video> List_TutorialVideo_Obj { get; set; }

        #endregion

        #region Portfolio
        public Portfolio_Business Portfolio_Business_Obj { get; set; }
        public HttpPostedFileBase Portfolio_Image { get; set; }
        public Portfolio Portfolio_Obj { get; set; }
        public IList<Portfolio_Business> List_Portfolio_Obj { get; set; }

        #endregion

        #region Gallery
        public Gallery_Business Gallery_Business_Obj { get; set; }
        public HttpPostedFileBase Gallery_Image { get; set; }
        public Gallery Gallery_Obj { get; set; }
        public IList<Gallery_Business> List_Gallery_Obj { get; set; }

        #endregion
        
        #region Banner
        public Banner Banner_Obj { get; set; }
        public IList<Banner> List_Banner_Obj { get; set; }
        public HttpPostedFileBase Banner_Images { get; set; }
        #endregion
      
        #region Products
        public Products Products_Obj { get; set; }
        public IList<Products> List_Products_Obj { get; set; }
        public HttpPostedFileBase Products_Images { get; set; }
        #endregion

        #region BannerHeadingList
        public Banner_Heading_List Banner_Heading_List_Obj { get; set; }
        public Banner_Heading_List_Business Banner_Heading_List_Business_Obj { get; set; }
        public IList<Banner_Heading_List> List_Banner_Heading_List_Obj { get; set; }
        public IList<Banner_Heading_List_Business> List_Banner_Heading_List_Business_Obj { get; set; }
        #endregion

        #region ProductsDetails
        public Products_Details Products_Details_Obj { get; set; }
        public Products_Details_Business Products_Details_Business_Obj { get; set; }
        public IList<Products_Details> List_Products_Details_Obj { get; set; }
        public IList<Products_Details_Business> List_Products_Details_Business_Obj { get; set; }
        public HttpPostedFileBase Banner_Images_1 { get; set; }
        public HttpPostedFileBase About_Product_Images_1 { get; set; }
        public HttpPostedFileBase About_Product_Images_2 { get; set; }
        public HttpPostedFileBase Feature_Images_1 { get; set; }
        public HttpPostedFileBase Feature_Images_2 { get; set; }
        public HttpPostedFileBase Og_Images { get; set; }

        #endregion

        #region ProductOverview
        public Product_Overview Product_Overview_Obj { get; set; }
        public Product_Overview_Business Product_Overview_Business_Obj { get; set; }
        public IList<Product_Overview> List_Product_Overview_Obj { get; set; }
        public IList<Product_Overview_Business> List_Product_Overview_Business_Obj { get; set; }
        public HttpPostedFileBase Product_Overview_Logo { get; set; }
        #endregion

        #region ProductFeature

        public Product_Feature Product_Feature_Obj { get; set; }
        public Product_Feature_Business Product_Feature_Business_Obj { get; set; }
        public IList<Product_Feature> List_Product_Feature_Obj { get; set; }
        public IList<Product_Feature_Business> List_Product_Feature_Business_Obj { get; set; }

        #endregion

        #region SoftwareFeatureModule

        public Software_Feature_Module Software_Feature_Module_Obj { get; set; }
        public Software_Feature_Module_Business Software_Feature_Module_Business_Obj { get; set; }
        public IList<Software_Feature_Module> List_Software_Feature_Module_Obj { get; set; }
        public IList<Software_Feature_Module_Business> List_Software_Feature_Module_Business_Obj { get; set; }
        public HttpPostedFileBase Software_Feature_Module_Icon { get; set; }

        #endregion

        #region SoftwareFeatureModuleDetails
        public Software_Feature_Module_Details Software_Feature_Module_Details_Obj { get; set; }
        public Software_Feature_Module_Details_Business Software_Feature_Module_Details_Business_Obj { get; set; }
        public IList<Software_Feature_Module_Details> List_Software_Feature_Module_Details_Obj { get; set; }
        public IList<Software_Feature_Module_Details_Business> List_Software_Feature_Module_Details_Business_Obj { get; set; }

        #endregion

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