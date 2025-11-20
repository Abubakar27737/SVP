using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Models
{
    public class TRMSRejectionReason : BaseEntity
    {
        public int ID { get; set; }
        public int TRMSRejectionID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string FormType { get; set; }
    }
}
