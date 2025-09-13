using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using SchoolManagement.DAL;
using SchoolManagement.Models;

namespace SchoolManagement.Controllers
{
    public class HomeController : Controller
    {
        HomeService service=new HomeService();
        public ActionResult Index()
        {
            TempData["message"] = "message form tempdata";
            TempData.Keep();//we use keep to access on other action method.nowit is accessable itself view and any one other view
            return  View();
        }
        public ActionResult Contact()
        {
            string result = (string)TempData.Peek("message");
            if (result != null)
            {
                ViewBag.Message = "Your contactxvxcvxcbxb page.";
            }
            return View();
        }

        public ActionResult About()
        {

            List<SchoolData_modal> item = new List<SchoolData_modal>();
            SchoolData_modal sdm1=new SchoolData_modal();
            sdm1.Sr_No = 1;
            sdm1.SchoolName = "BGSD";
            sdm1.SchoolAddress = "Bazar";
            sdm1.FacualityName = "MKP";
            sdm1.FacualityAddress = "Dhani";
            sdm1.Id = 1;

            SchoolData_modal sdm2 = new SchoolData_modal();
            sdm2.Sr_No = 1;
            sdm2.SchoolName = "BGSD";
            sdm2.SchoolAddress = "Bazar";
            sdm2.FacualityName = "MKP";
            sdm2.FacualityAddress = "Dhani";
            sdm2.Id = 1;

            SchoolData_modal sdm3 = new SchoolData_modal();
            sdm3.Sr_No = 1;
            sdm3.SchoolName = "BGSD";
            sdm3.SchoolAddress = "Bazar";
            sdm3.FacualityName = "MKP";
            sdm3.FacualityAddress = "Dhani";
            sdm3.Id = 1;
            //ViewBag.data = sdm;//single object ko view me bhej rahe hai.we can send multiple object in view by creating list
            item.Add(sdm1);
            item.Add(sdm2);
            item.Add(sdm3);

            ViewBag.Message = "Your application description page.";
            return View(item);
        }

        
        //add school data
        //public ActionResult AddSchoolData(SchoolData_modal sdm)
        //{
        //    try
        //    {
        //        var result = service.AddSchoolData(sdm);
        //        return Json(new { success = result.status, message = result.message }, JsonRequestBehavior.AllowGet);
        //    }catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
        //public ActionResult ShowSchoolData(string searchschollname)
        //{
        //    try
        //    {
        //        var response=service.ShowSchoolData(searchschollname);
        //        return Json(new { success = response.status,message=response.message,data=response.Data }, JsonRequestBehavior.AllowGet);
        //    }
        //    catch(Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public ActionResult DeleteSchoolData(int id)
        //{
        //    try
        //    {
        //        var reponse = service.DeleteSchoolData(id);
        //        return Json(new {success= reponse.status,message=reponse.message}, JsonRequestBehavior.AllowGet);   
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
       

       //public ActionResult UpdateSudentDetails(int id) {
       //     ViewBag.Id = id;
       //     //TempData["Id"] = id;
       //     //TempData.Keep();
       //     return View();
       // }

        //public ActionResult GetStudentById(int Id) {
        //     //int idFromQueryString = Convert.ToInt32(Request.QueryString["id"]);
        //    //int id = Convert.ToInt32(TempData.Peek("Id"));

        //    var reponse = service.GetStudentDetailsById(Id);
        //    return Json(new { success = reponse.status,data =reponse.Data, message = reponse.message }, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult ProductDetails()
        {
           List<ProductModel> product=new List<ProductModel>();
            ProductModel model1 = new ProductModel();
            model1.ProductId = 1;
            model1.ProductName = "Glass";
            model1.ProductImage = "~/Images/IMG_20240218_230754.jpg";
            product.Add(model1);

            ProductModel model2 = new ProductModel();
            model2.ProductId = 2;
            model2.ProductName = "Battery";
            model2.ProductImage = "~/Images/IMG_20240218_230754.jpg";
            product.Add(model2);

            ProductModel model3 = new ProductModel();
            model3.ProductId = 3;
            model3.ProductName = "Charger";
            model3.ProductImage = "~/Images/IMG_20240218_230754.jpg";
            product.Add(model3);
            return View(product);
        }
        //school data json view......
        public ActionResult SchoolData()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        //Insert data using json file
        public ActionResult SaveDataInToJsonFile(SchoolData_modal data)
        {
            service.SaveDataInToJsonFile(data);
            return Json(new {message="Data Saved Successfully",success=true},JsonRequestBehavior.AllowGet);
        }

        //show data using json file
        public ActionResult GetSchoolDataFromJson()
        {
            var reponse = service.GetSchoolDataFromJson();
            return Json(new { success = reponse.status, data = reponse.Data, message = reponse.message }, JsonRequestBehavior.AllowGet);
        }

        //delete data using json files
        public ActionResult DeleteSchoolDataFromJson(int Id)
        {
            try
            {
                var result = service.DeleteSchoolDataFromJson(Id);
                return Json(new { success=true,message="Data Deleted Successfully"}, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //open view on another page to find view...
        public ActionResult UpdateJsonfilesById(int id)
        {
            ViewBag.Id = id;
            //TempData["Id"] = id;
            //TempData.Keep();
            return View();
        }
        //get detailse for set in input field by id.....
        public ActionResult GetJSonfilesToUpdateById(int Id)
        {
            try
            {
                var result=service.GetJSonfilesToUpdateById(Id);
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //update json files.....
    }
}