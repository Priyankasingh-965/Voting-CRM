using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/janmatsurvey")]
    public class JanmatSurveyController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpPost]
        [Route("save")]
        public IHttpActionResult SaveSurvey(tbl_JanmatSurvey model)
        {
            try
            {
                tbl_JanmatSurvey survey = new tbl_JanmatSurvey();

                survey.UserId = model.UserId;
                survey.UserName = model.UserName;

                survey.PanchayatId = model.PanchayatId;
                survey.PanchayatName = model.PanchayatName;

                survey.BoothId = model.BoothId;
                survey.BoothName = model.BoothName;

                survey.FullName = model.FullName;
                survey.MobileNumber = model.MobileNumber;
                survey.VoterId = model.VoterId;

                survey.DOB = model.DOB;
                survey.AgeGroup = model.AgeGroup;

                survey.Profession = model.Profession;

                survey.MaritalStatus = model.MaritalStatus;

                survey.VoteDecisionBy = model.VoteDecisionBy;

                survey.DecisionMakerName = model.DecisionMakerName;
                survey.DecisionMakerProfession = model.DecisionMakerProfession;
                survey.DecisionMakerMobile = model.DecisionMakerMobile;

                survey.CasteCategory = model.CasteCategory;

                survey.Gender = model.Gender;

                survey.TotalVotesInHouse = model.TotalVotesInHouse;

                survey.Latitude = model.Latitude;
                survey.Longitude = model.Longitude;

                survey.CreatedDate = DateTime.Now;
                survey.IsActive = true;

                db.tbl_JanmatSurvey.Add(survey);
                db.SaveChanges();

                return Ok(new
                {
                    Status = true,
                    Message = "Survey Saved Successfully"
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
