using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSSummaryPendingNXPFormsResponse
    {
        public int? responseCode { get; set; }
        public string responseMessage { get; set; }

        [JsonProperty("responseResult")]
        public PNXPsResponseResult responseResult { get; set; }
    }


    public class SummaryNXPContent
    {
        public string currencyCode { get; set; }
        public string statusCode { get; set; }
        public string status { get; set; }
        public string formNumber { get; set; }
        public long? currentStageDate { get; set; }
        public string applicationNumber { get; set; }
        public long? createdAt { get; set; }
        public decimal? exchangeRate { get; set; }
        public string exchangeRateApplicantCurrency { get; set; }
        public long? updatedAt { get; set; }
        public string designatedBankCode { get; set; }
        public string processingBankCode { get; set; }
        public string applicantName { get; set; }
        public decimal? initialShipmentTotalQuantity { get; set; }
        public double? initialShipmentTotalDollarFoB { get; set; }
        public int? processingBankId { get; set; }
        public int applicantId { get; set; }
        public string processingBankName { get; set; }
        public int? designatedBankId { get; set; }
        public string designatedBankName { get; set; }
        public string processingBankBranchName { get; set; }
        public double initialShipmentNessLevyPayable { get; set; }
        public int id { get; set; }
    }

    public class Pageable
    {
        public Sort sort { get; set; }
        public int pageSize { get; set; }
        public int pageNumber { get; set; }
        public int offset { get; set; }
        public bool paged { get; set; }
        public bool unpaged { get; set; }
    }

    public class PNXPsResponseResult
    {
        public List<SummaryNXPContent> content { get; set; }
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

    public class Sort
    {
        public bool sorted { get; set; }
        public bool unsorted { get; set; }
    }

    public enum SummaryNXPType
    {
        PENDING, PROCESSED
    }

    public enum PIAType
    {
        OIL, NON_OIL
    }
}
