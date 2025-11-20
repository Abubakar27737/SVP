using Microsoft.EntityFrameworkCore;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public class ShipmentService : IShipmentService
    {
        private IShipmentRepo _shipmentRepo;
        private ICargoRepo _cargoRepo;
        private IRFIDetailsRepo _rfiRepo;
        private ITerminalRepo _terminalRepo;
        private ICountryRepo _countryRepo;
        private IRepo<Container> _containerRepo;

        public ShipmentService(IShipmentRepo shipmentRepo, IRFIDetailsRepo rfiRepo, ITerminalRepo terminalRepo, ICountryRepo countryRepo, ICargoRepo cargoRepo, IRepo<Container> containerRepo)
        {
            _shipmentRepo = shipmentRepo;
            _rfiRepo = rfiRepo;
            _terminalRepo = terminalRepo;
            _cargoRepo = cargoRepo;
            _countryRepo = countryRepo;
            _containerRepo = containerRepo;
        }

        public bool DoesItemExist(int id) => _shipmentRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _shipmentRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<Country> FetchAllCountries() => _countryRepo.GetAll().Where(x => x.IsActive);
        public bool DoesNXPHaveAnyShipmentStillInWorkflow(int rfiID) => _shipmentRepo.GetAll().Any(x => x.RFIDetailsId == rfiID && x.IsActive && !x.HasCertificateBeenGenerated && x.IsInspectionReport);

        public IQueryable<Shipment> GetAll()
        {
            return _shipmentRepo.GetAll().Include(x => x.Cargos);
        }

        public async Task<bool> SaveInvoiceDetailsForShipment(int shipmentID, string invoiceRef, DateTime invoiceDate)
        {
            var shipmentToBeEdited = await _shipmentRepo.Find(shipmentID);
            shipmentToBeEdited.InvoiceDate = invoiceDate;
            shipmentToBeEdited.InvoiceNumber = invoiceRef;
            await _shipmentRepo.Update(shipmentToBeEdited);
            return true;
        }

        public async Task<(decimal fob, decimal nessLevy)> EditCargoUnitPrice(int cargoID, decimal unitPrice, bool isOilBasedPIA)
        {
            var cargoToBeEdited = await _cargoRepo.Find(cargoID);
            cargoToBeEdited.UnitPrice = unitPrice;
            await _cargoRepo.Update(cargoToBeEdited);
            var shipment = await _shipmentRepo.GetAll().Include(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == cargoToBeEdited.ShipmentId.Value);
            shipment.ToTalFOB = shipment.Cargos.Sum(x => x.UnitPrice.Value * x.Quantity.Value);
            shipment.NESSLevy = isOilBasedPIA ? (shipment.ToTalFOB * 0.0012m) : (shipment.ToTalFOB * 0.005m);
            await _shipmentRepo.Update(shipment);
            return (shipment.ToTalFOB, shipment.NESSLevy);
        }

        public async Task<Shipment> FetchShipmentById(int id) => await _shipmentRepo.GetAll().Include(x => x.Cargos).ThenInclude(x => x.DischargeTerminal)
                                                                                            .Include(x => x.Cargos).ThenInclude(x => x.ExportTerminal)
                                                                                            .Include(x => x.Containers).ThenInclude(x => x.ContainerType)
                                                                                            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

        public async Task SimpleShipmentUpdateAsync(Shipment shipment)
        {
            await _shipmentRepo.Update(shipment);
        }

        public async Task<Shipment> UpdateShipmentAsync(Shipment shipment, string userId)
        {
            await UpdateFOBAsync(shipment.RFIDetailsId);
            shipment.HasCertificateBeenGenerated = false;
            shipment.IsActive = true;
            var existingShipment = await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.IsInspectionReport && x.RFIDetailsId == shipment.RFIDetailsId && !x.HasLeftInspection);
            if (existingShipment != null)
            {
                existingShipment.ModifiedDate = DateTime.Now;
                existingShipment.ModifiedBy = userId;
                existingShipment.DischargePoint = shipment.DischargePoint;
                existingShipment.ExpectedShippingDate = shipment.ExpectedShippingDate;
                existingShipment.Country = shipment.Country;
                existingShipment.TotalQuantity = shipment.TotalQuantity;
                existingShipment.ModeOfPackaging = shipment.ModeOfPackaging;
                existingShipment.GrossWeight = shipment.GrossWeight;
                existingShipment.LoadingRefNo = shipment.LoadingRefNo;
                existingShipment.VesselName = shipment.VesselName;
                existingShipment.VesselIMONo = shipment.VesselIMONo;
                existingShipment.NetWeight = shipment.NetWeight;
                existingShipment.DestinationPort = shipment.DestinationPort;
                existingShipment.QualityAPI = shipment.QualityAPI;
                existingShipment.QualityBSW = shipment.QualityBSW;
                existingShipment.QualitySG = shipment.QualitySG;
                var cargos = _cargoRepo.GetAll().Where(x => x.ShipmentId == existingShipment.Id);
                var containers = _containerRepo.GetAll().Where(x => x.ShipmentID == existingShipment.Id);
                if (cargos != null)
                {
                    foreach (var item in cargos)
                    {
                        item.IsActive = false;
                        await _cargoRepo.Update(item);
                    }
                }
                foreach (var item in shipment.Cargos)
                {
                    item.ShipmentId = existingShipment.Id;
                    await _cargoRepo.Insert(item);
                }
                if (containers != null)
                {
                    foreach (var item in containers)
                    {
                        item.IsActive = false;
                        await _containerRepo.Update(item);
                    }
                }
                if(shipment.Containers != null) 
                { 
                    foreach(var item in shipment.Containers)
                    {
                        item.ShipmentID = existingShipment.Id;
                        await _containerRepo.Insert(item);
                    }
                }
                await _shipmentRepo.Update(existingShipment);
            }
            //else
            //{
            //    shipment.CreatedDate = DateTime.Now;
            //    shipment.CreatedBy = userId;
            //    await _shipmentRepo.Insert(shipment);
            //}
            return existingShipment;
        }

        public async Task<Shipment> AddShipmentAsync(Shipment shipment, /*string userId,*/ List<Cargo> cargos)
        {
            try
            {
                shipment.HasCertificateBeenGenerated = false;
                shipment.IsActive = true;

                shipment.ModifiedDate = DateTime.Now;
                //shipment.ModifiedBy = userId;
                //var cargoIds = shipment.Cargos.Select(x => x.Id);
                //if (cargoIds != null)
                //{
                    foreach (var item in shipment.Cargos)
                    {
                        item.IsActive= false;
                        await _cargoRepo.Update(item);
                    }
                //}
                foreach (var item in cargos)
                {
                    item.ShipmentId = shipment.Id;
                    await _cargoRepo.Insert(item);
                }
                await _shipmentRepo.Update(shipment);

                return shipment;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Shipment> EditShipmentAsync(Shipment shipment, string userId)
        {
            await UpdateFOBAsync(shipment.RFIDetailsId);
            shipment.HasCertificateBeenGenerated = false;
            shipment.CreatedDate = DateTime.Now;
            shipment.CreatedBy = userId;

            return shipment;
        }

        public async Task DeleteContainerAsync(int id, string assignedUserId)
        {
            var container = await _containerRepo.Find(id);
            container.IsActive = false;
            container.ModifiedDate = DateTime.Now;
            container.ModifiedBy = assignedUserId;
            await _containerRepo.Update(container);
        }

        public async Task<List<Shipment>> AddInspectionReportShipmentsAsync(List<Shipment> shipments)
        {
            var newShipments = shipments.Select(x => x.ShallowCopy()).ToList();
            newShipments.ForEach(x => { x.IsInspectionReport = true; x.Id = default(int); x.Cargos.ToList().ForEach(a => { a.IsInspectionReport = true; a.Id = default(int); }); });
            await UpdateFOBAsync(shipments[0].RFIDetailsId);
            return (await _shipmentRepo.InsertBulk(newShipments)).ToList();
        }

        public async Task DeleteShipmentAsync(int shipmentId)
        {
            var shipment = await _shipmentRepo.Find(shipmentId);
            var rfiID = shipment.RFIDetailsId;
            shipment.IsActive = false;
            await _shipmentRepo.Update(shipment);
            //await _shipmentRepo.Delete(shipmentId);
            //await UpdateFOBAsync(rfiID);
        }

        private async Task UpdateFOBAsync(int? rfiId)
        {
            if (rfiId == null) throw new ArgumentNullException(nameof(rfiId), "Please confirm that you are not passing null to method ==> UpdateFOBAsync(int? rfiId)");
            var rfi = await _rfiRepo.GetAll().Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == rfiId);
            rfi.TotalFOBExporter = 0;
            if (rfi.Shipments != null)
            {
                foreach (var item in rfi.Shipments)
                {
                    item.ToTalFOB = (item.Cargos != null)? item.Cargos.Sum(x => x.Quantity.Value * x.UnitPrice.Value) : 0;
                    await _shipmentRepo.Update(item);
                    rfi.TotalFOBExporter += item.Cargos.Select(x => x.Quantity * x.UnitPrice).Sum();
                }
                await _rfiRepo.Update(rfi);
            }
        }
    }
}
