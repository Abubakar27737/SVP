using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class FxCurrency : BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Symbol { get; set; }
        public string Description { get; set; }
        public decimal PerDollarRate { get; set; }
        public decimal? PreApprovedPerDollarRate { get; set; }
        public DateTime? InitialisedPerDollarRateDate { get; set; }
        public DateTime? ApprovedPerDollarRateDate { get; set; }
        [ForeignKey("InitialiserUser")] public string Initialiser { get; set; }
        [ForeignKey("ApproverUser")] public string Approver { get; set; }

        public PIAUser InitialiserUser { get; set; }
        public PIAUser ApproverUser { get; set; }
    }
}
