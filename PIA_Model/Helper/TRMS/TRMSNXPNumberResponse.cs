using PIA_Model.Models;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System;

namespace PIA_Model.Helper.TRMS
{
    public class TRMSNXPNumberResponse
    {
        public int responseCode { get; set; }
        public string responseMessage { get; set; }
        public ResponseResult responseResult { get; set; }

        public RFIDetails ConvertToRFIDetails()
        {
            RFIDetails rfi = new RFIDetails();
            try
            {
                decimal? totalFoBExporterInNaira = null;
                if (responseResult.totalDollarFoBExporter != null && responseResult.exchangeRate != null)
                {
                    totalFoBExporterInNaira = responseResult.totalDollarFoBExporter * responseResult.exchangeRate;
                }
                rfi = new RFIDetails()
                {
                    NxpStatus = responseResult.statusCode ?? null,
                    ModeofTransportation = responseResult.transportationMode.name,
                    InspectionVesselName = responseResult.vesselName,
                    NXPExpiryPeriod = responseResult.expiryPeriod ?? null,
                    NXPCreationDate = responseResult.createdAt ?? null,
                    TotalFOBExporter = totalFoBExporterInNaira,
                    CurrencyCode = responseResult.currency?.name ?? null,
                    ExchangeRate = responseResult.exchangeRate ?? null,
                    //CurrencyCode = responseResult.currency?.code ?? null,
                    //CurrencySellRate = ((decimal?)responseResult.currency?.sellRate.Value)?? null,
                    BillOfLadingDate = responseResult.billOfLadingDate == null ? null : responseResult.billOfLadingDate.ToString(),
                    BillOfLadingNo = responseResult.billOfLadingNumber == null ? null : responseResult.billOfLadingNumber.ToString(),
                    GrossWeight = responseResult.totalGrossWeightExporter ?? null,
                    NetWeight = responseResult.totalNetWeightExporter ?? null,
                    Quantity = responseResult.totalQuantityExporter ?? null,

                    InstitutionCode = responseResult.inspectionPia == null ? null : responseResult.inspectionPia.code ?? null,
                    ExporterName = responseResult.contact.name ?? null,
                    ExporterAddress = responseResult.contact.address == null ? null : responseResult.contact.address.ToString(),
                    ExporterEmailAddress = responseResult.contact.emailAddress == null ? null : responseResult.contact.emailAddress.ToString(),
                    ConsigneeName = responseResult.consigneeName ?? null,
                    ConsigneeAddress = $"{responseResult.consigneeAddressLine1 ?? ""} {responseResult.consigneeAddressLine2 ?? ""} {responseResult.consigneeAddressCity ?? ""} {responseResult.consigneeAddressState ?? ""}",
                    ConsigneeEmailAddress = responseResult.consigneeEmail ?? null,
                    ConsigneePhoneNumber = responseResult.consigneePhone ?? null,

                    Shipments = responseResult.shipments == null ? null : GetAllShipments(),
                    ExportTerminal = responseResult.loadingTerminal == null ? null : responseResult.loadingTerminal.name,
                    VesselName = responseResult.vesselName ?? null,
                    RCNumber = responseResult.contact.rcNumber,
                    FormNumber = responseResult.formNumber,
                    DesignatedBank = responseResult.designatedBank.name,
                    ProcessingBank = responseResult.processingBank.name,
                    NESSLevy = (decimal?)responseResult.nessLevyPayable,
                    FreightCharges = responseResult.totalFreightCharges,
                    RegistryPort = $"{responseResult.portShipment.code ?? ""} - {responseResult.portShipment.name ?? ""}",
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
            if (responseResult.shipments != null)
            {
                foreach (var shipment in responseResult.shipments)
                {
                    Models.Shipment _shipment = new Models.Shipment();
                    List<Cargo> cargos = new List<Cargo>();
                    if (shipment?.items != null)
                    {
                        foreach (var item in shipment?.items)
                        {
                            Cargo cargo = new Cargo()
                            {
                                ShipmentCode = shipment.id,
                                Name = item.hsCode?.name ?? "",
                                HSCode = item.hsCode?.code ?? "",
                                Description = item.hsCode?.description == null ? null : item.hsCode?.description.ToString(),
                                Quantity = item.exporterQuantity,
                                UnitPrice = item.exporterUnitPrice,
                                MeasurementUnit = item.unitOfMeasurement?.name ?? "",
                                Quality = item.quality.ToString(),
                                GrossWeight = item.exporterGrossWeight.HasValue ? item.exporterGrossWeight.Value : 0.00m,
                                NetWeight = item.exporterNetWeight.HasValue ? item.exporterNetWeight.Value : 0.00m
                            };
                            cargos.Add(cargo);
                        }
                    }
                    _shipment.Cargos = cargos;
                    var country = shipment.portDestinationExporter?.country == null ? null : shipment.portDestinationExporter.country.ToString();
                    _shipment.DischargePoint = $"{shipment.portDestinationExporter?.code} - {shipment.portDestinationExporter?.name} - {country}";
                    _shipment.ExpectedShippingDate = new DateTime(1970, 1, 1).AddMilliseconds(value: shipment.expectedShipmentDate.HasValue ? shipment.expectedShipmentDate.Value : default(double));
                    _shipment.ToTalFOB = shipment.totalFoB.HasValue ? shipment.totalFoB.Value : default;
                    _shipment.TotalQuantity = shipment.totalQuantity.HasValue ? shipment.totalQuantity.Value : default(int);
                    _shipment.GrossWeight = shipment.totalGrossWeight.HasValue ? shipment.totalGrossWeight.Value : default;
                    _shipment.NetWeight = shipment.totalNetWeight.HasValue ? shipment.totalNetWeight.Value : default;
                    shipments.Add(_shipment);
                }
            }
            return shipments;
        }
    }

    public class Contact
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public object code { get; set; }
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
        public string address { get; set; }
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public string rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public string taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public string type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
    }

