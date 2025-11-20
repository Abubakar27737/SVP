using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSRejectionReasons
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public RejectionReasonsResponseResult responseResult { get; set; }
    }


    public class RejectionReasonsContent
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string formType { get; set; }
    }

    public class RejectionReasonsResponseResult
    {
        public List<RejectionReasonsContent> content { get; set; }
        public Pageable pageable { get; set; }
        public bool last { get; set; }
        public int totalPages { get; set; }
        public int totalElements { get; set; }
        public bool first { get; set; }
        public Sort sort { get; set; }
        public int numberOfElements { get; set; }
        public int size { get; set; }
        public int number { get; set; }
    }
}
