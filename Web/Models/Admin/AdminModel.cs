using Domain;
using System.Collections.Generic;
using System.Web;

namespace Web.Models
{
    public class AdminModel
    {
        #region Product
        public Product Product_Obj { get; set; }
        public IList<Product> List_Product_Obj { get; set; }
        public HttpPostedFileBase Product_Icon { get; set; }
        #endregion

        #region Blog_Category
        public Blog_Category BlogCategory_Obj { get; set; }
        public IList<Blog_Category> List_BlogCategory_Obj { get; set; }
        #endregion

        #region BlogFAQ
        public Blog_FAQ Blog_FAQ_Obj { get; set; }
        public Blog_FAQ_Business Blog_FAQ_Business_Obj { get; set; }
        public IList<Blog_FAQ_Business> List_Blog_FAQ_Business_Obj { get; set; }
        public IList<Blog_FAQ> List_Blog_FAQ_Obj { get; set; }

        public IList<Blog_Business> List_Blog_Business_Obj { get; set; }

        #endregion

        #region Blog
        public HttpPostedFileBase Blog_Image { get; set; }
        public HttpPostedFileBase Meta_Og_Image { get; set; }
        public Blog Blog_Obj { get; set; }
        public Blog_Business Blog_Business_Obj { get; set; }
        public IList<Blog_Business> List_Blog_Obj { get; set; }
        #endregion

        #region Status
        public Status Status_Obj { get; set; }
        public IList<Status> List_Status_Obj { get; set; }
        #endregion

        #region ClientFeedback
        public HttpPostedFileBase Client_Logo { get; set; }
        public Client_Feedback ClientFeedback_Obj { get; set; }
        public IList<Client_Feedback> List_ClientFeedback_Obj { get; set; }

        #endregion

        #region CustomerDemo
        public Customer_Demo_Business CustomerDemo_Business_Obj { get; set; }
        public Customer_Demo CustomerDemo_Obj { get; set; }
        public IList<Customer_Demo_Business> List_CustomerDemo_Obj { get; set; }
        #endregion

        #region CustomerEnquiry
        public Customer_Enquiry CustomerEnquiry_Obj { get; set; }
        public IList<Customer_Enquiry> List_CustomerEnquiry_Obj { get; set; }
        #endregion

        #region Customer_Comment
        public Customer_Comment_Business CustomerComment_Business_Obj { get; set; }
        public Customer_Comment CustomerComment_Obj { get; set; }
        public IList<Customer_Comment_Business> List_CustomerComment_Obj { get; set; }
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

        #region  EnquiryFollowUp
        public Enquiry_Follow_Up_Business EnquiryFollowUp_Business_Obj { get; set; }
        public Enquiry_Follow_Up EnquiryFollowUp_Obj { get; set; }
        public IList<Enquiry_Follow_Up_Business> List_EnquiryFollowUp_Obj { get; set; }

        #endregion

        #region DemoFollowUp
        public Demo_Follow_Up_Business DemoFollowUp_Business_Obj { get; set; }
        public Demo_Follow_Up DemoFollowUp_Obj { get; set; }
        public IList<Demo_Follow_Up_Business> List_DemoFollowUp_Obj { get; set; }
        #endregion

        #region User
        public User User_Obj { get; set; }
        public User_Business User_Business_Obj { get; set; }
        public IList<User_Business> List_User_Obj { get; set; }
        #endregion

        #region tblUserRole
        public string Password { get; set; }
        public User_Role User_Role_Obj { get; set; }
        public IList<User_Role> List_User_Role_Obj { get; set; }
        #endregion
    
        #region Banner
        public Banner Banner_Obj { get; set; }
        public IList<Banner> List_Banner_Obj { get; set; }
        public HttpPostedFileBase Banner_Images { get; set; }
        #endregion

        #region BannerHeadingList
        public Banner_Heading_List Banner_Heading_List_Obj { get; set; }
        public Banner_Heading_List_Business Banner_Heading_List_Business_Obj { get; set; }
        public IList<Banner_Heading_List> List_Banner_Heading_List_Obj { get; set; }
        public IList<Banner_Heading_List_Business> List_Banner_Heading_List_Business_Obj { get; set; }
        #endregion

        #region Products
        public Products Products_Obj { get; set; }
        public IList<Products> List_Products_Obj { get; set; }
        public HttpPostedFileBase Products_Images { get; set; }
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