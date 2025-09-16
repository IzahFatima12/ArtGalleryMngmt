using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using ArtGalleryMngmt.Data;
using ArtGalleryMngmt.Models;

using System.IO;

namespace ArtGalleryMngmt.Controllers
{
    public class ArtworkController : Controller
    {
        private ArtGalleryMngmtContext db = new ArtGalleryMngmtContext();

        public ArtworkController()
        {
            // ✅ Prevent EF from creating proxy objects that cause issues with views
            db.Configuration.ProxyCreationEnabled = false;
            db.Configuration.LazyLoadingEnabled = false;
        }

        // GET: Artwork
        public ActionResult Index(string q = "")
        {
            ViewBag.Query = q;

            var artworks = db.Artworks
                             .Include(a => a.Artist)
                             .Where(a => string.IsNullOrEmpty(q)
                                      || a.Title.Contains(q)
                                      || a.Artist.Name.Contains(q))
                             .ToList();

            // Optional Debug to ensure name is loading
            var testArtwork = artworks.FirstOrDefault();
            System.Diagnostics.Debug.WriteLine("ARTIST NAME: " + testArtwork?.Artist?.Name);

            return View(artworks);
        }

        // GET: Artwork/Details/5
        public ActionResult Details(int? id)

        {
            db.Configuration.ProxyCreationEnabled = false;
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var artwork = db.Artworks
                            .Include(a => a.Artist)
                            .FirstOrDefault(a => a.ArtworkId == id);

            if (artwork == null)
            {
                return HttpNotFound();
            }

            return View(artwork);
        }

        // GET: Artwork/Create
        public ActionResult Create()
        {
            ViewBag.ArtistId = new SelectList(db.Artists, "ArtistId", "Name");
            return View();
        }

        // POST: Artwork/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(
      [Bind(Include = "ArtworkId,Title,Description,ArtistId")] Artwork artwork,
      HttpPostedFileBase ImageFile
  )
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    var rootName = Path.GetFileNameWithoutExtension(ImageFile.FileName);
                    var ext = Path.GetExtension(ImageFile.FileName);
                    var fileName = $"{rootName}_{Guid.NewGuid():N}{ext}";

                    var saveDir = Server.MapPath("~/Content/Uploads");
                    var savePath = Path.Combine(saveDir, fileName);
                    ImageFile.SaveAs(savePath);

                    artwork.ImageUrl = Url.Content("~/Content/Uploads/" + fileName);
                }
                else
                {
                    ModelState.AddModelError("ImageFile", "Please select an image file.");
                    ViewBag.ArtistId = new SelectList(db.Artists, "ArtistId", "Name", artwork.ArtistId);
                    return View(artwork);
                }

                db.Artworks.Add(artwork);

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ArtistId = new SelectList(db.Artists, "ArtistId", "Name", artwork.ArtistId);
            return View(artwork);
        }


        // GET: Artwork/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Artwork artwork = db.Artworks.Find(id);
            if (artwork == null)
            {
                return HttpNotFound();
            }

            ViewBag.ArtistId = new SelectList(db.Artists, "ArtistId", "Name", artwork.ArtistId);
            return View(artwork);
        }

        // POST: Artwork/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(
    [Bind(Include = "ArtworkId,Title,Description,ArtistId")] Artwork artwork,
    HttpPostedFileBase ImageFile
)
        {
            if (ModelState.IsValid)
            {
                db.Entry(artwork).State = EntityState.Modified;
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    var rootName = Path.GetFileNameWithoutExtension(ImageFile.FileName);
                    var ext = Path.GetExtension(ImageFile.FileName);
                    var fileName = $"{rootName}_{Guid.NewGuid():N}{ext}";

                    var saveDir = Server.MapPath("~/Content/uploads");
                    var savePath = Path.Combine(saveDir, fileName);
                    ImageFile.SaveAs(savePath);

                    artwork.ImageUrl = Url.Content("~/Content/uploads/" + fileName);
                }

                // Now mark modified and save
                db.Entry(artwork).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ArtistId = new SelectList(db.Artists, "ArtistId", "Name", artwork.ArtistId);
            return View(artwork);
        }

       
        // POST: Artwork/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Artwork artwork = db.Artworks.Find(id);
            db.Artworks.Remove(artwork);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
