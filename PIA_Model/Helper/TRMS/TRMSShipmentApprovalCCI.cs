using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSShipmentApprovalCCIRequest
    {
        public string approved { get; set; }
        public string note { get; set; }
        public object rejectionReasonCode { get; set; }
        public string ciNumber { get; set; }
        public string ciFileId { get; set; }
        public string ciType { get; set; }
    }

}
