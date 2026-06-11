using System;
using System.Linq;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/surveyer")]
    public class SurveyerWorkerLoginController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("login")]
        public IHttpActionResult Login()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                string mobileNumber = request["MobileNumber"];
                string password = request["Password"];
                string defaultMobile = "9876543210";
                string defaultPassword = "1234";

                if (string.IsNullOrEmpty(mobileNumber) || string.IsNullOrEmpty(password))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Mobile Number and Password are required"
                    });
                }

                bool isValidUser = false;

                  // 1. Database user check
                isValidUser = db.SurveyForms.Any(x =>
                x.MobileNumber == mobileNumber &&
                x.Password == password
                );

                // 2. Default user check
               if (!isValidUser)
               {
                if (mobileNumber == defaultMobile && password == defaultPassword)
               {
               isValidUser = true;
               }
               }

                if (!isValidUser)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Invalid Mobile Number or Password"
                    });
                }

                return Ok(new
                {
                    status = true,
                    message = "Login Successfully"
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }
    }
}