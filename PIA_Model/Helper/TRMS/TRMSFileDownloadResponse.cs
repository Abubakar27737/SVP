using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSFileDownloadResponse
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public FileDownloadResponseResult responseResult { get; set; }
    }

    public class FileDownloadResponseResult
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string fileId { get; set; }
        public string data { get; set; }
        public string fileName { get; set; }
        public string diskFileName { get; set; }
        public string label { get; set; }
        public string mimeType { get; set; }
        public bool deleted { get; set; }
    }

}
