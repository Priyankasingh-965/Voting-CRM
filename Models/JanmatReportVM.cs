using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace votersurvey.Models
{
    public class JanmatReportVM
    {
        public string Village { get; set; }

        public int BJP { get; set; }

        public int SP { get; set; }

        public int BSP { get; set; }

        public int Congress { get; set; }

        public int TotalSurvey { get; set; }
    }
}