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
    [RoutePrefix("api/assembly")]
    public class AddAssemblyApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpPost]
        [Route("AddAssembly")]
        public IHttpActionResult AddAssembly()
        {
            try
            {
                var request = HttpContext.Current.Request;

                tbl_Assembly model = new tbl_Assembly();

                model.StateId = Convert.ToInt32(request["StateId"]);
                model.DistrictId = Convert.ToInt32(request["DistrictId"]);
                model.AssemblyName = request["AssemblyName"];

                if (string.IsNullOrWhiteSpace(model.AssemblyName))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Assembly Name Required"
                    });
                }

                bool exists = db.tbl_Assembly.Any(x =>
                    x.StateId == model.StateId &&
                    x.DistrictId == model.DistrictId &&
                    x.AssemblyName == model.AssemblyName);

                if (exists)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Assembly Already Exists"
                    });
                }

                db.tbl_Assembly.Add(model);
                db.SaveChanges();

                return Ok(new
                {
                    status = true,
                    message = "Assembly Added Successfully",
                    AssemblyId = model.Id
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
