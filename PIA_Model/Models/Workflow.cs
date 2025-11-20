//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using System.Text;

//namespace PIA_Model.Models
//{
//    public class Workflow : BaseEntity
//    {
//        [Key]
//        public int Id { get; set; }

//        [ForeignKey("RFIDetails")]
//        public int RFIDetailsId { get; set; }

//        [ForeignKey("PIAUser")]
//        public string AssignedUserId { get; set; }
//        public string WorkflowStatus { get; set; }

//        [ForeignKey("Institution")]
//        public string InstitutionCode { get; set; }

//        public Institution Institution { get; set; }
//        public RFIDetails RFIDetails { get; set; }
//        public PIAUser PIAUser { get; set; }
//    }
//}
