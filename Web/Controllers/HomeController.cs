using BusinessLayer;
using BusinessLayer.Interface;
using Domain;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Web.Models;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        #region Home
        public ActionResult Home()
        {
            HomeModel Model = new HomeModel();
            ICustomerManager Manger = new CustomerManager();
            IAdminManager AdminManager = new AdminManager();
            IProductManager Product_Manager_Obj = new ProductManager();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_CustomerEnquiry_Obj = Manger.GetCustomerEnquiry(0);
            Model.List_ClientFeedback_Obj = AdminManager.GetClientFeedback(0);
            Model.List_Banner_Obj = AdminManager.GetBanner(0);
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            Model.List_Banner_Heading_List_Business_Obj = AdminManager.GetBannerHeadingList(0, 0);
            Model.Home_Page_Seo_Obj = Seo_Manager_Obj.GetHomePageSeo(0).FirstOrDefault();
            return View(Model);
        }

        #endregion

        #region  Product Details
        public ActionResult ProductDetails(string Page_Link)
        {
            HomeModel Model = new HomeModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            Model.Products_Details_Business_Obj = Product_Manager_Obj.GetProductsDetails(0,0, Page_Link).FirstOrDefault();
            var Products_Id = Model.Products_Details_Business_Obj.FK_Products_Id;
            Model.List_Product_Overview_Business_Obj = Product_Manager_Obj.GetProductOverview(0, Products_Id);
            Model.Product_Feature_Business_Obj = Product_Manager_Obj.GetProductFeature(0, Products_Id).FirstOrDefault();
            Model.List_Software_Feature_Module_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModule(0, Products_Id);
            Model.List_Software_Feature_Module_Details_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModuleDetails(0, 0, Products_Id);
            return View(Model);
        }
        #endregion

        //public ActionResult ProductDetails(int Products_Id)
        //{
        //    HomeModel Model = new HomeModel();
        //    IProductManager Product_Manager_Obj = new ProductManager();
        //    Model.Products_Details_Business_Obj = Product_Manager_Obj.GetProductsDetails(0, Products_Id).FirstOrDefault();
        //    Model.List_Product_Overview_Business_Obj = Product_Manager_Obj.GetProductOverview(0, Products_Id);
        //    Model.Product_Feature_Business_Obj = Product_Manager_Obj.GetProductFeature(0, Products_Id).FirstOrDefault();
        //    Model.List_Software_Feature_Module_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModule(0, Products_Id);
        //    Model.List_Software_Feature_Module_Details_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModuleDetails(0, 0, Products_Id);
        //    return View(Model);
        //}

        #region Header
        public ActionResult Header()
        {
            HomeModel Model = new HomeModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Details_Business_Obj = Product_Manager_Obj.GetProductsDetails(0, 0, null);
            return PartialView("_Header", Model);
        }

        #endregion

        #region Footer
        public ActionResult Footer()
        {
            HomeModel Model = new HomeModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Details_Business_Obj = Product_Manager_Obj.GetProductsDetails(0, 0, null);
            return PartialView("_Footer", Model);
        }

        #endregion

        #region Company
        public ActionResult Company()
        {
            //Redirect to SEO-friendly URL if accessed via /Home/Company
            if (!Request.RawUrl.Equals("/company-profile", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("CompanyProfile");
            }
            HomeModel Model = new HomeModel();
            IAdminManager Manager = new AdminManager();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_ClientFeedback_Obj = Manager.GetClientFeedback(0);
            Model.Company_Profile_Seo_Obj = Seo_Manager_Obj.GetCompanyProfileSeo(0).FirstOrDefault();
            return View(Model);
        }

        #endregion

        #region FAQs
        public ActionResult FAQs()
        {
            HomeModel Model = new HomeModel();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.Faq_Seo_Obj = Seo_Manager_Obj.GetFaqSeo(0).FirstOrDefault();
            return View(Model);
        }

        #endregion

        #region Contact
        public ActionResult Contact()
        {
            //Redirect to SEO-friendly URL if accessed via /Home/Contact
            if (!Request.RawUrl.Equals("/contact-us", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("Contact");
            }
            HomeModel Model = new HomeModel();
            ICustomerManager Manger = new CustomerManager();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Contact_Seo_Obj = Seo_Manager_Obj.GetContactSeo(0);
            Model.Contact_Seo_Obj = Model.List_Contact_Seo_Obj.FirstOrDefault();
            Model.List_CustomerEnquiry_Obj = Manger.GetCustomerEnquiry(0);
            return View(Model);
        }

        #endregion

        #region Products
        public ActionResult Products()
        {
            return View();
        }

        #endregion

        #region Portfolio
        public ActionResult Portfolio()
        {
            HomeModel Model = new HomeModel();
            IAdminManager Manager = new AdminManager();
            Model.List_Portfolio_Obj = Manager.GetPortfolio(0, 0);

            return View(Model);
        }

        #endregion

        #region TutorialVideo
        public ActionResult TutorialVideo()
        {
            HomeModel Model = new HomeModel();
            IAdminManager Manager = new AdminManager();
            Model.List_TutorialVideo_Obj = Manager.GetTutorialVideo(0);

            return View(Model);
        }

        #endregion

        #region Gallery
        public ActionResult Gallery(int? Portfolio_Id)
        {
            HomeModel Model = new HomeModel();
            IAdminManager Manager = new AdminManager();

            Model.List_Gallery_Obj = Manager.GetGallery(0, Portfolio_Id);

            return View(Model);
        }

        #endregion

        #region Clientfeedback
        public ActionResult Clientfeedback()
        {
            //Redirect to SEO-friendly URL if accessed via /Home/Clientfeedback
            if (!Request.RawUrl.Equals("/our-client", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("OurClient");
            }
            HomeModel Model = new HomeModel();
            IAdminManager Manager = new AdminManager();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Client_Seo_Obj = Seo_Manager_Obj.GetClientSeo(0);
            Model.Client_Seo_Obj = Model.List_Client_Seo_Obj.FirstOrDefault();
            Model.List_ClientFeedback_Obj = Manager.GetClientFeedback(0);
            return View(Model);
        }

        #endregion

        #region WorkProcess
        public ActionResult WorkProcess()
        {
            return View();
        }

        #endregion

        //public ActionResult Blogs(int? Blog_Category_Id)
        //{
        //    HomeModel Model = new HomeModel();
        //    IAdminManager Manager = new AdminManager();
        //    Model.List_Blog_Obj = Manager.GetBlog(0, Blog_Category_Id, null);

        //    return View(Model);
        //}

        #region Blogs
        public ActionResult Blogs()
        {
            // Redirect to SEO-friendly route if accessed via /Home/Blogs or any non-/blog path
            if (!Request.RawUrl.Equals("/blog", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("Blogs");
            }
            HomeModel Model = new HomeModel();
            IAdminManager Manager = new AdminManager();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Blog_Seo_Obj = Seo_Manager_Obj.GetBlogSeo(0);
            Model.Blog_Seo_Obj = Model.List_Blog_Seo_Obj.FirstOrDefault();
            Model.List_Blog_Obj = Manager.GetBlog(0, 0, null);
            return View(Model);
        }

        #endregion

        #region BlogDetails
        public ActionResult BlogDetails(string Blog_Link)
        {

            HomeModel Model = new HomeModel();
            IAdminManager Manager = new AdminManager();
            ICustomerManager CustomerManager = new CustomerManager();
            Model.List_Blog_Obj = Manager.GetBlog(0, 0, Blog_Link).Take(10).ToList();
            Model.Blog_Obj = Manager.GetBlog(0, 0, Blog_Link).FirstOrDefault();
            Model.List_BlogCategory_Obj = Manager.GetBlogCategory(0);
            var Blog_Id = Model.Blog_Obj.Blog_Id;
            Model.List_Blog_FAQ_Business_Obj = Manager.GetBlogFAQ(0,0);
            Model.List_CustomerEnquiry_Obj = CustomerManager.GetCustomerEnquiry(0);
            Model.List_CustomerComment_Obj = CustomerManager.GetCustomerComment(0, Blog_Id, 2);
            return View(Model);
        }

        #endregion

        #region NidhiSoftware
        public ActionResult NidhiSoftware()
        {
            HomeModel Model = new HomeModel();
            ICustomerManager Manger = new CustomerManager();

            Model.List_CustomerEnquiry_Obj = Manger.GetCustomerEnquiry(0);


            return View(Model);
        }

        #endregion

        #region NBFCSoftware
        public ActionResult NBFCSoftware()
        {
            HomeModel Model = new HomeModel();
            ICustomerManager Manger = new CustomerManager();

            Model.List_CustomerEnquiry_Obj = Manger.GetCustomerEnquiry(0);


            return View(Model);
        }

        #endregion

        #region CooperativeSoftware
        public ActionResult CooperativeSoftware()
        {
            HomeModel Model = new HomeModel();
            ICustomerManager Manger = new CustomerManager();

            Model.List_CustomerEnquiry_Obj = Manger.GetCustomerEnquiry(0);


            return View(Model);
        }

        #endregion

        #region MicrofinanceSoftware
        public ActionResult MicrofinanceSoftware()
        {
            HomeModel Model = new HomeModel();
            ICustomerManager Manger = new CustomerManager();

            Model.List_CustomerEnquiry_Obj = Manger.GetCustomerEnquiry(0);


            return View(Model);
        }

        #endregion

        #region PrivacyPolicy
        public ActionResult PrivacyPolicy()
        {
            // Redirect to SEO-friendly route if accessed via /Home/PrivacyPolicy or any non-/privacy-policy path
            if (!Request.RawUrl.Equals("/privacy-policy", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("Privacy");
            }
            return View();
        }

        #endregion

        #region TermsConditions
        public ActionResult TermsConditions()
        {
            // Redirect to SEO-friendly route if accessed via /Home/TermsConditions or any non-/terms-and-conditions path
            if (!Request.RawUrl.Equals("/terms-and-conditions", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("Terms");
            }
            return View();
        }

        #endregion

        #region Sitemap
        public ActionResult Sitemap()
        {
            // Redirect to SEO-friendly route if accessed via /Home/Sitemap or any non-/sitemap path
            if (!Request.RawUrl.Equals("/sitemap", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("Sitemap");
            }
            return View();
        }

        #endregion

        #region Error404
        public ActionResult Error404()
        {
            // Redirect to SEO-friendly route if accessed via /Home/Error404 or any non-/error404 path
            if (!Request.RawUrl.Equals("/error404", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("Error404");
            }
            return View();
        }

        #endregion

        #region ThankYou
        public ActionResult ThankYou()
        {
            // Redirect to SEO-friendly route if accessed via /Home/ThankYou or any non-/thank-you path
            if (!Request.RawUrl.Equals("/thank-you", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("ThankYou");
            }
            ViewBag.Title = "ThankYou";
            return View();
        }

        #endregion

        #region Upload Image By Ck Editer
        public ActionResult UploadImage(HttpPostedFileBase upload)
        {
            try
            {
                if (upload != null && upload.ContentLength > 0)
                {
                    // Generate a random blog code
                    Random rnd = new Random();
                    int code = rnd.Next(1000000, 9999999);
                    string blogCode = "BEC-" + code.ToString();

                    // Define the upload directory
                    string uploadPath = Server.MapPath("~/Upload/Blog/editor-image/");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    // Count existing files with the same blog code
                    int no = 0;
                    string[] files = Directory.GetFiles(uploadPath, blogCode + "*");
                    no = files.Length;

                    // Get file extension and save the file with a unique name
                    string extension = Path.GetExtension(upload.FileName);
                    string fileName = blogCode + "_" + no + extension;
                    string filePath = Path.Combine(uploadPath, fileName);

                    upload.SaveAs(filePath);

                    // Generate image URL
                    string imageUrl = Url.Content("~/Upload/Blog/editor-image/" + fileName);

                    return Json(new
                    {
                        uploaded = true,
                        url = imageUrl
                    });
                }
                else
                {
                    return Json(new
                    {
                        uploaded = false,
                        error = new { message = "Upload failed: No file received." }
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    uploaded = false,
                    error = new { message = "Upload failed: " + ex.Message }
                });
            }
        }

        #endregion
    }
}