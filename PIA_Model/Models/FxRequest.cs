using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class FxRequest : BaseEntity
    {
        public int Id { get; set; }
        [ForeignKey("Institution")] public string InstitutionCode { get; set; }
        public string TIN { get; set; }
        public string RequestorType { get; set; }
        public string NameOfRequestor { get; set; }
        public string FormMNumber { get; set; }
        public string FxRequestNumber { get; set; }
        public string ApprovalStatus { get; set; }
        public string Stage { get; set; }
        public decimal Amount { get; set; }
        public string ReasonForRequest { get; set; }
        public string TED2FI_CorrectionRemarks { get; set; }
        public bool? IsFormInputDetailsApproved { get; set; }
        [ForeignKey("AssignedByUser")] public string AssignedByUserId { get; set; }
        [ForeignKey("AssignedUser")] public string AssignedUserId { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string AccountNumber { get; set; }
        [ForeignKey("FxCurrency")] public int CurrencyId { get; set; }
        public decimal FxPerDollarRateAtRequestCreation { get; set; }
        public decimal DollarEquivalentAmount { get; set; }

        public Institution Institution { get; set; }
        public FxCurrency FxCurrency { get; set; }
        public PIAUser AssignedByUser { get; set; }
        public PIAUser AssignedUser { get; set; }
        public ICollection<FxAttachment> FxAttachments { get; set; }
    }

    public enum RequestorType
    {
        SME, BANK
    }
}
