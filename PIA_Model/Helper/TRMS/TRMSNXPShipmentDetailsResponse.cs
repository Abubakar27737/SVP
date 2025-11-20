using System;
using System.Collections.Generic;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSNXPShipmentDetailsResponse
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public ShipmentDetailsResponseResult responseResult { get; set; }
    }

    public class ShipmentDetailsResponseResult
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public Form form { get; set; }
        public string shipmentNumber { get; set; }
        public string statusCode { get; set; }
        public long? expectedShipmentDateExporter { get; set; }
        public long? expectedShipmentDate { get; set; }
        public object expectedShipmentDatePreAmend { get; set; }
        public object vesselNameTmp { get; set; }
        public object vesselNameExporter { get; set; }
        public object vesselName { get; set; }
        public object vesselNamePreAmend { get; set; }
        public float? exchangeRate { get; set; }
        public float? exchangeRateApplicantCurrency { get; set; }
        public float? totalNetWeight { get; set; }
        public object totalNetWeightExporter { get; set; }
        public object ncsTotalNetWeight { get; set; }
        public object meaTotalNetWeight { get; set; }
        public float? totalGrossWeight { get; set; }
        public object totalGrossWeightExporter { get; set; }
        public object ncsTotalGrossWeight { get; set; }
        public object meaTotalGrossWeight { get; set; }
        public float? totalQuantity { get; set; }
        public object totalQuantityExporter { get; set; }
        public object ncsTotalQuantity { get; set; }
        public object meaTotalQuantity { get; set; }
        public object dprTotalQuantity { get; set; }
        public float? totalCF { get; set; }
        public object totalFreightCharges { get; set; }
        public float? totalFoB { get; set; }
        public float? totalDollarFoB { get; set; }
        public bool? piaApproved { get; set; }
        public bool? ncsApproved { get; set; }
        public object currentDPRActor { get; set; }
        public string currentMEAActor { get; set; }
        public bool? dprApproved { get; set; }
        public bool? meaApproved { get; set; }
        public bool? activeProcess { get; set; }
        public long? currentStageDate { get; set; }
        public object processReset { get; set; }
        public Portdestination portDestination { get; set; }
        public object portDestinationPreAmend { get; set; }
        public object portDestinationExporter { get; set; }
        public Item[] items { get; set; }
        public object[] attachments { get; set; }
        public object dprCertificateNumber { get; set; }
        public object dprVarianceReportFile { get; set; }
        public bool pciApproved { get; set; }
        public object pciNumber { get; set; }
        public string inspectionNote { get; set; }
        public long? inspectionDate { get; set; }
        public object pciFile { get; set; }
        public object[] nonCCIIssuance { get; set; }
        public object ciNumber { get; set; }
        public object ciType { get; set; }
        public object ciDate { get; set; }
        public bool? ciApproved { get; set; }
        public object ciFile { get; set; }
        public object meaEvRepCode { get; set; }
        public object meaEvRepFile { get; set; }
        public bool? nessLevyPaymentApproved { get; set; }
        public string transactionCode { get; set; }
        public object transactionFile { get; set; }
        public object nessLevyPayableExporter { get; set; }
        public float? nessLevyPayable { get; set; }
        public float? nessLevyPaid { get; set; }
        public long? nessLevyDate { get; set; }
        public bool? sgdApproved { get; set; }
        public object sgdNumber { get; set; }
        public object sgdStatus { get; set; }
        public object sgdInspectionAct { get; set; }
        public object sgdDateIssued { get; set; }
        public object sgdDateEntered { get; set; }
        public object sgdFile { get; set; }
        public object certificateOfOrigin { get; set; }
        public object goodsReleasedForShipment { get; set; }
        public bool? billOfLadingApproved { get; set; }
        public Shippingline shippingLine { get; set; }
        public object shippingLinePreAmend { get; set; }
        public object billOfLadingNumber { get; set; }
        public object billOfLadingDate { get; set; }
        public object shipmentDate { get; set; }
        public object billOfLadingFile { get; set; }
        public object amountToRepatriate { get; set; }
        public object amountRepatriated { get; set; }
        public object repatriationDueDate { get; set; }
        public object repatriationDate { get; set; }
        public object[] repatriations { get; set; }
        public bool? fullRepatriationReceived { get; set; }
        public object amendmentNumberSerial { get; set; }
        public object preAmendmentRequestStatus { get; set; }
        public object amendmentNumber { get; set; }
        public object amendmentReason { get; set; }
        public bool? amendmentInit { get; set; }
        public bool? amendmentComplete { get; set; }
        public object amendmentRequestDate { get; set; }
        public object amendmentCompletedDate { get; set; }
        public object[] amendmentAttachments { get; set; }
        public object amendmentHistory { get; set; }
        public object[] amendments { get; set; }
        public object lockedBy { get; set; }
        public object[] workflowNotes { get; set; }
        public object cancellationNumberSerial { get; set; }
        public bool? cancelled { get; set; }
        public object preCancellationRequestStatus { get; set; }
        public object cancellationNumber { get; set; }
        public object cancellationReason { get; set; }
        public bool? cancellationInit { get; set; }
        public bool? cancellationComplete { get; set; }
        public object cancellationRequestDate { get; set; }
        public object cancellationCompletedDate { get; set; }
        public object moveToRepatriation { get; set; }
        public bool? deleted { get; set; }
    }

    public class Form
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public Contact contact { get; set; }
        public object tin { get; set; }
        public int? year { get; set; }
        public string formType { get; set; }
        public string statusCode { get; set; }
        public string status { get; set; }
        public string applicationNumber { get; set; }
        public object lastApplicationNumber { get; set; }
        public string formNumber { get; set; }
        public int? formNumberSerial { get; set; }
        public object cancellationNumberSerial { get; set; }
        public object extensionNumberSerial { get; set; }
        public long? formNumberAssignedDate { get; set; }
        public object amendmentNumberSerial { get; set; }
        public bool? amendmentInit { get; set; }
        public bool? cancelled { get; set; }
        public bool? isDeleted { get; set; }
        public long? expireAt { get; set; }
        public int? expiryPeriod { get; set; }
        public long? dateSubmitted { get; set; }
        public bool? activeProcess { get; set; }
        public object currentStageDate { get; set; }
        public object processReset { get; set; }
        public object currentPVSVersion { get; set; }
        public string consigneeName { get; set; }
        public string consigneeEmail { get; set; }
        public string consigneePhone { get; set; }
        public string consigneeAddressLine1 { get; set; }
        public object consigneeAddressLine2 { get; set; }
        public string consigneeAddressCity { get; set; }
        public string consigneeAddressState { get; set; }
        public Consigneecountry consigneeCountry { get; set; }
        public object byOrderOf { get; set; }
        public object nepcNumber { get; set; }
        public object cacNumber { get; set; }
        public object licenseNumber { get; set; }
        public object rcNumber { get; set; }
        public string accountNumber { get; set; }
        public object accountNumberPreAmend { get; set; }
        public string processingFeeAccountNumber { get; set; }
        public object processingFeeAccountNumberPreAmend { get; set; }
        public string sector { get; set; }
        public int? numOfItemsExpected { get; set; }
        public float? exchangeRate { get; set; }
        public float? exchangeRateApplicantCurrency { get; set; }
        public float? totalNetWeight { get; set; }
        public object totalNetWeightExporter { get; set; }
        public object ncsTotalNetWeight { get; set; }
        public object meaTotalNetWeight { get; set; }
        public float? totalGrossWeight { get; set; }
        public object totalGrossWeightExporter { get; set; }
        public object ncsTotalGrossWeight { get; set; }
        public object meaTotalGrossWeight { get; set; }
        public float? totalQuantity { get; set; }
        public object totalQuantityExporter { get; set; }
        public object ncsTotalQuantity { get; set; }
        public object meaTotalQuantity { get; set; }
        public object dprTotalQuantity { get; set; }
        public float? totalCF { get; set; }
        public float? totalFreightCharges { get; set; }
        public float? totalFoB { get; set; }
        public object totalFoBExporter { get; set; }
        public object totalDollarFoBExporter { get; set; }
        public float? totalDollarFoB { get; set; }
        public float? nessLevyPayable { get; set; }
        public float? nessLevyPaymentPercent { get; set; }
        public bool? shipmentsCompleted { get; set; }
        public object endShipmentsRequestApproved { get; set; }
        public object endShipmentsRequestDate { get; set; }
        public object endShipmentsRequestReason { get; set; }
        public Designatedbank designatedBank { get; set; }
        public object designatedBankPreAmend { get; set; }
        public Processingbank processingBank { get; set; }
        public object processingBankPreAmend { get; set; }
        public Processingbankbranch processingBankBranch { get; set; }
        public object processingBankBranchPreAmend { get; set; }
        public Country country { get; set; }
        public object countryPreAmend { get; set; }
        public object countryExporter { get; set; }
        public Inspectionlocation inspectionLocation { get; set; }
        public object inspectionLocationPreAmend { get; set; }
        public Transportationmode transportationMode { get; set; }
        public object transportationModePreAmend { get; set; }
        public Portshipment portShipment { get; set; }
        public object portShipmentPreAmend { get; set; }
        public object loadingTerminal { get; set; }
        public object loadingTerminalPreAmend { get; set; }
        public Currency currency { get; set; }
        public object currencyPreAmend { get; set; }
        public Paymentmode paymentMode { get; set; }
        public object paymentModePreAmend { get; set; }
        public Pia pia { get; set; }
        public object piaPreAmend { get; set; }
        public Ncs ncs { get; set; }
        public Ted ted { get; set; }
        public Monitoringmea monitoringMea { get; set; }
        public object monitoringMeaPreAmend { get; set; }
        public Tempshippingline tempShippingLine { get; set; }
        public object tempShippingLinePreAmend { get; set; }
        public Dpr dpr { get; set; }
        public object[] nonInspectionReasons { get; set; }
        public object[] pvsResponses { get; set; }
        public object[] failedInspections { get; set; }
        public PermitWithAttachment[] permits { get; set; }
        public Attachment[] attachments { get; set; }
        public object extension1PreStatusCode { get; set; }
        public object extension1ExpirationDate { get; set; }
        public object extension1Number { get; set; }
        public object extension1Reason { get; set; }
        public bool? extension1Init { get; set; }
        public bool? extension1Complete { get; set; }
        public object extension1RequestDate { get; set; }
        public object extension1CompletedDate { get; set; }
        public bool? dueExtension1 { get; set; }
        public object extension2PreStatusCode { get; set; }
        public object extension2ExpirationDate { get; set; }
        public object extension2Number { get; set; }
        public object extension2Reason { get; set; }
        public bool? extension2Init { get; set; }
        public bool? extension2Complete { get; set; }
        public object extension2RequestDate { get; set; }
        public object extension2CompletedDate { get; set; }
        public bool? dueExtension2 { get; set; }
        public object preCancellationRequestStatus { get; set; }
        public object cancellationNumber { get; set; }
        public object cancellationReason { get; set; }
        public bool? cancellationInit { get; set; }
        public bool? cancellationComplete { get; set; }
        public object cancellationRequestDate { get; set; }
        public object cancellationCompletedDate { get; set; }
        public Initialshipment initialShipment { get; set; }
        public object shipmentTmp { get; set; }
        public object[] shipments { get; set; }
        public object lockedBy { get; set; }
        public object amendments { get; set; }
        public Workflownote[] workflowNotes { get; set; }
        public object preAmendmentRequestStatus { get; set; }
        public object amendmentNumber { get; set; }
        public object amendmentReason { get; set; }
        public bool? amendmentComplete { get; set; }
        public object amendmentRequestDate { get; set; }
        public object amendmentCompletedDate { get; set; }
        public object[] amendmentAttachments { get; set; }
        public object amendmentHistory { get; set; }
        public object einvoice { get; set; }
        public bool? oilExport { get; set; }
    }

    public class Consigneecountry
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public object code3 { get; set; }
    }

    public class Designatedbank
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public string code { get; set; }
        public object firstName { get; set; }
        public object middleName { get; set; }
        public object lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public object emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public object phone { get; set; }
        public object address { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public object accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
        public object sector { get; set; }
    }

    public class Processingbank
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public string code { get; set; }
        public object firstName { get; set; }
        public object middleName { get; set; }
        public object lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public object emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public object phone { get; set; }
        public object address { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public object accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
        public object sector { get; set; }
    }

    public class Processingbankbranch
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object emailAddress { get; set; }
        public object phone { get; set; }
        public object bankCode { get; set; }
    }

    public class Inspectionlocation
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public object[] pias { get; set; }
        public object[] meas { get; set; }
    }

    public class Transportationmode
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
    }

    public class Portshipment
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object location { get; set; }
        public object transportationMode { get; set; }
    }

    public class Paymentmode
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
    }

    public class Monitoringmea
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public string code { get; set; }
        public object firstName { get; set; }
        public object middleName { get; set; }
        public object lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public string emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public string phone { get; set; }
        public object address { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public object accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
        public object sector { get; set; }
    }

    public class Tempshippingline
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public string code { get; set; }
        public object firstName { get; set; }
        public object middleName { get; set; }
        public object lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public object emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public object phone { get; set; }
        public object address { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public object accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
        public object sector { get; set; }
    }

    public class Initialshipment
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public object form { get; set; }
        public string shipmentNumber { get; set; }
        public string statusCode { get; set; }
        public long? expectedShipmentDateExporter { get; set; }
        public long? expectedShipmentDate { get; set; }
        public long? expectedShipmentDatePreAmend { get; set; }
        public string vesselNameTmp { get; set; }
        public string vesselNameExporter { get; set; }
        public string vesselName { get; set; }
        public string vesselNamePreAmend { get; set; }
        public decimal? exchangeRate { get; set; }
        public object exchangeRateApplicantCurrency { get; set; }
        public decimal? totalNetWeight { get; set; }
        public decimal? totalNetWeightExporter { get; set; }
        public decimal? ncsTotalNetWeight { get; set; }
        public decimal? meaTotalNetWeight { get; set; }
        public decimal? totalGrossWeight { get; set; }
        public decimal? totalGrossWeightExporter { get; set; }
        public decimal? ncsTotalGrossWeight { get; set; }
        public decimal? meaTotalGrossWeight { get; set; }
        public decimal? totalQuantity { get; set; }
        public decimal? totalQuantityExporter { get; set; }
        public decimal? ncsTotalQuantity { get; set; }
        public decimal? meaTotalQuantity { get; set; }
        public decimal? dprTotalQuantity { get; set; }
        public decimal? totalCF { get; set; }
        public decimal? totalFreightCharges { get; set; }
        public decimal? totalFoB { get; set; }
        public decimal? totalDollarFoB { get; set; }
        public bool? piaApproved { get; set; }
        public bool? ncsApproved { get; set; }
        public object currentDPRActor { get; set; }
        public object currentMEAActor { get; set; }
        public bool dprApproved { get; set; }
        public bool? meaApproved { get; set; }
        public bool? activeProcess { get; set; }
        public long? currentStageDate { get; set; }
        public object processReset { get; set; }
        public Portdestination portDestination { get; set; }
        public object portDestinationPreAmend { get; set; }
        public object portDestinationExporter { get; set; }
        public Item[] items { get; set; }
        public object attachments { get; set; }
        public object dprCertificateNumber { get; set; }
        public object dprVarianceReportFile { get; set; }
        public bool? pciApproved { get; set; }
        public object pciNumber { get; set; }
        public object inspectionNote { get; set; }
        public object inspectionDate { get; set; }
        public object pciFile { get; set; }
        public object[] nonCCIIssuance { get; set; }
        public object ciNumber { get; set; }
        public object ciType { get; set; }
        public object ciDate { get; set; }
        public bool? ciApproved { get; set; }
        public object ciFile { get; set; }
        public object meaEvRepCode { get; set; }
        public object meaEvRepFile { get; set; }
        public bool? nessLevyPaymentApproved { get; set; }
        public object transactionCode { get; set; }
        public object transactionFile { get; set; }
        public object nessLevyPayableExporter { get; set; }
        public object nessLevyPayable { get; set; }
        public object nessLevyPaid { get; set; }
        public object nessLevyDate { get; set; }
        public bool? sgdApproved { get; set; }
        public object sgdNumber { get; set; }
        public object sgdStatus { get; set; }
        public object sgdInspectionAct { get; set; }
        public object sgdDateIssued { get; set; }
        public object sgdDateEntered { get; set; }
        public object sgdFile { get; set; }
        public object certificateOfOrigin { get; set; }
        public object goodsReleasedForShipment { get; set; }
        public bool? billOfLadingApproved { get; set; }
        public object shippingLine { get; set; }
        public object shippingLinePreAmend { get; set; }
        public object billOfLadingNumber { get; set; }
        public object billOfLadingDate { get; set; }
        public object shipmentDate { get; set; }
        public object billOfLadingFile { get; set; }
        public decimal? amountToRepatriate { get; set; }
        public decimal? amountRepatriated { get; set; }
        public object repatriationDueDate { get; set; }
        public object repatriationDate { get; set; }
        public object[] repatriations { get; set; }
        public bool? fullRepatriationReceived { get; set; }
        public object amendmentNumberSerial { get; set; }
        public object preAmendmentRequestStatus { get; set; }
        public object amendmentNumber { get; set; }
        public object amendmentReason { get; set; }
        public bool? amendmentInit { get; set; }
        public bool? amendmentComplete { get; set; }
        public object amendmentRequestDate { get; set; }
        public object amendmentCompletedDate { get; set; }
        public object[] amendmentAttachments { get; set; }
        public object amendmentHistory { get; set; }
        public object amendments { get; set; }
        public object lockedBy { get; set; }
        public object workflowNotes { get; set; }
        public object cancellationNumberSerial { get; set; }
        public bool? cancelled { get; set; }
        public object preCancellationRequestStatus { get; set; }
        public object cancellationNumber { get; set; }
        public object cancellationReason { get; set; }
        public bool? cancellationInit { get; set; }
        public bool? cancellationComplete { get; set; }
        public object cancellationRequestDate { get; set; }
        public object cancellationCompletedDate { get; set; }
        public object moveToRepatriation { get; set; }
        public bool? deleted { get; set; }
    }

    public class Portdestination
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public Country country { get; set; }
    }

    public class Hscode
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public object sector { get; set; }
        public object subCategory { get; set; }
        public object[] permits { get; set; }
        public bool? banned { get; set; }
    }

    public class Packagingmode
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
    }

    public class Sectoralpurpose
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
    }

    public class Dgdtagvalue
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string value { get; set; }
        public string label { get; set; }
    }

    public class PermitWithAttachment
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string permitNumber { get; set; }
        public Permit permit { get; set; }
        public File file { get; set; }
        public object validationStatus { get; set; }
        public int? formId { get; set; }
        public bool? deleted { get; set; }
    }

    public class Workflownote
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public object formId { get; set; }
        public bool? approved { get; set; }
        public int? formTypeId { get; set; }
        public object rejectionReason { get; set; }
        public Formcontact formContact { get; set; }
        public object daemonReviewerName { get; set; }
        public object daemonSupervisorName { get; set; }
        public string applicationStatusCode { get; set; }
        public object noteTitle { get; set; }
        public string noteDescription { get; set; }
        public bool? deleted { get; set; }
    }

    public class Formcontact
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public object name { get; set; }
        public object description { get; set; }
        public object code { get; set; }
        public string firstName { get; set; }
        public object middleName { get; set; }
        public string lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public object emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public object phone { get; set; }
        public object address { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public object accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public Contactorganization contactOrganization { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
        public object sector { get; set; }
    }

    public class Contactorganization
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public string code { get; set; }
        public object firstName { get; set; }
        public object middleName { get; set; }
        public object lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public object emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public object phone { get; set; }
        public object address { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public object accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
        public object sector { get; set; }
    }

    public class Shippingline
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public string code { get; set; }
        public object firstName { get; set; }
        public object middleName { get; set; }
        public object lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public object emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public object phone { get; set; }
        public object address { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public object accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
        public object sector { get; set; }
    }

    public class Packagingmode1
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
    }

}
