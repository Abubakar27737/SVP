using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class WorkflowCommunication : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        //[ForeignKey("Workflow")]
        //public int WorkflowId { get; set; }

        [ForeignKey("RFIDetails")]
        public int RFIDetailsId { get; set; }

        [ForeignKey("FromPIAUser")] public string FromUserId { get; set; }
        [ForeignKey("ToPIAUser")] public string ToUserId { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }

        //public Workflow Workflow { get; set; }
        public RFIDetails RFIDetails { get; set; }
        public PIAUser FromPIAUser { get; set; }
        public PIAUser ToPIAUser { get; set; }
    }
}
