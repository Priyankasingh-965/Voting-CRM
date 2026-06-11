using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/surveyer")]
    public class ChangePasswordController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("changepassword")]
        public IHttpActionResult ChangePassword()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                string uniqueId = request["UniqueId"];
                string oldPassword = request["OldPassword"];
                string newPassword = request["NewPassword"];

                if (string.IsNullOrEmpty(uniqueId) ||
                    string.IsNullOrEmpty(oldPassword) ||
                    string.IsNullOrEmpty(newPassword))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "UniqueId, OldPassword and NewPassword are required"
                    });
                }

                var surveyer = db.SurveyForms
                    .FirstOrDefault(x =>
                        x.UniqueId == uniqueId &&
                        x.Password == oldPassword);

                if (surveyer == null)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Invalid UniqueId or Old Password"
                    });
                }

                surveyer.Password = newPassword;
                db.SaveChanges();

                return Ok(new
                {
                    status = true,
                    message = "Password Changed Successfully"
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
