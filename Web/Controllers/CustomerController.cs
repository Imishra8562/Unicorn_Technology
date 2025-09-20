using BusinessLayer.Interface;
using BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web.Models;
using System.Net.Mail;
using System.Text;

namespace Web.Controllers
{
    public class CustomerController : Controller
    {
        // GET: Customer
        public ActionResult SaveCustomerDemo(CustomerModel Model, int? Product_Id)
        {
            ICustomerManager Manger = new CustomerManager();
            Model.CustomerDemo_Business_Obj = Manger.GetCustomerDemo(0, Product_Id).FirstOrDefault();
            Model.CustomerDemo_Obj.Created_By = 1;

            int Id = Manger.SaveCustomerDemo(Model.CustomerDemo_Obj);
            if (Id != 0 && Id > 0)
            {
                string to = "info@sbcreationgroup.com"; //To address    
                string from = "noreply@sbcreationgroup.com"; //From address    
                MailMessage message = new MailMessage(from, to);

                message.Body = "Unicorn Technology :-  Software Demo details of Clients whose Name is : " + Model.CustomerDemo_Obj.Customer_Name + ",  Email id is :  " + Model.CustomerDemo_Obj.Customer_Email + ",  Phone no : " + Model.CustomerDemo_Obj.Customer_Mobile_No + ",  Software Demo For : " + Model.CustomerDemo_Business_Obj.Product_Name + ",   Software Demo date on : " + Model.CustomerDemo_Obj.Demo_Date + ", Message is : " + Model.CustomerDemo_Obj.Message;
                message.BodyEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
                System.Net.NetworkCredential basicCredential1 = new
                System.Net.NetworkCredential("noreply@sbcreationgroup.com", "Sbcreation@1");
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = basicCredential1;
                string output;
                try
                {
                    client.Send(message);
                    output = "success";
                }
                catch (Exception ex)
                {
                    //throw ex;
                    output = "invalid";
                }

                TempData["DisplayMessage"] = "Sent";
            }
            else
            {
                TempData["DisplayMessage"] = "Fail";
            }

            return RedirectToAction("ThankYou", "Home");
        }
      
        public ActionResult SaveCustomerEnquiry(CustomerModel Model)
        {
            ICustomerManager Manger = new CustomerManager();

            Model.CustomerEnquiry_Obj.Created_By = 1;


            int Id = Manger.SaveCustomerEnquiry(Model.CustomerEnquiry_Obj);
            
            if (Id != 0 && Id > 0)
            {

                //email codeing 
                string to = "info@sbcreationgroup.com"; //To address    
                string from = "noreply@sbcreationgroup.com"; //From address    
                MailMessage message = new MailMessage(from, to);

                message.Body = "Unicorn Technology :- Customer Enquiry details of Clients whose Name is : " + Model.CustomerEnquiry_Obj.Customer_Name + ",   Email id is : " + Model.CustomerEnquiry_Obj.Customer_Email + ",  Phone no " + Model.CustomerEnquiry_Obj.Customer_Mobile_No + ", Message is " + Model.CustomerEnquiry_Obj.Message;
                message.BodyEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;
                SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
                System.Net.NetworkCredential basicCredential1 = new
                System.Net.NetworkCredential("noreply@sbcreationgroup.com", "Sbcreation@1");
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                client.Credentials = basicCredential1;
                string output;
                try
                {
                    client.Send(message);
                    output = "success";
                }
                catch (Exception ex)
                {
                    //throw ex;
                    output = "invalid";
                }


                TempData["DisplayMessage"] = "Sent";
            }
            else
            {
                TempData["DisplayMessage"] = "Fail";
            }

            return RedirectToAction("ThankYou", "Home");
        }
       
        public ActionResult SaveCustomerComment(CustomerModel Model)
        {
            ICustomerManager Manger = new CustomerManager();

            Model.CustomerComment_Obj.Created_By = 1;

            int Id = Manger.SaveCustomerComment(Model.CustomerComment_Obj);

            if (Id != 0 && Id > 0)
            {
                TempData["DisplayMessage"] = "Sent";
            }
            else
            {
                TempData["DisplayMessage"] = "Fail";
            }

            return RedirectToAction("Blogs", "Home");
        }
      

    }
}