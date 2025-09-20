using BusinessLayer;
using BusinessLayer.Interface;
using Common;
using Domain;
using System;
using System.IO;
using System.Linq;
using System.Web.Mvc;

using Web.Controllers;
using Web.Models;


namespace Web.Areas.Admin.Controllers
{
    public class AdminController : Controller
    {

        #region Get System IP
        public string SystemIP()
        {
            string Ipaddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (string.IsNullOrEmpty(Ipaddress))
            {
                Ipaddress = Request.ServerVariables["REMOTE_ADDR"];
            }
            return Ipaddress;
        }

        #endregion

        #region AdminDashboard

        [CookiesExpireFilter]
        public ActionResult AdminDashboard(int? Product_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();

            Model.List_Product_Obj = Manger.GetProduct(0);
            Model.List_Blog_Obj = Manger.GetBlog(0,0,null);
            Model.List_ClientFeedback_Obj = Manger.GetClientFeedback(0);
            Model.List_EnquiryFollowUp_Obj = Manger.GetEnquiryFollowUp(0, 0);
            Model.List_DemoFollowUp_Obj = Manger.GetDemoFollowUp(0, 0);
            Model.List_TutorialVideo_Obj = Manger.GetTutorialVideo(0);
            Model.List_Gallery_Obj = Manger.GetGallery(0,0);
            Model.List_Portfolio_Obj = Manger.GetPortfolio(0, 0);

            ICustomerManager CustomerManager = new CustomerManager();   
            Model.List_CustomerComment_Obj = CustomerManager.GetCustomerComment(0,0,0);
            Model.List_CustomerDemo_Obj = CustomerManager.GetCustomerDemo(0, Product_Id);
            Model.List_CustomerEnquiry_Obj = CustomerManager.GetCustomerEnquiry(0); 
            return View(Model);
        }

        #endregion

        #region EmployeeDashboard

        [CookiesExpireFilter]
        public ActionResult EmployeeDashboard(int? Product_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();

            Model.List_Product_Obj = Manger.GetProduct(0);
            Model.List_EnquiryFollowUp_Obj = Manger.GetEnquiryFollowUp(0, 0);
            Model.List_DemoFollowUp_Obj = Manger.GetDemoFollowUp(0, 0);

            ICustomerManager CustomerManager = new CustomerManager();
            Model.List_CustomerComment_Obj = CustomerManager.GetCustomerComment(0,0,0);
            Model.List_CustomerDemo_Obj = CustomerManager.GetCustomerDemo(0, Product_Id);
            Model.List_CustomerEnquiry_Obj = CustomerManager.GetCustomerEnquiry(0);
            return View(Model);
        }

        #endregion

        #region Header
        public ActionResult Header()
        {
            return PartialView("_Header");
        }

        #endregion

        #region Menu

        [CookiesExpireFilter]
        public ActionResult Menu()
        {
            AdminModel Model = new AdminModel();
            ISecurityManager Manger = new SecurityManager();
            Model.List_User_Role_Obj = Manger.GetUserRole(0);
            Model.List_User_Obj = Manger.GetUser(0, 0,null,null);
            return PartialView("_Menu");
        }
        #endregion

        #region Footer
        public ActionResult Footer()
        {
            return PartialView("_Footer");
        }
        #endregion

        #region Product

