using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Project1.Models;
using System.Data.Entity;

namespace Project1.Controllers
{
    public class CustomerController : Controller
    {
        WORKWITHJSONEntities db;

        public CustomerController()
        {
            db = new WORKWITHJSONEntities();    
        }
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult GetAllCustomer()
        {
            List<Tblcustomer> lst = db.Tblcustomers.ToList();

            return Json(lst,JsonRequestBehavior.AllowGet);
        }

        public string AddCustomer(Tblcustomer st)
        {
            db.Tblcustomers.Add(st);
            db.SaveChanges();
            return "Added Successfully!";


        }
        public JsonResult getcustomerid(int id)
        {
            Tblcustomer st = db.Tblcustomers.Find(id);
            return Json(st, JsonRequestBehavior.AllowGet);
        }

        public string UpdateData(Tblcustomer st)
        {
            db.Entry<Tblcustomer> (st).State = EntityState.Modified;
            db.SaveChanges();
            return "Updated Successfully!";
        }

        public string DeleteCustomer(int id)
        {
             Tblcustomer st = db.Tblcustomers.Find(id);
            db.Tblcustomers.Remove(st);
            db.SaveChanges();
            return " Deleted Successfully!";

        }
    }
}