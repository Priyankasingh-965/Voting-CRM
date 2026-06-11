using System;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using votersurvey.ApiClass;
using votersurvey.Models;

namespace votersurvey.API
{
    [RoutePrefix("api/BoothSurvey")]
    public class BoothSurveyApiController : ApiController
    {
        growup_dharmdbEntities db = new growup_dharmdbEntities();

        [HttpPost]
        [Route("Submit")]
        public HttpResponseMessage Submit(BoothSurveyModel model)
        {
            try
            {
                if (model == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, new
                    {
                        Status = false,
                        Message = "Invalid Data"
                    });
                }

                TimeZoneInfo indianTimeZone =
                    TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime indianDate =
                    TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, indianTimeZone);

                tbl_BoothSurvey survey = new tbl_BoothSurvey();

                // Basic Info
                survey.BoothNo = model.BoothNo;
                survey.VillageId = model.VillageId;
                survey.SurveyEmployeeId = model.SurveyEmployeeId;
                survey.CreateDate = indianDate;

                // Caste Wise Data
                survey.Jaat = model.Jaat;
                survey.Gujjar = model.Gujjar;
                survey.Dalit = model.Dalit;
                survey.OBC = model.OBC;
                survey.Alpasankhyak = model.Alpasankhyak;
                survey.Anya_Caste = model.Anya_Caste;

                // Pradhan Result
                survey.Pradhan1st_Name = model.Pradhan1st_Name;
                survey.Pradhan1st_Jaati = model.Pradhan1st_Jaati;
                survey.Pradhan1st_Mobile = model.Pradhan1st_Mobile;

                survey.Pradhan2nd_Name = model.Pradhan2nd_Name;
                survey.Pradhan2nd_Jaati = model.Pradhan2nd_Jaati;
                survey.Pradhan2nd_Mobile = model.Pradhan2nd_Mobile;

                survey.Pradhan3rd_Name = model.Pradhan3rd_Name;
                survey.Pradhan3rd_Jaati = model.Pradhan3rd_Jaati;
                survey.Pradhan3rd_Mobile = model.Pradhan3rd_Mobile;

                survey.MirSahabName = model.MirSahabName;
                survey.MirSahabContactNumber = model.MirSahabContactNumber;

                // Jila Panchayat Result
                survey.JP1st_Name = model.JP1st_Name;
                survey.JP1st_Jaati = model.JP1st_Jaati;
                survey.JP1st_Mobile = model.JP1st_Mobile;

                survey.JP2nd_Name = model.JP2nd_Name;
                survey.JP2nd_Jaati = model.JP2nd_Jaati;
                survey.JP2nd_Mobile = model.JP2nd_Mobile;

                survey.JP3rd_Name = model.JP3rd_Name;
                survey.JP3rd_Jaati = model.JP3rd_Jaati;
                survey.JP3rd_Mobile = model.JP3rd_Mobile;

                survey.JP_Varsh = model.JP_Varsh;

                // Yuva Team
                survey.Yuva1_Name = model.Yuva1_Name;
                survey.Yuva1_Umra = model.Yuva1_Umra;
                survey.Yuva1_Mobile = model.Yuva1_Mobile;
                survey.Yuva1_Jaati = model.Yuva1_Jaati;
                survey.Yuva1_TeamCount = model.Yuva1_TeamCount;
                survey.Yuva1_Role = model.Yuva1_Role;

                survey.Yuva2_Name = model.Yuva2_Name;
                survey.Yuva2_Umra = model.Yuva2_Umra;
                survey.Yuva2_Mobile = model.Yuva2_Mobile;
                survey.Yuva2_Jaati = model.Yuva2_Jaati;
                survey.Yuva2_TeamCount = model.Yuva2_TeamCount;
                survey.Yuva2_Role = model.Yuva2_Role;

                survey.Yuva3_Name = model.Yuva3_Name;
                survey.Yuva3_Umra = model.Yuva3_Umra;
                survey.Yuva3_Mobile = model.Yuva3_Mobile;
                survey.Yuva3_Jaati = model.Yuva3_Jaati;
                survey.Yuva3_TeamCount = model.Yuva3_TeamCount;
                survey.Yuva3_Role = model.Yuva3_Role;

                // Influential Families
                survey.InfFamily1_Pramukh = model.InfFamily1_Pramukh;
                survey.InfFamily1_MemberCount = model.InfFamily1_MemberCount;
                survey.InfFamily1_Jaati = model.InfFamily1_Jaati;
                survey.InfFamily1_Mobile = model.InfFamily1_Mobile;
                survey.InfFamily1_PrabhavKshetra = model.InfFamily1_PrabhavKshetra;
                survey.InfFamily1_Vivaran = model.InfFamily1_Vivaran;

                survey.InfFamily2_Pramukh = model.InfFamily2_Pramukh;
                survey.InfFamily2_MemberCount = model.InfFamily2_MemberCount;
                survey.InfFamily2_Jaati = model.InfFamily2_Jaati;
                survey.InfFamily2_Mobile = model.InfFamily2_Mobile;
                survey.InfFamily2_PrabhavKshetra = model.InfFamily2_PrabhavKshetra;
                survey.InfFamily2_Vivaran = model.InfFamily2_Vivaran;

                survey.InfFamily3_Pramukh = model.InfFamily3_Pramukh;
                survey.InfFamily3_MemberCount = model.InfFamily3_MemberCount;
                survey.InfFamily3_Jaati = model.InfFamily3_Jaati;
                survey.InfFamily3_Mobile = model.InfFamily3_Mobile;
                survey.InfFamily3_PrabhavKshetra = model.InfFamily3_PrabhavKshetra;
                survey.InfFamily3_Vivaran = model.InfFamily3_Vivaran;

