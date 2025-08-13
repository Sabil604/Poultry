using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Poultry;

namespace Poultry.Controllers
{
    public class FeedStocksController : Controller
    {
        private PoultryContext db = new PoultryContext();

        // GET: FeedStocks
        public ActionResult Index()
        {
            return View(db.FeedStocks.ToList());
        }

        // GET: FeedStocks/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            FeedStock feedStock = db.FeedStocks.Find(id);
            if (feedStock == null)
            {
                return HttpNotFound();
            }
            return View(feedStock);
        }

        // GET: FeedStocks/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FeedStocks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FeedType,QuantityKg")] FeedStock feedStock)
        {
            if (ModelState.IsValid)
            {
                db.FeedStocks.Add(feedStock);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(feedStock);
        }

        // GET: FeedStocks/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            FeedStock feedStock = db.FeedStocks.Find(id);
            if (feedStock == null)
            {
                return HttpNotFound();
            }
            return View(feedStock);
        }

        // POST: FeedStocks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,FeedType,QuantityKg")] FeedStock feedStock)
        {
            if (ModelState.IsValid)
            {
                db.Entry(feedStock).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(feedStock);
        }

        // GET: FeedStocks/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            FeedStock feedStock = db.FeedStocks.Find(id);
            if (feedStock == null)
            {
                return HttpNotFound();
            }
            return View(feedStock);
        }

        // POST: FeedStocks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            FeedStock feedStock = db.FeedStocks.Find(id);
            db.FeedStocks.Remove(feedStock);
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
