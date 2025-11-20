using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class InspectionAttachment : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string FileLocation { get; set; }
        [ForeignKey("RFIDetails")] public int rfiDetailsId { get; set; }
        public int ShipmentId { get; set; }
        [ForeignKey("InspectionAttachmentType")] public int? InspectionAttachmentTypeId { get; set; }

        public RFIDetails RFIDetails { get; set; }
        public Shipment Shipment { get; set; }
        public InspectionAttachmentType InspectionAttachmentType { get; set; }
    }
}
