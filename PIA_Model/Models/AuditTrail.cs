using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PIA_Model.Models
{
    public class AuditTrail : BaseEntity
    {
        public int Id { get; set; }
        [ForeignKey("User")]public string UserId { get; set; }
        public string AccessedModule { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string ActivityDetail { get; set; }

        public PIAUser User { get; set; }
    }
}
