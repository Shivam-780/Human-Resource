using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data; // ADO.NET class
using System.Data.SqlClient;
using MajorProject_HRMS_APP25.Models;
using System.Web.Management; // AD.NET class

namespace MajorProject_HRMS_APP25.Controllers
{
    public class HomeController : Controller
    {
        DBLayerClass dbLayer = new DBLayerClass();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AddEmployee()
        {

            return View();
        }
        [HttpPost]
        public ActionResult AddEmployee(EmployeeDataClass EmployeeObj)
        {
            Random rnd = new Random();
            int password = rnd.Next(10000, 99999);
            try
            {
                SqlParameter[] parametersToInsert = new SqlParameter[]
                {
                    new SqlParameter("@EmployeeName", EmployeeObj.EmployeeNameAttribute),
                    new SqlParameter("@EmployeeGender", EmployeeObj.EmployeeGenderAttribute),
                    new SqlParameter("@EmployeeDOB", EmployeeObj.EmployeeDOBAttribute),
                    //new SqlParameter("@EmployeeDOB", EmployeeObj.EmployeeDOBAttribute.ToString("yyyy-MM-dd")),
                    new SqlParameter("@EmployeeContactNumber", EmployeeObj.EmployeeContactNumberAttribute),
                    new SqlParameter("@EmployeePersonalEmail", EmployeeObj.EmployeePersonalEmailAttribute),
                    new SqlParameter("@EmployeeOfficialEmail", EmployeeObj.EmployeeOfficialEmailAttribute),
                    new SqlParameter("@EmployeeAddress", EmployeeObj.EmployeeAddressAttribute),
                    new SqlParameter("@EmployeeAadharNumber", EmployeeObj.EmployeeAadharNumberAttribute),
                    new SqlParameter("@EmployeeId", EmployeeObj.EmployeeIdAttribute),
                    new SqlParameter("@EmployeeRole", EmployeeObj.EmployeeRoleAttribute),
                    new SqlParameter("@EmployeeDesignation", EmployeeObj.EmployeeDesignationAttribute),
                    new SqlParameter("@EmployeeDOJ", EmployeeObj.EmployeeDOJAttribute),
                    //new SqlParameter("@EmployeeDOJ", EmployeeObj.EmployeeDOJAttribute.ToString("yyyy-MM-dd hh:mm:ss")),
                    new SqlParameter("@EmployeePAN", EmployeeObj.EmployeePANAttribute),
                    new SqlParameter("@EmployeeAccountNumber", EmployeeObj.EmployeeAccountNumberAttribute),
                    new SqlParameter("@EmployeeBankName", EmployeeObj.EmployeeBankNameAttribute),
                    new SqlParameter("@EmployeeIFSCcode", EmployeeObj.EmployeeIFSCcodeAttribute),
                    new SqlParameter("@EmployeeSalary", EmployeeObj.EmployeeSalaryAttribute),
                    new SqlParameter("@EmployeePassword", password),
                    new SqlParameter("@Action",1)

                };

                object ScalarResult = dbLayer.ExecuteScaler("SP_HRMS_Procedure", parametersToInsert);
                return Content($"<script>alert('{ScalarResult}');location.href='/Home/ListEmployee'</script>");

                //int result = dbLayer.ExecuteIUD("SP_HRMS_Procedure", parametersToInsert);


                //if (result > 0)
                //{
                //    return Content("<script>alert('Data Inserted Successfully');location.href='/Home/ListEmployee'</script>");
                //}
                //else
                //{
                //    return Content("<script>alert('Data Insert Failed');location.href='/Home/AddEmployee'</script>");
                //}
            }
            catch (Exception ex) 
            {
                ViewBag.Error = ex.Message;
            }
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult ListEmployee()
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parametersToInsert = new SqlParameter[]
                {
                    new SqlParameter("@Action",2)
                };
                dt = dbLayer.ExecuteSelect("SP_HRMS_Procedure", parametersToInsert);
            }
            catch (Exception ex)
            { 
                ViewBag.Error = ex.Message;
            }
            return View(dt);
        }
    }
}