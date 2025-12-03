using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace SpeakBook.APIs
{
    /// <summary>
    /// Summary description for APIs
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class APIs : System.Web.Services.WebService
    {

        string strcon = ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString;
        DataClasses1DataContext dc = new DataClasses1DataContext(ConfigurationManager.ConnectionStrings["speakbookConnectionString"].ConnectionString);
        JavaScriptSerializer js = new JavaScriptSerializer();


        [WebMethod]
        public void Register(string token, string Name, string Email, string Password, string CPassword, string Phone, string Dob)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                SqlConnection sqlconnection = new SqlConnection(strcon);
                sqlconnection.Open();
                SqlCommand sqlcommand = new SqlCommand("SELECT COUNT(*) FROM Register WHERE Email = @Email", sqlconnection);
                sqlcommand.CommandType = System.Data.CommandType.Text;
                sqlcommand.Parameters.AddWithValue("@Email", Email);
                int emai = (Int32)sqlcommand.ExecuteScalar();

                if (emai > 0)
                {
                    Context.Response.Write("{\"Message\":" + js.Serialize("Already Registered!") + "}");
                }
                else
                {
                    dc.InsertRegister(Name, Email, Password, CPassword, Phone, Dob).ToString();
                    Context.Response.Write("{\"Message\":" + js.Serialize("Register Successfully!") + "}");
                }

                sqlconnection.Close();
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("Invalid Token!") + "}");
            }
        }


        [WebMethod]
        public void Loginsuser(string token, string Email, string Password)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {

                var emailCheck = dc.Registers.Where(x => x.Email == Email).FirstOrDefault();

                if (emailCheck != null)
                {

                    var list = dc.Logins(Email, Password).ToList();
                    int data = (list.Count > 0 ? (list[0].Column1 ?? 0) : 0);

                    if (data == 1)
                    {
                        Context.Response.Write("{\"Message\":" + js.Serialize("Successfully Loggedin!") + "}");
                    }
                    else
                    {
                        Context.Response.Write("{\"Message\":" + js.Serialize("Invalid Password!") + "}");
                    }
                }
                else
                {

                    Context.Response.Write("{\"Message\":" + js.Serialize("Please Register First!") + "}");
                }
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("Invalid Token!") + "}");
            }
        }


        [WebMethod]
        public void Mail(string token, string Email, string otp)
        {
            JavaScriptSerializer js = new JavaScriptSerializer();

            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress("speakbook24@gmail.com", "SpeakBook!");
                    mail.To.Add(Email);
                    mail.Subject = "SpeakBook! Verification!";
                    mail.IsBodyHtml = true;

                    string emailBody = $@"
                <html>
                <head>
                    <style>
                        .email-template {{
                            font-family: Arial, sans-serif;
                            color: #333;
                        }}
                        .header {{
                            background-color: #FF8C00;
                            padding: 10px;
                            text-align: center;
                            color: #fff;
                            font-size: 18px;
                        }}
                        .content {{
                            padding: 20px;
                            text-align: center;
                        }}
                        .otp {{
                            font-size: 24px;
                            font-weight: bold;
                            color: #FF5722;
                        }}
                        .footer {{
                            background-color: #FED8B1;
                            padding: 10px;
                            text-align: center;
                            font-size: 12px;
                            color: #333;
                        }}
                    </style>
                </head>
                <body>
                    <div class='email-template'>
                        <div class='header'>
                            Your OTP Code
                        </div>
                        <div class='content'>
                            <p>Hello,</p>
                            <p>Your One Time Password is:</p>
                            <p class='otp'>{otp}</p>
                            <p>Please use this code to complete your verification process. The code is valid for 10 minutes.</p>
                        </div>
                        <div class='footer'>
                            &copy; 2025 speakbook. All rights reserved.
                        </div>
                    </div>
                </body>
                </html>";

                    mail.Body = emailBody;

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                    smtp.Port = 587;
                    smtp.Credentials = new System.Net.NetworkCredential("speakbook24@gmail.com", "zhfk uapi agac idlc");
                    smtp.EnableSsl = true;

                    smtp.Send(mail);

                    Context.Response.Write("{\"message\":" + js.Serialize("Mail sent successfully! OTP: " + otp) + "}");
                }
                catch (Exception ex)
                {
                    Context.Response.Write("{\"message\":" + js.Serialize("Failed to send mail: " + ex.Message) + "}");
                }
            }
            else
            {
                Context.Response.Write("{\"message\":" + js.Serialize("Invalid Token!") + "}");
            }
        }


        [WebMethod]
        public void ShowProfile(string token,string Email)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                var list = dc.ShowProfile(Email).ToList();
                Context.Response.Write( js.Serialize(list) );

            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }

        [WebMethod]
        public void UpdateProfile(string token,string Name ,string Email,string Phone,string Dob,string Images)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                byte[] imageBytes = Convert.FromBase64String(Images);
                string FileExtension = ".png";
                string FileName = $"{Guid.NewGuid()}{FileExtension}";
                string FolderPath = Server.MapPath("/image/");
                string FilePath = Path.Combine(FolderPath, FileName);
                File.WriteAllBytes(FilePath, imageBytes);


                dc.UpdateProfile(Name,Email,Phone,Dob, "https://speakbook.in/image/" + FileName).ToString();
                Context.Response.Write("{\"Message\":" + js.Serialize("Updated Successfully!") + "}");
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }

        [WebMethod]
        public void ForgotPassword(string token,string Email,string NewPassword)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                dc.ForgotPassword(Email, NewPassword).ToString();
                Context.Response.Write("{\"Message\":" + js.Serialize("Forgot Successfully!") + "}");
            }
        }

        
        [WebMethod]
        public void Addfeedback(string token,string Email,string rating,string query,string Reply)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
          
                dc.InsertFeedback(Email,rating,query, Reply).ToString();
                Context.Response.Write("{\"Message\":" + js.Serialize("Add Feedback") + "}");
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }

        [WebMethod]
        public void ShowFeedback(string token)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                var list = dc.ShowFeedback().ToList();
                Context.Response.Write(js.Serialize(list));
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }

        [WebMethod]
        public void UpdateFeedbacks(string token,int id,string Email,string rating,string query)
        {
            if (token.Equals("SJELQJEHFOJLKDJ")) 
            {
                dc.UpdateFeedback(id,Email,rating,query).ToString();
                Context.Response.Write("{\"Message\":" + js.Serialize("Updated Successfully!") + "}");
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }

        [WebMethod]
        public void DeletesFeedbacks(string token, int ID)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                dc.DeleteFeedback(ID).ToString();
                Context.Response.Write("{\"Message\":" + js.Serialize("Deleted Successfully!") + "}");
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }


        [WebMethod]
        public void UpdateSubscription(string token, string Email,string Phone,string SubscriptionName,string StartDate,string ExpiryDate,string Status,string amt)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                dc.UpdateSubscription(Email, Phone, SubscriptionName, StartDate, ExpiryDate, Status).ToString();
                AddTransaction(token, StartDate, amt, Email);
                Context.Response.Write("{\"Message\":" + js.Serialize("Updated Successfully!") + "}");
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }


        [WebMethod]
        public void ShowSubscriptions(string token, string Email)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                var list = dc.ShowSubscription(Email).ToList();
                Context.Response.Write(js.Serialize(list));
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }


         public void AddTransaction(string token, string Dates, string Amount, string Phone)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                string transactionId = "TXN" + Guid.NewGuid().ToString("N").Substring(0, 10);
                dc.InsertTransaction(transactionId, Dates, Amount, Phone).ToString();
                Context.Response.Write("{\"Message\":" + js.Serialize("Inserted Successfully!") + "}");
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }


        [WebMethod]
        public void ShowTransactions(string token, string Phone)
        {
            if (token.Equals("SJELQJEHFOJLKDJ"))
            {
                var list = dc.ShowTransaction(Phone).ToList();
                Context.Response.Write(js.Serialize(list));
            }
            else
            {
                Context.Response.Write("{\"Message\":" + js.Serialize("invalid token") + "}");
            }
        }


    }
}
