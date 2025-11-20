using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class FxWorkflowCommunication : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("FxRequest")]
        public int FxRequestId { get; set; }

        [ForeignKey("FromPIAUser")] public string FromUserId { get; set; }
        [ForeignKey("ToPIAUser")] public string ToUserId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public bool ToExternal { get; set; }

        //public Workflow Workflow { get; set; }
        public FxRequest FxRequest { get; set; }
        public PIAUser FromPIAUser { get; set; }
        public PIAUser ToPIAUser { get; set; }
    }
}
