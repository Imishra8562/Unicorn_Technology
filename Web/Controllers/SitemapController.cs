using BusinessLayer;
using BusinessLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using System.Xml.Linq;
using Web.Models;

namespace Web.Controllers
{
    public class SitemapController : Controller
    {
        private List<SitemapNode> GetSitemapNodes()
        {
            var nodes = new List<SitemapNode>();
            var canonicalScheme = "https";

            // static pages
            nodes.Add(new SitemapNode
            {
                Title = "Home",
                Url = Url.Action("Home", "Home", null, canonicalScheme),
                LastModified = DateTime.UtcNow,
                ChangeFrequency = "daily",
                Priority = 1.0
            });
            nodes.Add(new SitemapNode
            {
                Title = "Company Overview",
                Url = Url.Action("Company", "Home", null, canonicalScheme),
                LastModified = DateTime.UtcNow,
                ChangeFrequency = "weekly",
                Priority = 0.8
            });
            nodes.Add(new SitemapNode
            {
                Title = "Our Clients",
                Url = Url.Action("Clientfeedback", "Home", null, canonicalScheme),
                LastModified = DateTime.UtcNow,
                ChangeFrequency = "weekly",
                Priority = 0.8
            });
            nodes.Add(new SitemapNode
            {
                Title = "Privacy Policy",
                Url = Url.Action("PrivacyPolicy", "Home", null, canonicalScheme),
                LastModified = DateTime.UtcNow,
                ChangeFrequency = "monthly",
                Priority = 0.5
            });
            nodes.Add(new SitemapNode
            {
                Title = "Terms Conditions",
                Url = Url.Action("TermsConditions", "Home", null, canonicalScheme),
                LastModified = DateTime.UtcNow,
                ChangeFrequency = "monthly",
                Priority = 0.5
            });
            nodes.Add(new SitemapNode
            {
                Title = "Contact Us",
                Url = Url.Action("Contact", "Home", null, canonicalScheme),
                LastModified = DateTime.UtcNow,
                ChangeFrequency = "monthly",
                Priority = 0.5
            });
            nodes.Add(new SitemapNode
            {
                Title = "Blogs",
                Url = Url.Action("Blogs", "Home", null, canonicalScheme),
                LastModified = DateTime.UtcNow,
                ChangeFrequency = "daily",
                Priority = 1.0
            });

            // dynamic products
            HomeModel Model = new HomeModel();
            IAdminManager adminManager = new AdminManager();
            IProductManager Product_Manager_Obj = new ProductManager();
            Model.List_Products_Details_Business_Obj = Product_Manager_Obj.GetProductsDetails(0, 0, null);
            if(Model.List_Products_Details_Business_Obj != null)
            {
                foreach (var product in Model.List_Products_Details_Business_Obj)
                {
                    if(!string.IsNullOrEmpty(product.Page_Link))
                    {
                        var lastModified = product.Modified_On ?? product.Created_On;
                        nodes.Add(new SitemapNode
                        {
                            Title = product.Products_Name,
                            Url = Url.Action("ProductDetails", "Home", new { Page_Link = product.Page_Link }, canonicalScheme),
                            LastModified = lastModified,
                            ChangeFrequency = "weekly",
                            Priority = 0.7
                        });
                    }
                }
            }
           


            // dynamic blogs
            Model.List_Blog_Business_Obj = adminManager.GetBlog(0, 0, null);
            if (Model.List_Blog_Business_Obj != null)
            {
                foreach (var blog in Model.List_Blog_Business_Obj)
                {
                    if (!string.IsNullOrEmpty(blog.Blog_Link))
                    {
                        var lastModified = blog.Modified_On ?? blog.Created_On;
                        nodes.Add(new SitemapNode
                        {
                            Title = blog.Blog_Heading,
                            Url = Url.Action("BlogDetails", "Home", new { Blog_Link = blog.Blog_Link }, canonicalScheme),
                            LastModified = lastModified,
                            ChangeFrequency = "daily",
                            Priority = 1.0
                        });
                    }
                }
            }
            return nodes;
        }

        [OutputCache(Duration = 3600, VaryByParam = "none")]
        public ActionResult Index()
        {
            var sitemapNodes = GetSitemapNodes();
            XNamespace xmlns = "http://www.sitemaps.org/schemas/sitemap/0.9";

            var xml = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement(xmlns + "urlset",
                    from node in sitemapNodes
                    select new XElement(xmlns + "url",
                        new XElement(xmlns + "loc", node.Url),
                        node.LastModified.HasValue ? new XElement(xmlns + "lastmod", node.LastModified.Value.ToString("yyyy-MM-dd")) : null,
                        !string.IsNullOrEmpty(node.ChangeFrequency) ? new XElement(xmlns + "changefreq", node.ChangeFrequency) : null,
                        node.Priority.HasValue ? new XElement(xmlns + "priority", node.Priority.Value.ToString("F1")) : null
                    )
                )
            );

            return Content(xml.ToString(), "text/xml");
        }

        public ActionResult Sitemap()
        {
            // Redirect to SEO-friendly URL if accessed via /Sitemap/Sitemap
            if (!Request.RawUrl.Equals("/sitemap", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToRoutePermanent("Sitemap");
            }
            // Generate sitemap nodes and pass them to the
            var sitemapNodes = GetSitemapNodes();
            return View("Sitemap", sitemapNodes);
        }
    }
}
