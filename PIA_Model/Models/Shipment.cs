using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class Shipment : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("RFIDetails")]
        public int? RFIDetailsId { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal TotalQuantity { get; set; }
        public string DischargePoint { get; set; }
        public string ShipmentNumber { get; set; }
        public DateTime? ExpectedShippingDate { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal ToTalFOB { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal NESSLevy { get; set; }
        public decimal? NESSLevyPaid { get; set; }
        public decimal? ExchangeRate { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal GrossWeight { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal NetWeight { get; set; }
        public bool IsInspectionReport { get; set; }
        public string VesselName { get; set; }
        public string Country { get; set; }
        public string CCINumber { get; set; }
        public string PCINumber { get; set; }
        public DateTime? CCIIssuanceDate { get; set; }
        public DateTime? PCIIssuanceDate { get; set; }
        public string NCCINumber { get; set; }
        public decimal? QualityAPI { get; set; }
        public decimal? QualityBSW { get; set; }
        public decimal? QualitySG { get; set; }
        public string InspectionOfficerAppraisal { get; set; }
        public string DocumentationAppraisal { get; set; }
        public string DestinationPort { get; set; }
        public bool HasCertificateBeenGenerated { get; set; }
        public bool HasLeftInspection { get; set; }
        public bool HasLeftWorkflow { get; set; } = false;
        public bool HasSplitShipment { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public string InspectionManager { get; set; }
        public string InspectionManagerID { get; set; }
        public bool? InDocumentationPool { get; set; } = false;
        public string ModeOfPackaging { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string LoadingRefNo { get; set; }
        public string VesselIMONo { get; set; }
        public DateTime? DateOfInspection { get; set; }
        [NotMapped] public string ContainerTypeAndNumber { get; set; }
        public DateTime? DateSentToExporter { get; set; }
        public string TRMSStatus { get; set; }

        [JsonIgnore]public RFIDetails RFIDetails { get; set; }
        public ICollection<Cargo> Cargos { get; set; }
        public ICollection<Container> Containers { get; set; }

        public Shipment ShallowCopy()
        {
            var other = (Shipment) this.MemberwiseClone();
            other.Cargos = new List<Cargo>();
            foreach(var cargo in this.Cargos){
                other.Cargos.Add(cargo.ShallowCopy());
            }
            return other;
        }
    }
}
