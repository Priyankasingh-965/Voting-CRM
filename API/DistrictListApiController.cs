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
    public class DistrictListApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("DistrictList")]
        public IHttpActionResult DistrictList()
        {
            try
            {
                var district = (from d in db.tbl_District
                                join s in db.tbl_State
                                on d.SID equals s.Id
                                select new
                                {
                                    Id = d.Id,
                                    DistrictName = d.DistrictName,
                                    StateId = s.Id,
                                    StateName = s.StateName
                                }).ToList();

                return Ok(new
                {
                    status = true,
                    message = "District List Found",
                    data = district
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
