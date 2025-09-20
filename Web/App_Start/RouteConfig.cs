using System.Web.Mvc;
using System.Web.Routing;

public class RouteConfig
{
    public static void RegisterRoutes(RouteCollection routes)
    {
        routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

        // Specific static or SEO routes come FIRST
        routes.MapRoute(
            name: "SitemapXml",
            url: "sitemap.xml",
            defaults: new { controller = "Sitemap", action = "Index" }
        );

        routes.MapRoute(
            name: "Sitemap",
            url: "sitemap",
            defaults: new { controller = "Sitemap", action = "Sitemap" }
        );

        routes.MapRoute(
            name: "Terms",
            url: "terms-and-conditions",
            defaults: new { controller = "Home", action = "TermsConditions" }
        );

        routes.MapRoute(
            name: "Privacy",
            url: "privacy-policy",
            defaults: new { controller = "Home", action = "PrivacyPolicy" }
        );

        routes.MapRoute(
            name: "CompanyProfile",
            url: "company-profile",
            defaults: new { controller = "Home", action = "Company" }
        );

        routes.MapRoute(
            name: "OurClient",
            url: "our-client",
            defaults: new { controller = "Home", action = "Clientfeedback" }
        );

        routes.MapRoute(
            name: "Blogs",
            url: "blog",
            defaults: new { controller = "Home", action = "Blogs" }
        );

        routes.MapRoute(
            name: "BlogDetails",
            url: "blog/{Blog_Link}",
            defaults: new { controller = "Home", action = "BlogDetails" }
        );

        routes.MapRoute(
            name: "Contact",
            url: "contact-us",
            defaults: new { controller = "Home", action = "Contact" }
        );

        routes.MapRoute(
            name: "ThankYou",
            url: "thank-you",
            defaults: new { controller = "Home", action = "ThankYou" }
        );

        // Catch-all product friendly page link
        routes.MapRoute(
            name: "ProductDetailsFriendly",
            url: "{Page_Link}",
            defaults: new { controller = "Home", action = "ProductDetails" },
            constraints: new
            {
                Page_Link = @"^(?!blog$|contact-us$|thank-you$|company-profile$|our-client$|sitemap$|sitemap.xml$|privacy-policy$|terms-and-conditions$).*"
            }
            // added sitemap.xml and sitemap to exclusion
        );

        // Default fallback route
        routes.MapRoute(
            name: "Default",
            url: "{controller}/{action}/{id}",
            defaults: new { controller = "Home", action = "Home", id = UrlParameter.Optional }
        );
    }
}
