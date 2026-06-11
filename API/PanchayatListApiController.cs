using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/panchayat")]
    public class PanchayatListApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("PanchayatList")]
        public IHttpActionResult PanchayatList()
        {
            var panchayatList =
                (from p in db.tbl_Panchayat

                 join s in db.tbl_State
                 on p.StateId equals s.Id

                 join d in db.tbl_District
                 on p.DistrictId equals d.Id

                 join a in db.tbl_Assembly
                 on p.AssemblyId equals a.Id

                 join b in db.tbl_Block
                 on p.BlockId equals b.Id

                 select new
                 {
                     Id = p.Id,

                     PanchayatName = p.PanchayatName,

                     StateName = s.StateName,

                     DistrictName = d.DistrictName,

                     AssemblyName = a.AssemblyName,

                     BlockName = b.BlockName
                 }).ToList();

            return Ok(new
            {
                status = true,
                message = "Panchayat List",
                data = panchayatList
            });
        }
    }
}
