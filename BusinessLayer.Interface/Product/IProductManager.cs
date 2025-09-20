using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interface
{
    public interface IProductManager
    {
        #region Products
        int SaveProducts(Products Object);
        IList<Products> GetProducts(int? Products_Id, string Products_Code);
        int UpdateProducts(Products Object);
        int DeleteProducts(int Products_Id);
        #endregion

        #region ProductsDetails

        int SaveProductsDetails(Products_Details Object);
        IList<Products_Details_Business> GetProductsDetails(int? Products_Details_Id, int? Product_Id ,string Page_Link);
        int UpdateProductsDetails(Products_Details Object);
        int DeleteProductsDetails(int Products_Details_Id);

        #endregion

        #region ProductOverview
        int SaveProductOverview(Product_Overview Object);
        IList<Product_Overview_Business> GetProductOverview(int? Product_Overview_Id, int? Products_Id);
        int UpdateProductOverview(Product_Overview Object);
        int DeleteProductOverview(int Product_Overview_Id);

        #endregion

        #region ProductFeature
        int SaveProductFeature(Product_Feature Object);
        IList<Product_Feature_Business> GetProductFeature(int? Product_Feature_Id, int? Products_Id);
        int UpdateProductFeature(Product_Feature Object);
        int DeleteProductFeature(int Product_Feature_Id);

        #endregion

        #region SoftwareFeatureModule
        int SaveSoftwareFeatureModule(Software_Feature_Module Object);
        IList<Software_Feature_Module_Business> GetSoftwareFeatureModule(int? Software_Feature_Module_Id, int? Products_Id);
        int UpdateSoftwareFeatureModule(Software_Feature_Module Object);
        int DeleteSoftwareFeatureModule(int Software_Feature_Module_Id);

        #endregion

        #region SoftwareFeatureModuleDetails
        int SaveSoftwareFeatureModuleDetails(Software_Feature_Module_Details Object);
        IList<Software_Feature_Module_Details_Business> GetSoftwareFeatureModuleDetails(int? Software_Feature_Module_Details_Id, int? Software_Feature_Module_Id, int? Product_Id);
        int UpdateSoftwareFeatureModuleDetails(Software_Feature_Module_Details Object);
        int DeleteSoftwareFeatureModuleDetails(int Software_Feature_Module_Details_Id);

        #endregion
    
    }
}
