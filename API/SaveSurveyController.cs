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
    public class SaveSurveyController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();
        [HttpPost]
        [Route("api/AddSurveyData/SaveSurvey")]
        public HttpResponseMessage SaveSurvey()
        {
            try
            {
                var httpRequest = HttpContext.Current.Request;

                string imagePath = null;

                if (httpRequest.Files.Count > 0)
                {
                    HttpPostedFile postedFile = httpRequest.Files["PublicImage"];

                    if (postedFile != null)
                    {
                        HttpPostedFileBase fileBase =
                            new HttpPostedFileWrapper(postedFile);

                        imagePath = FileUploader.UploadImage(fileBase, "Images");
                    }
                }
                TimeZoneInfo indianTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                DateTime indianDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, indianTimeZone).Date;
                Tbl_Survey_ManageMent survey = new Tbl_Survey_ManageMent()

                {
                    SurveyEmployeeId = int.TryParse(httpRequest["SurveyEmployeeId"], out int employeeId) ? employeeId : (int?)null,

                    VillageId = int.TryParse(httpRequest["VillageId"], out int villageId) ? villageId : (int?)null,
                    VoterName = httpRequest["VoterName"],
                    //CandidateCurrentParty = httpRequest["CandidateCurrentParty"],
                    Village = httpRequest["Village"],
                    BoothNo = httpRequest["BoothNo"],
                    MobileNo = httpRequest["MobileNo"],
                    Occupation = httpRequest["Occupation"],
                    VoterId = httpRequest["VoterId"],
                    Age = httpRequest["Age"],
                    Gender = httpRequest["Gender"],
                    WorkBetterInAssembly = httpRequest["WorkBetterInAssembly"],
                    SatisfiedOrNot = httpRequest["SatisfiedOrNot"],
                    WorkDoneByMLA = httpRequest["WorkDoneByMLA"],
                    IsMlaWinAgain = httpRequest["IsMlaWinAgain"],
                    StrongestCandidate = httpRequest["StrongestCandidate"],
                    EasyToMeetCandidate = httpRequest["EasyToMeetCandidate"],
                    CandidateProfile = httpRequest["CandidateProfile"],
                    WiningPotential = httpRequest["WiningPotential"],
                    Public_Vote = httpRequest["Public_Vote"],
                    PublicOpinion = httpRequest["PublicOpinion"],
                    Party_Situation = httpRequest["Party_Situation"],
                    PublicSuggestion = httpRequest["PublicSuggestion"],
                    TotalVoterInHouse = httpRequest["TotalVoterInHouse"],
                    VoteDeciderInHouse = httpRequest["VoteDeciderInHouse"],
                    VoteDeciderName = httpRequest["VoteDeciderName"],
                    VoteDeciderContact = httpRequest["VoteDeciderContact"],
                    VoteDeciderOccupation = httpRequest["VoteDeciderOccupation"],
                    PublicImage = imagePath,
                    Category = httpRequest["Category"],
                    IsVoting = httpRequest["IsVoting"],
                    LastElectionVotingParty = httpRequest["LastElectionVotingParty"],
                    CurrentElectionParty = httpRequest["CurrentElectionParty"],
                    IsPublicSatisfiedFromCurrentMLA = httpRequest["IsPublicSatisfiedFromCurrentMLA"],
                    Public_Priority = httpRequest["Public_Priority"],
                    Problem_Solving_Candidate = httpRequest["Problem_Solving_Candidate"],
                    WhoStandWithPublicInBadSituation = httpRequest["WhoStandWithPublicInBadSituation"],
                    IsCurrentMLA_Active = httpRequest["IsCurrentMLA_Active"],
                    MeetingPeopleWith = httpRequest["MeetingPeopleWith"],
                    SatisfiedWithPresentGovernmmentOrNot = httpRequest["SatisfiedWithPresentGovernmmentOrNot"],
                    SatisfiedWithCentralGovernMent = httpRequest["SatisfiedWithCentralGovernMent"],
                    WhyYouDontWantToVoteCurrentMLA = httpRequest["WhyYouDontWantToVoteCurrentMLA"],
                    WhyYouWantToVoteCurrentMLA = httpRequest["WhyYouWantToVoteCurrentMLA"],
                    WinningParty = httpRequest["WinningParty"],
                    Publoic_Problem = httpRequest.Form.GetValues("Publoic_Problem") != null ? string.Join(", ", httpRequest.Form.GetValues("Publoic_Problem")) : "",
                    WhichTypeCandidatePeoplePrefer = httpRequest["WhichTypeCandidatePeoplePrefer"],
                    IfTodayElectionHappenWhoseYouVote = httpRequest["IfTodayElectionHappenWhoseYouVote"],
                    YourAreaSituation = httpRequest["YourAreaSituation"],
                    IsNdaAllianceStrong = httpRequest["IsNdaAllianceStrong"],
                    BirthDay = string.IsNullOrEmpty(httpRequest["BirthDay"]) ? (DateTime?)null : Convert.ToDateTime(httpRequest["BirthDay"]),
                    MarriedOrUnMarried = httpRequest["MarriedOrUnMarried"],
                    Anniversary = string.IsNullOrEmpty(httpRequest["Anniversary"]) ? (DateTime?)null : Convert.ToDateTime(httpRequest["Anniversary"]),
                    CreateDate = indianDate
                };

                db.Tbl_Survey_ManageMent.Add(survey);
                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    Status = true,
                    Message = "Survey Added Successfully",
                    Id = survey.Id,
                    Image = imagePath
                });
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }
    }
}
