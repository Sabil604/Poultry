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
    public class EggProductionsController : Controller
    {
        private PoultryContext db = new PoultryContext();

        // GET: EggProductions
        public ActionResult Index()
        {
            var eggProductions = db.EggProductions.Include(e => e.Chicken);
            return View(eggProductions.ToList());
        }

        // GET: EggProductions/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EggProduction eggProduction = db.EggProductions.Find(id);
            if (eggProduction == null)
            {
                return HttpNotFound();
            }
            return View(eggProduction);
        }

        // GET: EggProductions/Create
        public ActionResult Create()
        {
            ViewBag.ChickenId = new SelectList(db.Chickens, "Id", "Breed");
            return View();
        }

        // POST: EggProductions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Date,EggsCollected,ChickenId")] EggProduction eggProduction)
        {
            if (ModelState.IsValid)
            {
                db.EggProductions.Add(eggProduction);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.ChickenId = new SelectList(db.Chickens, "Id", "Breed", eggProduction.ChickenId);
            return View(eggProduction);
        }

        // GET: EggProductions/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EggProduction eggProduction = db.EggProductions.Find(id);
            if (eggProduction == null)
            {
                return HttpNotFound();
            }
            ViewBag.ChickenId = new SelectList(db.Chickens, "Id", "Breed", eggProduction.ChickenId);
            return View(eggProduction);
        }

        // POST: EggProductions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Date,EggsCollected,ChickenId")] EggProduction eggProduction)
        {
            if (ModelState.IsValid)
            {
                db.Entry(eggProduction).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ChickenId = new SelectList(db.Chickens, "Id", "Breed", eggProduction.ChickenId);
            return View(eggProduction);
        }

        // GET: EggProductions/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            EggProduction eggProduction = db.EggProductions.Find(id);
            if (eggProduction == null)
            {
                return HttpNotFound();
            }
            return View(eggProduction);
        }

        // POST: EggProductions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            EggProduction eggProduction = db.EggProductions.Find(id);
            db.EggProductions.Remove(eggProduction);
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
