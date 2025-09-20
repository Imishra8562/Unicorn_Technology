using BusinessLayer;
using BusinessLayer.Interface;
using Common;
using Domain;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Areas.Admin.Model;
using Web.Controllers;



namespace Web.Areas.Admin.Controllers
{
    public class ProductController : Controller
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

        #region Products

        [CookiesExpireFilter]
        public ActionResult Products(int? Products_Id)
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(Products_Id, null);
            if (Products_Id.HasValue)
            {
                Model.Products_Obj = Product_Manager_Obj.GetProducts(Products_Id, null).FirstOrDefault();
            }
            return View(Model);
        }

       [CookiesExpireFilter]
       [HttpPost]
        public ActionResult SaveProducts(ProductModel Model)
        {
            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Products_Obj.Products_Code = "P-" + Code.ToString();

            int No = 0;
            if (Model.Products_Icon != null)
            {
                string fullPath = Request.MapPath("/Upload/Product/Product_Icon/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Obj.Products_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Products_Icon.FileName);
                Model.Products_Icon.SaveAs(Server.MapPath("~/Upload/Product/Product_Icon/" + Model.Products_Obj.Products_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Product_Icon/" + Model.Products_Obj.Products_Code + "_" + No + extension;
                Model.Products_Obj.Products_Icon = FilePathForPhoto;
            }

             No = 0;
            if (Model.Products_Images != null)
            {
                string fullPath = Request.MapPath("/Upload/Product/Image/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Obj.Products_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Products_Images.FileName);
                Model.Products_Images.SaveAs(Server.MapPath("~/Upload/Product/Image/" + Model.Products_Obj.Products_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Image/" + Model.Products_Obj.Products_Code + "_" + No + extension;
                Model.Products_Obj.Products_Images = FilePathForPhoto;
            }

            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Products_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Products_Obj.Created_IP = SystemIP();
            int Id = Product_Manager_Obj.SaveProducts(Model.Products_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Products Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Products !";
            }
            return RedirectToAction("Products");
        }
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateProducts(ProductModel Model)
        {
            IProductManager Products_Obj = new ProductManager();
            Model.Products_Obj.Modified_On = DateTime.Now;
            Model.Products_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Products_Obj.Modified_IP = SystemIP();
            int No = 0;
            if (Model.Products_Icon != null)
            {
                string fullPath = Request.MapPath("/Upload/Product/Product_Icon/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Obj.Products_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Products_Icon.FileName);
                Model.Products_Icon.SaveAs(Server.MapPath("~/Upload/Product/Product_Icon/" + Model.Products_Obj.Products_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Product_Icon/" + Model.Products_Obj.Products_Code + "_" + No + extension;
                Model.Products_Obj.Products_Icon = FilePathForPhoto;
            }

             No = 0;
            if (Model.Products_Images != null)
            {
                string fullPath = Request.MapPath("~/Upload/Product/Image/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Obj.Products_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Products_Images.FileName);
                Model.Products_Images.SaveAs(Server.MapPath("~/Upload/Product/Image/" + Model.Products_Obj.Products_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Image/" + Model.Products_Obj.Products_Code + "_" + No + extension;
                Model.Products_Obj.Products_Images = FilePathForPhoto;
            }
            int Id = Products_Obj.UpdateProducts(Model.Products_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Products Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Products !";
            }
            return RedirectToAction("Products");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteProducts(int Products_Id)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            int Id = Product_Manager_Obj.DeleteProducts(Products_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Products Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Products !";
            }
            return RedirectToAction("Products");
        }
        #endregion

        #region ProductsDetails

        [CookiesExpireFilter]
        public ActionResult ProductsDetails(int? Products_Details_Id)
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            Model.List_Products_Details_Business_Obj = Product_Manager_Obj.GetProductsDetails(Products_Details_Id, 0,null);
            if (Products_Details_Id.HasValue)
            {
                Model.Products_Details_Obj = Product_Manager_Obj.GetProductsDetails(Products_Details_Id, 0, null).FirstOrDefault();
            }
            return View(Model);
        }

        //[CookiesExpireFilter]
        //[HttpPost, ValidateInput(false)]
        //public ActionResult SaveProductsDetails(ProductModel Model)
        //{
        //    IProductManager Product_Manager_Obj = new ProductManager();
        //    Model.Products_Details_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
        //    Model.Products_Details_Obj.Created_IP = SystemIP();

        //    //Image
        //    Random rnd = new Random();
        //    int Code = rnd.Next(1000000, 9999999);
        //    Model.Products_Details_Obj.Products_Details_Code = "PD-" + Code.ToString();
        //    int No = 0;
        //    if (Model.Banner_Images_1 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Banner/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Banner_Images_1.FileName);
        //        Model.Banner_Images_1.SaveAs(Server.MapPath("~/Upload/Product/Banner/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Banner/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Banner_Images_1 = FilePathForPhoto;
        //    }
        //    No = 0;
        //    if (Model.About_Product_Images_1 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/About_Product_Images_1/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.About_Product_Images_1.FileName);
        //        Model.About_Product_Images_1.SaveAs(Server.MapPath("~/Upload/Product/About_Product_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/About_Product_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.About_Product_Images_1 = FilePathForPhoto;
        //    }
        //    No = 0;
        //    if (Model.About_Product_Images_2 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/About_Product_Images_2/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.About_Product_Images_1.FileName);
        //        Model.About_Product_Images_1.SaveAs(Server.MapPath("~/Upload/Product/About_Product_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/About_Product_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.About_Product_Images_2 = FilePathForPhoto;
        //    }
        //    No = 0;

        //    if (Model.Feature_Images_1 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Feature_Images_1/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Feature_Images_1.FileName);
        //        Model.Feature_Images_1.SaveAs(Server.MapPath("~/Upload/Product/Feature_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Feature_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Feature_Images_1 = FilePathForPhoto;
        //    }

        //    No = 0;
        //    if (Model.Feature_Images_2 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Feature_Images_2/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Feature_Images_2.FileName);
        //        Model.Feature_Images_2.SaveAs(Server.MapPath("~/Upload/Product/Feature_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Feature_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Feature_Images_2 = FilePathForPhoto;
        //    }

        //    No = 0;
        //    if (Model.Og_Images != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Og_Images/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Og_Images.FileName);
        //        Model.Og_Images.SaveAs(Server.MapPath("~/Upload/Product/Og_Images/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Og_Images/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Og_Images = FilePathForPhoto;
        //    }

        //    int Id = Product_Manager_Obj.SaveProductsDetails(Model.Products_Details_Obj);
        //    if (Id != 0 && Id > 0)
        //    {
        //        TempData["AlertType"] = "SUCCESS";
        //        TempData["AlertMessage"] = "Products Details Added Successfully !";
        //    }
        //    else
        //    {
        //        TempData["AlertType"] = "ERROR";
        //        TempData["AlertMessage"] = "Sorry, Failed to Add Products Details !";
        //    }
        //    return RedirectToAction("ListProductDetails");
        //}
        public void SaveCompressedImage(HttpPostedFileBase file, string savePath, int quality = 70)
        {
            using (MemoryStream inStream = new MemoryStream())
            {
                file.InputStream.CopyTo(inStream);
                byte[] photoBytes = inStream.ToArray();

                using (MemoryStream outStream = new MemoryStream())
                {
                    using (ImageProcessor.ImageFactory imageFactory = new ImageProcessor.ImageFactory(preserveExifData: true))
                    {
                        imageFactory.Load(photoBytes)
                                    .Format(new ImageProcessor.Imaging.Formats.JpegFormat { Quality = quality })
                                    .Save(outStream);
                    }
                    System.IO.File.WriteAllBytes(savePath, outStream.ToArray());
                }
            }
        }
        [CookiesExpireFilter]
        [HttpPost, ValidateInput(false)]
        public ActionResult SaveProductsDetails(ProductModel Model)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Products_Details_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Products_Details_Obj.Created_IP = SystemIP();

            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Products_Details_Obj.Products_Details_Code = "PD-" + Code.ToString();
            int No = 0;

            var uploadTargets = new[]
            {
        new { File = Model.Banner_Images_1, Folder = "Banner", PropName = "Banner_Images_1" },
        new { File = Model.About_Product_Images_1, Folder = "About_Product_Images_1", PropName = "About_Product_Images_1" },
        new { File = Model.About_Product_Images_2, Folder = "About_Product_Images_2", PropName = "About_Product_Images_2" },
        new { File = Model.Feature_Images_1, Folder = "Feature_Images_1", PropName = "Feature_Images_1" },
        new { File = Model.Feature_Images_2, Folder = "Feature_Images_2", PropName = "Feature_Images_2" },
        new { File = Model.Og_Images, Folder = "Og_Images", PropName = "Og_Images" }
    };

            foreach (var item in uploadTargets)
            {
                if (item.File != null)
                {
                    No = 0;
                    string fullPath = Request.MapPath("/Upload/Product/" + item.Folder + "/");
                    string[] files = System.IO.Directory.GetFiles(fullPath, Model.Products_Details_Obj.Products_Details_Code + "*");
                    foreach (string f in files) { No += 1; }

                    string extension = Path.GetExtension(item.File.FileName).ToLower();
                    string fileName = Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
                    string savePath = Path.Combine(fullPath, fileName);
                    string relativePath = "~/Upload/Product/" + item.Folder + "/" + fileName;

                    bool isImage = extension == ".jpg" || extension == ".jpeg" || extension == ".png";
                    bool isLarge = item.File.ContentLength > 5 * 1024 * 1024;

                    if (isImage && isLarge)
                        SaveCompressedImage(item.File, savePath); // Compress & Save
                    else
                        item.File.SaveAs(savePath); // Save as-is

                    // Dynamically assign the saved path to the correct property
                    typeof(Products_Details).GetProperty(item.PropName).SetValue(Model.Products_Details_Obj, relativePath);
                }
            }

            int Id = Product_Manager_Obj.SaveProductsDetails(Model.Products_Details_Obj);
            if (Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Products Details Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Products Details !";
            }

            return RedirectToAction("ListProductDetails");
        }


        //public ActionResult UpdateProductsDetails(ProductModel Model)
        //{
        //    IProductManager Product_Manager_Obj = new ProductManager();
        //    Model.Products_Details_Obj.Modified_On = DateTime.Now;
        //    Model.Products_Details_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
        //    Model.Products_Details_Obj.Modified_IP = SystemIP();

        //    int No = 0;
        //    if (Model.Banner_Images_1 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Banner/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Banner_Images_1.FileName);
        //        Model.Banner_Images_1.SaveAs(Server.MapPath("~/Upload/Product/Banner/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Banner/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Banner_Images_1 = FilePathForPhoto;
        //    }

        //    No = 0;
        //    if (Model.About_Product_Images_1 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/About_Product_Images_1/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.About_Product_Images_1.FileName);
        //        Model.About_Product_Images_1.SaveAs(Server.MapPath("~/Upload/Product/About_Product_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/About_Product_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.About_Product_Images_1 = FilePathForPhoto;
        //    }
        //    No = 0;
        //    if (Model.About_Product_Images_2 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/About_Product_Images_2/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.About_Product_Images_1.FileName);
        //        Model.About_Product_Images_1.SaveAs(Server.MapPath("~/Upload/Product/About_Product_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/About_Product_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.About_Product_Images_2 = FilePathForPhoto;
        //    }
        //    No = 0;

        //    if (Model.Feature_Images_1 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Feature_Images_1/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Feature_Images_1.FileName);
        //        Model.Feature_Images_1.SaveAs(Server.MapPath("~/Upload/Product/Feature_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Feature_Images_1/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Feature_Images_1 = FilePathForPhoto;
        //    }

        //    No = 0;
        //    if (Model.Feature_Images_2 != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Feature_Images_2/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Feature_Images_2.FileName);
        //        Model.Feature_Images_2.SaveAs(Server.MapPath("~/Upload/Product/Feature_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Feature_Images_2/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Feature_Images_2 = FilePathForPhoto;
        //    }

        //    No = 0;
        //    if (Model.Og_Images != null)
        //    {
        //        string fullPath = Request.MapPath("/Upload/Product/Og_Images/");
        //        string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Products_Details_Obj.Products_Details_Code + "*"));
        //        foreach (string f in files)
        //        {
        //            No += 1;
        //        }
        //        string extension = System.IO.Path.GetExtension(Model.Og_Images.FileName);
        //        Model.Og_Images.SaveAs(Server.MapPath("~/Upload/Product/Og_Images/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension));
        //        string FilePathForPhoto = "~/Upload/Product/Og_Images/" + Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
        //        Model.Products_Details_Obj.Og_Images = FilePathForPhoto;
        //    }

        //    int Id = Product_Manager_Obj.UpdateProductsDetails(Model.Products_Details_Obj);

        //    if (Id != 0 && Id > 0)
        //    {
        //        TempData["AlertType"] = "SUCCESS";
        //        TempData["AlertMessage"] = " Products Updated Successfully !";
        //    }
        //    else
        //    {
        //        TempData["AlertType"] = "ERROR";
        //        TempData["AlertMessage"] = "Sorry, Failed to Update Products !";
        //    }
        //    return RedirectToAction("ListProductDetails");
        //}
        [CookiesExpireFilter]
        [HttpPost, ValidateInput(false)]
        public ActionResult UpdateProductsDetails(ProductModel Model)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Products_Details_Obj.Modified_On = DateTime.Now;
            Model.Products_Details_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Products_Details_Obj.Modified_IP = SystemIP();

            int No = 0;

            var uploadTargets = new[]
            {
        new { File = Model.Banner_Images_1, Folder = "Banner", PropName = "Banner_Images_1" },
        new { File = Model.About_Product_Images_1, Folder = "About_Product_Images_1", PropName = "About_Product_Images_1" },
        new { File = Model.About_Product_Images_2, Folder = "About_Product_Images_2", PropName = "About_Product_Images_2" },
        new { File = Model.Feature_Images_1, Folder = "Feature_Images_1", PropName = "Feature_Images_1" },
        new { File = Model.Feature_Images_2, Folder = "Feature_Images_2", PropName = "Feature_Images_2" },
        new { File = Model.Og_Images, Folder = "Og_Images", PropName = "Og_Images" }
    };

            foreach (var item in uploadTargets)
            {
                if (item.File != null)
                {
                    No = 0;

                    string fullPath = Request.MapPath("/Upload/Product/" + item.Folder + "/");
                    string[] files = System.IO.Directory.GetFiles(fullPath, Model.Products_Details_Obj.Products_Details_Code + "*");
                    foreach (string f in files) { No += 1; }

                    string extension = Path.GetExtension(item.File.FileName).ToLower();
                    string fileName = Model.Products_Details_Obj.Products_Details_Code + "_" + No + extension;
                    string savePath = Path.Combine(fullPath, fileName);
                    string relativePath = "~/Upload/Product/" + item.Folder + "/" + fileName;

                    bool isImage = extension == ".jpg" || extension == ".jpeg" || extension == ".png";
                    bool isLarge = item.File.ContentLength > 5 * 1024 * 1024;

                    if (isImage && isLarge)
                        SaveCompressedImage(item.File, savePath); // optional compression
                    else
                        item.File.SaveAs(savePath);

                    typeof(Products_Details).GetProperty(item.PropName).SetValue(Model.Products_Details_Obj, relativePath);
                }
            }

            int Id = Product_Manager_Obj.UpdateProductsDetails(Model.Products_Details_Obj);

            if (Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Products Updated Successfully!";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Products!";
            }

            return RedirectToAction("ListProductDetails");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteProductsDetails(int Products_Details_Id)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            int Id = Product_Manager_Obj.DeleteProductsDetails(Products_Details_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Products Details Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Products Details!";
            }
            return RedirectToAction("ListProductDetails");
        }

        [CookiesExpireFilter]
        public ActionResult ListProductDetails()
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            Model.List_Products_Details_Business_Obj = Product_Manager_Obj.GetProductsDetails(0, 0,null);
            return View(Model);

        }

        [CookiesExpireFilter]
        public ActionResult EditProductsDetails(int? Products_Details_Id)
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            if (Products_Details_Id.HasValue)
            {
                Model.Products_Details_Obj = Product_Manager_Obj.GetProductsDetails(Products_Details_Id, 0, null).FirstOrDefault();
            }
            return View(Model);
        }
        #endregion

        #region ProductFeature
        public ActionResult ProductFeature(int? Product_Feature_Id)
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            Model.List_Product_Feature_Business_Obj = Product_Manager_Obj.GetProductFeature(Product_Feature_Id, 0);
            if (Product_Feature_Id.HasValue)
            {
                Model.Product_Feature_Obj = Product_Manager_Obj.GetProductFeature(Product_Feature_Id, 0).FirstOrDefault();
            }
            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveProductFeature(ProductModel Model)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Product_Feature_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Product_Feature_Obj.Created_IP = SystemIP();
            int Id = Product_Manager_Obj.SaveProductFeature(Model.Product_Feature_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Product Feature  Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Product Feature  !";
            }
            return RedirectToAction("ProductFeature");
        }
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateProductFeature(ProductModel Model)
        {
            IProductManager Products_Obj = new ProductManager();
            Model.Product_Feature_Obj.Modified_On = DateTime.Now;
            Model.Product_Feature_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Product_Feature_Obj.Modified_IP = SystemIP();

            int Id = Products_Obj.UpdateProductFeature(Model.Product_Feature_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Product Feature Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Product Feature !";
            }
            return RedirectToAction("ProductFeature");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteProductFeature(int Product_Feature_Id)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            int Id = Product_Manager_Obj.DeleteProductFeature(Product_Feature_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Product Feature Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Product Feature!";
            }
            return RedirectToAction("ProductFeature");
        }
        #endregion

        #region ProductOverview
        public ActionResult ProductOverview(int? Product_Overview_Id)
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            Model.List_Product_Overview_Business_Obj = Product_Manager_Obj.GetProductOverview(Product_Overview_Id, 0);
            if (Product_Overview_Id.HasValue)
            {
                Model.Product_Overview_Obj = Product_Manager_Obj.GetProductOverview(Product_Overview_Id, 0).FirstOrDefault();
            }
            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveProductOverview(ProductModel Model)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Product_Overview_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Product_Overview_Obj.Created_IP = SystemIP();

            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Product_Overview_Obj.Product_Overview_Code = "PO-" + Code.ToString();
            int No = 0;
            if (Model.Product_Overview_Logo != null)
            {
                string fullPath = Request.MapPath("/Upload/Product/Overview_Logo/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Product_Overview_Obj.Product_Overview_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Product_Overview_Logo.FileName);
                Model.Product_Overview_Logo.SaveAs(Server.MapPath("~/Upload/Product/Overview_Logo/" + Model.Product_Overview_Obj.Product_Overview_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Overview_Logo/" + Model.Product_Overview_Obj.Product_Overview_Code + "_" + No + extension;
                Model.Product_Overview_Obj.Product_Overview_Logo = FilePathForPhoto;
            }
            int Id = Product_Manager_Obj.SaveProductOverview(Model.Product_Overview_Obj);

            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Product Overview  Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Product Overview  !";
            }
            return RedirectToAction("ProductOverview");
        }
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateProductOverview(ProductModel Model)
        {
            IProductManager Products_Obj = new ProductManager();
            Model.Product_Overview_Obj.Modified_On = DateTime.Now;
            Model.Product_Overview_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Product_Overview_Obj.Modified_IP = SystemIP();

            int No = 0;
            if (Model.Product_Overview_Logo != null)
            {
                string fullPath = Request.MapPath("/Upload/Product/Overview_Logo/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Product_Overview_Obj.Product_Overview_Code + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Product_Overview_Logo.FileName);
                Model.Product_Overview_Logo.SaveAs(Server.MapPath("~/Upload/Product/Overview_Logo/" + Model.Product_Overview_Obj.Product_Overview_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Overview_Logo/" + Model.Product_Overview_Obj.Product_Overview_Code + "_" + No + extension;
                Model.Product_Overview_Obj.Product_Overview_Logo = FilePathForPhoto;
            }

            int Id = Products_Obj.UpdateProductOverview(Model.Product_Overview_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Product Overview Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Product Feature !";
            }
            return RedirectToAction("ProductOverview");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteProductOverview(int Product_Overview_Id)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            int Id = Product_Manager_Obj.DeleteProductOverview(Product_Overview_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Product Overview Deleted Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Delete Product Overview!";
            }
            return RedirectToAction("ProductOverview");
        }
        #endregion

        #region SoftwareFeatureModule
        public ActionResult SoftwareFeatureModule(int? Software_Feature_Module_Id)
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0, null);
            Model.List_Software_Feature_Module_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModule(Software_Feature_Module_Id, 0);
            if (Software_Feature_Module_Id.HasValue)
            {
                Model.Software_Feature_Module_Obj = Product_Manager_Obj.GetSoftwareFeatureModule(Software_Feature_Module_Id, 0).FirstOrDefault();
            }
            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult SaveSoftwareFeatureModule(ProductModel Model)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Software_Feature_Module_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Software_Feature_Module_Obj.Created_IP = SystemIP();

            //Image
            Random rnd = new Random();
            int Code = rnd.Next(1000000, 9999999);
            Model.Software_Feature_Module_Obj.Software_Feature_Module_Code = "SF-" + Code.ToString();
            int No = 0;
            if (Model.Software_Feature_Module_Icon != null)
            {
                string fullPath = Request.MapPath("~/Upload/Product/Module_Icon/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Software_Feature_Module_Obj.Software_Feature_Module_Icon + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Software_Feature_Module_Icon.FileName);
                Model.Software_Feature_Module_Icon.SaveAs(Server.MapPath("~/Upload/Product/Module_Icon/" + Model.Software_Feature_Module_Obj.Software_Feature_Module_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Module_Icon/" + Model.Software_Feature_Module_Obj.Software_Feature_Module_Code + "_" + No + extension;
                Model.Software_Feature_Module_Obj.Software_Feature_Module_Icon = FilePathForPhoto;
            }

    

            int Id = Product_Manager_Obj.SaveSoftwareFeatureModule(Model.Software_Feature_Module_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Software Feature Module Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Software Feature Module !";
            }
            return RedirectToAction("SoftwareFeatureModule");
        }
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateSoftwareFeatureModule(ProductModel Model)
        {
            IProductManager Products_Obj = new ProductManager();
            Model.Software_Feature_Module_Obj.Modified_On = DateTime.Now;
            Model.Software_Feature_Module_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Software_Feature_Module_Obj.Modified_IP = SystemIP();

            int No = 0;
            if (Model.Software_Feature_Module_Icon != null)
            {
                string fullPath = Request.MapPath("~/Upload/Product/Module_Icon/");
                string[] files = System.IO.Directory.GetFiles(fullPath, (Model.Software_Feature_Module_Obj.Software_Feature_Module_Icon + "*"));
                foreach (string f in files)
                {
                    No += 1;
                }
                string extension = System.IO.Path.GetExtension(Model.Software_Feature_Module_Icon.FileName);
                Model.Software_Feature_Module_Icon.SaveAs(Server.MapPath("~/Upload/Product/Module_Icon/" + Model.Software_Feature_Module_Obj.Software_Feature_Module_Code + "_" + No + extension));
                string FilePathForPhoto = "~/Upload/Product/Module_Icon/" + Model.Software_Feature_Module_Obj.Software_Feature_Module_Code + "_" + No + extension;
                Model.Software_Feature_Module_Obj.Software_Feature_Module_Icon = FilePathForPhoto;
            }


            int Id = Products_Obj.UpdateProducts(Model.Products_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Products Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Products !";
            }
            return RedirectToAction("SoftwareFeatureModule");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteSoftwareFeatureModule(int Software_Feature_Module_Id)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            int Id = Product_Manager_Obj.DeleteSoftwareFeatureModule(Software_Feature_Module_Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertMessage"] = "Software Feature Module Deleted Successfully !";
            }
            else
            {
                TempData["AlertMessage"] = "Sorry, Failed to Delete Software Feature Module!";
            }
            return RedirectToAction("SoftwareFeatureModule");
        }
        #endregion

        #region SoftwareFeatureModuleDetails
        public ActionResult SoftwareFeatureModuleDetails(int? Software_Feature_Module_Details_Id)
        {
            ProductModel Model = new ProductModel();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Obj = Product_Manager_Obj.GetProducts(0,null);
            Model.List_Software_Feature_Module_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModule(0, 0);
            Model.List_Software_Feature_Module_Details_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModuleDetails(0, 0,0);
            if (Software_Feature_Module_Details_Id.HasValue)
            {
                Model.Software_Feature_Module_Details_Obj = Product_Manager_Obj.GetSoftwareFeatureModuleDetails(Software_Feature_Module_Details_Id, 0,0).FirstOrDefault();
            }
            return View(Model);
        }

        [CookiesExpireFilter]
        [HttpPost, ValidateInput(false)]
        public ActionResult SaveSoftwareFeatureModuleDetails(ProductModel Model)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Software_Feature_Module_Details_Obj.Created_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Software_Feature_Module_Details_Obj.Created_IP = SystemIP();
            int Id = Product_Manager_Obj.SaveSoftwareFeatureModuleDetails(Model.Software_Feature_Module_Details_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = "Software Feature Module Details Added Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Add Software Feature Module Details !";
            }
            return RedirectToAction("SoftwareFeatureModuleDetails");
        }
        [CookiesExpireFilter]
        [HttpPost]
        public ActionResult UpdateSoftwareFeatureModuleDetails(ProductModel Model)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.Software_Feature_Module_Details_Obj.Modified_On = DateTime.Now;
            Model.Software_Feature_Module_Details_Obj.Modified_By = Convert.ToInt32(CookiesStateManager.Cookies_Logged_User_Id);
            Model.Software_Feature_Module_Details_Obj.Modified_IP = SystemIP();

            int Id = Product_Manager_Obj.UpdateSoftwareFeatureModuleDetails(Model.Software_Feature_Module_Details_Obj);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertType"] = "SUCCESS";
                TempData["AlertMessage"] = " Products Updated Successfully !";
            }
            else
            {
                TempData["AlertType"] = "ERROR";
                TempData["AlertMessage"] = "Sorry, Failed to Update Products !";
            }
            return RedirectToAction("SoftwareFeatureModuleDetails");
        }

        [CookiesExpireFilter]
        public ActionResult DeleteSoftwareFeatureModuleDetails(int Software_Feature_Module_Details__Id)
        {
            IProductManager Product_Manager_Obj = new ProductManager();
            int Id = Product_Manager_Obj.DeleteSoftwareFeatureModuleDetails(Software_Feature_Module_Details__Id);
            if (Id != 0 && Id > 0)
            {
                TempData["AlertMessage"] = "Software Feature Module Details Deleted Successfully !";
            }
            else
            {
                TempData["AlertMessage"] = "Sorry, Failed to Delete Software Feature Module Details!";
            }
            return RedirectToAction("SoftwareFeatureModuleDetails");
        }
        #endregion

        public JsonResult GetModule(int? Products_Id)
         {
        IProductManager Product_Manager_Obj = new ProductManager();
        ProductModel model = new ProductModel();
        model.List_Software_Feature_Module_Business_Obj = Product_Manager_Obj.GetSoftwareFeatureModule(0, Products_Id);
       // IList<Software_Feature_Module_Business> List_Software_Feature_Module_Obj = Product_Manager_Obj.GetSoftwareFeatureModule(0, Products_Id);
        return Json(new SelectList(model.List_Software_Feature_Module_Business_Obj.ToArray(), "Software_Feature_Module_Id", "Software_Feature_Module_Heading"), JsonRequestBehavior.AllowGet);
    }
}
}