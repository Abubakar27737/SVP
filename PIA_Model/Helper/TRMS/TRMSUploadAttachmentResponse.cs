using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSUploadAttachmentResponse
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public UploadAttachmentResponseResult responseResult { get; set; }
    }


    public class UploadAttachmentResponseResult
    {
        public string fileId { get; set; }
        public string fileName { get; set; }
        public string mimeType { get; set; }
        public string label { get; set; }
    }
}
