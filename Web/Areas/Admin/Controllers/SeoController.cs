using BusinessLayer;
using BusinessLayer.Interface;
using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Areas.Admin.Models;
using Web.Controllers;

namespace Web.Areas.Admin.Controllers
{
    public class SeoController : Controller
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
       
        
        #region HomePageSeo

        [CookiesExpireFilter]
        public ActionResult HomePageSeo(int? Home_Page_Seo_Id)
        {
            SeoModel Model = new SeoModel();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Home_Page_Seo_Obj = Seo_Manager_Obj.GetHomePageSeo(0);
            if (Home_Page_Seo_Id.HasValue)
            {
                Model.Home_Page_Seo_Obj = Seo_Manager_Obj.GetHomePageSeo(Home_Page_Seo_Id).FirstOrDefault();
            }
            return View(Model);
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult SaveHomePageSeo(SeoModel Model)
        {
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Home_Page_Seo_Obj.Home_Page_Seo_Code = "HP-" + Code.ToString();
            int No = 0;
            No = 0;
            if (Model.Home_Page_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/Home/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Home_Page_Seo_Obj.Home_Page_Seo_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Home_Page_Seo_Og_Image.FileName);
                Model.Home_Page_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/Home/" + Model.Home_Page_Seo_Obj.Home_Page_Seo_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/Home/" + Model.Home_Page_Seo_Obj.Home_Page_Seo_Code + "_" + No + extension;
                Model.Home_Page_Seo_Obj.Og_Image = FilePathForPhoto;
            }

            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.Home_Page_Seo_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Home_Page_Seo_Obj.Created_IP = SystemIP();
            int Id = Seo_Manager_Obj.SaveHomePageSeo(Model.Home_Page_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Home Page Seo Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Home Page Seo !";
            }
            return RedirectToAction("HomePageSeo");
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult UpdateHomePageSeo(SeoModel Model)
        {
            ISeoManager Home_Page_Seo_Obj = new SeoManager();
            Model.Home_Page_Seo_Obj.Modified_On = DateTime.Now;
            Model.Home_Page_Seo_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Home_Page_Seo_Obj.Modified_IP = SystemIP();
            int No = 0;
            if (Model.Home_Page_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/Home/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Home_Page_Seo_Obj.Home_Page_Seo_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Home_Page_Seo_Og_Image.FileName);
                Model.Home_Page_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/Home/" + Model.Home_Page_Seo_Obj.Home_Page_Seo_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/Home/" + Model.Home_Page_Seo_Obj.Home_Page_Seo_Code + "_" + No + extension;
                Model.Home_Page_Seo_Obj.Og_Image = FilePathForPhoto;
            }

            int Id = Home_Page_Seo_Obj.UpdateHomePageSeo(Model.Home_Page_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Home Page Seo Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Home Page Seo !";
            }
            return RedirectToAction("HomePageSeo");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteHomePageSeo(int Home_Page_Seo_Id)
        {
            ISeoManager Seo_Manager_Obj = new SeoManager();
            int Id = Seo_Manager_Obj.DeleteHomePageSeo(Home_Page_Seo_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Home Page Seo Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Home Page Seo !";
            }
            return RedirectToAction("HomePageSeo");
        }
        #endregion
      
        #region CompanyProfileSeo

        [CookiesExpireFilter]
        public ActionResult CompanyProfileSeo(int? Company_Profile_Seo_Id)
        {
            SeoModel Model = new SeoModel();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Company_Profile_Seo_Obj = Seo_Manager_Obj.GetCompanyProfileSeo(0);
            if (Company_Profile_Seo_Id.HasValue)
            {
                Model.Company_Profile_Seo_Obj = Seo_Manager_Obj.GetCompanyProfileSeo(Company_Profile_Seo_Id).FirstOrDefault();
            }
            return View(Model);
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult SaveCompanyProfileSeo(SeoModel Model)
        {
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Company_Profile_Seo_Obj.Company_Profile_Seo_Code = "CP-" + Code.ToString();

            int No = 0;

            if (Model.Company_Profile_Seo_Images != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/Company/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Company_Profile_Seo_Obj.Company_Profile_Seo_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Company_Profile_Seo_Images.FileName);
                Model.Company_Profile_Seo_Images.SaveAs(Server.MapPath("~/Upload/Seo/Company/" + Model.Company_Profile_Seo_Obj.Company_Profile_Seo_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/Company/" + Model.Company_Profile_Seo_Obj.Company_Profile_Seo_Code + "_" + No + extension;
                Model.Company_Profile_Seo_Obj.Og_Image = FilePathForPhoto;
            }

            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.Company_Profile_Seo_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Company_Profile_Seo_Obj.Created_IP = SystemIP();
            int Id = Seo_Manager_Obj.SaveCompanyProfileSeo(Model.Company_Profile_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Company Profile Seo Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Company Profile Seo !";
            }
            return RedirectToAction("CompanyProfileSeo");
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult UpdateCompanyProfileSeo(SeoModel Model)
        {
            ISeoManager Company_Profile_Seo_Obj = new SeoManager();
            Model.Company_Profile_Seo_Obj.Modified_On = DateTime.Now;
            Model.Company_Profile_Seo_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Company_Profile_Seo_Obj.Modified_IP = SystemIP();

           int No = 0;
            if (Model.Company_Profile_Seo_Images != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/Company/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Company_Profile_Seo_Obj.Company_Profile_Seo_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Company_Profile_Seo_Images.FileName);
                Model.Company_Profile_Seo_Images.SaveAs(Server.MapPath("~/Upload/Seo/Company/" + Model.Company_Profile_Seo_Obj.Company_Profile_Seo_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/Company/" + Model.Company_Profile_Seo_Obj.Company_Profile_Seo_Code + "_" + No + extension;
                Model.Company_Profile_Seo_Obj.Og_Image = FilePathForPhoto;
            }
            int Id = Company_Profile_Seo_Obj.UpdateCompanyProfileSeo(Model.Company_Profile_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Company Profile Seo Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Company Profile Seo !";
            }
            return RedirectToAction("CompanyProfileSeo");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteCompanyProfileSeo(int Company_Profile_Seo_Id)
        {
            ISeoManager Seo_Manager_Obj = new SeoManager();
            int Id = Seo_Manager_Obj.DeleteCompanyProfileSeo(Company_Profile_Seo_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Company Profile Seo Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Company Profile Seo !";
            }
            return RedirectToAction("CompanyProfileSeo");
        }
        #endregion

        #region FaqSeo

        [CookiesExpireFilter]
        public ActionResult FaqSeo(int? Faq_Seo_Id)
        {
            SeoModel Model = new SeoModel();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Faq_Seo_Obj = Seo_Manager_Obj.GetFaqSeo(0);
            if (Faq_Seo_Id.HasValue)
            {
                Model.Faq_Seo_Obj = Seo_Manager_Obj.GetFaqSeo(Faq_Seo_Id).FirstOrDefault();
            }
            return View(Model);
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult SaveFaqSeo(SeoModel Model)
        {
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Faq_Seo_Obj.Faq_Seo_Code = "FQ-" + Code.ToString();

            int No = 0;
    
            No = 0;
            if (Model.Faq_Seo_Images != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/Image/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Faq_Seo_Obj.Faq_Seo_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Faq_Seo_Images.FileName);
                Model.Faq_Seo_Images.SaveAs(Server.MapPath("~/Upload/Seo/Image/" + Model.Faq_Seo_Obj.Faq_Seo_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/Image/" + Model.Faq_Seo_Obj.Faq_Seo_Code + "_" + No + extension;
                Model.Faq_Seo_Obj.Og_Image = FilePathForPhoto;
            }

            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.Faq_Seo_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Faq_Seo_Obj.Created_IP = SystemIP();
            int Id = Seo_Manager_Obj.SaveFaqSeo(Model.Faq_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Faq Seo Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Faq Seo !";
            }
            return RedirectToAction("FaqSeo");
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult UpdateFaqSeo(SeoModel Model)
        {
            ISeoManager Faq_Seo_Obj = new SeoManager();
            Model.Faq_Seo_Obj.Modified_On = DateTime.Now;
            Model.Faq_Seo_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Faq_Seo_Obj.Modified_IP = SystemIP();
            int No = 0;

            No = 0;
            if (Model.Faq_Seo_Images != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/Image/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Faq_Seo_Obj.Faq_Seo_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Faq_Seo_Images.FileName);
                Model.Faq_Seo_Images.SaveAs(Server.MapPath("~/Upload/Seo/Image/" + Model.Faq_Seo_Obj.Faq_Seo_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/Image/" + Model.Faq_Seo_Obj.Faq_Seo_Code + "_" + No + extension;
                Model.Faq_Seo_Obj.Og_Image = FilePathForPhoto;
            }
            int Id = Faq_Seo_Obj.UpdateFaqSeo(Model.Faq_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Faq  Seo Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Faq Seo !";
            }
            return RedirectToAction("FaqSeo");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteFaqSeo(int Faq_Seo_Id)
        {
            ISeoManager Seo_Manager_Obj = new SeoManager();
            int Id = Seo_Manager_Obj.DeleteFaqSeo(Faq_Seo_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Faq Seo Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Faq Seo !";
            }
            return RedirectToAction("FaqSeo");
        }
        #endregion

        #region Client Seo
        [CookiesExpireFilter]
        public ActionResult ClientSeo(int? Client_Seo_Id) {
            SeoModel Model = new SeoModel();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Client_Seo_Obj = Seo_Manager_Obj.GetClientSeo(0);
            if (Client_Seo_Id.HasValue)
            {
                Model.Client_Seo_Obj = Seo_Manager_Obj.GetClientSeo(Client_Seo_Id).FirstOrDefault();
            }
            return View(Model);
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult SaveClientSeo(SeoModel Model)
        {
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Client_Seo_Obj.Client_Code = "CSC-" + Code.ToString();

            int No = 0;

            No = 0;
            if (Model.Client_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/ClientSeo/OgImage");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Client_Seo_Obj.Client_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Client_Seo_Og_Image.FileName);
                Model.Client_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/ClientSeo/OgImage" + Model.Client_Seo_Obj.Client_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/ClientSeo/OgImage" + Model.Client_Seo_Obj.Client_Code + "_" + No + extension;
                Model.Client_Seo_Obj.Og_Image = FilePathForPhoto;
            }

            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.Client_Seo_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Client_Seo_Obj.Created_IP = SystemIP();
            int Id = Seo_Manager_Obj.SaveClientSeo(Model.Client_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Client Seo Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Client Seo !";
            }
            return RedirectToAction("ClientSeo");
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult UpdateClientSeo(SeoModel Model)
        {
            ISeoManager Client_Seo_Obj = new SeoManager();
            Model.Client_Seo_Obj.Modified_On = DateTime.Now;
            Model.Client_Seo_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Client_Seo_Obj.Modified_IP = SystemIP();
            int No = 0;

            No = 0;
            if (Model.Client_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/ClientSeo/OgImage");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Client_Seo_Obj.Client_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Client_Seo_Og_Image.FileName);
                Model.Client_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/ClientSeo/OgImage" + Model.Client_Seo_Obj.Client_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/ClientSeo/OgImage" + Model.Client_Seo_Obj.Client_Code + "_" + No + extension;
                Model.Client_Seo_Obj.Og_Image = FilePathForPhoto;
            }
            int Id = Client_Seo_Obj.UpdateClientSeo(Model.Client_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Client  Seo Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Client Seo !";
            }
            return RedirectToAction("ClientSeo");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteClientSeo(int Client_Seo_Id)
        {
            ISeoManager Seo_Manager_Obj = new SeoManager();
            int Id = Seo_Manager_Obj.DeleteClientSeo(Client_Seo_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Faq Seo Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Faq Seo !";
            }
            return RedirectToAction("ClientSeo");
        }
        #endregion

        #region Blog Seo
        [CookiesExpireFilter]
        public ActionResult BlogSeo(int? Blog_Seo_Id)
        {
            SeoModel Model = new SeoModel();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Blog_Seo_Obj = Seo_Manager_Obj.GetBlogSeo(0);
            if (Blog_Seo_Id.HasValue)
            {
                Model.Blog_Seo_Obj = Seo_Manager_Obj.GetBlogSeo(Blog_Seo_Id).FirstOrDefault();
            }
            return View(Model);
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult SaveBlogSeo(SeoModel Model)
        {
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Blog_Seo_Obj.Blog_Code = "BS-" + Code.ToString();

            int No = 0;

            No = 0;
            if (Model.Blog_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/BlogSeo/OgImage");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Blog_Seo_Obj.Blog_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Blog_Seo_Og_Image.FileName);
                Model.Blog_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/BlogSeo/OgImage" + Model.Blog_Seo_Obj.Blog_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/BlogSeo/OgImage" + Model.Blog_Seo_Obj.Blog_Code + "_" + No + extension;
                Model.Blog_Seo_Obj.Og_Image = FilePathForPhoto;
            }

            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.Blog_Seo_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Blog_Seo_Obj.Created_IP = SystemIP();
            int Id = Seo_Manager_Obj.SaveBlogSeo(Model.Blog_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Blog Seo Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Blog Seo !";
            }
            return RedirectToAction("BlogSeo");
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult UpdateBlogSeo(SeoModel Model)
        {
            ISeoManager Blog_Seo_Obj = new SeoManager();
            Model.Blog_Seo_Obj.Modified_On = DateTime.Now;
            Model.Blog_Seo_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Blog_Seo_Obj.Modified_IP = SystemIP();
            int No = 0;

            No = 0;
            if (Model.Blog_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/BlogSeo/OgImage");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Blog_Seo_Obj.Blog_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Blog_Seo_Og_Image.FileName);
                Model.Blog_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/BlogSeo/OgImage" + Model.Blog_Seo_Obj.Blog_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/BlogSeo/OgImage" + Model.Blog_Seo_Obj.Blog_Code + "_" + No + extension;
                Model.Blog_Seo_Obj.Og_Image = FilePathForPhoto;
            }
            int Id = Blog_Seo_Obj.UpdateBlogSeo(Model.Blog_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Blog  Seo Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Blog Seo !";
            }
            return RedirectToAction("BlogSeo");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteBlogSeo(int Blog_Seo_Id)
        {
            ISeoManager Seo_Manager_Obj = new SeoManager();
            int Id = Seo_Manager_Obj.DeleteBlogSeo(Blog_Seo_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Faq Seo Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Faq Seo !";
            }
            return RedirectToAction("BlogSeo");
        }
        #endregion

        #region Contact Seo
        [CookiesExpireFilter]
        public ActionResult ContactSeo(int? Contact_Seo_Id)
        {
            SeoModel Model = new SeoModel();
            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.List_Contact_Seo_Obj = Seo_Manager_Obj.GetContactSeo(0);
            if (Contact_Seo_Id.HasValue)
            {
                Model.Contact_Seo_Obj = Seo_Manager_Obj.GetContactSeo(Contact_Seo_Id).FirstOrDefault();
            }
            return View(Model);
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult SaveContactSeo(SeoModel Model)
        {
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Contact_Seo_Obj.Contact_Code = "CS-" + Code.ToString();

            int No = 0;

            No = 0;
            if (Model.Contact_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/ContactSeo/OgImage");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Contact_Seo_Obj.Contact_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Contact_Seo_Og_Image.FileName);
                Model.Contact_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/ContactSeo/OgImage" + Model.Contact_Seo_Obj.Contact_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/ContactSeo/OgImage" + Model.Contact_Seo_Obj.Contact_Code + "_" + No + extension;
                Model.Contact_Seo_Obj.Og_Image = FilePathForPhoto;
            }

            ISeoManager Seo_Manager_Obj = new SeoManager();
            Model.Contact_Seo_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Contact_Seo_Obj.Created_IP = SystemIP();
            int Id = Seo_Manager_Obj.SaveContactSeo(Model.Contact_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Contact Seo Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Contact Seo !";
            }
            return RedirectToAction("ContactSeo");
        }

        [HttpPost]
        [CookiesExpireFilter]
        public ActionResult UpdateContactSeo(SeoModel Model)
        {
            ISeoManager Contact_Seo_Obj = new SeoManager();
            Model.Contact_Seo_Obj.Modified_On = DateTime.Now;
            Model.Contact_Seo_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Contact_Seo_Obj.Modified_IP = SystemIP();
            int No = 0;

            No = 0;
            if (Model.Contact_Seo_Og_Image != null)
            {
                string fullPath = Request.MapPath("~/Upload/Seo/ContactSeo/OgImage");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Contact_Seo_Obj.Contact_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Contact_Seo_Og_Image.FileName);
                Model.Contact_Seo_Og_Image.SaveAs(Server.MapPath("~/Upload/Seo/ContactSeo/OgImage" + Model.Contact_Seo_Obj.Contact_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Seo/ContactSeo/OgImage" + Model.Contact_Seo_Obj.Contact_Code + "_" + No + extension;
                Model.Contact_Seo_Obj.Og_Image = FilePathForPhoto;
            }
            int Id = Contact_Seo_Obj.UpdateContactSeo(Model.Contact_Seo_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Contact  Seo Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Contact Seo !";
            }
            return RedirectToAction("ContactSeo");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteContactSeo(int Contact_Seo_Id)
        {
            ISeoManager Seo_Manager_Obj = new SeoManager();
            int Id = Seo_Manager_Obj.DeleteContactSeo(Contact_Seo_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Faq Seo Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Faq Seo !";
            }
            return RedirectToAction("ContactSeo");
        }
        #endregion
    }
}