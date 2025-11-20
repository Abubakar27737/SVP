using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class RegulatorCertificateVerification : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("RFIDetails")]
        public int RFIDetailsId { get; set; }
        [ForeignKey("Regulator")]
        public int RegulatorId { get; set; }
        [ForeignKey("Shipment")]
        public int ShipmentId { get; set; }
        public bool IsVerified { get; set; }

        public RFIDetails RFIDetails { get; set; }
        public Shipment Shipment { get; set; }
        public Regulator Regulator { get; set; }
    }
}
