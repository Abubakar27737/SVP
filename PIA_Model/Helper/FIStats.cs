using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper
{
    public class FIStats
    {
        public string FinancialInstitutionName { get; set; }
        public string FinancialInstitutionCode { get; set; }
        public decimal Quarter1Amount { get; set; }
        public decimal Quarter2Amount { get; set; }
        public decimal Quarter3Amount { get; set; }
        public decimal Quarter4Amount { get; set; }
        public int Quarter1Count { get; set; }
        public int Quarter2Count { get; set; }
        public int Quarter3Count { get; set; }
        public int Quarter4Count { get; set; }
        public string ApprovalStatus { get; set; }
    }
}
