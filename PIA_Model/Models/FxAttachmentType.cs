using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class FxAttachmentType : BaseEntity
    {
        [Key] public string Id { get; set; }
        public string Description { get; set; }
        public bool IsSingleUpload { get; set; } = true;
        public bool IsInternal { get; set; }
    }
}
