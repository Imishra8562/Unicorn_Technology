using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web.Models
{
    public class SitemapNode
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public DateTime? LastModified { get; set; }
        public string ChangeFrequency { get; set; }
        public double? Priority { get; set; }

    }
}