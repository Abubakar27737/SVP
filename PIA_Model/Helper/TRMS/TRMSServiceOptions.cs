using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSServiceOptions
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FormUsername { get; set; }
        public string FormPassword { get; set; }
        public string TRMSAdminUsername { get; set; }
        public string TRMSAdminPassword { get; set; }
        public string GrantType { get; set; }
        public string BaseUrl { get; set; }
        public string AdminBaseUrl { get; set; }
        public string AccessTokenRequestURI { get; set; }
        public string PendingNxpFormsRequestURI { get; set; }
        public string ProcessedNxpFormsRequestURI { get; set; }
        public string AdminCurrencyRequestURI { get; set; }
        public string NxpFormDetailsRequestURI { get; set; }
        public string OilPIAReviewerApproveOrRejectURI { get; set; }
        public string NonOilPIAReviewerApproveOrRejectURI { get; set; }
        public string PendingShipmentsRequestURI { get; set; }
        public string NxpShipmentDetailsRequestURI { get; set; }
        public string ApproveWithCCIRequestURI { get; set; }
        public string RejectWithNCCIRequestURI { get; set; }
        public string FileUploadRequestURI { get; set; }
        public string ViewFileRequestURI { get; set; }
        public string DownloadFileRequestURI { get; set; }
        public string RejectionReasonsRequestURI { get; set; }
        public int MaxFileSize { get; set; }
    }
}
