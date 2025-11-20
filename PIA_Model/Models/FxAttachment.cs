using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class FxAttachment : BaseEntity
    {
        public int Id { get; set; }
        [ForeignKey("FxAttachmentType")] public string FxAttachmentTypeName { get; set; }
        public string FileLocation { get; set; }
        public string TrustedFileNameForFileStorage { get; set; }
        public bool? IsApproved { get; set; }
        public string Reason { get; set; }
        [ForeignKey("FxRequest")] public int FxRequestId { get; set; }

        [JsonIgnore] public FxRequest FxRequest { get; set; }
        [JsonIgnore] public FxAttachmentType FxAttachmentType { get; set; }
    }
}
