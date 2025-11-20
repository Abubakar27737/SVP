using Microsoft.AspNetCore.Http;
using PIA_Model.Models;
using PIA_Model.Repos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PIA_Model.Helper.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;

namespace PIA_Model.Services
{
    public class InspectionAttachmentService : IInspectionAttachmentService
    {
        private IInspectionAttachmentRepo _inspectionAttachmentRepo;
        private IInspectionAttachmentTypeRepo _iatRepo;
        private IRFIDetailsRepo _rfiRepo;
        private IWorkflowCommunicationRepo _wfCommRepo;
        private UserManager<PIAUser> _userManager;
        private readonly string _targetFilePath;
        private readonly string _systemUserUsername;

        public InspectionAttachmentService(IInspectionAttachmentRepo inspectionAttachmentRepo, IInspectionAttachmentTypeRepo iatRepo,
            IWorkflowCommunicationRepo wfCommRepo, IRFIDetailsRepo rfiRepo, IConfiguration config, UserManager<PIAUser> userManager)
        {
            _inspectionAttachmentRepo = inspectionAttachmentRepo;
            _iatRepo = iatRepo;
            _rfiRepo = rfiRepo;
            _wfCommRepo = wfCommRepo;
            _targetFilePath = config.GetValue<string>("StoredFilesPath");
            _systemUserUsername = config.GetValue<string>("SYSTEM_USERNAME");
            _userManager = userManager;
        }

        public bool DoesItemExist(int id) => _inspectionAttachmentRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _inspectionAttachmentRepo.GetAll().Any(item => item.Id.ToString() == id);

        public bool DoesItemExist(string name, int rfiDetailsId) => _inspectionAttachmentRepo.GetAll().Any(item => item.Name.ToString() == name && item.rfiDetailsId == rfiDetailsId);

        public IQueryable<InspectionAttachment> GetAll()
        {
            return _inspectionAttachmentRepo.GetAll();
        }

        public async Task DeleteAttachmentAsync(int id, string systemUserId, string assignedUserId)
        {
            var attachment = await _inspectionAttachmentRepo.Find(id);
            attachment.IsActive = false;
            await _inspectionAttachmentRepo.Update(attachment);
            await _wfCommRepo.Insert(new WorkflowCommunication
            {
                RFIDetailsId = attachment.rfiDetailsId,
                FromUserId = systemUserId,
                ToUserId = assignedUserId,
                Message = $"This INSPECTION OFFICER just deleted an attachment named {attachment.Name} from his inspection report!",
                CreatedBy = assignedUserId,
                CreatedDate = DateTime.Now
            });
        }

        public async Task<string> AddFileAttachmentAsync(InspectionAttachment attachment, IFormFile file, int? chunk, string systemUserId, string userId, string[] permittedExtensions)
        { 
            var errors ="";
            bool isFileReplaced = false;
            var rfiFolder = "NXP - " + (await _rfiRepo.GetAll().FirstOrDefaultAsync(x => x.Id == attachment.rfiDetailsId)).NxpNumber;
            var newFolderPath = Path.Combine(Directory.GetCurrentDirectory(), _targetFilePath, rfiFolder);
            var newFilePath = Path.Combine(Directory.GetCurrentDirectory(), _targetFilePath, rfiFolder, attachment.Name);
            Console.WriteLine($"================================================================================================");
            Console.WriteLine($"====================={newFolderPath}================================{newFilePath}===========================================");
            Console.WriteLine($"================================================================================================");
            if (!Directory.Exists(newFolderPath))
                Directory.CreateDirectory(newFolderPath);
            try
            {
                if (chunk == 0 && File.Exists(newFilePath))
                { 
                    File.Delete(newFilePath);
                    var existingAttachment = await GetAll().FirstOrDefaultAsync(x => x.Name == attachment.Name && x.rfiDetailsId == attachment.rfiDetailsId);
                    if(existingAttachment != null) 
                    { 
                        await _inspectionAttachmentRepo.Delete(existingAttachment.Id);
                        isFileReplaced = true;
                    }
                }
                using (var fs = new FileStream(newFilePath, chunk == 0 ? FileMode.Create : FileMode.Append))
                {
                    var isTypePermitted = FileHelpers.IsValidFileExtensionAndSignature(file.FileName, file.OpenReadStream(), permittedExtensions);
                    if(!isTypePermitted)
                        errors += "This type of file is not permitted. ";
                    else if(file.OpenReadStream().Length == 0)
                        errors += "This is an empty file. ";
                    else{
                        await file.CopyToAsync(fs);
                    }
                }
                //var s = attachment.Name.Substring(0, attachment.Name.LastIndexOf('.'));
                //attachment.InspectionAttachmentTypeId = _iatRepo.GetAll().FirstOrDefault(x => x.Name == attachment.Name.Substring(0, attachment.Name.LastIndexOf('.'))).Id;
                if (!DoesItemExist(attachment.Name, attachment.rfiDetailsId))
                {
                    attachment.CreatedDate = DateTime.Now;
                    attachment.CreatedBy = userId;
                    attachment.IsActive = true;
                    var attahedFile = await _inspectionAttachmentRepo.Insert(attachment);
                    await _wfCommRepo.Insert(new WorkflowCommunication
                    {
                        RFIDetailsId = attahedFile.rfiDetailsId,
                        FromUserId = systemUserId,
                        ToUserId = userId,
                        Message = isFileReplaced? $"This INSPECTION OFFICER just replaced an attachment named {attachment.Name} in his inspection report!" :
                        $"This INSPECTION OFFICER just added an attachment named {attachment.Name} to his inspection report!",
                        CreatedBy = userId,
                        CreatedDate = DateTime.Now
                    });
                    return errors;
                }
                //attachment.ModifiedDate = DateTime.Now;
                //attachment.ModifiedBy = userId;
                //await _inspectionAttachmentRepo.Update(attachment);
                return errors;
            }
            catch (Exception ex)
            {
                errors += ex.Message;
                return errors;
            }
        }
        
        public async Task AddFileAttachmentAsync(InspectionAttachment attachment, string userId, string subject, string message)
        {
            var systemUser = await _userManager.FindByNameAsync(_systemUserUsername);
            attachment.CreatedDate = DateTime.Now;
            attachment.CreatedBy = userId;
            var attahedFile = await _inspectionAttachmentRepo.Insert(attachment);
            await _wfCommRepo.Insert(new WorkflowCommunication
            {
                RFIDetailsId = attahedFile.rfiDetailsId,
                FromUserId = systemUser.Id,
                ToUserId = userId,
                Subject = subject,
                Message = message,
                CreatedBy = userId,
                CreatedDate = DateTime.Now
            });
        }

        public IQueryable<InspectionAttachment> GetAllAttachmentsForSpecifiedRFI(int rfiDetailsId)
        {
            return _inspectionAttachmentRepo.GetAll().Where(x => x.rfiDetailsId == rfiDetailsId && x.IsActive);
        }

        public IQueryable<InspectionAttachment> GetAllAttachmentsForSpecifiedShipment(int shipmentId)
        {
            return _inspectionAttachmentRepo.GetAll().Include(x => x.Shipment).Where(x => x.ShipmentId == shipmentId && x.IsActive && x.Shipment.IsActive);
        }
    }
}
