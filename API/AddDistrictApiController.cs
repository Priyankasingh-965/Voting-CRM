using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/district")]
    public class AddDistrictApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpPost]
        [Route("AddDistrict")]
        public IHttpActionResult AddDistrict()
        {
            try
            {
                var request = System.Web.HttpContext.Current.Request;

                tbl_District model = new tbl_District();

                model.SID = Convert.ToInt32(request["SID"]);
                model.DistrictName = request["DistrictName"];

                if (string.IsNullOrWhiteSpace(model.DistrictName))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "District Name Required"
                    });
                }

                db.tbl_District.Add(model);
                db.SaveChanges();

                return Ok(new
                {
                    status = true,
                    message = "District Added Successfully",
                    DistrictId = model.Id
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
