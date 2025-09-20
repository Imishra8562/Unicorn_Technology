using BusinessLayer.Interface;
using DataLayer;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
  public  class ProductManager : IProductManager
    {
        #region Products
        public int SaveProducts(Products Object)
        {
            int Id = 0;
            try
            {
                Products_Repository db = new Products_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Products> GetProducts(int? Products_Id, string Products_Code)
        {
            IList<Products> ListObj = new List<Products>();
            try
            {
                Products_Repository db = new Products_Repository();
                ListObj = db.ListProducts(Products_Id, Products_Code);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListObj;
        }
        public int UpdateProducts(Products Object)
        {
            int Id = 0;
            try
            {
                Products_Repository db = new Products_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteProducts(int Products_Id)
        {
            int Id = 0;
            try
            {
                Products_Repository db = new Products_Repository();
                Id = db.Delete(Products_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        #endregion

        #region ProductsDetails

        public int SaveProductsDetails(Products_Details Object)
        {
            int Id = 0;
            try
            {
                Products_Details_Repository db = new Products_Details_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Products_Details_Business> GetProductsDetails(int? Products_Details_Id, int? Products_Id, string Page_Link)
        {
            IList<Products_Details_Business> ListObj = new List<Products_Details_Business>();
            try
            {
                Products_Details_Repository db = new Products_Details_Repository();
                ListObj = db.ListProductsDetails(Products_Details_Id, Products_Id,Page_Link);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListObj;
        }
        public int UpdateProductsDetails(Products_Details Object)
        {
            int Id = 0;
            try
            {
                Products_Details_Repository db = new Products_Details_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteProductsDetails(int Products_Details_Id)
        {
            int Id = 0;
            try
            {
                Products_Details_Repository db = new Products_Details_Repository();
                Id = db.Delete(Products_Details_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        #endregion

        #region ProductOverview

        public int SaveProductOverview(Product_Overview Object)
        {
            int Id = 0;
            try
            {
                Product_Overview_Repository db = new Product_Overview_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Product_Overview_Business> GetProductOverview(int? Product_Overview_Id, int? Products_Id)
        {
            IList<Product_Overview_Business> ListObj = new List<Product_Overview_Business>();
            try
            {
                Product_Overview_Repository db = new Product_Overview_Repository();
                ListObj = db.ListProductOverview(Product_Overview_Id, Products_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListObj;
        }
        public int UpdateProductOverview(Product_Overview Object)
        {
            int Id = 0;
            try
            {
                Product_Overview_Repository db = new Product_Overview_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteProductOverview(int Product_Overview_Id)
        {
            int Id = 0;
            try
            {
                Product_Overview_Repository db = new Product_Overview_Repository();
                Id = db.Delete(Product_Overview_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }

        #endregion

        #region ProductFeature
        public int SaveProductFeature(Product_Feature Object)
        {
            int Id = 0;
            try
            {
                Product_Feature_Repository db = new Product_Feature_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Product_Feature_Business> GetProductFeature(int? Product_Feature_Id, int? Products_Id)
        {
            IList<Product_Feature_Business> ListObj = new List<Product_Feature_Business>();
            try
            {
                Product_Feature_Repository db = new Product_Feature_Repository();
                ListObj = db.ListProductFeature(Product_Feature_Id, Products_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListObj;
        }
        public int UpdateProductFeature(Product_Feature Object)
        {
            int Id = 0;
            try
            {
                Product_Feature_Repository db = new Product_Feature_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteProductFeature(int Product_Feature_Id)
        {
            int Id = 0;
            try
            {
                Product_Feature_Repository db = new Product_Feature_Repository();
                Id = db.Delete(Product_Feature_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }

        #endregion

        #region SoftwareFeatureModule
        public int SaveSoftwareFeatureModule(Software_Feature_Module Object)
        {
            int Id = 0;
            try
            {
                Software_Feature_Module_Repository db = new Software_Feature_Module_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Software_Feature_Module_Business> GetSoftwareFeatureModule(int? Software_Feature_Module_Id, int? Products_Id)
        {
            IList<Software_Feature_Module_Business> ListObj = new List<Software_Feature_Module_Business>();
            try
            {
                Software_Feature_Module_Repository db = new Software_Feature_Module_Repository();
                ListObj = db.ListSoftwareFeatureModule(Software_Feature_Module_Id, Products_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListObj;
        }
        public int UpdateSoftwareFeatureModule(Software_Feature_Module Object)
        {
            int Id = 0;
            try
            {
                Software_Feature_Module_Repository db = new Software_Feature_Module_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteSoftwareFeatureModule(int Software_Feature_Module_Id)
        {
            int Id = 0;
            try
            {
                Software_Feature_Module_Repository db = new Software_Feature_Module_Repository();
                Id = db.Delete(Software_Feature_Module_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }

        #endregion

        #region SoftwareFeatureModuleDetails
        public int SaveSoftwareFeatureModuleDetails(Software_Feature_Module_Details Object)
        {
            int Id = 0;
            try
            {
                Software_Feature_Module_Details_Repository db = new Software_Feature_Module_Details_Repository();
                Id = db.Add(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Id;
        }

        public IList<Software_Feature_Module_Details_Business> GetSoftwareFeatureModuleDetails(int? Software_Feature_Module_Details_Id, int? Software_Feature_Module_Id, int? Product_Id)
        {
            IList<Software_Feature_Module_Details_Business> ListObj = new List<Software_Feature_Module_Details_Business>();
            try
            {
                Software_Feature_Module_Details_Repository db = new Software_Feature_Module_Details_Repository();
                ListObj = db.ListSoftwareFeatureModuleDetails(Software_Feature_Module_Details_Id, Software_Feature_Module_Id, Product_Id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ListObj;
        }
        public int UpdateSoftwareFeatureModuleDetails(Software_Feature_Module_Details Object)
        {
            int Id = 0;
            try
            {
                Software_Feature_Module_Details_Repository db = new Software_Feature_Module_Details_Repository();
                Id = db.Update(Object);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Id;
        }
        public int DeleteSoftwareFeatureModuleDetails(int Software_Feature_Module_Details_Id)
        {
            int Id = 0;
            try
            {
                Software_Feature_Module_Details_Repository db = new Software_Feature_Module_Details_Repository();
                Id = db.Delete(Software_Feature_Module_Details_Id);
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
