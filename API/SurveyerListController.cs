using System;
using System.Linq;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/surveyer")]
    public class SurveyerListController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("list")]
        public IHttpActionResult SurveyerList()
        {
            try
            {
                var surveyers = db.SurveyForms.Select(x => new
                {
                    x.Id,
                    x.FullName,
                    x.FatherName,
                    x.MobileNumber,
                    x.AlternateNumber,
                    x.Email,
                    x.Address,
                    x.State,
                    x.District,
                    x.AadhaarNumber,
                    x.VoterID,
                    x.UserImage,
                    x.AdharImage,
                    x.PanImage,
                    x.VoterIdImage,
                    x.DrivingLicenseImage,
                    x.JoiningDate,
                    x.CreatedDate
                }).ToList();

                var villages = db.tbl_Panchayat.Select(v => new
                {
                    v.Id,
                    v.PanchayatName
                }).ToList();

                return Ok(new
                {
                    status = true,
                    message = "Data Found",
                    surveyers = surveyers,
                    villages = villages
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