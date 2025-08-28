using Project1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Project1.Controllers
{
    public class InvoiceController : Controller
    {
        // GET: Invoice
        WORKWITHJSONEntities db;
        public InvoiceController()
        {
            db = new WORKWITHJSONEntities();
        }
        public ActionResult Index()
        {
            return View();
        }
        public JsonResult GetAllcustomer()
        {
            List<Tblcustomer> list = db.Tblcustomers.ToList();
            return Json(list, JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetAllItems()
        {
            List<tblItem> list = db.tblItems.ToList();
            return Json(list, JsonRequestBehavior.AllowGet);

        }
    }
}