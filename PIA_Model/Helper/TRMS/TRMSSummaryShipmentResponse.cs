using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSSummaryShipmentResponse
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public ShipmentResponseResult responseResult { get; set; }
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class ShipmentContent
    {
        public string statusCode { get; set; }
        public string currentStageDate { get; set; }
        public string shipmentNumber { get; set; }
        public string pciNumber { get; set; }
        public double nessLevyPayable { get; set; }
        public string ciType { get; set; }
        public string ciNumber { get; set; }
        public long? createdAt { get; set; }
        public double totalDollarFoB { get; set; }
        public long? updatedAt { get; set; }
        public string formApplicationNumber { get; set; }
        public string applicantName { get; set; }
        public int applicantId { get; set; }
        public string formFormNumber { get; set; }
        public int id { get; set; }
    }

    public class ShipmentResponseResult
    {
        public List<ShipmentContent> content { get; set; }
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