    public class Country
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string code3 { get; set; }
    }

    public class CountryExporter
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public string code3 { get; set; }
    }

    public class PortDestination
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public object country { get; set; }
    }

    public class PortDestinationExporter
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public string code { get; set; }
        public object country { get; set; }
    }

    public class Category
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public string sector { get; set; }
    }

    public class SubCategory
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public Category category { get; set; }
    }

    public class Stakeholder
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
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
        public string address { get; set; }
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
    }

    public class Permit
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public Stakeholder stakeholder { get; set; }
        public bool? deleted { get; set; }
    }

    public class HsCode
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
        public string sector { get; set; }
        public SubCategory subCategory { get; set; }
        public List<Permit> permits { get; set; }
        public bool? banned { get; set; }
    }

    public class UnitOfMeasurement
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
    }

    public class PackagingMode
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
    }

    public class SectoralPurpose
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
    }

    public class Item
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string description { get; set; }
        public decimal? unitPrice { get; set; }
        public decimal? exporterUnitPrice { get; set; }
        public object ncsUnitPrice { get; set; }
        public object meaUnitPrice { get; set; }
        public decimal? quantity { get; set; }
        public decimal exporterQuantity { get; set; }
        public decimal? ncsQuantity { get; set; }
        public decimal? meaQuantity { get; set; }
        public decimal? dprQuantity { get; set; }
        public decimal? netWeight { get; set; }
        public decimal? exporterNetWeight { get; set; }
        public decimal? ncsNetWeight { get; set; }
        public decimal? meaNetWeight { get; set; }
        public decimal? grossWeight { get; set; }
        public decimal? exporterGrossWeight { get; set; }
        public decimal? ncsGrossWeight { get; set; }
        public decimal? meaGrossWeight { get; set; }
        public decimal? foB { get; set; }
        public decimal? foBExporter { get; set; }
        public decimal? dollarFoB { get; set; }
        public decimal? dollarFoBExporter { get; set; }
        public decimal? frightCharge { get; set; }
        public object quality { get; set; }
        public HsCode hsCode { get; set; }
        public UnitOfMeasurement unitOfMeasurement { get; set; }
        public object dprUnitOfMeasurement { get; set; }
        public PackagingMode packagingMode { get; set; }
        public SectoralPurpose sectoralPurpose { get; set; }
        public bool? deleted { get; set; }
        public object unitPricePreAmend { get; set; }
        public object quantityPreAmend { get; set; }
        public decimal? nessLevyPayable { get; set; }
        public decimal? frightChargePreAmend { get; set; }
        public int? originalShipmentItemId { get; set; }

        public object descriptionPreAmend { get; set; }
        public object hsCodePreAmend { get; set; }

        public Dgdtagvalue[] dgdTagValues { get; set; }
    }

    public class Shipment
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public long? expectedShipmentDate { get; set; }
        public long? expectedShipmentDateExporter { get; set; }
        public decimal? totalQuantity { get; set; }
        public decimal? totalNetWeight { get; set; }
        public decimal? totalGrossWeight { get; set; }
        public decimal? totalFreightCharges { get; set; }
        public decimal? totalFoB { get; set; }
        public decimal? totalDollarFoB { get; set; }
        public decimal? totalCF { get; set; }
        public Country country { get; set; }
        public CountryExporter countryExporter { get; set; }
        public PortDestination portDestination { get; set; }
        public PortDestinationExporter portDestinationExporter { get; set; }
        public List<Item> items { get; set; }
        public object dprCertificateNumber { get; set; }
        public object dprCertificateFile { get; set; }
        public bool? deleted { get; set; }
    }

    public class DesignatedBank
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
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
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
    }

    public class ProcessingBank
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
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
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
    }

    public class ProcessingBankBranch
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object emailAddress { get; set; }
        public object phone { get; set; }
        public string bankCode { get; set; }
    }

    public class Ncs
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
        public string address { get; set; }
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
    }

    public class Ted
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
        public string address { get; set; }
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
    }

    public class Dpr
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
        public string address { get; set; }
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
    }

    public class TransportationMode
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
    }

    public class File
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string fileId { get; set; }
        public string fileName { get; set; }
        public string diskFileName { get; set; }
        public string label { get; set; }
        public string mimeType { get; set; }
        public bool? deleted { get; set; }
    }

    public class Attachment
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string entity { get; set; }
        public int? entityId { get; set; }
        public File file { get; set; }
    }

    public class ContactOrganization
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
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
        public string address { get; set; }
        public string sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
    }

    public class Permission
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string name { get; set; }
        public string referenceMethodName { get; set; }
        public string appliesTo { get; set; }
        public string appGroup { get; set; }
        public bool? defaultPublic { get; set; }
    }

    public class Role
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string role { get; set; }
        public string orgCode { get; set; }
        public List<Permission> permissions { get; set; }
    }

    public class User
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public object mobile { get; set; }
        public List<Role> roles { get; set; }
        public bool? active { get; set; }
        public object lastLogin { get; set; }
        public object lastFailedLogin { get; set; }
        public object failedLoginLockDttm { get; set; }
        public object failedLoginUnlockDttm { get; set; }
        public object failedLoginLockDuration { get; set; }
        public string lastLoginIp { get; set; }
        public string lastLoginLocation { get; set; }
        public string userType { get; set; }
        public string workflowGroup { get; set; }
        public bool? deleted { get; set; }
        public bool? locked { get; set; }
    }

    public class FormContact
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public object name { get; set; }
        public object description { get; set; }
        public object code { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        public bool? enabled { get; set; }
        public bool? underEmbargo { get; set; }
        public object licenseExpiryDate { get; set; }
        public object licenseStatus { get; set; }
        public bool? deleted { get; set; }
        public string emailAddress { get; set; }
        public object emailAddress2 { get; set; }
        public object phone { get; set; }
        public object address { get; set; }
        public object sector { get; set; }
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
        public ContactOrganization contactOrganization { get; set; }
        public string workflowGroup { get; set; }
        public User user { get; set; }
        public object lga { get; set; }
    }

    public class WorkflowNote
    {
        public int? id { get; set; }
        public object createdAt { get; set; }
        public object updatedAt { get; set; }
        public object archivedAt { get; set; }
        public int? formId { get; set; }
        public bool? approved { get; set; }
        public int? formTypeId { get; set; }
        public object rejectionReason { get; set; }
        public FormContact formContact { get; set; }
        public object noteTitle { get; set; }
        public string noteDescription { get; set; }
        public bool? deleted { get; set; }
    }

    public class Stakeholder2
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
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
        public string address { get; set; }
        public object sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
    }

    public class File2
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string fileId { get; set; }
        public string fileName { get; set; }
        public string diskFileName { get; set; }
        public object label { get; set; }
        public string mimeType { get; set; }
        public bool? deleted { get; set; }
    }

    public class Pia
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
        public string address { get; set; }
        public string sector { get; set; }
        public object passportNumber { get; set; }
        public object bvn { get; set; }
        public object rcNumber { get; set; }
        public object licenseNumber { get; set; }
        public object nepcRegistrationNumber { get; set; }
        public object taxIdentificationNumber { get; set; }
        public object jobRole { get; set; }
        public object type { get; set; }
        public object organizationType { get; set; }
        public string accountCategory { get; set; }
        public bool? designatedBank { get; set; }
        public object contactOrganization { get; set; }
        public object workflowGroup { get; set; }
        public object user { get; set; }
        public object lga { get; set; }
        public object createdBy { get; set; }
    }

    public class TransportationMode2
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
    }

    public class PortShipment
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object location { get; set; }
        public Pia pia { get; set; }
        public TransportationMode2 transportationMode { get; set; }
    }

    public class Currency
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public long? archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public decimal? sellRate { get; set; }
        public decimal? buyRate { get; set; }
        public object description { get; set; }
        public long? exchangeRateDate { get; set; }
        public decimal? currencyMarket { get; set; }
        public decimal? midRevalRate { get; set; }
        public Country country { get; set; }
        public object exchangeRate { get; set; }
        public object exchangeRateApplicantCurrency { get; set; }
        public object currency { get; set; }
    }

    public class LoadingTerminal
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public object description { get; set; }
    }

    public class ResponseResult
    {
        public int? id { get; set; }
        public long? createdAt { get; set; }
        public long? updatedAt { get; set; }
        public object archivedAt { get; set; }
        public Contact contact { get; set; }
        public string tin { get; set; }
        public int? year { get; set; }
        public List<Shipment> shipments { get; set; }
        public List<object> nonInspectionReasons { get; set; }
        public List<object> nonCCIIssuance { get; set; }
        public List<object> shipmentsTmp { get; set; }
        public DesignatedBank designatedBank { get; set; }
        public ProcessingBank processingBank { get; set; }
        public ProcessingBankBranch processingBankBranch { get; set; }
        public string formNumber { get; set; }
        public string consigneeName { get; set; }
        public string consigneeEmail { get; set; }
        public string consigneePhone { get; set; }
        public string consigneeAddressLine1 { get; set; }
        public string consigneeAddressLine2 { get; set; }
        public string consigneeAddressCity { get; set; }
        public string consigneeAddressState { get; set; }
        public Pia inspectionPia { get; set; }
        public string inspectionNote { get; set; }
        public long? inspectionDate { get; set; }
        public Ncs ncs { get; set; }
        public Ted ted { get; set; }
        public object monitoringMea { get; set; }
        public object meaEvRepCode { get; set; }
        public object meaEvRepFile { get; set; }
        public Dpr dpr { get; set; }
        public object dprVarianceReportFile { get; set; }
        public object shippingLine { get; set; }
        public object billOfLadingNumber { get; set; }
        public object billOfLadingDate { get; set; }
        public object shipmentDate { get; set; }
        public object billOfLadingFile { get; set; }
        public bool? billOfLadingApproved { get; set; }
        public List<object> repatriations { get; set; }
        public bool? fullRepatriationReceived { get; set; }
        public object sgdNumber { get; set; }
        public object sgdStatus { get; set; }
        public object sgdInspectionAct { get; set; }
        public object sgdDate { get; set; }
        public object sgdFile { get; set; }
        public object certificateOfOrigin { get; set; }
        public object goodsReleasedForShipment { get; set; }
        public bool? sgdApproved { get; set; }
        public TransportationMode transportationMode { get; set; }
        public List<Attachment> attachments { get; set; }
        public List<WorkflowNote> workflowNotes { get; set; }
        public List<PermitWithAttachment> permits { get; set; }
        public List<object> cancellationAttachments { get; set; }
        public PortShipment portShipment { get; set; }
        public LoadingTerminal loadingTerminal { get; set; }
        public Currency currency { get; set; }
        public string byOrderOf { get; set; }
        public object nepcNumber { get; set; }
        public string cacNumber { get; set; }
        public object licenseNumber { get; set; }
        public string rcNumber { get; set; }
        public string paymentMethod { get; set; }
        public string accountNumber { get; set; }
        public string processingFeeAccountNumber { get; set; }
        public object manifestReference { get; set; }
        public string sector { get; set; }
        public string formType { get; set; }
        public string vesselName { get; set; }
        public object vesselNameTmp { get; set; }
        public string vesselNameExporter { get; set; }
        public string applicationNumber { get; set; }
        public int? lastApplicationNumber { get; set; }
        public int? formNumberSerial { get; set; }
        public object cancellationNumberSerial { get; set; }
        public object amendmentNumberSerial { get; set; }
        public object extensionNumberSerial { get; set; }
        public int? regulatoryPermitNumber { get; set; }
        public object monitorValue { get; set; }
        public object inspectorValue { get; set; }
        public object customsValue { get; set; }
        public int? numOfItemsExpected { get; set; }
        public object currentDPRActor { get; set; }
        public object currentMEAActor { get; set; }
        public bool? piaApproved { get; set; }
        public bool? ncsApproved { get; set; }
        public bool? dprApproved { get; set; }
        public bool? meaApproved { get; set; }
        public decimal? totalNetWeight { get; set; }
        public decimal? totalNetWeightExporter { get; set; }
        public object ncsTotalNetWeight { get; set; }
        public object meaTotalNetWeight { get; set; }
        public decimal? totalGrossWeight { get; set; }
        public decimal? totalGrossWeightExporter { get; set; }
        public decimal? ncsTotalGrossWeight { get; set; }
        public decimal? meaTotalGrossWeight { get; set; }
        public decimal? totalQuantity { get; set; }
        public decimal? totalQuantityExporter { get; set; }
        public object ncsTotalQuantity { get; set; }
        public object meaTotalQuantity { get; set; }
        public object dprTotalQuantity { get; set; }
        public decimal? totalCF { get; set; }
        public decimal? totalFreightCharges { get; set; }
        public decimal? exchangeRate { get; set; }
        public double? exchangeRateApplicantCurrency { get; set; }
        public object amountToRepatriate { get; set; }
        public object amountRepatriated { get; set; }
        public decimal? totalFoB { get; set; }
        public decimal? totalFoBExporter { get; set; }
        public decimal? totalDollarFoB { get; set; }
        public decimal? totalDollarFoBExporter { get; set; }
        public object repatriationDueDate { get; set; }
        public object repatriationDate { get; set; }
        public object manifestDate { get; set; }
        public object validityPeriod { get; set; }
        public object dateRejected { get; set; }
        public object dateNessLevyExpected { get; set; }
        public long? currentStageDate { get; set; }
        public string transactionCode { get; set; }
        public object transactionFile { get; set; }
        public double? nessLevyPayableExporter { get; set; }
        public double? nessLevyPayable { get; set; }
        public double? nessLevyPaid { get; set; }
        public long? nessLevyDate { get; set; }
        public bool? nessLevyPaymentApproved { get; set; }
        public object ciNumber { get; set; }
        public object ciType { get; set; }
        public object ciDate { get; set; }
        public bool? ciApproved { get; set; }
        public object ciFile { get; set; }
        public object pciNumber { get; set; }
        public bool? pciApproved { get; set; }
        public object pciFile { get; set; }
        public bool? cancelled { get; set; }
        public decimal? expiryPeriod { get; set; }
        public double? expireAt { get; set; }
        public string statusCode { get; set; }
        public string status { get; set; }
        public int? locationTracker { get; set; }
        public object dateSubmitted { get; set; }
        public object preExtension1RequestStatus { get; set; }
        public object extension1Number { get; set; }
        public object extension1Reason { get; set; }
        public bool? extension1Init { get; set; }
        public bool? extension1Complete { get; set; }
        public object extension1RequestDate { get; set; }
        public object extension1CompletedDate { get; set; }
        public object dueExtension1 { get; set; }
        public object preExtension2RequestStatus { get; set; }
        public object extension2Number { get; set; }
        public object extension2Reason { get; set; }
        public bool? extension2Init { get; set; }
        public bool? extension2Complete { get; set; }
        public object extension2RequestDate { get; set; }
        public object extension2CompletedDate { get; set; }
        public object dueExtension2 { get; set; }
        public object preCancellationRequestStatus { get; set; }
        public object cancellationNumber { get; set; }
        public object cancellationReason { get; set; }
        public bool? cancellationInit { get; set; }
        public bool? cancellationComplete { get; set; }
        public object cancellationRequestDate { get; set; }
        public object cancellationCompletedDate { get; set; }
        public object preAmendmentRequestStatus { get; set; }
        public object amendmentNumber { get; set; }
        public object amendmentReason { get; set; }
        public bool? amendmentInit { get; set; }
        public bool? amendmentComplete { get; set; }
        public object amendmentRequestDate { get; set; }
        public object amendmentCompletedDate { get; set; }
        public bool? activeProcess { get; set; }
        public bool? deleted { get; set; }
        public bool? oilExport { get; set; }
    }
}
