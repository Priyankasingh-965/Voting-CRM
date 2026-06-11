using System;
using System.Linq;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/surveyer")]
    public class SurveyerWorkerDetailsController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpGet]
        [Route("view")]
        public IHttpActionResult ViewSurveyer(string mobileNumber)
        {
            try
            {
                var surveyer = db.SurveyForms
                    .Where(x => x.MobileNumber == mobileNumber)
                    .Select(x => new
                    {
                        x.Id,
                        x.UniqueId,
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
                        x.Password,
                        x.JoiningDate,
                        x.CreatedDate,

                        UserImage = string.IsNullOrEmpty(x.UserImage)
                            ? ""
                            : (x.UserImage.StartsWith("/Images/")
                                ? x.UserImage
                                : "/Images/" + x.UserImage),

                        AdharImage = string.IsNullOrEmpty(x.AdharImage)
                            ? ""
                            : (x.AdharImage.StartsWith("/Images/")
                                ? x.AdharImage
                                : "/Images/" + x.AdharImage),

                        PanImage = string.IsNullOrEmpty(x.PanImage)
                            ? ""
                            : (x.PanImage.StartsWith("/Images/")
                                ? x.PanImage
                                : "/Images/" + x.PanImage),

                        VoterIdImage = string.IsNullOrEmpty(x.VoterIdImage)
                            ? ""
                            : (x.VoterIdImage.StartsWith("/Images/")
                                ? x.VoterIdImage
                                : "/Images/" + x.VoterIdImage),

                        DrivingLicenseImage = string.IsNullOrEmpty(x.DrivingLicenseImage)
                            ? ""
                            : (x.DrivingLicenseImage.StartsWith("/Images/")
                                ? x.DrivingLicenseImage
                                : "/Images/" + x.DrivingLicenseImage)
                    })
                    .FirstOrDefault();

                if (surveyer == null)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Surveyer Not Found"
                    });
                }

                return Ok(new
                {
                    status = true,
                    message = "Surveyer Details Found",
                    data = surveyer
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