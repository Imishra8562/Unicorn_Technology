using Domain;
using System.Collections.Generic;


namespace BusinessLayer.Interface
{
    public interface IAdminManager
    {
        #region Product
        int SaveProduct(Product Object);
        IList<Product> GetProduct(int? Product_Id);
        int UpdateProduct(Product Object);
        int DeleteProduct(int Product_Id);
        #endregion

        #region BlogCategory
        int SaveBlogCategory(Blog_Category Object);
        IList<Blog_Category> GetBlogCategory(int? Blog_Category_Id);
        int UpdateBlogCategory(Blog_Category Object);
        int DeleteBlogCategory(int Blog_Category_Id);
        #endregion

        #region Blog
        int SaveBlog(Blog Object);
        IList<Blog_Business> GetBlog(int? Blog_Id, int? Blog_Category_Id, string Blog_Link);
        int UpdateBlog(Blog Object);
        int DeleteBlog(int Blog_Id);
        #endregion

        #region BlogFAQ
        int SaveBlogFAQ(Blog_FAQ Object);
        IList<Blog_FAQ_Business> GetBlogFAQ(int? Blog_FAQ_Id, int? Blog_Id);
        int UpdateBlogFAQ(Blog_FAQ Object);
        int DeleteBlogFAQ(int Blog_FAQ_Id);

        #endregion

        #region Status
        int SaveStatus(Status Object);
        IList<Status> GetStatus(int? Status_Id);
        int UpdateStatus(Status Object);
        int DeleteStatus(int Status_Id);
        #endregion

        #region ClientFeedback
        int SaveClientFeedback(Client_Feedback Object);
        IList<Client_Feedback> GetClientFeedback(int? Client_Feedback_Id);
        int UpdateClientFeedback(Client_Feedback Object);
        int DeleteClientFeedback(int Client_Feedback_Id);
        #endregion

        #region TutorialVideo
        int SaveTutorialVideo(Tutorial_Video Object);
        IList<Tutorial_Video> GetTutorialVideo(int? Tutorial_Video_Id);
        int UpdateTutorialVideo(Tutorial_Video Object);
        int DeleteTutorialVideo(int Tutorial_Video_Id);
        #endregion

        #region Portfolio
        int SavePortfolio(Portfolio Object);
        IList<Portfolio_Business> GetPortfolio(int? Portfolio_Id, int? Product_Id);
        int UpdatePortfolio(Portfolio Object);
        int DeletePortfolio(int Portfolio_Image_Id);
        #endregion

        #region Gallery
        int SaveGallery(Gallery Object);
        IList<Gallery_Business> GetGallery(int? Gallery_Id, int? Portfolio_Id);
        int UpdateGallery(Gallery Object);
        int DeleteGallery(int Gallery_Image_Id);
        #endregion

        #region EnquiryFollowUp
        int SaveEnquiryFollowUp(Enquiry_Follow_Up Object);
        IList<Enquiry_Follow_Up_Business> GetEnquiryFollowUp(int? Enquiry_Follow_Up_Id, int? Customer_Enquiry_Id);
        int UpdateEnquiryFollowUp(Enquiry_Follow_Up Object);
        int DeleteEnquiryFollowUp(int Enquiry_Follow_Up_Id);
        #endregion

        #region DemoFollowUp
        int SaveDemoFollowUp(Demo_Follow_Up Object);
        IList<Demo_Follow_Up_Business> GetDemoFollowUp(int? Demo_Follow_Up_Id, int? Customer_Demo_Id);
        int UpdateDemoFollowUp(Demo_Follow_Up Object);
        int DeleteDemoFollowUp(int Demo_Follow_Up_Id);
        #endregion

        #region Banner
        int SaveBanner(Banner Object);
        IList<Banner> GetBanner(int? Banner_Id);
        int UpdateBanner(Banner Object);
        int DeleteBanner(int Banner_Id);
        #endregion

        #region BannerHeadingList
        int SaveBannerHeadingList(Banner_Heading_List Object);
        IList<Banner_Heading_List_Business> GetBannerHeadingList(int? Banner_Heading_List_Id, int? Banner_Id);
        int UpdateBannerHeadingList(Banner_Heading_List Object);
        int DeleteBannerHeadingList(int Banner_Heading_List_Id);

        #endregion

  
    }
}
