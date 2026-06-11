using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/block")]
    public class BlockListApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("BlockList")]
        public IHttpActionResult BlockList()
        {
            var blockList =
                (from b in db.tbl_Block

                 join s in db.tbl_State
                 on b.StateId equals s.Id

                 join d in db.tbl_District
                 on b.DistrictId equals d.Id

                 join a in db.tbl_Assembly
                 on b.AssemblyId equals a.Id

                 select new
                 {
                     Id = b.Id,
                     BlockName = b.BlockName,
                     StateId = b.StateId,
                     DistrictId = b.DistrictId,
                     AssemblyId = b.AssemblyId,
                     StateName = s.StateName,
                     DistrictName = d.DistrictName,
                     AssemblyName = a.AssemblyName
                 }).ToList();

            return Ok(new
            {
                status = true,
                message = "Block List",
                data = blockList
            });
        }
    }
}