                // Social Families
                survey.SocFamily1_Pramukh = model.SocFamily1_Pramukh;
                survey.SocFamily1_Yogdan = model.SocFamily1_Yogdan;
                survey.SocFamily1_Jaati = model.SocFamily1_Jaati;
                survey.SocFamily1_Mobile = model.SocFamily1_Mobile;
                survey.SocFamily1_GaonPrabhav = model.SocFamily1_GaonPrabhav;

                survey.SocFamily2_Pramukh = model.SocFamily2_Pramukh;
                survey.SocFamily2_Yogdan = model.SocFamily2_Yogdan;
                survey.SocFamily2_Jaati = model.SocFamily2_Jaati;
                survey.SocFamily2_Mobile = model.SocFamily2_Mobile;
                survey.SocFamily2_GaonPrabhav = model.SocFamily2_GaonPrabhav;

                survey.SocFamily3_Pramukh = model.SocFamily3_Pramukh;
                survey.SocFamily3_Yogdan = model.SocFamily3_Yogdan;
                survey.SocFamily3_Jaati = model.SocFamily3_Jaati;
                survey.SocFamily3_Mobile = model.SocFamily3_Mobile;
                survey.SocFamily3_GaonPrabhav = model.SocFamily3_GaonPrabhav;

                // Village Problems
                survey.VP_Paani = model.VP_Paani;
                survey.VP_Sadak = model.VP_Sadak;
                survey.VP_Bijli = model.VP_Bijli;
                survey.VP_Swasthya = model.VP_Swasthya;
                survey.VP_Shiksha = model.VP_Shiksha;
                survey.VP_Rojgar = model.VP_Rojgar;
                survey.VP_Safai = model.VP_Safai;
                survey.VP_Anya = model.VP_Anya;

                // Area Problems
                survey.AP_Paani = model.AP_Paani;
                survey.AP_Sadak = model.AP_Sadak;
                survey.AP_Bijli = model.AP_Bijli;
                survey.AP_Swasthya = model.AP_Swasthya;
                survey.AP_Shiksha = model.AP_Shiksha;
                survey.AP_Rojgar = model.AP_Rojgar;
                survey.AP_Kanoon = model.AP_Kanoon;
                survey.AP_Anya = model.AP_Anya;

                // Sports
                survey.Sports1_Name = model.Sports1_Name;
                survey.Sports1_KhelPrakar = model.Sports1_KhelPrakar;
                survey.Sports1_Jaati = model.Sports1_Jaati;
                survey.Sports1_Mobile = model.Sports1_Mobile;
                survey.Sports1_Uplabdhi = model.Sports1_Uplabdhi;
                survey.Sports1_SamparkNo = model.Sports1_SamparkNo;

                survey.Sports2_Name = model.Sports2_Name;
                survey.Sports2_KhelPrakar = model.Sports2_KhelPrakar;
                survey.Sports2_Jaati = model.Sports2_Jaati;
                survey.Sports2_Mobile = model.Sports2_Mobile;
                survey.Sports2_Uplabdhi = model.Sports2_Uplabdhi;
                survey.Sports2_SamparkNo = model.Sports2_SamparkNo;

                survey.Sports3_Name = model.Sports3_Name;
                survey.Sports3_KhelPrakar = model.Sports3_KhelPrakar;
                survey.Sports3_Jaati = model.Sports3_Jaati;
                survey.Sports3_Mobile = model.Sports3_Mobile;
                survey.Sports3_Uplabdhi = model.Sports3_Uplabdhi;
                survey.Sports3_SamparkNo = model.Sports3_SamparkNo;

                // Mahila
                survey.Mahila1_Name = model.Mahila1_Name;
                survey.Mahila1_Umra = model.Mahila1_Umra;
                survey.Mahila1_Bhumika = model.Mahila1_Bhumika;
                survey.Mahila1_Jaati = model.Mahila1_Jaati;
                survey.Mahila1_Mobile = model.Mahila1_Mobile;
                survey.Mahila1_GaonPrabhav = model.Mahila1_GaonPrabhav;

                survey.Mahila2_Name = model.Mahila2_Name;
                survey.Mahila2_Umra = model.Mahila2_Umra;
                survey.Mahila2_Bhumika = model.Mahila2_Bhumika;
                survey.Mahila2_Jaati = model.Mahila2_Jaati;
                survey.Mahila2_Mobile = model.Mahila2_Mobile;
                survey.Mahila2_GaonPrabhav = model.Mahila2_GaonPrabhav;

                survey.Mahila3_Name = model.Mahila3_Name;
                survey.Mahila3_Umra = model.Mahila3_Umra;
                survey.Mahila3_Bhumika = model.Mahila3_Bhumika;
                survey.Mahila3_Jaati = model.Mahila3_Jaati;
                survey.Mahila3_Mobile = model.Mahila3_Mobile;
                survey.Mahila3_GaonPrabhav = model.Mahila3_GaonPrabhav;

                survey.Mahila4_Name = model.Mahila4_Name;
                survey.Mahila4_Umra = model.Mahila4_Umra;
                survey.Mahila4_Bhumika = model.Mahila4_Bhumika;
                survey.Mahila4_Jaati = model.Mahila4_Jaati;
                survey.Mahila4_Mobile = model.Mahila4_Mobile;
                survey.Mahila4_GaonPrabhav = model.Mahila4_GaonPrabhav;

                db.tbl_BoothSurvey.Add(survey);
                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    Status = true,
                    Message = "Booth Survey Added Successfully",
                    Id = survey.Id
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