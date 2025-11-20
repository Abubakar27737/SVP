using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSNXPReviewerRequest
    {
        public string approved { get; set; }
        public string note { get; set; }
        public string rejectionReasonCode { get; set; }
        public TRMSSplitShipment shipment { get; set; }
    }

    public class TRMSNXPReviewerOilRequest : TRMSNXPReviewerRequest
    {
        public int shipmentsCompleted { get; set; }
    }

    public class TRMSNXPReviewerNonOilRequest : TRMSNXPReviewerRequest
    {
        public bool shipmentsCompleted { get; set; }
    }


    public class TRMSItem
    {
        public int id { get; set; }
        public int splitId { get; set; }
        public decimal quantity { get; set; }
        public decimal unitPrice { get; set; }
        public string quality { get; set; }
    }

    public class TRMSSplitShipment
    {
        public List<TRMSItem> items { get; set; }
        public string ciNumber { get; set; }
        public string ciFileId { get; set; }
        public string inspectionNote { get; set; }
        public string inspectionDate { get; set; }
    }


}
