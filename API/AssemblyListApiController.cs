using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/assembly")]
    public class AssemblyListApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("AssemblyList")]
        public IHttpActionResult AssemblyList()
        {
            var assemblyList =
                (from a in db.tbl_Assembly

                 join s in db.tbl_State
                 on a.StateId equals s.Id

                 join d in db.tbl_District
                 on a.DistrictId equals d.Id

                 select new
                 {
                     Id = a.Id,
                     AssemblyName = a.AssemblyName,
                     StateId = a.StateId,
                     DistrictId = a.DistrictId,
                     StateName = s.StateName,
                     DistrictName = d.DistrictName
                 }).ToList();

            return Ok(new
            {
                status = true,
                message = "Assembly List",
                data = assemblyList
            });
        }
    }
}
