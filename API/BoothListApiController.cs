using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/booth")]
    public class BoothListApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("BoothList")]
        public IHttpActionResult BoothList()
        {
            var boothList =
                (from bo in db.tbl_Booth

                 join s in db.tbl_State
                 on bo.StateId equals s.Id

                 join d in db.tbl_District
                 on bo.DistrictId equals d.Id

                 join a in db.tbl_Assembly
                 on bo.AssemblyId equals a.Id

                 join b in db.tbl_Block
                 on bo.BlockId equals b.Id

                 join p in db.tbl_Panchayat
                 on bo.PanchayatId equals p.Id

                 select new
                 {
                     Id = bo.Id,
                     BoothName = bo.BoothName,
                     StateName = s.StateName,
                     DistrictName = d.DistrictName,
                     AssemblyName = a.AssemblyName,
                     BlockName = b.BlockName,
                     PanchayatName = p.PanchayatName
                 }).ToList();

            return Ok(new
            {
                status = true,
                message = "Booth List",
                data = boothList
            });
        }
    }
}
