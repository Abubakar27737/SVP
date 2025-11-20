using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class RFIDetails : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [Column("NXPNumber")] public string NxpNumber { get; set; }
        public bool HasNCCIBeenGenerated { get; set; }
        public bool HasCCIBeenGenerated { get; set; }
        public bool HasPCIBeenGenerated { get; set; }
        [Column("NXPStatus")] public string NxpStatus { get; set; }
        public decimal? NXPExpiryPeriod { get; set; }
        public long? NXPCreationDate { get; set; }
        //public string PIACode { get; set; }
        public string RFINumber { get; set; }
        public string ExporterName { get; set; }
        public string ExporterAddress { get; set; }
        public string ExporterEmailAddress { get; set; }
        public string ConsigneeName { get; set; }
        public string ConsigneeAddress { get; set; }
        public string ConsigneeEmailAddress { get; set; }
        public string ConsigneePhoneNumber { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal? TotalFOBExporter { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal? Quantity { get; set; }
        public string InspectionOfficerAppraisal { get; set; }
        public string DocumentationOfficerAppraisal { get; set; }
        public bool HasCompletedRFIFormRegistration { get; set; } = false;
        public bool HasSplitShipments { get; set; }
        public bool HasSplitShipmentsFinished { get; set; } = true;


        public string ExportTerminal { get; set; }
        //public string ExportTerminal_IR { get; set; }
        public string VesselIMONumber { get; set; }
        //public string VesselIMONumber_IR { get; set; }
        public string VesselName { get; set; }
        //public string VesselName_IR { get; set; }
        public string LoadingReferenceNumber { get; set; }
        //public string LoadingReferenceNumber_IR { get; set; }
        public string ShippingAgent { get; set; }
        //public string ShippingAgent_IR { get; set; }
        public DateTime? ShippingDate { get; set; }
        //public DateTime? ShippingDate_IR { get; set; }
        public string RegistryPort { get; set; }
        //public string RegistryPort_IR { get; set; }
        public string DischargePoint { get; set; }
        public string ExportRepresentativeName { get; set; }
        public string ExportRepresentativePosition { get; set; }
        public string ModeofTransportation { get; set; }
        public DateTime? PreLiftingDate { get; set; }
        //public DateTime? PreLiftingDate_IR { get; set; }
        public DateTime? PreLiftingMeetingDate { get; set; }
        //public DateTime? PreLiftingMeetingDate_IR { get; set; }
        public DateTime? ExpectedInspectionDate { get; set; }
        public DateTime? InspectionDate { get; set; }
        //public DateTime? InspectionDate_IR { get; set; }
        

        public bool Is_IP_ASTM_Standards_Applied { get; set; }


        //public string ExporterName_IR { get; set; }
        //public string ExporterAddress_IR { get; set; }
        public string ImporterName { get; set; }
        public string ImporterAddress { get; set; }
        //public string ImporterName_IR { get; set; }
        //public string ImporterAddress_IR { get; set; }

        [ForeignKey("RegisteredBy")] public string RegisteredByPIAUserId { get; set; }
        [ForeignKey("AssignedPIAUser")] public string AssignedPIAUserId { get; set; }
        [ForeignKey("AssignedByPIAUser")] public string AssignedByUserId { get; set; }
        public string TaskStatus { get; set; }
        [ForeignKey("Institution")] public string InstitutionCode { get; set; }
        public string TaskEndRemark { get; set; }
        public bool IsInspectionReport { get; set; }

        public string InspectionVesselName { get; set; }
        [ForeignKey("Terminal")] public int? TerminalId { get; set; }
        //[ForeignKey("CargoType")] public int CargoTypeId { get; set; }
        public string VesselAgent { get; set; }
        public string Consignor { get; set; }
        public string Consignee { get; set; }
        public string BillOfLadingDate { get; set; }
        public string BillOfLadingNo { get; set; }
        public string Destination { get; set; }
        public bool? InDocumentationPool { get; set; } = false;
        public DateTime? CommencementDate { get; set; } = DateTime.Now;
        public DateTime? CompletionDate { get; set; }
        public DateTime? CommencedLoadingDate { get; set; }
        public DateTime? CompletedLoadingDate { get; set; }
        public DateTime? SailingDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? GrossVolume { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? NetVolume { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? GrossWeight { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? NetWeight { get; set; }

        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? GrossAPI { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? NetAPI { get; set; }
        [DisplayFormat(DataFormatString = "{0:N4}")] public decimal? GrossSpecificGravity { get; set; }
        [DisplayFormat(DataFormatString = "{0:N4}")] public decimal? NetSpecificGravity { get; set; }
        public string BS_W { get; set; }
        public string RCNumber { get; set; }
        public string FormNumber { get; set; }
        public string DesignatedBank { get; set; }
        public string ProcessingBank { get; set; }
        public string CurrencyCode { get; set; }
        public string RejectionReasonCode { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? ExchangeRate { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal? CurrencySellRate { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal? TotalInvoiceValue { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? NESSLevy { get; set; }
        [DisplayFormat(DataFormatString = "{0:N2}")] public decimal? FreightCharges { get; set; }


        public Terminal Terminal { get; set; }
        //public CargoType CargoType { get; set; }
        public Institution Institution { get; set; }
        public PIAUser AssignedPIAUser { get; set; }
        public PIAUser AssignedByPIAUser { get; set; }
        public PIAUser RegisteredBy { get; set; }
        public ICollection<Shipment> Shipments { get; set; }

        [NotMapped]public List<SplitShipmentDetails> SplitShipmentDetails { get; set; }
    }

    public enum WorkflowStatus
    {
        INCOMPLETE_RFI_REGISTRATION, NEW, PENDING, APPROVED, REJECTED, AWAITING_NESSLEVY_PAYMENT, EXPORTER
    }

    public enum TRMSStatus
    {
        SENT, PIA_REVIEWER, PIA_APPROVER
    }

    public enum WorkflowStages
    {
        FI_INITIATION, FI_CORRECTION, TED_REVIEWER, TED_APPROVER, FMD_APPROVER, CLOSED
    }

    public class SplitShipmentDetails
    {
        public int? SplitShipmentItemId { get; set; }
        public decimal? SplitShipmentQuantity { get; set; }
        public string SplitShipmentDescription { get; set; }
        public bool IsChecked { get; set; }
    }
}
