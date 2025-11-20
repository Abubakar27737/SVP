using PIA_Model.Models;
using System;
using System.Collections.Generic;
using PIA_Model.Helper.Extensions;
using System.Text;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSNXPFormDetails
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public Responseresult responseResult { get; set; }

        public RFIDetails ConvertToRFIDetails()
        {
            RFIDetails rfi = new RFIDetails();
            try
            {
                //decimal? totalFoBExporterInNaira = null;
                //if (responseResult?.totalDollarFoBExporter != null && responseResult?.exchangeRate != null)
                //{
                //    totalFoBExporterInNaira = responseResult.totalDollarFoBExporter * responseResult.exchangeRate;
                //}
                rfi = new RFIDetails()
                {
                    NxpStatus = responseResult?.statusCode ?? null,
                    ModeofTransportation = responseResult?.transportationMode?.name,
                    InspectionVesselName = responseResult?.initialShipment?.vesselName,
                    NXPExpiryPeriod = responseResult?.expiryPeriod ?? null,
                    NXPCreationDate = responseResult?.createdAt ?? null,
                    TotalFOBExporter = responseResult?.totalDollarFoB,
                    CurrencyCode = responseResult?.currency?.name ?? null,
                    ExchangeRate = responseResult?.exchangeRate ?? null,
                    //CurrencyCode = responseResult.currency?.code ?? null,
                    //CurrencySellRate = ((decimal?)responseResult.currency?.sellRate.Value)?? null,
                    BillOfLadingDate = responseResult?.initialShipment?.billOfLadingDate?.ConvertToDateTime() == null ? null : responseResult?.initialShipment?.billOfLadingDate?.ConvertToDateTime().ToShortDateString(),
                    BillOfLadingNo = responseResult?.initialShipment?.billOfLadingNumber,
                    GrossWeight = responseResult?.totalGrossWeightExporter ?? null,
                    NetWeight = responseResult?.totalNetWeightExporter ?? null,
                    Quantity = responseResult?.totalQuantityExporter ?? null,

                    InstitutionCode = responseResult?.pia?.code,
                    ExporterName = responseResult?.contact?.name ?? null,
                    ExporterAddress = responseResult?.contact?.address == null ? null : responseResult.contact.address.ToString(),
                    ExporterEmailAddress = responseResult?.contact?.emailAddress,
                    ConsigneeName = responseResult?.consigneeName ?? null,
                    ConsigneeAddress = $"{responseResult?.consigneeAddressLine1 ?? ""} {responseResult?.consigneeAddressLine2 ?? ""} {responseResult?.consigneeAddressCity ?? ""} {responseResult?.consigneeAddressState ?? ""}",
                    ConsigneeEmailAddress = responseResult?.consigneeEmail ?? null,
                    ConsigneePhoneNumber = responseResult?.consigneePhone ?? null,

                    Shipments = responseResult?.initialShipment == null ? null : GetAllShipments(),
                    DischargePoint = $"{ responseResult?.initialShipment?.portDestination?.code} - {responseResult?.initialShipment?.portDestination?.name }",
                    VesselName = responseResult?.initialShipment?.vesselName,
                    RCNumber = responseResult?.contact?.rcNumber,
                    FormNumber = responseResult?.formNumber,
                    DesignatedBank = responseResult?.designatedBank?.name,
                    ProcessingBank = responseResult?.processingBank?.name,
                    NESSLevy = (decimal?)responseResult?.nessLevyPayable,
                    FreightCharges = responseResult?.totalFreightCharges,
                    ExportTerminal = $"{responseResult?.portShipment?.code ?? ""} - {responseResult?.portShipment?.name ?? ""}",
                };
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                rfi = null;
            }
            return rfi;
        }

        List<Models.Shipment> GetAllShipments()
        {
            List<Models.Shipment> shipments = new List<Models.Shipment>();
            if (responseResult?.initialShipment != null)
            {
                var shipment = responseResult?.initialShipment;
                //foreach (var shipment in responseResult.shipments)
                //{
                    Models.Shipment _shipment = new Models.Shipment();
                    List<Cargo> cargos = new List<Cargo>();
                    if (shipment?.items != null)
                    {
                        foreach (var item in shipment?.items)
                        {
                            Cargo cargo = new Cargo()
                            {
                                ShipmentCode = shipment.id,
                                SplitShipmentItemId = item?.id,
                                Name = item.hsCode?.name ?? "",
                                HSCode = item.hsCode?.code ?? "",
                                Description = item.description + item.hsCode?.description?.ToString(),
                                Quantity = item.exporterQuantity,
                                UnitPrice = item.exporterUnitPrice,
                                MeasurementUnit = item.unitOfMeasurement?.name ?? "",
                                Quality = item.quality?.ToString(),
                                GrossWeight = item.exporterGrossWeight.HasValue ? item.exporterGrossWeight.Value : 0.00m,
                                NetWeight = item.exporterNetWeight.HasValue ? item.exporterNetWeight.Value : 0.00m
                            };
                            cargos.Add(cargo);
                        }
                    }
                    _shipment.Cargos = cargos;
                    //var country = shipment.portDestinationExporter?.country == null ? null : shipment.portDestinationExporter.country.ToString();
                    //_shipment.DischargePoint = $"{shipment.portDestinationExporter?.code} - {shipment.portDestinationExporter?.name} - {country}";
                    _shipment.ExpectedShippingDate = new DateTime(1970, 1, 1).AddMilliseconds(value: shipment.expectedShipmentDate.HasValue ? shipment.expectedShipmentDate.Value : default(double));
                    _shipment.ToTalFOB = shipment.totalFoB.HasValue ? shipment.totalFoB.Value : default;
                    _shipment.TotalQuantity = shipment.totalQuantity.HasValue ? shipment.totalQuantity.Value : default(int);
                    _shipment.GrossWeight = shipment.totalGrossWeight.HasValue ? shipment.totalGrossWeight.Value : default;
                    _shipment.NetWeight = shipment.totalNetWeight.HasValue ? shipment.totalNetWeight.Value : default;
                    shipments.Add(_shipment);
                //}
            }
            return shipments;
        }
    }

    public class Responseresult
    {
        public int id { get; set; }
        public long createdAt { get; set; }
        public long updatedAt { get; set; }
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
        public object formNumberSerial { get; set; }
        public object cancellationNumberSerial { get; set; }
        public object extensionNumberSerial { get; set; }
        public object formNumberAssignedDate { get; set; }
        public object amendmentNumberSerial { get; set; }
        public bool? amendmentInit { get; set; }
        public bool? cancelled { get; set; }
        public bool? isDeleted { get; set; }
        public long? expireAt { get; set; }
        public int? expiryPeriod { get; set; }
        public long dateSubmitted { get; set; }
        public bool activeProcess { get; set; }
        public object currentStageDate { get; set; }
        public object processReset { get; set; }
        public int? currentPVSVersion { get; set; }
        public string consigneeName { get; set; }
        public string consigneeEmail { get; set; }
        public string consigneePhone { get; set; }
        public string consigneeAddressLine1 { get; set; }
        public string consigneeAddressLine2 { get; set; }
        public string consigneeAddressCity { get; set; }
        public string consigneeAddressState { get; set; }
        public Consigneecountry consigneeCountry { get; set; }
        public string byOrderOf { get; set; }
        public object nepcNumber { get; set; }
        public object cacNumber { get; set; }
        public object licenseNumber { get; set; }
        public string rcNumber { get; set; }
        public string accountNumber { get; set; }
        public object accountNumberPreAmend { get; set; }
        public string processingFeeAccountNumber { get; set; }
        public object processingFeeAccountNumberPreAmend { get; set; }
        public string sector { get; set; }
        public int numOfItemsExpected { get; set; }
        public decimal? exchangeRate { get; set; }
        public decimal? exchangeRateApplicantCurrency { get; set; }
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
        public decimal? totalFoBExporter { get; set; }
        public decimal? totalDollarFoBExporter { get; set; }
        public decimal? totalDollarFoB { get; set; }
        public decimal? nessLevyPayable { get; set; }
        public decimal? nessLevyPaymentPercent { get; set; }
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
        public object pvsResponses { get; set; }
        public object[] failedInspections { get; set; }
        public FullPermit[] permits { get; set; }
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
        public TRMSShipment initialShipment { get; set; }
        public object shipmentTmp { get; set; }
        public TRMSShipment[] shipments { get; set; }
        public object lockedBy { get; set; }
        public object[] amendments { get; set; }
        public object[] workflowNotes { get; set; }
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

    public class TRMSShipment
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public object form { get; set; }
        public string shipmentNumber { get; set; }
        public string statusCode { get; set; }
        public long? expectedShipmentDateExporter { get; set; }
        public long? expectedShipmentDate { get; set; }
        public long? expectedShipmentDatePreAmend { get; set; }
        public object vesselNameTmp { get; set; }
        public object vesselNameExporter { get; set; }
        public string vesselName { get; set; }
        public object vesselNamePreAmend { get; set; }
        public decimal? exchangeRate { get; set; }
        public decimal? exchangeRateApplicantCurrency { get; set; }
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
        public bool piaApproved { get; set; }
        public bool ncsApproved { get; set; }
        public string currentDPRActor { get; set; }
        public string currentMEAActor { get; set; }
        public bool dprApproved { get; set; }
        public bool meaApproved { get; set; }
        public bool activeProcess { get; set; }
        public object currentStageDate { get; set; }
        public object processReset { get; set; }
        public Portdestination portDestination { get; set; }
        public object portDestinationPreAmend { get; set; }
        public object portDestinationExporter { get; set; }
        public Item[] items { get; set; }
        public Attachment[] attachments { get; set; }
        public object dprCertificateNumber { get; set; }
        public object dprVarianceReportFile { get; set; }
        public bool pciApproved { get; set; }
        public string pciNumber { get; set; }
        public string inspectionNote { get; set; }
        public long? inspectionDate { get; set; }
        public File pciFile { get; set; }
        public object[] nonCCIIssuance { get; set; }
        public object ciNumber { get; set; }
        public object ciType { get; set; }
        public object ciDate { get; set; }
        public bool ciApproved { get; set; }
        public object ciFile { get; set; }
        public object meaEvRepCode { get; set; }
        public object meaEvRepFile { get; set; }
        public bool nessLevyPaymentApproved { get; set; }
        public object transactionCode { get; set; }
        public object transactionFile { get; set; }
        public decimal? nessLevyPayableExporter { get; set; }
        public decimal? nessLevyPayable { get; set; }
        public decimal? nessLevyPaid { get; set; }
        public long? nessLevyDate { get; set; }
        public bool sgdApproved { get; set; }
        public object sgdNumber { get; set; }
        public object sgdStatus { get; set; }
        public object sgdInspectionAct { get; set; }
        public object sgdDateIssued { get; set; }
        public object sgdDateEntered { get; set; }
        public object sgdFile { get; set; }
        public object certificateOfOrigin { get; set; }
        public object goodsReleasedForShipment { get; set; }
        public bool billOfLadingApproved { get; set; }
        public Shippingline shippingLine { get; set; }
        public object shippingLinePreAmend { get; set; }
        public string billOfLadingNumber { get; set; }
        public long? billOfLadingDate { get; set; }
        public object shipmentDate { get; set; }
        public object billOfLadingFile { get; set; }
        public object amountToRepatriate { get; set; }
        public object amountRepatriated { get; set; }
        public object repatriationDueDate { get; set; }
        public object repatriationDate { get; set; }
        public object[] repatriations { get; set; }
        public bool fullRepatriationReceived { get; set; }
        public object amendmentNumberSerial { get; set; }
        public object preAmendmentRequestStatus { get; set; }
        public object amendmentNumber { get; set; }
        public object amendmentReason { get; set; }
        public bool amendmentInit { get; set; }
        public bool amendmentComplete { get; set; }
        public object amendmentRequestDate { get; set; }
        public object amendmentCompletedDate { get; set; }
        public object[] amendmentAttachments { get; set; }
        public object amendmentHistory { get; set; }
        public object amendments { get; set; }
        public object lockedBy { get; set; }
        public object workflowNotes { get; set; }
        public object cancellationNumberSerial { get; set; }
        public bool cancelled { get; set; }
        public object preCancellationRequestStatus { get; set; }
        public object cancellationNumber { get; set; }
        public object cancellationReason { get; set; }
        public bool cancellationInit { get; set; }
        public bool cancellationComplete { get; set; }
        public object cancellationRequestDate { get; set; }
        public object cancellationCompletedDate { get; set; }
        public object moveToRepatriation { get; set; }
        public bool deleted { get; set; }
    }

    public class Unitofmeasurement
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
    }

    public class Pvsresponse
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public int version { get; set; }
        public int failedPushId { get; set; }
        public string response { get; set; }
        public string errors { get; set; }
        public string errorType { get; set; }
        public string status { get; set; }
        public long? statusDate { get; set; }
        public long? statusDate2 { get; set; }
    }

    public class FullPermit
    {
        public int id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string permitNumber { get; set; }
        public Permit permit { get; set; }
        public File file { get; set; }
        public object validationStatus { get; set; }
        public int formId { get; set; }
        public bool deleted { get; set; }
    }

}
