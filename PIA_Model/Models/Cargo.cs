using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class Cargo : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public int? SplitShipmentItemId { get; set; }

        [ForeignKey("Shipment")]
        public int? ShipmentId { get; set; }
        public int? CargoTypeId { get; set; }
        public int? ShipmentCode { get; set; }
        public string Name { get; set; }
        public string HSCode { get; set; }
        public string Description { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal? Quantity { get; set; } = 1;
        public string Quality { get; set; }
        public string QualityDescription { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal? UnitPrice { get; set; } = 0;
        public string MeasurementUnit { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal GrossWeight { get; set; }
        [DisplayFormat(DataFormatString = "{0:N6}")] public decimal NetWeight { get; set; }
        public bool IsInspectionReport { get; set; }


        public int? DestinationCountryID { get; set; }
        public int? DischargeTerminalID { get; set; }
        public int? ExportTerminalID { get; set; }
        public DateTime? BillOfLadingDate { get; set; }


        [Newtonsoft.Json.JsonIgnore]
        public Shipment Shipment { get; set; }
        public CargoType CargoType { get; set; }
        public Country DestinationCountry { get; set; }
        public Terminal DischargeTerminal { get; set; }
        public Terminal ExportTerminal { get; set; }

        public Cargo ShallowCopy()
        {
            var other = (Cargo) this.MemberwiseClone();
            other.Shipment = null;
            return other;
        }
    }
}
