using BusinessLayer.Interface;
using DataLayer;
using Domain;
using System;
using System.Collections.Generic;
using System.Data;


namespace BusinessLayer
{
    public class AdminManager : IAdminManager
    {
        #region Product
        public int SaveProduct(Product Object)
        {
            int Id = 0;

            try
            {
                Product_Repository db = new Product_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Product> GetProduct(int? Product_Id)
        {
            IList<Product> ListObj = new List<Product>();
            try
            {
                Product_Repository db = new Product_Repository();
                DataSet ds = db.List(Product_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Product>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateProduct(Product Object)
        {
            int Id = 0;

            try
            {
                Product_Repository db = new Product_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteProduct(int Product_Id)
        {
            int Id = 0;

            try
            {
                Product_Repository db = new Product_Repository();
                Id = db.Delete(Product_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region BlogCategory
        public int SaveBlogCategory(Blog_Category Object)
        {
            int Id = 0;

            try
            {
                BlogCategory_Repository db = new BlogCategory_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Blog_Category> GetBlogCategory(int? Blog_Category_Id)
        {
            IList<Blog_Category> ListObj = new List<Blog_Category>();
            try
            {
                BlogCategory_Repository db = new BlogCategory_Repository();
                DataSet ds = db.List(Blog_Category_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Blog_Category>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateBlogCategory(Blog_Category Object)
        {
            int Id = 0;

            try
            {
                BlogCategory_Repository db = new BlogCategory_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteBlogCategory(int Blog_Category_Id)
        {
            int Id = 0;

            try
            {
                BlogCategory_Repository db = new BlogCategory_Repository();
                Id = db.Delete(Blog_Category_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region Blog
        public int SaveBlog(Blog Object)
        {
            int Id = 0;

            try
            {
                Blog_Repository db = new Blog_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Blog_Business> GetBlog(int? Blog_Id, int? Blog_Category_Id, string Blog_Link)
        {
            IList<Blog_Business> ListObj = new List<Blog_Business>();
            try
            {
                Blog_Repository db = new Blog_Repository();
                ListObj = db.ListBlog(Blog_Id, Blog_Category_Id, Blog_Link);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateBlog(Blog Object)
        {
            int Id = 0;

            try
            {
                Blog_Repository db = new Blog_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteBlog(int Blog_Id)
        {
            int Id = 0;

            try
            {
                Blog_Repository db = new Blog_Repository();
                Id = db.Delete(Blog_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region BlogFAQ
        public int SaveBlogFAQ(Blog_FAQ Object)
        {
            int Id = 0;
            try
            {
                Blog_FAQ_Repository db = new Blog_FAQ_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }

        public IList<Blog_FAQ_Business> GetBlogFAQ(int? Blog_FAQ_Id, int? Blog_Id)
        {
            IList<Blog_FAQ_Business> ListObj = new List<Blog_FAQ_Business>();
            try
            {
                Blog_FAQ_Repository db = new Blog_FAQ_Repository();
                ListObj = db.ListBlogFAQ(Blog_FAQ_Id, Blog_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListObj;
        }
        public int UpdateBlogFAQ(Blog_FAQ Object)
        {
            int Id = 0;
            try
            {
                Blog_FAQ_Repository db = new Blog_FAQ_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteBlogFAQ(int Blog_FAQ_Id)
        {
            int Id = 0;
            try
            {
                Blog_FAQ_Repository db = new Blog_FAQ_Repository();
                Id = db.Delete(Blog_FAQ_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }

        #endregion

        #region Status
        public int SaveStatus(Status Object)
        {
            int Id = 0;

            try
            {
                Status_Repository db = new Status_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Status> GetStatus(int? Status_Id)
        {
            IList<Status> ListObj = new List<Status>();
            try
            {
                Status_Repository db = new Status_Repository();
                DataSet ds = db.List(Status_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Status>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateStatus(Status Object)
        {
            int Id = 0;

            try
            {
                Status_Repository db = new Status_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteStatus(int Status_Id)
        {
            int Id = 0;

            try
            {
                Status_Repository db = new Status_Repository();
                Id = db.Delete(Status_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region ClientFeedback
        public int SaveClientFeedback(Client_Feedback Object)
        {
            int Id = 0;

            try
            {
                ClientFeedback_Repository db = new ClientFeedback_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Client_Feedback> GetClientFeedback(int? Client_Feedback_Id)
        {
            IList<Client_Feedback> ListObj = new List<Client_Feedback>();
            try
            {
                ClientFeedback_Repository db = new ClientFeedback_Repository();
                DataSet ds = db.List(Client_Feedback_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Client_Feedback>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateClientFeedback(Client_Feedback Object)
        {
            int Id = 0;

            try
            {
                ClientFeedback_Repository db = new ClientFeedback_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteClientFeedback(int Client_Feedback_Id)
        {
            int Id = 0;

            try
            {
                ClientFeedback_Repository db = new ClientFeedback_Repository();
                Id = db.Delete(Client_Feedback_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region TutorialVideo
        public int SaveTutorialVideo(Tutorial_Video Object)
        {
            int Id = 0;

            try
            {
                TutorialVideo_Repository db = new TutorialVideo_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Tutorial_Video> GetTutorialVideo(int? Tutorial_Video_Id)
        {
            IList<Tutorial_Video> ListObj = new List<Tutorial_Video>();
            try
            {
                TutorialVideo_Repository db = new TutorialVideo_Repository();
                DataSet ds = db.List(Tutorial_Video_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Tutorial_Video>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateTutorialVideo(Tutorial_Video Object)
        {
            int Id = 0;

            try
            {
                TutorialVideo_Repository db = new TutorialVideo_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteTutorialVideo(int Tutorial_Video_Id)
        {
            int Id = 0;

            try
            {
                TutorialVideo_Repository db = new TutorialVideo_Repository();
                Id = db.Delete(Tutorial_Video_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region Portfolio
        public int SavePortfolio(Portfolio Object)
        {
            int Id = 0;

            try
            {
                Portfolio_Repository db = new Portfolio_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Portfolio_Business> GetPortfolio(int? Portfolio_Id, int? Product_Id)
        {
            IList<Portfolio_Business> ListObj = new List<Portfolio_Business>();
            try
            {
                Portfolio_Repository db = new Portfolio_Repository();
                ListObj = db.ListPortfolio(Portfolio_Id, Product_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdatePortfolio(Portfolio Object)
        {
            int Id = 0;

            try
            {
                Portfolio_Repository db = new Portfolio_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeletePortfolio(int Portfolio_Id)
        {
            int Id = 0;

            try
            {
                Portfolio_Repository db = new Portfolio_Repository();
                Id = db.Delete(Portfolio_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region Gallery
        public int SaveGallery(Gallery Object)
        {
            int Id = 0;

            try
            {
                Gallery_Repository db = new Gallery_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Gallery_Business> GetGallery(int? Product_Id,int? Portfolio_Id )
        {
            IList<Gallery_Business> ListObj = new List<Gallery_Business>();
            try
            {
                Gallery_Repository db = new Gallery_Repository();
                ListObj = db.ListGallery(Product_Id,Portfolio_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateGallery(Gallery Object)
        {
            int Id = 0;

            try
            {
                Gallery_Repository db = new Gallery_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteGallery(int Gallery_Id)
        {
            int Id = 0;

            try
            {
                Gallery_Repository db = new Gallery_Repository();
                Id = db.Delete(Gallery_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region EnquiryFollowUp
        public int SaveEnquiryFollowUp(Enquiry_Follow_Up Object)
        {
            int Id = 0;

            try
            {
                EnquiryFollowUp_Repository db = new EnquiryFollowUp_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Enquiry_Follow_Up_Business> GetEnquiryFollowUp(int? Enquiry_Follow_Up_Id, int? Customer_Enquiry_Id)
        {
            IList<Enquiry_Follow_Up_Business> ListObj = new List<Enquiry_Follow_Up_Business>();
            try
            {
                EnquiryFollowUp_Repository db = new EnquiryFollowUp_Repository();
                ListObj = db.ListEnquiryFollowUp(Enquiry_Follow_Up_Id, Customer_Enquiry_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateEnquiryFollowUp(Enquiry_Follow_Up Object)
        {
            int Id = 0;

            try
            {
                EnquiryFollowUp_Repository db = new EnquiryFollowUp_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteEnquiryFollowUp(int Enquiry_Follow_Up_Id)
        {
            int Id = 0;

            try
            {
                EnquiryFollowUp_Repository db = new EnquiryFollowUp_Repository();
                Id = db.Delete(Enquiry_Follow_Up_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region DemoFollowUp
        public int SaveDemoFollowUp(Demo_Follow_Up Object)
        {
            int Id = 0;

            try
            {
                DemoFollowUp_Repository db = new DemoFollowUp_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Demo_Follow_Up_Business> GetDemoFollowUp(int? Demo_Follow_Up_Id, int? Customer_Demo_Id)
        {
            IList<Demo_Follow_Up_Business> ListObj = new List<Demo_Follow_Up_Business>();
            try
            {
                DemoFollowUp_Repository db = new DemoFollowUp_Repository();
                ListObj = db.ListDemoFollowUp(Demo_Follow_Up_Id, Customer_Demo_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateDemoFollowUp(Demo_Follow_Up Object)
        {
            int Id = 0;

            try
            {
                DemoFollowUp_Repository db = new DemoFollowUp_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteDemoFollowUp(int Demo_Follow_Up_Id)
        {
            int Id = 0;

            try
            {
                DemoFollowUp_Repository db = new DemoFollowUp_Repository();
                Id = db.Delete(Demo_Follow_Up_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region Banner
        public int SaveBanner(Banner Object)
        {
            int Id = 0;
            try
            {
                Banner_Repository db = new Banner_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public IList<Banner> GetBanner(int? Banner_Id)
        {
            IList<Banner> ListObj = new List<Banner>();
            try
            {
                Banner_Repository db = new Banner_Repository();
                DataSet ds = db.List(Banner_Id);
                if (ds != null && ds.Tables != null && ds.Tables.Count > 0 && ds.Tables[0].Rows != null)
                {
                    ListObj = DataBaseUtil.DataTableToList<Banner>(ds.Tables[0]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateBanner(Banner Object)
        {
            int Id = 0;

            try
            {
                Banner_Repository db = new Banner_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        public int DeleteBanner(int Banner_Id)
        {
            int Id = 0;

            try
            {
                Banner_Repository db = new Banner_Repository();
                Id = db.Delete(Banner_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }
        #endregion

        #region BannerHeadingList
        public int SaveBannerHeadingList(Banner_Heading_List Object)
        {
            int Id = 0;
            try
            {
                Banner_Heading_List_Repository db = new Banner_Heading_List_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }

        public IList<Banner_Heading_List_Business> GetBannerHeadingList(int? Banner_Heading_List_Id, int? Banner_Id)
        {
            IList<Banner_Heading_List_Business> ListObj = new List<Banner_Heading_List_Business>();
            try
            {
                Banner_Heading_List_Repository db = new Banner_Heading_List_Repository();
                ListObj = db.ListBannerHeadingList(Banner_Heading_List_Id, Banner_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ListObj;
        }
        public int UpdateBannerHeadingList(Banner_Heading_List Object)
        {
            int Id = 0;
            try
            {
                Banner_Heading_List_Repository db = new Banner_Heading_List_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteBannerHeadingList(int Banner_Heading_List_Id)
        {
            int Id = 0;
            try
            {
                Banner_Heading_List_Repository db = new Banner_Heading_List_Repository();
                Id = db.Delete(Banner_Heading_List_Id);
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
