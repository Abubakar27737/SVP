using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using PIA_Model.Helper;
using PIA_Model.Helper.Data;
using PIA_Model.Helper.Data.Requests;
using PIA_Model.Helper.Data.Responses;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services.EmailService;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PIA_Model.Services
{
    public class FxRequestService : IFxRequestService
    {
        private IRepo<FxRequest> _fxRequestRepo;
        private IRepo<Institution> _instRepo;
        private IRepo<FxAttachment> _fxAttachmentRepo;
        private IRepo<ApplicationVariable> _appVarRepo;
        private IRepo<FxWorkflowCommunication> _fxWfCommRepo;
        private IRepo<FxCurrency> _fxCurrencyRepo;
        private IRepo<FxCurrencyHistory> _fxCurrencyHistoryRepo;
        private IRepo<FxAttachmentType> _fxAttachmentTypeRepo;
        private readonly UserManager<PIAUser> _userManager;

        private readonly SendGridEmailService _emailSender;

        public FxRequestService(IRepo<FxRequest> fxRequestRepo, IRepo<Institution> instRepo, IRepo<FxAttachment> fxAttachmentRepo,
            IRepo<FxWorkflowCommunication> fxWfCommRepo, IRepo<FxAttachmentType> fxAttachmentTypeRepo, IRepo<ApplicationVariable> appVarRepo
            , UserManager<PIAUser> userManager, SendGridEmailService emailSender, IRepo<FxCurrency> fxCurrencyRepo, IRepo<FxCurrencyHistory> fxCurrencyHistoryRepo)
        {
            _fxRequestRepo = fxRequestRepo;
            _instRepo = instRepo;
            _fxAttachmentRepo = fxAttachmentRepo;
            _fxWfCommRepo = fxWfCommRepo;
            _fxAttachmentTypeRepo = fxAttachmentTypeRepo;
            _appVarRepo = appVarRepo;
            _userManager = userManager;
            _emailSender = emailSender;
            _fxCurrencyRepo = fxCurrencyRepo;
            _fxCurrencyHistoryRepo = fxCurrencyHistoryRepo;
        }

        public bool DoesItemExist(int id) => _fxRequestRepo.GetAll().Any(item => item.Id == id);

        public bool DoesItemExist(string id) => _fxRequestRepo.GetAll().Any(item => item.Id.ToString() == id);

        public IQueryable<FxRequest> GetAll(PIAUser piaUser)
        {
            return piaUser.IsInternalUser ? _fxRequestRepo.GetAll().Where(x => x.IsActive)
                : _fxRequestRepo.GetAll().Where(x => x.IsActive && x.InstitutionCode == piaUser.InstitutionCode);
        }

        public IQueryable<FxCurrency> GetAllCurrencies()
        {
            return _fxCurrencyRepo.GetAll().Where(x => x.IsActive);
        }

        public async Task<FxRequest> UpdateFxRequestAsync(FxRequest fxRequest, PIAUser user)
        {
            var updatedFxRequest = await GetAll(user).Include(x => x.FxAttachments).FirstOrDefaultAsync(x => x.Id == fxRequest.Id);
            if (updatedFxRequest == null) throw new KeyNotFoundException("Could not find record with specified id matching the user institution");
            if (updatedFxRequest.IsFormInputDetailsApproved != true)
            {
                //updatedFxRequest.TIN = fxRequest.TIN;
                //updatedFxRequest.NameOfRequestor = fxRequest.NameOfRequestor;
                updatedFxRequest.FormMNumber = fxRequest.FormMNumber;
                updatedFxRequest.ReasonForRequest = fxRequest.ReasonForRequest;
                updatedFxRequest.AccountNumber = fxRequest.AccountNumber;
                updatedFxRequest.Stage = nameof(WorkflowStages.TED_APPROVER);

                updatedFxRequest.ModifiedBy = user.Id;
                updatedFxRequest.ModifiedDate = DateTime.Now;
                await _fxRequestRepo.Update(updatedFxRequest);
            }
            return updatedFxRequest;
        }

        public async Task AppraiseFxRequestFormAsync(int fxRequestId, bool isApproved, string msg2Approver, string approverUserId, PIAUser user)
        {
            var updatedFxRequest = await _fxRequestRepo.GetAll().FirstOrDefaultAsync(x => x.Id == fxRequestId && x.IsActive);
            if (updatedFxRequest == null) throw new KeyNotFoundException("Could not find record with specified id matching the user institution");
            updatedFxRequest.IsFormInputDetailsApproved = isApproved;
            updatedFxRequest.AssignedUserId = approverUserId;
            updatedFxRequest.AssignedByUserId = user.Id;
            updatedFxRequest.ModifiedBy = user.Id;
            updatedFxRequest.ModifiedDate = DateTime.Now;
            updatedFxRequest.Stage = nameof(WorkflowStages.TED_APPROVER);

            await _fxRequestRepo.Update(updatedFxRequest);

            await _fxWfCommRepo.Insert(new FxWorkflowCommunication
            {
                FxRequestId = fxRequestId,
                FromUserId = user.Id,
                ToUserId = approverUserId,
                Subject = isApproved? "Appraisal - Recommended for Approval" : "Appraisal - Recommended for Rejection",
                Message = msg2Approver,
                CreatedBy = user.Id,
                CreatedDate = DateTime.Now
            });
        }

        public async Task AppraiseAttachmentAndAddCommunicationAsync(FxAttachment fxAttachment, PIAUser user)
        {
            var updatedAttachment = await _fxAttachmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == fxAttachment.Id && x.FxRequestId == fxAttachment.FxRequestId);
            if (updatedAttachment == null) throw new KeyNotFoundException("Could not find record with specified id matching the user institution");
            updatedAttachment.IsApproved = fxAttachment.IsApproved;
            updatedAttachment.Reason = fxAttachment.Reason;
            updatedAttachment.ModifiedBy = user.Id;
            updatedAttachment.ModifiedDate = DateTime.Now;
            await _fxAttachmentRepo.Update(updatedAttachment);
            if (fxAttachment.IsApproved != true)
            { 
                await _fxWfCommRepo.Insert(new FxWorkflowCommunication
                {
                    FxRequestId = fxAttachment.FxRequestId,
                    FromUserId = user.Id,
                    Message = $"Rejection reason for {fxAttachment.FxAttachmentTypeName}:<br/> {fxAttachment.Reason}",
                    CreatedBy = user.Id,
                    CreatedDate = DateTime.Now
                });
            }
        }

        public async Task AppraiseAttachmentAsync(int attachmentid, bool isApproved, PIAUser user)
        {
            var updatedAttachment = await _fxAttachmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == attachmentid);
            if (updatedAttachment == null) throw new KeyNotFoundException("Could not find record with specified id matching the user institution");
            updatedAttachment.IsApproved = isApproved;
            updatedAttachment.ModifiedBy = user.Id;
            updatedAttachment.ModifiedDate = DateTime.Now;
            await _fxAttachmentRepo.Update(updatedAttachment);
        }

        public async Task DeactivateFxRequestAsync(int fxRequestId, string userID)
        {
            var updatedFxRequest = await _fxRequestRepo.Find(fxRequestId);
            if (updatedFxRequest == null) return;
            updatedFxRequest.ModifiedBy = userID;
            updatedFxRequest.ModifiedDate = DateTime.Now;
            updatedFxRequest.IsActive = false;
            await _fxRequestRepo.Update(updatedFxRequest);
        }

        public async Task<decimal> GetRemainingApprovalBalanceAsync(PIAUser user)
        {
            if (user.IsInternalUser) { 
            var totalFxAmountObj = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "TOTAL_FX_APPROVAL_AMOUNT");
            var totalFxAmount = Convert.ToDecimal(totalFxAmountObj.Value);
                var totalRequestedAmountApprovedForFI = await _fxRequestRepo.GetAll()
                        .Where(x => x.ApprovalStatus == nameof(WorkflowStatus.APPROVED)).SumAsync(x => x.DollarEquivalentAmount);
                return totalFxAmount - totalRequestedAmountApprovedForFI;
            }
            else
            {
                var bankLimit = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "BANK_LIMIT").Value;
                decimal _bankLimit = Convert.ToDecimal(bankLimit);
                (DateTime startDateOfCurrentQuarter, DateTime endDateOfCurrentQuarter) = GetDateRangeForCurrentQuarter();
                var totalRequestedAmountForFIInCurrentQuarter = await _fxRequestRepo.GetAll()
                    .Where(x => x.ApprovalStatus != nameof(WorkflowStatus.REJECTED) && x.InstitutionCode == user.InstitutionCode
                        && x.CreatedDate >= startDateOfCurrentQuarter && x.CreatedDate <= endDateOfCurrentQuarter)
                    .SumAsync(x => x.DollarEquivalentAmount);
                return _bankLimit - totalRequestedAmountForFIInCurrentQuarter;

            }
        }

        public async Task<FxRequest> CreateFxRequestAsync(FxRequest fxRequest, PIAUser user)
        {
            var fxReq = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "FX_REQUEST_NUMBER");
            var fxReqNo = fxReq.Value;
            var smeLimit = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "SME_LIMIT").Value;
            var bankLimit = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "BANK_LIMIT").Value;
            var currency = await _fxCurrencyRepo.GetAll().FirstOrDefaultAsync(x => x.Id == fxRequest.CurrencyId);

            int _fxReqNo = Convert.ToInt32(fxReqNo) + 1;
            decimal _smeLimit = Convert.ToDecimal(smeLimit);
            decimal _bankLimit = Convert.ToDecimal(bankLimit);

            fxRequest.CreatedBy = user.Id;
            fxRequest.CreatedDate = DateTime.Now;
            fxRequest.IsActive = true;
            fxRequest.ApprovalStatus = nameof(WorkflowStatus.PENDING);
            fxRequest.Stage = nameof(WorkflowStages.TED_APPROVER);
            fxRequest.InstitutionCode = user.InstitutionCode;
            fxRequest.FxPerDollarRateAtRequestCreation = currency.PerDollarRate;
            fxRequest.FxRequestNumber = $"{fxRequest.FormMNumber}-{_fxReqNo:000000}";
            fxRequest.DollarEquivalentAmount = fxRequest.Amount / currency.PerDollarRate;

            string parentTIN = fxRequest.TIN.Split('-')[0];
            (DateTime startDateOfCurrentQuarter, DateTime endDateOfCurrentQuarter) = GetDateRangeForCurrentQuarter();

            var totalRequestedAmountForTINInCurrentQuarter = await _fxRequestRepo.GetAll()
                .Where(x => x.TIN.StartsWith(parentTIN) && x.ApprovalStatus != nameof(WorkflowStatus.REJECTED)
                    && x.CreatedDate >= startDateOfCurrentQuarter && x.CreatedDate <= endDateOfCurrentQuarter)
                .SumAsync(x => x.DollarEquivalentAmount);
            var totalRequestedAmountForFIInCurrentQuarter = await _fxRequestRepo.GetAll()
                .Where(x => x.ApprovalStatus != nameof(WorkflowStatus.REJECTED) && x.InstitutionCode == user.InstitutionCode
                    && x.CreatedDate >= startDateOfCurrentQuarter && x.CreatedDate <= endDateOfCurrentQuarter)
                .SumAsync(x => x.DollarEquivalentAmount);
            if (totalRequestedAmountForTINInCurrentQuarter + fxRequest.DollarEquivalentAmount > _smeLimit) throw new ApplicationException("This customer has gone over its request limit for the quarter");
            if (totalRequestedAmountForFIInCurrentQuarter + fxRequest.DollarEquivalentAmount > _bankLimit) throw new ApplicationException("This request will overshoot your FX request limit for this quarter");

                fxReq.Value = _fxReqNo.ToString();
            await _appVarRepo.Update(fxReq);

            return await _fxRequestRepo.Insert(fxRequest);
        }

        public async Task<FxAttachment> CreateFxAttachmentWithoutFileAsync(FxAttachment fxAttachment, string userID)
        {
            fxAttachment.CreatedBy = userID;
            fxAttachment.CreatedDate = DateTime.Now;
            return await _fxAttachmentRepo.Insert(fxAttachment);
        }

        public async Task UpdateFxAttachmentWithoutFileAsync(string fxAttachmentTypeName, int fxRequestId, string userID)
        {
            var fxAttachment = await _fxAttachmentRepo.GetAll().FirstOrDefaultAsync(x => x.FxRequestId == fxRequestId && x.FxAttachmentTypeName == fxAttachmentTypeName);
            fxAttachment.ModifiedBy = userID;
            fxAttachment.ModifiedDate = DateTime.Now;
            fxAttachment.FileLocation = null;
            fxAttachment.TrustedFileNameForFileStorage = null;
            await _fxAttachmentRepo.Update(fxAttachment);
        }

        public async Task<FxRequest> GetById(PIAUser piaUser, int fxRequestId)
        {
            var fxRequest = await _fxRequestRepo.GetAll()
                .FirstOrDefaultAsync(x => x.Id == fxRequestId && x.IsActive);
            return fxRequest.InstitutionCode == piaUser.InstitutionCode || piaUser.IsInternalUser ? fxRequest : null;
        }

        public async Task<List<IGrouping<int, FxRequest>>> GroupFxRequestsByStatusAndMonthAsync(string fxStatus, PIAUser user)
        {
            var allowableYears = new List<int> { DateTime.Now.Year - 1, DateTime.Now.Year };
            return fxStatus == nameof(WorkflowStatus.APPROVED) ? await GetAll(user).Where(x => x.ApprovalStatus == fxStatus && allowableYears.Contains(x.ApprovedDate.Value.Year))?.GroupBy(x => x.ApprovedDate.Value.Month)?.ToListAsync()
                : await GetAll(user).Where(x => x.ApprovalStatus == fxStatus && allowableYears.Contains(x.RejectedDate.Value.Year))?.GroupBy(x => x.RejectedDate.Value.Month)?.ToListAsync();
        }

        public async Task<FxAttachment> GetFxAttachmentById(int fxAttachmentId)
        {
            return await _fxAttachmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == fxAttachmentId);
        }

        public async Task<string> AddFileAttachmentAsync(FxAttachment fxAttachment, IFormFile file, int? chunk, string filePath, string userId, string[] permittedExtensions)
        {
            var errors = "";
            //bool isFileReplaced = false;
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);
            try
            {
                var existingAttachment = await _fxAttachmentRepo.GetAll().FirstOrDefaultAsync(x => x.TrustedFileNameForFileStorage == fxAttachment.TrustedFileNameForFileStorage.Replace('/','_') && x.FxRequestId == fxAttachment.FxRequestId);
                if (chunk == 0 && File.Exists(fxAttachment.FileLocation))
                {
                    File.Delete(fxAttachment.FileLocation);
                    //if (existingAttachment != null)
                    //{
                    //    await _fxAttachmentRepo.Delete(existingAttachment.Id);
                    //    //isFileReplaced = true;
                    //}
                }
                using (var fs = new FileStream(fxAttachment.FileLocation, chunk == 0 ? FileMode.Create : FileMode.Append))
                {
                    var isTypePermitted = FileHelpers.IsValidFileExtensionAndSignature(file.FileName, file.OpenReadStream(), permittedExtensions);
                    if (!isTypePermitted)
                        errors += "This type of file is not permitted. ";
                    else if (file.OpenReadStream().Length == 0)
                        errors += "This is an empty file. ";
                    else
                    {
                        await file.CopyToAsync(fs);
                    }
                }

                if (existingAttachment == null)
                {
                    fxAttachment.CreatedDate = DateTime.Now;
                    fxAttachment.CreatedBy = userId;
                    fxAttachment.IsActive = true;
                    var attahedFile = await _fxAttachmentRepo.Insert(fxAttachment);
                }
                else
                {
                    existingAttachment.ModifiedBy = userId;
                    existingAttachment.ModifiedDate = DateTime.Now;
                    existingAttachment.IsApproved = null;
                    await _fxAttachmentRepo.Update(existingAttachment);
                }
                await _fxWfCommRepo.Insert(new FxWorkflowCommunication
                {
                    FxRequestId = fxAttachment.FxRequestId,
                    FromUserId = userId,
                    Message = $"This user just uploaded an attachment named {fxAttachment.TrustedFileNameForFileStorage} under category {fxAttachment.FxAttachmentTypeName}",
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now
                });
                return errors;
            }
            catch (Exception ex)
            {
                errors += ex.Message;
                return errors;
            }
        }

        public async Task AssignFxRequestAsync(int fxRequestId, string userId, string assignedUserId, string subject, string message)
        {
            var fxRequestToBeUpdated = await _fxRequestRepo.GetAll().FirstOrDefaultAsync(x => x.Id == fxRequestId && x.IsActive);
            fxRequestToBeUpdated.AssignedUserId = assignedUserId;
            fxRequestToBeUpdated.AssignedByUserId = userId;
            bool isTransferToFMDApprover = false;

            var assignedUser = await _userManager.Users.Include(x => x.UserRoles).ThenInclude(x => x.Role).FirstOrDefaultAsync(x => x.Id == assignedUserId);
            if(assignedUser.UserRoles.Any(x => x.Role.Name == "TED REVIEWER"))
            {
                fxRequestToBeUpdated.Stage = nameof(WorkflowStages.TED_REVIEWER);
            }
            else if(assignedUser.UserRoles.Any(x => x.Role.Name == "TED APPROVER"))
            {
                fxRequestToBeUpdated.Stage = nameof(WorkflowStages.TED_APPROVER);
            }
            else if(assignedUser.UserRoles.Any(x => x.Role.Name == "FMD APPROVER"))
            {
                fxRequestToBeUpdated.Stage = nameof(WorkflowStages.FMD_APPROVER);
                isTransferToFMDApprover = true;
            }

            fxRequestToBeUpdated.ModifiedBy = userId;
            fxRequestToBeUpdated.ModifiedDate = DateTime.Now;

            await _fxRequestRepo.Update(fxRequestToBeUpdated);

            await _fxWfCommRepo.Insert(new FxWorkflowCommunication
            {
                FxRequestId = fxRequestId,
                FromUserId = userId,
                ToUserId = assignedUserId,
                Subject = subject,
                Message = message,
                CreatedBy = userId,
                CreatedDate = DateTime.Now
            });

            if (isTransferToFMDApprover)
            {
                var fmdEmailAddress = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "FMD_GROUP_EMAIL").Value;
                var tedToFmdEmailTemplate = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "TED_TO_FMD").Value;
                string tedToFmdEmail = string.Format(tedToFmdEmailTemplate, fxRequestToBeUpdated.FxRequestNumber);
                await _emailSender.SendEmailAsync(
                fmdEmailAddress,
                $"Document Confirmation for FX Request with Reference Number - {fxRequestToBeUpdated.FxRequestNumber}", tedToFmdEmail) ;
            }
        }

        public async Task SendToFIForCorrectionAsync(int fxRequestId, string userId, string correctionMessage)
        {
            var fxRequestToBeUpdated = await _fxRequestRepo.GetAll().FirstOrDefaultAsync(x => x.Id == fxRequestId && x.IsActive);
            fxRequestToBeUpdated.Stage = nameof(WorkflowStages.FI_CORRECTION);
            fxRequestToBeUpdated.AssignedByUserId = userId;
            fxRequestToBeUpdated.AssignedUserId = null;
            fxRequestToBeUpdated.TED2FI_CorrectionRemarks = correctionMessage;

            fxRequestToBeUpdated.ModifiedBy = userId;
            fxRequestToBeUpdated.ModifiedDate = DateTime.Now;

            await _fxRequestRepo.Update(fxRequestToBeUpdated);

            await _fxWfCommRepo.Insert(new FxWorkflowCommunication
            {
                FxRequestId = fxRequestId,
                FromUserId = userId,
                Message = correctionMessage,
                CreatedBy = userId,
                CreatedDate = DateTime.Now
            });
        }

        public async Task<string> MarkFxRequestStatusAsync(int fxRequestId, string userId, string status, IFormFile file, int? chunk, string targetFilePath, string[] permittedExtensions)
        {
            string errors = string.Empty;
            var fxRequestToBeUpdated = await _fxRequestRepo.GetAll().Include(x => x.FxCurrency).FirstOrDefaultAsync(x => x.Id == fxRequestId && x.IsActive);
            var fxInstitution = _instRepo.GetAll().FirstOrDefault(x => x.InstitutionCode == fxRequestToBeUpdated.InstitutionCode);
            fxRequestToBeUpdated.AssignedUserId = null;
            fxRequestToBeUpdated.AssignedByUserId = null;
            fxRequestToBeUpdated.Stage = nameof(WorkflowStages.CLOSED);
            bool isRejected = status.ToLower() == "rejected";
            if (isRejected)
            {
                fxRequestToBeUpdated.ApprovalStatus = nameof(WorkflowStatus.REJECTED);
                fxRequestToBeUpdated.RejectedDate = DateTime.Now;
            }
            else
            {
                fxRequestToBeUpdated.ApprovalStatus = nameof(WorkflowStatus.APPROVED);
                fxRequestToBeUpdated.ApprovedDate = DateTime.Now;
                var totalFxAmountObj = _appVarRepo.GetAll().AsNoTracking().FirstOrDefault(x => x.VariableName == "TOTAL_FX_AVAILABLE");
                var totalFxAmount = Convert.ToDecimal(totalFxAmountObj.Value);
                if (totalFxAmount < fxRequestToBeUpdated.DollarEquivalentAmount) throw new ApplicationException("Requested amount exceed remaining available balance! Kindly top your Fx balance to continue.");
            }
            

            fxRequestToBeUpdated.ModifiedBy = userId;
            fxRequestToBeUpdated.ModifiedDate = DateTime.Now;

            await _fxRequestRepo.Update(fxRequestToBeUpdated);

            await _fxWfCommRepo.Insert(new FxWorkflowCommunication
            {
                FxRequestId = fxRequestId,
                FromUserId = userId,
                Message = $"User has closed this Fx Request and marked it as {status.ToLower()}",
                CreatedBy = userId,
                CreatedDate = DateTime.Now
            });

            if (file != null)
            {
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                string trustedFileNameForFileStorage = isRejected ? $"REJECTON{ext}" : $"APPROVAL{ext}";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), targetFilePath, $"FxRequest - {fxRequestToBeUpdated.FxRequestNumber}");

                if (!Directory.Exists(filePath))
                    Directory.CreateDirectory(filePath);
                try
                {
                    var fileLocation = Path.Combine(filePath, trustedFileNameForFileStorage);
                    using (var fs = new FileStream(fileLocation, chunk == 0 ? FileMode.Create : FileMode.Append))
                    {
                        var isTypePermitted = FileHelpers.IsValidFileExtensionAndSignature(file.FileName, file.OpenReadStream(), permittedExtensions);
                        if (!isTypePermitted)
                            errors += "This type of file is not permitted. ";
                        else if (file.OpenReadStream().Length == 0)
                            errors += "This is an empty file. ";
                        else
                        {
                            await file.CopyToAsync(fs);
                        }
                    }

                    await _fxAttachmentRepo.Insert(new FxAttachment
                    {
                        FxAttachmentTypeName = isRejected ? "REJECTON" : "APPROVAL",
                        FileLocation = "",
                        TrustedFileNameForFileStorage = trustedFileNameForFileStorage,
                        IsApproved = true,
                        FxRequestId = fxRequestId,
                        CreatedBy = userId,
                        CreatedDate = DateTime.Now
                    });
                }
                catch (Exception ex)
                {
                    errors += ex.Message;
                }
            }

            if (!isRejected)
            {
                var remainingTotal = await UpdateTotalFxAmountAsync(-fxRequestToBeUpdated.DollarEquivalentAmount, userId);
                var lowBalanceValueObj = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "LOW_BALANCE_VALUE").Value;
                var lowBalanceValue = Convert.ToDecimal(lowBalanceValueObj);
                var tedEmailAddress = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "TED_GROUP_EMAIL").Value;
                var bksdEmailAddress = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "BKSD_GROUP_EMAIL").Value;
                var fmdEmailAddress = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "FMD_GROUP_EMAIL").Value;
                var fmdToBksdEmailTemplate = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "FMD_TO_BKSD").Value;
                var fmdToFIEmailTemplate = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "FMD_TO_FI").Value;
                string fmdToBksdEmail = string.Format(fmdToBksdEmailTemplate, fxRequestToBeUpdated.FxRequestNumber,
                    $"{fxRequestToBeUpdated.Amount} {fxRequestToBeUpdated.FxCurrency.Name}", fxRequestToBeUpdated.ApprovedDate, fxRequestToBeUpdated.FxRequestNumber,
                    fxRequestToBeUpdated.AccountNumber, fxRequestToBeUpdated.ReasonForRequest);
                string fmdToBksdFI = string.Format(fmdToFIEmailTemplate, fxInstitution.Name, fxRequestToBeUpdated.FxRequestNumber,
                    $"{fxRequestToBeUpdated.Amount} {fxRequestToBeUpdated.FxCurrency.Name}", fxRequestToBeUpdated.ApprovedDate, fxRequestToBeUpdated.FxRequestNumber,
                    fxRequestToBeUpdated.AccountNumber, fxRequestToBeUpdated.ReasonForRequest);
                
                await _emailSender.SendEmailAsync(
                bksdEmailAddress, 
                $"Approval Notification for FX Request with Reference Number - {fxRequestToBeUpdated.FxRequestNumber}",
                fmdToBksdEmail, tedEmailAddress);

                await _emailSender.SendEmailAsync(
                fxInstitution.Email, 
                $"Approval Notification for FX Request with Reference Number - {fxRequestToBeUpdated.FxRequestNumber}",
                fmdToBksdFI);

                if(remainingTotal <= lowBalanceValue)
                    await _emailSender.SendEmailAsync(fmdEmailAddress, $"SVP System Alert - Notification of Low Fx Balance",
                        $"<p>Dear FMD</p><p>Kindly note that your Fx balance is running low and is currently at {remainingTotal}.</p><p>Kindly top up your balance soonest, in order to be able to continue satisfying FX request.</p><p>Thank you</p>");
            }

            return errors;
        }

        public async Task<decimal> UpdateTotalFxAmountAsync (decimal creditAmount, string userId)
        {
            var totalFxAmountObj = _appVarRepo.GetAll().FirstOrDefault(x => x.VariableName == "TOTAL_FX_AVAILABLE");
            var totalFxAmount = Convert.ToDecimal(totalFxAmountObj.Value);
            var amountAfterDebitIsApplied = totalFxAmount + creditAmount;
            totalFxAmountObj.Value = amountAfterDebitIsApplied.ToString();
            totalFxAmountObj.ModifiedDate= DateTime.Now;
            totalFxAmountObj.ModifiedBy= userId;
            await _appVarRepo.Update(totalFxAmountObj);
            return amountAfterDebitIsApplied;
        }

        public async Task<FxCurrency> CreateFxCurrencyAsync(FxCurrency fxCurrency, string userId)
        {
            fxCurrency.IsActive= true;
            fxCurrency.CreatedDate= DateTime.Now;
            fxCurrency.CreatedBy= userId;
            var newCurrency = await _fxCurrencyRepo.Insert(fxCurrency);

            await _fxCurrencyHistoryRepo.Insert(new FxCurrencyHistory
            {
                FxCurrencyId = newCurrency.Id,
                Name = newCurrency.Name,
                ShortName = newCurrency.ShortName,
                Symbol = newCurrency.Symbol,
                Description = newCurrency.Description,
                PerDollarRate = newCurrency.PerDollarRate,
                IsActive = true,
                CreatedBy = userId,
                CreatedDate = DateTime.Now
            });

            return newCurrency;
        }

        public async Task UpdateFxCurrencyAsync(FxCurrency fxCurrency, string userId)
        {
            var fxCurrencyToBeUpdated = _fxCurrencyRepo.GetAll().FirstOrDefault(x => x.Id == fxCurrency.Id);

            fxCurrencyToBeUpdated.Name = fxCurrency.Name;
            fxCurrencyToBeUpdated.ShortName = fxCurrency.ShortName;
            fxCurrencyToBeUpdated.Symbol = fxCurrency.Symbol;
            fxCurrencyToBeUpdated.Description = fxCurrency.Description;
            fxCurrencyToBeUpdated.PreApprovedPerDollarRate = fxCurrency.PerDollarRate;
            fxCurrencyToBeUpdated.InitialisedPerDollarRateDate = DateTime.Now;
            fxCurrencyToBeUpdated.Initialiser = userId;
            fxCurrencyToBeUpdated.ModifiedDate= DateTime.Now;
            fxCurrencyToBeUpdated.ModifiedBy= userId;
            await _fxCurrencyRepo.Update(fxCurrencyToBeUpdated);

            await _fxCurrencyHistoryRepo.Insert(new FxCurrencyHistory
            {
                FxCurrencyId = fxCurrencyToBeUpdated.Id,
                Name = fxCurrencyToBeUpdated.Name,
                ShortName= fxCurrencyToBeUpdated.ShortName,
                Symbol = fxCurrencyToBeUpdated.Symbol,
                Description = fxCurrencyToBeUpdated.Description,
                PreApprovedPerDollarRate = fxCurrencyToBeUpdated.PreApprovedPerDollarRate,
                InitialisedPerDollarRateDate = fxCurrencyToBeUpdated.InitialisedPerDollarRateDate,
                Initialiser = fxCurrencyToBeUpdated.Initialiser,
                IsActive = true,
                CreatedBy = userId,
                CreatedDate = DateTime.Now
            });
        }

        public async Task ApproveAllFxCurrencyAsync(string userId)
        {
            var fxCurrencies = _fxCurrencyRepo.GetAll().ToList();
            foreach(var item in fxCurrencies) 
            {
                var historyItem = _fxCurrencyHistoryRepo.GetAll().FirstOrDefault(x => x.InitialisedPerDollarRateDate == item.InitialisedPerDollarRateDate && x.FxCurrencyId == item.Id);

                item.PerDollarRate = item.PreApprovedPerDollarRate.Value;
                item.ApprovedPerDollarRateDate = DateTime.Now;
                item.Approver = userId;

                item.ModifiedDate = DateTime.Now;
                item.ModifiedBy = userId;

                await _fxCurrencyRepo.Update(item);

                historyItem.PerDollarRate = item.PerDollarRate;
                historyItem.ApprovedPerDollarRateDate = item.ApprovedPerDollarRateDate;
                historyItem.Approver = item.Approver;

                historyItem.ModifiedDate = DateTime.Now;
                historyItem.ModifiedBy = userId;

                await _fxCurrencyHistoryRepo.Update(historyItem);
            }
        }

        public async Task AssignMultipleFxRequestsAsync(List<int> fxRequestIds, string loggedInUserId, string assignedUserId)
        {
            foreach (var id in fxRequestIds)
            {
                var fxRequestId = _fxRequestRepo.GetAll().FirstOrDefault(x => x.Id == id);
                fxRequestId.AssignedUserId = assignedUserId;
                fxRequestId.AssignedByUserId = loggedInUserId;
                fxRequestId.Stage = nameof(WorkflowStages.TED_REVIEWER);

                await _fxRequestRepo.Update(fxRequestId);

                await _fxWfCommRepo.Insert(new FxWorkflowCommunication
                {
                    FxRequestId = id,
                    FromUserId = loggedInUserId,
                    ToUserId = assignedUserId,
                    Message = $"You have been assigned FxRequest with reference Number Number: {fxRequestId.FxRequestNumber} to treat",
                    CreatedBy = loggedInUserId,
                    CreatedDate = DateTime.Now
                });
            }
        }

        public IQueryable<FxAttachmentType> GetAllFxAttachmentTypes()
        {
            return _fxAttachmentTypeRepo.GetAll().Where(x => x.IsActive);
        }

        public async Task<DataTableResponse> GetOptionResponse(DataTableOptions options)
        {
            return await _fxRequestRepo.GetOptionResponse(options);
        }

        public async Task<DataTableResponse> GetOptionResponseWithSpec(DataTableOptions options, ISpecification<FxRequest> spec)
        {
            return await _fxRequestRepo.GetOptionResponseWithSpec(options, spec);
        }
        public async Task<DataTableResponse> GetOptionResponseWithCriteriaAndSpec(DataTableOptions options, ISpecification<FxRequest> spec)
        {
            return await _fxRequestRepo.GetOptionResponseWithSpecAndCriteria(options, spec);
        }

        public IQueryable<FxWorkflowCommunication> GetAllFxWorkflowCommunications()
        {
            return _fxWfCommRepo.GetAll().Include(x => x.FromPIAUser).Include(x => x.ToPIAUser).Where(x => x.IsActive);
        }

        public async Task<List<FIStats>> GetFIStats()
        {
            var allFIStats = new List<FIStats>();
            var allFIs = _instRepo.GetAll().Include(x => x.InstitutionType).Where(x => x.IsActive && x.InstitutionType.Name == "Financial Institution");
            foreach(var fi in allFIs)
            {
                var allFIFxRequests = _fxRequestRepo.GetAll().Where(x => x.IsActive && x.InstitutionCode == fi.InstitutionCode);

                var allApprovedFIFxRequests = allFIFxRequests.Where(x => x.ApprovalStatus == nameof(WorkflowStatus.APPROVED));
                var allRejectedFIFxRequests = allFIFxRequests.Where(x => x.ApprovalStatus == nameof(WorkflowStatus.REJECTED));
                var allPendingFIFxRequests = allFIFxRequests.Where(x => x.ApprovalStatus == nameof(WorkflowStatus.PENDING));

                var quarter1FirstDay = new DateTime(DateTime.Now.Year, 1, 1);
                var quarter2FirstDay = new DateTime(DateTime.Now.Year, 4, 1);
                var quarter3FirstDay = new DateTime(DateTime.Now.Year, 7, 1);
                var quarter4FirstDay = new DateTime(DateTime.Now.Year, 10, 1);

                allFIStats.Add(new FIStats
                {
                    FinancialInstitutionName = fi.Name,
                    FinancialInstitutionCode = fi.InstitutionCode,
                    ApprovalStatus = nameof(WorkflowStatus.APPROVED),
                    Quarter1Amount = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter1FirstDay && x.ApprovedDate <= quarter1FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter2Amount = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter2FirstDay && x.ApprovedDate <= quarter2FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter3Amount = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter3FirstDay && x.ApprovedDate <= quarter3FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter4Amount = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter4FirstDay && x.ApprovedDate <= quarter4FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter1Count = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter1FirstDay && x.ApprovedDate <= quarter1FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter2Count = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter2FirstDay && x.ApprovedDate <= quarter2FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter3Count = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter3FirstDay && x.ApprovedDate <= quarter3FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter4Count = await allApprovedFIFxRequests.Where(x => x.ApprovedDate >= quarter4FirstDay && x.ApprovedDate <= quarter4FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync()
                });

                allFIStats.Add(new FIStats
                {
                    FinancialInstitutionName = fi.Name,
                    FinancialInstitutionCode = fi.InstitutionCode,
                    ApprovalStatus = nameof(WorkflowStatus.REJECTED),
                    Quarter1Amount = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter1FirstDay && x.RejectedDate <= quarter1FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter2Amount = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter2FirstDay && x.RejectedDate <= quarter2FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter3Amount = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter3FirstDay && x.RejectedDate <= quarter3FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter4Amount = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter4FirstDay && x.RejectedDate <= quarter4FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter1Count = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter1FirstDay && x.RejectedDate <= quarter1FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter2Count = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter2FirstDay && x.RejectedDate <= quarter2FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter3Count = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter3FirstDay && x.RejectedDate <= quarter3FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter4Count = await allRejectedFIFxRequests.Where(x => x.RejectedDate >= quarter4FirstDay && x.RejectedDate <= quarter4FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync()
                });

                allFIStats.Add(new FIStats
                {
                    FinancialInstitutionName = fi.Name,
                    FinancialInstitutionCode = fi.InstitutionCode,
                    ApprovalStatus = nameof(WorkflowStatus.PENDING),
                    Quarter1Amount = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter1FirstDay && x.CreatedDate <= quarter1FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter2Amount = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter2FirstDay && x.CreatedDate <= quarter2FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter3Amount = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter3FirstDay && x.CreatedDate <= quarter3FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter4Amount = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter4FirstDay && x.CreatedDate <= quarter4FirstDay.AddMonths(3).AddMinutes(-1)).SumAsync(x => x.DollarEquivalentAmount),
                    Quarter1Count = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter1FirstDay && x.CreatedDate <= quarter1FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter2Count = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter2FirstDay && x.CreatedDate <= quarter2FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter3Count = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter3FirstDay && x.CreatedDate <= quarter3FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync(),
                    Quarter4Count = await allPendingFIFxRequests.Where(x => x.CreatedDate >= quarter4FirstDay && x.CreatedDate <= quarter4FirstDay.AddMonths(3).AddMinutes(-1)).CountAsync()
                });
            }
            return allFIStats;
        }

        private (DateTime StartDate, DateTime EndDate) GetDateRangeForCurrentQuarter()
        {
            // Get the current date
            DateTime today = DateTime.Today;

            // Get the current quarter
            int quarter = (today.Month - 1) / 3 + 1;

            // Get the first day of the quarter
            DateTime firstDay = new DateTime(today.Year, (quarter - 1) * 3 + 1, 1);

            // Get the last day of the quarter
            DateTime lastDay = firstDay.AddMonths(3).AddDays(-1);

            return (firstDay, lastDay);
        }
    }
}
