using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace votersurvey.ApiClass
{
    public class BoothSurveyModel
    {
        //public int Id { get; set; }
         
        // Basic Info
        public string BoothNo { get; set; }
        public int? VillageId { get; set; }
        public int? SurveyEmployeeId { get; set; }
        public DateTime? CreateDate { get; set; }

        // Caste Wise Data
        public int? Jaat { get; set; }
        public int? Gujjar { get; set; }
        public int? Dalit { get; set; }
        public int? OBC { get; set; }
        public int? Alpasankhyak { get; set; }
        public int? Anya_Caste { get; set; }

        // Pradhan Result
        public string Pradhan1st_Name { get; set; }
        public string Pradhan1st_Jaati { get; set; }
        public string Pradhan1st_Mobile { get; set; }

        public string Pradhan2nd_Name { get; set; }
        public string Pradhan2nd_Jaati { get; set; }
        public string Pradhan2nd_Mobile { get; set; }

        public string Pradhan3rd_Name { get; set; }
        public string Pradhan3rd_Jaati { get; set; }
        public string Pradhan3rd_Mobile { get; set; }

        public string MirSahabName { get; set; }
        public string MirSahabContactNumber { get; set; }

        // Jila Panchayat Result
        public string JP1st_Name { get; set; }
        public string JP1st_Jaati { get; set; }
        public string JP1st_Mobile { get; set; }

        public string JP2nd_Name { get; set; }
        public string JP2nd_Jaati { get; set; }
        public string JP2nd_Mobile { get; set; }

        public string JP3rd_Name { get; set; }
        public string JP3rd_Jaati { get; set; }
        public string JP3rd_Mobile { get; set; }

        public string JP_Varsh { get; set; }

        // Yuva Team
        public string Yuva1_Name { get; set; }
        public string Yuva1_Umra { get; set; }
        public string Yuva1_Mobile { get; set; }
        public string Yuva1_Jaati { get; set; }
        public string Yuva1_TeamCount { get; set; }
        public string Yuva1_Role { get; set; }

        public string Yuva2_Name { get; set; }
        public string Yuva2_Umra { get; set; }
        public string Yuva2_Mobile { get; set; }
        public string Yuva2_Jaati { get; set; }
        public string Yuva2_TeamCount { get; set; }
        public string Yuva2_Role { get; set; }

        public string Yuva3_Name { get; set; }
        public string Yuva3_Umra { get; set; }
        public string Yuva3_Mobile { get; set; }
        public string Yuva3_Jaati { get; set; }
        public string Yuva3_TeamCount { get; set; }
        public string Yuva3_Role { get; set; }

        // Influential Families
        public string InfFamily1_Pramukh { get; set; }
        public string InfFamily1_MemberCount { get; set; }
        public string InfFamily1_Jaati { get; set; }
        public string InfFamily1_Mobile { get; set; }
        public string InfFamily1_PrabhavKshetra { get; set; }
        public string InfFamily1_Vivaran { get; set; }

        public string InfFamily2_Pramukh { get; set; }
        public string InfFamily2_MemberCount { get; set; }
        public string InfFamily2_Jaati { get; set; }
        public string InfFamily2_Mobile { get; set; }
        public string InfFamily2_PrabhavKshetra { get; set; }
        public string InfFamily2_Vivaran { get; set; }

        public string InfFamily3_Pramukh { get; set; }
        public string InfFamily3_MemberCount { get; set; }
        public string InfFamily3_Jaati { get; set; }
        public string InfFamily3_Mobile { get; set; }
        public string InfFamily3_PrabhavKshetra { get; set; }
        public string InfFamily3_Vivaran { get; set; }

        // Social Strong Families
        public string SocFamily1_Pramukh { get; set; }
        public string SocFamily1_Yogdan { get; set; }
        public string SocFamily1_Jaati { get; set; }
        public string SocFamily1_Mobile { get; set; }
        public string SocFamily1_GaonPrabhav { get; set; }

        public string SocFamily2_Pramukh { get; set; }
        public string SocFamily2_Yogdan { get; set; }
        public string SocFamily2_Jaati { get; set; }
        public string SocFamily2_Mobile { get; set; }
        public string SocFamily2_GaonPrabhav { get; set; }

        public string SocFamily3_Pramukh { get; set; }
        public string SocFamily3_Yogdan { get; set; }
        public string SocFamily3_Jaati { get; set; }
        public string SocFamily3_Mobile { get; set; }
        public string SocFamily3_GaonPrabhav { get; set; }

        // Village Problems
        public bool VP_Paani { get; set; }
        public bool VP_Sadak { get; set; }
        public bool VP_Bijli { get; set; }
        public bool VP_Swasthya { get; set; }
        public bool VP_Shiksha { get; set; }
        public bool VP_Rojgar { get; set; }
        public bool VP_Safai { get; set; }
        public string VP_Anya { get; set; }

        // Area Problems
        public bool AP_Paani { get; set; }
        public bool AP_Sadak { get; set; }
        public bool AP_Bijli { get; set; }
        public bool AP_Swasthya { get; set; }
        public bool AP_Shiksha { get; set; }
        public bool AP_Rojgar { get; set; }
        public bool AP_Kanoon { get; set; }
        public string AP_Anya { get; set; }

        // Sports Youth
        public string Sports1_Name { get; set; }
        public string Sports1_KhelPrakar { get; set; }
        public string Sports1_Jaati { get; set; }
        public string Sports1_Mobile { get; set; }
        public string Sports1_Uplabdhi { get; set; }
        public string Sports1_SamparkNo { get; set; }

        public string Sports2_Name { get; set; }
        public string Sports2_KhelPrakar { get; set; }
        public string Sports2_Jaati { get; set; }
        public string Sports2_Mobile { get; set; }
        public string Sports2_Uplabdhi { get; set; }
        public string Sports2_SamparkNo { get; set; }

        public string Sports3_Name { get; set; }
        public string Sports3_KhelPrakar { get; set; }
        public string Sports3_Jaati { get; set; }
        public string Sports3_Mobile { get; set; }
        public string Sports3_Uplabdhi { get; set; }
        public string Sports3_SamparkNo { get; set; }

        // Women Participants
        public string Mahila1_Name { get; set; }
        public string Mahila1_Umra { get; set; }
        public string Mahila1_Bhumika { get; set; }
        public string Mahila1_Jaati { get; set; }
        public string Mahila1_Mobile { get; set; }
        public string Mahila1_GaonPrabhav { get; set; }

        public string Mahila2_Name { get; set; }
        public string Mahila2_Umra { get; set; }
        public string Mahila2_Bhumika { get; set; }
        public string Mahila2_Jaati { get; set; }
        public string Mahila2_Mobile { get; set; }
        public string Mahila2_GaonPrabhav { get; set; }

        public string Mahila3_Name { get; set; }
        public string Mahila3_Umra { get; set; }
        public string Mahila3_Bhumika { get; set; }
        public string Mahila3_Jaati { get; set; }
        public string Mahila3_Mobile { get; set; }
        public string Mahila3_GaonPrabhav { get; set; }

        public string Mahila4_Name { get; set; }
        public string Mahila4_Umra { get; set; }
        public string Mahila4_Bhumika { get; set; }
        public string Mahila4_Jaati { get; set; }
        public string Mahila4_Mobile { get; set; }
        public string Mahila4_GaonPrabhav { get; set; }
    }
}