using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.ApiClass;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/admin")]
    public class AdminLoginController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login(AdminLoginModel model)
        {
            if (model == null)
            {
                return BadRequest("Invalid Request");
            }

            var admin = db.tbl_AdminLogin
                          .FirstOrDefault(x =>
                              x.UserName == model.Username &&
                              x.Password == model.Password);

            if (admin != null)
            {
                return Ok(new
                {
                    Status = true,
                    Message = "Login Successful",
                    AdminId = admin.Id,
                    UserName = admin.UserName
                });
            }

            return Ok(new
            {
                Status = false,
                Message = "Invalid Username Or Password"
            });
        }
    }
}
