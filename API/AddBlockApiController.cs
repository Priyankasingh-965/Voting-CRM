using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/block")]
    public class AddBlockApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpPost]
        [Route("AddBlock")]
        public IHttpActionResult AddBlock()
        {
            try
            {
                var request = HttpContext.Current.Request;

                tbl_Block model = new tbl_Block();

                model.StateId = Convert.ToInt32(request["StateId"]);
                model.DistrictId = Convert.ToInt32(request["DistrictId"]);
                model.AssemblyId = Convert.ToInt32(request["AssemblyId"]);
                model.BlockName = request["BlockName"];

                if (string.IsNullOrWhiteSpace(model.BlockName))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Block Name Required"
                    });
                }

                bool exists = db.tbl_Block.Any(x =>
                    x.StateId == model.StateId &&
                    x.DistrictId == model.DistrictId &&
                    x.AssemblyId == model.AssemblyId &&
                    x.BlockName == model.BlockName);

                if (exists)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Block Already Exists"
                    });
                }

                db.tbl_Block.Add(model);
                db.SaveChanges();

                return Ok(new
                {
                    status = true,
                    message = "Block Added Successfully",
                    BlockId = model.Id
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
