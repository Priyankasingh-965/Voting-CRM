using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;
namespace votersurvey.API
{
    [RoutePrefix("api/state")]
    public class AddStateController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("addSate")]
        public IHttpActionResult AddState()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                string stateName = request["StateName"];

                if (string.IsNullOrEmpty(stateName))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "State Name is required"
                    });
                }
                tbl_State obj = new tbl_State();
                obj.StateName = stateName;
                var exists = db.tbl_State
               .Any(x => x.StateName.ToLower() == stateName.ToLower());

                if (exists)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "State Already Exists"
                    });
                }
                db.tbl_State.Add(obj);
                db.SaveChanges();

                return Ok(new
                {
                    status = true,
                    message = "State Added Successfully",
                    data = new
                    {
                        obj.Id,
                        obj.StateName
                    }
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
