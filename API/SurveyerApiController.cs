using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using votersurvey.Models;
namespace votersurvey.API
{
    [RoutePrefix("api/surveyer")]
    public class SurveyerApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpPost]
        [Route("Add")]
        public IHttpActionResult AddSurveyer()
        {
            var request = HttpContext.Current.Request;

            try
            {
                SurveyForm model = new SurveyForm();

                // ================= TEXT FIELDS =================

                model.FullName = request["FullName"];
                model.FatherName = request["FatherName"];
                model.MobileNumber = request["MobileNumber"];
                model.AlternateNumber = request["AlternateNumber"];
                model.Email = request["Email"];
                model.Address = request["Address"];
                model.State = request["State"];
                model.District = request["District"];
                model.AadhaarNumber = request["AadhaarNumber"];
                model.VoterID = request["VoterID"];
                model.Password = request["Password"];

                // ================= VALIDATION =================

                if (string.IsNullOrWhiteSpace(model.FullName))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Full Name Required"
                    });
                }

                if (string.IsNullOrWhiteSpace(model.MobileNumber))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Mobile Number Required"
                    });
                }

                if (model.MobileNumber.Length != 10)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Mobile Number Must Be 10 Digits"
                    });
                }

                if (string.IsNullOrWhiteSpace(model.Password))
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Password Required"
                    });
                }

                // Duplicate Mobile Check
                bool mobileExists = db.SurveyForms
                                      .Any(x => x.MobileNumber == model.MobileNumber);

                if (mobileExists)
                {
                    return Ok(new
                    {
                        status = false,
                        message = "Mobile Number Already Exists"
                    });
                }

                // Joining Date
                if (!string.IsNullOrEmpty(request["JoiningDate"]))
                {
                    model.JoiningDate = Convert.ToDateTime(request["JoiningDate"]);
                }

                // ================= UNIQUE ID =================

                int count = db.SurveyForms.Count() + 1;
                model.UniqueId = "VSW" + count.ToString("D3");

                // ================= CREATED DATE =================

                model.CreatedDate = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                    DateTime.UtcNow,
                    "India Standard Time"
                );

                // ================= IMAGE FOLDER =================

                string folder = HttpContext.Current.Server.MapPath("~/Images/");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                // ================= FILE UPLOAD =================

                if (request.Files["UserImage"] != null)
                {
                    model.UserImage = "/Images/" +
                        SaveFile(request.Files["UserImage"], folder);
                }

                if (request.Files["AdharImageFile"] != null)
                {
                    model.AdharImage = "/Images/" +
                        SaveFile(request.Files["AdharImageFile"], folder);
                }

                if (request.Files["PanImageFile"] != null)
                {
                    model.PanImage = "/Images/" +
                        SaveFile(request.Files["PanImageFile"], folder);
                }

                if (request.Files["VoterIdImageFile"] != null)
                {
                    model.VoterIdImage = "/Images/" +
                        SaveFile(request.Files["VoterIdImageFile"], folder);
                }

                if (request.Files["DrivingLicenseImageFile"] != null)
                {
                    model.DrivingLicenseImage = "/Images/" +
                        SaveFile(request.Files["DrivingLicenseImageFile"], folder);
                }

                // ================= SAVE =================

                db.SurveyForms.Add(model);
                db.SaveChanges();

                return Ok(new
                {
                    status = true,
                    message = "Surveyer Added Successfully",
                    SurveyerId = model.Id,
                    UniqueId = model.UniqueId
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

        // ================= FILE SAVE METHOD =================

        private string SaveFile(HttpPostedFile file, string folder)
        {
            if (file == null || file.ContentLength == 0)
                return null;

            string ext = Path.GetExtension(file.FileName);

            string fileName = Guid.NewGuid().ToString() + ext;

            string path = Path.Combine(folder, fileName);

            file.SaveAs(path);

            return fileName;
        }
    }
}