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
    public class StateListController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();
        [HttpGet]
        [Route("list")]
        public IHttpActionResult StateList()
        {
            try
            {
                var states = db.tbl_State
                               .Select(x => new
                               {
                                   x.Id,
                                   x.StateName
                               })
                               .ToList();
                return Ok(new
                {
                    status = true,
                    message = "State List Found",
                    total = states.Count,
                    data = states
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
