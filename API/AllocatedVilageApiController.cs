using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/Employee")]
    public class AllocatedVilageApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("AssignedVillageList")]
        public IHttpActionResult AssignedVillageList(int employeeId)
        {
            try
            {
                var employee = db.SurveyForms
                                 .FirstOrDefault(x => x.Id == employeeId);

                if (employee == null)
                {
                    return Ok(new
                    {
                        Status = false,
                        Message = "Employee not found"
                    });
                }

                var villageIds = (employee.AssignedVillageId ?? "")
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => Convert.ToInt32(x.Trim()))
                    .ToList();

                var data = (from p in db.tbl_Panchayat

                            join b in db.tbl_Block
                            on p.BlockId equals b.Id into blockData
                            from b in blockData.DefaultIfEmpty()

                            where villageIds.Contains(p.Id)

                            select new
                            {
                                EmployeeId = employee.Id,
                                EmployeeName = employee.FullName,
                                VillageId = p.Id,
                                VillageName = p.PanchayatName,
                                BlockId = b != null ? b.Id : (int?)null,
                                BlockName = b != null ? b.BlockName : ""
                            }).ToList();

                return Ok(new
                {
                    Status = true,
                    Message = "Data Found",
                    Data = data
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }
    }
}
