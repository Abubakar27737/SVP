using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS.AdminTRMS
{
    public class TRMSAdminRootResponse
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public ResponseResult responseResult { get; set; }
    }
    public class Content
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public decimal? sellRate { get; set; }
        public decimal? buyRate { get; set; }
        public string description { get; set; }
        public long? exchangeRateDate { get; set; }
        public int? currencyMarket { get; set; }
        public decimal? midRevalRate { get; set; }
        public Country country { get; set; }
        public decimal? exchangeRate { get; set; }
        public object exchangeRateApplicantCurrency { get; set; }
        public object currency { get; set; }
    }

    public class Country
    {
        public int id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string code3 { get; set; }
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

    public class ResponseResult
    {
        public List<Content> content { get; set; }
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

}
