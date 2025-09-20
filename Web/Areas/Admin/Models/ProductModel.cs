using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Areas.Admin.Model
{
    public class ProductModel
    {

        #region Products
        public Products Products_Obj { get; set; }
        public IList<Products> List_Products_Obj { get; set; }
        public HttpPostedFileBase Products_Images { get; set; }
        public HttpPostedFileBase Products_Icon { get; set; }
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
    
    }
}