        [CookiesExpireFilter]   
        public ActionResult Product(int? Product_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_Product_Obj = Manger.GetProduct(0);
            if (Product_Id.HasValue)
            {
                Model.Product_Obj = Manger.GetProduct(Product_Id).FirstOrDefault();
            }

            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveProduct(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Product_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Product_Obj.Created_IP = SystemIP();
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Product_Obj.Product_Code = "P-" + Code.ToString();
            int No = 0;
            if (Model.Product_Icon != null)
            {
                string fullPath = Request.MapPath("~/Upload/Product/Product_Icon/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Product_Obj.Product_Icon + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Product_Icon.FileName);
                Model.Product_Icon.SaveAs(Server.MapPath("~/Upload/Product/Product_Icon/" + Model.Product_Obj.Product_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Product_Icon/" + Model.Product_Obj.Product_Code + "_" + No + extension;
                Model.Product_Obj.Product_Icon = FilePathForPhoto;
            }
            int i = Manger.SaveProduct(Model.Product_Obj);
            return RedirectToAction("Product");
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateProduct(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Product_Obj.Modified_On = DateTime.Now;
            Model.Product_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Product_Obj.Modified_IP = SystemIP();

            int No = 0;
            if (Model.Product_Icon != null)
            {
                string fullPath = Request.MapPath("~/Upload/Product/Product_Icon/");
                string[] files = System.IO.Directory.GetFiles(fullPath,(Model.Product_Obj.Product_Icon + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Product_Icon.FileName);
                Model.Product_Icon.SaveAs(Server.MapPath("~/Upload/Product/Product_Icon/" + Model.Product_Obj.Product_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Product_Icon/" + Model.Product_Obj.Product_Code + "_" + No + extension;
                Model.Product_Obj.Product_Icon = FilePathForPhoto;
            }
            int i = Manger.UpdateProduct(Model.Product_Obj);
            return RedirectToAction("Product");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteProduct(int Product_Id)
        {
            IAdminManager Manger = new AdminManager();
            AdminModel Model = new AdminModel();
            int i = Manger.DeleteProduct(Product_Id);
            return RedirectToAction("Product");
        }

        #endregion

        #region BlogCategory

        [CookiesExpireFilter]
        public ActionResult BlogCategory(int? Blog_Category_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_BlogCategory_Obj = Manger.GetBlogCategory(0);
            if (Blog_Category_Id.HasValue)
            {
                Model.BlogCategory_Obj = Manger.GetBlogCategory(Blog_Category_Id).FirstOrDefault();
            }

            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveBlogCategory(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.BlogCategory_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.BlogCategory_Obj.Created_IP = SystemIP();
            int i = Manger.SaveBlogCategory(Model.BlogCategory_Obj);
            return RedirectToAction("BlogCategory");
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateBlogCategory(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.BlogCategory_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.BlogCategory_Obj.Modified_IP = SystemIP();
            Model.BlogCategory_Obj.Modified_On = DateTime.Now;
            int i = Manger.UpdateBlogCategory(Model.BlogCategory_Obj);
            return RedirectToAction("BlogCategory");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteBlogCategory(int Blog_Category_Id)
        {
            IAdminManager Manger = new AdminManager();
            AdminModel Model = new AdminModel();
            int i = Manger.DeleteBlogCategory(Blog_Category_Id);
            return RedirectToAction("BlogCategory");
        }

        #endregion

        #region Blog FAQ

        [CookiesExpireFilter]
        public ActionResult BlogFAQ(int? Blog_FAQ_Id, int? Blog_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();

            Model.List_Blog_FAQ_Business_Obj = Manger.GetBlogFAQ(0, 0);
            if (Blog_Id.HasValue)
            {
                Model.List_Blog_Business_Obj = Manger.GetBlog(Blog_Id, 0, null);
            }
            else
            {
                Model.List_Blog_Business_Obj = Manger.GetBlog(0, 0, null);
            }
            if (Blog_FAQ_Id.HasValue)
            {
                Model.Blog_FAQ_Obj = Manger.GetBlogFAQ(Blog_FAQ_Id, 0).FirstOrDefault();
            }

            return View(Model);
        }
        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult SaveBlogFAQ(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Blog_FAQ_Obj.Created_On = DateTime.Now;
            Model.Blog_FAQ_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Blog_FAQ_Obj.Created_IP = SystemIP();
            int Id = Manger.SaveBlogFAQ(Model.Blog_FAQ_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "success";
                TempData["AlertTitle"] = "SUCCESS";
                TempData["AlertMessage"] = "Blog Screenshot Added FAQ!";
            }
            else
            {
                TempData["AlertType"] = "error";
                TempData["AlertTitle"] = "FAILED";
                TempData["AlertMessage"] = "Sorry, Failed to Add Blog FAQ!";
            }
            return RedirectToAction("BlogFAQ");
        }
        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult UpdateBlogFAQ(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();

            Model.Blog_FAQ_Obj.Modified_On = DateTime.Now;
            Model.Blog_FAQ_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Blog_FAQ_Obj.Modified_IP = SystemIP();

            int Id = Manger.UpdateBlogFAQ(Model.Blog_FAQ_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "success";
                TempData["AlertTitle"] = "SUCCESS";
                TempData["AlertMessage"] = "Blog Screenshot Updated FAQ !";
            }
            else
            {
                TempData["AlertType"] = "error";
                TempData["AlertTitle"] = "FAILED";
                TempData["AlertMessage"] = "Sorry, Failed to Update Blog FAQ !";
            }
            return RedirectToAction("BlogFAQ");
        }
        [CookiesExpireFilter]
        public ActionResult DeleteBlogFAQ(int Blog_FAQ_Id)
        {
            IAdminManager Manger = new AdminManager();
            int Id = Manger.DeleteBlogFAQ(Blog_FAQ_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "success";
                TempData["AlertTitle"] = "SUCCESS";
                TempData["AlertMessage"] = "Blog Screenshot Deleted FAQ !";
            }
            else
            {
                TempData["AlertType"] = "error";
                TempData["AlertTitle"] = "FAILED";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Blog FAQ!";
            }
            return RedirectToAction("BlogFAQ");
        }

        #endregion

        #region Blog

        [CookiesExpireFilter]
        public ActionResult Blog(int? Blog_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_Blog_Obj = Manger.GetBlog(0, 0, null);
            Model.List_BlogCategory_Obj = Manger.GetBlogCategory(0);
            if (Blog_Id.HasValue)
            {
                Model.Blog_Obj = Manger.GetBlog(Blog_Id, 0, null).FirstOrDefault();
            }

            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SaveBlog(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            if (Model.Blog_Image != null)
            {
                string extension = System.IO.Path.GetExtension(Model.Blog_Image.FileName);
                Model.Blog_Image.SaveAs(Server.MapPath("~/Upload/Blog/Image/" + Model.Blog_Image.FileName));
                string FilePathForPhoto = "~/Upload/Blog/Image/" + Model.Blog_Image.FileName;
                Model.Blog_Obj.Blog_Image = FilePathForPhoto;
            }
            else
            {

            }
            if (Model.Meta_Og_Image != null)
            {
                string extension = System.IO.Path.GetExtension(Model.Meta_Og_Image.FileName);
                Model.Meta_Og_Image.SaveAs(Server.MapPath("~/Upload/Blog/Meta/Image/" + Model.Meta_Og_Image.FileName));
                string FilePathForPhoto = "~/Upload/Blog/Image/" + Model.Meta_Og_Image.FileName;
                Model.Blog_Obj.Meta_Og_Image = FilePathForPhoto;
            }
            else
            {

            }
            Model.Blog_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Blog_Obj.Created_IP = SystemIP();
            int i = Manger.SaveBlog(Model.Blog_Obj);
            return RedirectToAction("Blog");
        }

        [CookiesExpireFilter]
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult UpdateBlog(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Blog_Obj.Modified_On = DateTime.Now;
            Model.Blog_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Blog_Obj.Modified_IP = SystemIP();

            if (Model.Blog_Image != null)
            {
                string extension = System.IO.Path.GetExtension(Model.Blog_Image.FileName);
                Model.Blog_Image.SaveAs(Server.MapPath("~/Upload/Blog/Image/" + Model.Blog_Image.FileName));
                string FilePathForPhoto = "~/Upload/Blog/Image/" + Model.Blog_Image.FileName;
                Model.Blog_Obj.Blog_Image = FilePathForPhoto;
            }
            else
            {

            }
            if (Model.Meta_Og_Image != null)
            {
                string extension = System.IO.Path.GetExtension(Model.Meta_Og_Image.FileName);
                Model.Meta_Og_Image.SaveAs(Server.MapPath("~/Upload/Blog/Meta/Image/" + Model.Meta_Og_Image.FileName));
                string FilePathForPhoto = "~/Upload/Blog/Image/" + Model.Meta_Og_Image.FileName;
                Model.Blog_Obj.Meta_Og_Image = FilePathForPhoto;
            }
            else
            {

            }
            int i = Manger.UpdateBlog(Model.Blog_Obj);
            return RedirectToAction("Blog");
        }

        public ActionResult DeleteBlog(int Blog_Id)
        {
            IAdminManager Manger = new AdminManager();
            AdminModel Model = new AdminModel();
            int i = Manger.DeleteBlog(Blog_Id);

            return RedirectToAction("Blog");
        }

        #endregion
       
        #region Status
        [CookiesExpireFilter]  
        public ActionResult Status(int? Status_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_Status_Obj = Manger.GetStatus(0);
            if (Status_Id.HasValue)
            {
                Model.Status_Obj = Manger.GetStatus(Status_Id).FirstOrDefault();
            }

            return View(Model);
        }
      
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveStatus(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Status_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Status_Obj.Created_IP = SystemIP();     
            int i = Manger.SaveStatus(Model.Status_Obj);

            return RedirectToAction("Status");
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateStatus(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Status_Obj.Modified_On = DateTime.Now;
            Model.Status_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Status_Obj.Modified_IP = SystemIP();
            int i = Manger.UpdateStatus(Model.Status_Obj);

            return RedirectToAction("Status");
        }
       
        [CookiesExpireFilter]
        public ActionResult DeleteStatus(int Status_Id)
        {
            IAdminManager Manger = new AdminManager();
            int i = Manger.DeleteStatus(Status_Id);
            return RedirectToAction("Status");
        }

        #endregion

        #region ClientFeedback

        [CookiesExpireFilter]
        public ActionResult ClientFeedback(int? Client_Feedback_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();

            Model.List_ClientFeedback_Obj = Manger.GetClientFeedback(0);

            if (Client_Feedback_Id.HasValue)
            {
                Model.ClientFeedback_Obj = Manger.GetClientFeedback(Client_Feedback_Id).FirstOrDefault();
            }

            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveClientFeedback(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.ClientFeedback_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.ClientFeedback_Obj.Created_IP = SystemIP();
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.ClientFeedback_Obj.Client_Feedback_Code = "CFC-" + Code.ToString();
            int No = 0;
            if (Model.Client_Logo != null)
            {
                string fullPath = Request.MapPath("/Upload/ClientFeedback/Client_Logo/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.ClientFeedback_Obj.Client_Feedback_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Client_Logo.FileName);
                Model.Client_Logo.SaveAs(Server.MapPath("~/Upload/ClientFeedback/Client_Logo/" + Model.ClientFeedback_Obj.Client_Feedback_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/ClientFeedback/Client_Logo/" + Model.ClientFeedback_Obj.Client_Feedback_Code + "_" + No + extension;
                Model.ClientFeedback_Obj.Client_Logo = FilePathForPhoto;
            }
            
            int i = Manger.SaveClientFeedback(Model.ClientFeedback_Obj);

            return RedirectToAction("ClientFeedback");
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateClientFeedback(AdminModel Model)
        {
            IAdminManager Manager = new AdminManager();
            Model.ClientFeedback_Obj.Modified_On = DateTime.Now;
            Model.ClientFeedback_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.ClientFeedback_Obj.Modified_IP = SystemIP();
            int No = 0;
            if (Model.Client_Logo != null)
            {
                string fullPath = Request.MapPath("/Upload/ClientFeedback/Client_Logo/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.ClientFeedback_Obj.Client_Feedback_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Client_Logo.FileName);
                Model.Client_Logo.SaveAs(Server.MapPath("~/Upload/ClientFeedback/Client_Logo/" + Model.ClientFeedback_Obj.Client_Feedback_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/ClientFeedback/Client_Logo/" + Model.ClientFeedback_Obj.Client_Feedback_Code + "_" + No + extension;
                Model.ClientFeedback_Obj.Client_Logo = FilePathForPhoto;
            }
            int Id = Manager.UpdateClientFeedback(Model.ClientFeedback_Obj);
           
            return RedirectToAction("ClientFeedback");
        }


        [CookiesExpireFilter]
        public ActionResult DeleteClientFeedback(int Client_Feedback_Id)
        {
            IAdminManager Manger = new AdminManager();
            int i = Manger.DeleteClientFeedback(Client_Feedback_Id);
            return RedirectToAction("ClientFeedback");
        }

        #endregion

        #region CustomerComment

        [CookiesExpireFilter]
        public ActionResult CustomerComment()
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manager = new AdminManager();
            Model.List_Status_Obj = Manager.GetStatus(0);

            ICustomerManager CustomerManager = new CustomerManager();
            Model.List_CustomerComment_Obj = CustomerManager.GetCustomerComment(0,0,1);

            return View(Model);
        }
        #endregion

        #region ApprovedComment

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult ApprovedComment(int Customer_Comment_Id, int Status_Id)
        {
            AdminModel Model = new AdminModel();
            ICustomerManager CustomerManager = new CustomerManager();

            // load the comment first
            Model.CustomerComment_Obj = CustomerManager.GetCustomerComment(Customer_Comment_Id, 0, 0).FirstOrDefault();

            if (Model.CustomerComment_Obj != null)
            {
                Model.CustomerComment_Obj.FK_Status_Id = Status_Id;
                Model.CustomerComment_Obj.Modified_On = DateTime.Now;
                Model.CustomerComment_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
                Model.CustomerComment_Obj.Modified_IP = SystemIP();

                int i = CustomerManager.UpdateCustomerComment(Model.CustomerComment_Obj);
            }

            return RedirectToAction("CustomerComment");
        }

        #endregion

        #region TutorialVideo

        [CookiesExpireFilter]
        public ActionResult TutorialVideo(int? Tutorial_Video_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();

            Model.List_TutorialVideo_Obj = Manger.GetTutorialVideo(0);
            if (Tutorial_Video_Id.HasValue)
            {
                Model.TutorialVideo_Obj = Manger.GetTutorialVideo(Tutorial_Video_Id).FirstOrDefault();
            }

            return View(Model);
        }
        
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveTutorialVideo(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.TutorialVideo_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.TutorialVideo_Obj.Created_IP = SystemIP();
            int i = Manger.SaveTutorialVideo(Model.TutorialVideo_Obj);

            return RedirectToAction("TutorialVideo");
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateTutorialVideo(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.TutorialVideo_Obj.Modified_On = DateTime.Now;
            Model.TutorialVideo_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.TutorialVideo_Obj.Modified_IP = SystemIP();

            int i = Manger.UpdateTutorialVideo(Model.TutorialVideo_Obj);
            return RedirectToAction("TutorialVideo");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteTutorialVideo(int Tutorial_Video_Id)
        {
            IAdminManager Manger = new AdminManager();
            int i = Manger.DeleteTutorialVideo(Tutorial_Video_Id);

            return RedirectToAction("TutorialVideo");
        }

        #endregion

        #region Portfolio

        [CookiesExpireFilter]
        public ActionResult Portfolio(int? Portfolio_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_Portfolio_Obj = Manger.GetPortfolio(0,0);
            Model.List_Product_Obj = Manger.GetProduct(0);
            if (Portfolio_Id.HasValue)
            {
                Model.Portfolio_Obj = Manger.GetPortfolio(Portfolio_Id,0).FirstOrDefault();
            }
            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SavePortfolio(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            if (Model.Portfolio_Image != null)
            {
                string extension = System.IO.Path.GetExtension(Model.Portfolio_Image.FileName);
                Model.Portfolio_Image.SaveAs(Server.MapPath("~/Upload/Portfolio/Image/" + Model.Portfolio_Image.FileName));
                string FilePathForPhoto = "~/Upload/Portfolio/Image/" + Model.Portfolio_Image.FileName;
                Model.Portfolio_Obj.Portfolio_Image = FilePathForPhoto;
            }
            else
            {

            }
            Model.Portfolio_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Products_Obj.Created_IP = SystemIP();
            int i = Manger.SavePortfolio(Model.Portfolio_Obj);
            return RedirectToAction("Portfolio");
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdatePortfolio(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Portfolio_Obj.Modified_On = DateTime.Now;
            Model.Portfolio_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Portfolio_Obj.Modified_IP = SystemIP();
            int i = Manger.UpdatePortfolio(Model.Portfolio_Obj);
            return RedirectToAction("Portfolio");
        }

        [CookiesExpireFilter]
        public ActionResult DeletePortfolio(int Portfolio_Id)
        {
            IAdminManager Manger = new AdminManager();
            int i = Manger.DeletePortfolio(Portfolio_Id);
            return RedirectToAction("Portfolio");
        }

        #endregion

        #region Gallery
        [CookiesExpireFilter]
        public ActionResult Gallery(int? Gallery_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_Gallery_Obj = Manger.GetGallery(0, 0);
            Model.List_Portfolio_Obj = Manger.GetPortfolio(0,0);
            if (Gallery_Id.HasValue)
            {
                Model.Gallery_Obj = Manger.GetGallery(Gallery_Id, 0).FirstOrDefault();
            }

            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveGallery(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            if (Model.Gallery_Image != null)
            {
                string extension = System.IO.Path.GetExtension(Model.Gallery_Image.FileName);
                Model.Gallery_Image.SaveAs(Server.MapPath("~/Upload/Gallery/Image/" + Model.Gallery_Image.FileName));
                string FilePathForPhoto = "~/Upload/Gallery/Image/" + Model.Gallery_Image.FileName;
                Model.Gallery_Obj.Gallery_Image = FilePathForPhoto;
            }
            else
            {
            }
            Model.Gallery_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Gallery_Obj.Created_IP = SystemIP();
            int i = Manger.SaveGallery(Model.Gallery_Obj);
            return RedirectToAction("Gallery");
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateGallery(AdminModel Model)
        {
            IAdminManager Manger = new AdminManager();
            Model.Gallery_Obj.Modified_On = DateTime.Now;
            Model.Gallery_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Gallery_Obj.Modified_IP = SystemIP();

            int i = Manger.UpdateGallery(Model.Gallery_Obj);

            return RedirectToAction("Gallery");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteGallery(int Gallery_Id)
        {
            IAdminManager Manger = new AdminManager();
            int i = Manger.DeleteGallery(Gallery_Id);

            return RedirectToAction("Gallery");
        }

        #endregion

        #region CustomerEnquiry
      
        [CookiesExpireFilter]
        public ActionResult CustomerEnquiry()
        {
            AdminModel Model = new AdminModel();
            ICustomerManager CustomerManager = new CustomerManager();
            Model.List_CustomerEnquiry_Obj = CustomerManager.GetCustomerEnquiry(0);
            return View(Model);
        }
        #endregion

        #region EnquiryFollowUp
       
        [CookiesExpireFilter]
        public ActionResult EnquiryFollowUp(int? Customer_Enquiry_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            ICustomerManager CustomerManager = new CustomerManager();

            Model.List_EnquiryFollowUp_Obj = Manger.GetEnquiryFollowUp(0, Customer_Enquiry_Id);   
            Model.CustomerEnquiry_Obj = CustomerManager.GetCustomerEnquiry(Customer_Enquiry_Id).FirstOrDefault();
            return PartialView("_EnquiryFollowUp",Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveEnquiryFollowUp(AdminModel Model)
        {
            IAdminManager AdminMangerObj = new AdminManager();

            Model.EnquiryFollowUp_Obj.Created_By = 1;
            int i = AdminMangerObj.SaveEnquiryFollowUp(Model.EnquiryFollowUp_Obj);

            ICustomerManager CustomerMangerObj = new CustomerManager();
           
            Customer_Enquiry CustomerEnquiry_Obj = CustomerMangerObj.GetCustomerEnquiry(Model.CustomerEnquiry_Obj.Customer_Enquiry_Id).FirstOrDefault();
            CustomerEnquiry_Obj.Is_Final_Submit = Model.CustomerEnquiry_Obj.Is_Final_Submit;

            int z = CustomerMangerObj.UpdateCustomerEnquiry(CustomerEnquiry_Obj);

            return RedirectToAction("CustomerEnquiry");
        }
        #endregion

        #region EnquiryFollowUpList

        [CookiesExpireFilter]
        public ActionResult EnquiryFollowUpList(int? Customer_Enquiry_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            ICustomerManager CustomerManager = new CustomerManager();
            Model.List_EnquiryFollowUp_Obj = Manger.GetEnquiryFollowUp(0, Customer_Enquiry_Id);
            Model.List_CustomerEnquiry_Obj = CustomerManager.GetCustomerEnquiry(Customer_Enquiry_Id);
            return View(Model);
        }
        #endregion

        #region CustomerDemo

        [CookiesExpireFilter]
        public ActionResult CustomerDemo(int? Product_Id)
        {
            AdminModel Model = new AdminModel();
            ICustomerManager CustomerManager = new CustomerManager();
            Model.List_CustomerDemo_Obj = CustomerManager.GetCustomerDemo(0, Product_Id);
            //Model.List_CustomerEnquiry_Obj = CustomerManager.GetCustomerEnquiry(0);
            return View(Model);
        }
        #endregion

        #region DemoFollowUp

        [CookiesExpireFilter]
        public ActionResult DemoFollowUp(int? Customer_Demo_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_DemoFollowUp_Obj = Manger.GetDemoFollowUp(0, Customer_Demo_Id);
            ICustomerManager CustomerManager = new CustomerManager();
            Model.CustomerDemo_Obj = CustomerManager.GetCustomerDemo(Customer_Demo_Id, 0).FirstOrDefault();
            return PartialView("_DemoFollowUp",Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveDemoFollowUp(AdminModel Model)
        {
            IAdminManager AdminMangerObj = new AdminManager();

            Model.DemoFollowUp_Obj.Created_By = 1;
            int i = AdminMangerObj.SaveDemoFollowUp(Model.DemoFollowUp_Obj);

            ICustomerManager CustomerMangerObj = new CustomerManager();
            Customer_Demo CustomerDemo_Obj = CustomerMangerObj.GetCustomerDemo(Model.CustomerDemo_Obj.Customer_Demo_Id,0).FirstOrDefault();
            CustomerDemo_Obj.Is_Final_Submit = Model.CustomerDemo_Obj.Is_Final_Submit;

            int z = CustomerMangerObj.UpdateCustomerDemo(CustomerDemo_Obj);


            return RedirectToAction("CustomerDemo");
        }

        #endregion

        #region DemoFollowUpList

        [CookiesExpireFilter]
        public ActionResult DemoFollowUpList(int? Customer_Demo_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Manger = new AdminManager();
            Model.List_DemoFollowUp_Obj = Manger.GetDemoFollowUp(0, Customer_Demo_Id);
            ICustomerManager CustomerManager = new CustomerManager();
            Model.List_CustomerDemo_Obj = CustomerManager.GetCustomerDemo(Customer_Demo_Id, 0);
            return View(Model);
        }
        #endregion
    
        #region Banner

        [CookiesExpireFilter]
        public ActionResult Banner(int? Banner_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Banner_Manager_Obj = new AdminManager();
            Model.List_Banner_Obj = Banner_Manager_Obj.GetBanner(0);
            if (Banner_Id.HasValue)
            {
                Model.Banner_Obj = Banner_Manager_Obj.GetBanner(Banner_Id).FirstOrDefault();
            }
            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveBanner(AdminModel Model)
        {
            IAdminManager Banner_Manager_Obj = new AdminManager();
            Model.Banner_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Banner_Obj.Created_IP = SystemIP();
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Banner_Obj.Banner_Code = "B-" + Code.ToString();
            int No = 0;
            if (Model.Banner_Images != null)
            {
                string fullPath = Request.MapPath("/Upload/Banner/Image/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Banner_Obj.Banner_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Banner_Images.FileName);
                Model.Banner_Images.SaveAs(Server.MapPath("~/Upload/Banner/Image/" + Model.Banner_Obj.Banner_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Banner/Image/" + Model.Banner_Obj.Banner_Code + "_" + No + extension;
                Model.Banner_Obj.Banner_Images = FilePathForPhoto;
            }
            int Id = Banner_Manager_Obj.SaveBanner(Model.Banner_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Banner Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Banner !";
            }
            return RedirectToAction("Banner");
        }
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateBanner(AdminModel Model)
        {
            IAdminManager Banner_Manager_Obj = new AdminManager();
            Model.Banner_Obj.Modified_On = DateTime.Now;
            Model.Banner_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Banner_Obj.Modified_IP = SystemIP();
            int No = 0;
            if (Model.Banner_Images != null)
            {
                string fullPath = Request.MapPath("/Upload/Banner/Image/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Banner_Obj.Banner_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Banner_Images.FileName);
                Model.Banner_Images.SaveAs(Server.MapPath("~/Upload/Banner/Image/" + Model.Banner_Obj.Banner_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Banner/Image/" + Model.Banner_Obj.Banner_Code + "_" + No + extension;
                Model.Banner_Obj.Banner_Images = FilePathForPhoto;
            }
            int Id = Banner_Manager_Obj.UpdateBanner(Model.Banner_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Banner Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Banner !";
            }
            return RedirectToAction("Banner");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteBanner(int Banner_Id)
        {
            IAdminManager Banner_Manager_Obj = new AdminManager();
            int Id = Banner_Manager_Obj.DeleteBanner(Banner_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Banner Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Banner !";
            }
            return RedirectToAction("Banner");
        }
        #endregion

        #region BannerHeadingList

        [CookiesExpireFilter]
        public ActionResult BannerHeadingList(int? Banner_Heading_List_Id)
        {
            AdminModel Model = new AdminModel();
            IAdminManager Admin_Manager_Obj = new AdminManager();
            Model.List_Banner_Heading_List_Business_Obj = Admin_Manager_Obj.GetBannerHeadingList(0, null);
            Model.List_Banner_Obj = Admin_Manager_Obj.GetBanner(0);
            if (Banner_Heading_List_Id.HasValue)
            {
                Model.Banner_Heading_List_Business_Obj = Admin_Manager_Obj.GetBannerHeadingList(Banner_Heading_List_Id, 0).FirstOrDefault();
            }
            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveBannerHeadingList(AdminModel Model)
        {
            IAdminManager Admin_Manager_Obj = new AdminManager();
            Model.Banner_Heading_List_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Banner_Heading_List_Obj.Created_IP = SystemIP();
            int Id = Admin_Manager_Obj.SaveBannerHeadingList(Model.Banner_Heading_List_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Banner Heading List  Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Banner Heading List !";
            }
            return RedirectToAction("BannerHeadingList");
        }
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateBannerHeadingList(AdminModel Model)
        {
            IAdminManager Products_Obj = new AdminManager();
            Model.Banner_Heading_List_Obj.Modified_On = DateTime.Now;
            Model.Banner_Heading_List_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Banner_Heading_List_Obj.Modified_IP = SystemIP();
            int Id = Products_Obj.UpdateBannerHeadingList(Model.Banner_Heading_List_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Banner Heading List Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Banner Heading List !";
            }
            return RedirectToAction("BannerHeadingList");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteBannerHeadingList(int Banner_Heading_List_Id)
        {
            IAdminManager Admin_Manager_Obj = new AdminManager();
            int Id = Admin_Manager_Obj.DeleteBannerHeadingList(Banner_Heading_List_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Banner Heading List Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Banner Heading List!";
            }
            return RedirectToAction("BannerHeadingList");
        }
        #endregion
    }
}