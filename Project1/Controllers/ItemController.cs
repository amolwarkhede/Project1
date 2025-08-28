using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project1.Models;



namespace Project1.Controllers
{
    public class ItemController : Controller
    {
        // GET: Item
        WORKWITHJSONEntities db;

        public ItemController()
        {
            db = new WORKWITHJSONEntities();
        }
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetAllItems()
        {
            List<tblItem> lst = db.tblItems.ToList();
            return Json(lst,JsonRequestBehavior.AllowGet);
        }

        public string AddItems(tblItem st)
        {
            db.tblItems.Add(st);
            db.SaveChanges();
            return "Added succsfully!!";

        }
        public JsonResult GetItemID(int id)
        {
            tblItem s = db.tblItems.Find(id);
            return Json(s, JsonRequestBehavior.AllowGet);
        }
        public string UpdateItem(tblItem st)
        {
           db.Entry<tblItem> (st).State = EntityState.Modified;
          db.SaveChanges();
            return "UPDATED SUCCESSFULLY";
        }
        public string DeleteItems(int id)
        {
            tblItem st = db.tblItems.Find(id);
            db.tblItems.Remove(st);
            db.SaveChanges();
            return " Deleted Successfully!";

        }
    }
}