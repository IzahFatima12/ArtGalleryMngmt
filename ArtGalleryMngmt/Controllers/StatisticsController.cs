using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ArtGalleryMngmt.Data;
using Newtonsoft.Json;


namespace ArtGalleryMngmt.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly ArtGalleryMngmtContext db = new ArtGalleryMngmtContext();

        // GET: Statistics
        public ActionResult Index()
        {
            // Group artworks by artist name
            var stats = db.Artworks
                          .GroupBy(a => a.Artist.Name)
                          .Select(g => new {
                              Artist = g.Key,
                              Count = g.Count()
                          })
                          .ToList();

            // Serialize to JSON for Chart.js
            ViewBag.StatData = JsonConvert.SerializeObject(stats);
            return View();
        }
    }
}