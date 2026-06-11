using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace votersurvey.Models
{
    public class DistrictVM
    {
        public int Id { get; set; }

        public string StateName { get; set; }

        public string DistrictName { get; set; }
    }

    public class AssemblyVM
    {
        public int Id { get; set; }
        public string AssemblyName { get; set; }
        public string StateName { get; set; }
        public string DistrictName { get; set; }

    }

    public class BlockVM
    {
        public int Id { get; set; }
        public string BlockName { get; set; }
        public string StateName { get; set; }
        public string DistrictName { get; set; }
        public string AssemblyName { get; set; }

    }
    public class PanchayatVM
    {
        public int Id { get; set; }
        public string PanchayatName { get; set; }
        public string StateName { get; set; }
        public string DistrictName { get; set; }
        public string AssemblyName { get; set; }
        public string BlockName { get; set; }
    }

    public class BoothVM
    {
        public int Id { get; set; }

        public string BoothName { get; set; }

        public string StateName { get; set; }

        public string DistrictName { get; set; }

        public string AssemblyName { get; set; }

        public string BlockName { get; set; }

        public string PanchayatName { get; set; }
    }

    public class EmployeeAssignedVillageVM
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }

        public int? VillageId { get; set; }
        public string VillageName { get; set; }

        public int? BlockId { get; set; }
        public string BlockName { get; set; }


    }

    public class EmployeeSurveyListVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string MobileNo { get; set; }
        public string VoterId { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string Address { get; set; }
    }
}