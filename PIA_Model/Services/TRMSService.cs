using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Collections.Generic;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PIA_Model.Helper.TRMS;
using Newtonsoft.Json.Linq;
using PIA_Model.Repos;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq;
using PIA_Model.Models;
using MimeKit;
using SendGrid.Helpers.Mail;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore;
using System.Web;
using System.IO;
using Amazon.SimpleEmail.Model;
using System.Drawing;

namespace PIA_Model.Services
{
    public class TRMSService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TRMSServiceOptions _options;

        private readonly ITRMSRejectionReasonRepo _rejReasonRepo;
        private readonly IInstitutionRepo _instRepo;
        private readonly IRFIDetailsRepo _rfiRepo;
        private readonly IShipmentRepo _shipmentRepo;
        private readonly ITRMSRejectionReasonRepo _trmsRejReasonRepo;

        public TRMSService(IHttpClientFactory httpClientFactory, IOptions<TRMSServiceOptions> options, ITRMSRejectionReasonRepo rejReasonRepo,
            IInstitutionRepo instRepo, IRFIDetailsRepo rfiRepo, ITRMSRejectionReasonRepo trmsRejReasonRepo, IShipmentRepo shipmentRepo)
        {
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
            _rejReasonRepo = rejReasonRepo;
            _instRepo = instRepo;
            _rfiRepo = rfiRepo;
            _trmsRejReasonRepo = trmsRejReasonRepo;
            _shipmentRepo = shipmentRepo;
        }

        private async Task<TRMSToken> GetTRMSTokenAsync(string instCode)
        {
            var inst = _instRepo.GetAll().FirstOrDefault(x => x.InstitutionCode == instCode);

            var _httpClient = _httpClientFactory.CreateClient("TRMS");

            var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic",
                                Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes($"{_options.Username}:{_options.Password}")));
            var formContent = new FormUrlEncodedContent(new[]
                                                            {
                                                                new KeyValuePair<string, string>("username", inst.DaemonUsername),
                                                                new KeyValuePair<string, string>("password", inst.DaemonPassword),
                                                                new KeyValuePair<string, string>("grant_type", _options.GrantType)
                                                            });
            _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Cache-Control", "no-cache");
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

            var response = await _httpClient.PostAsync(_options.AccessTokenRequestURI, formContent);
            var json = await response.Content.ReadAsStringAsync();
            var trmsTokenResponse = JsonConvert.DeserializeObject<TRMSToken>(json);
            formContent.Dispose();
            return trmsTokenResponse;
        }

        private async Task<TRMSToken> GetTRMSAdminTokenAsync()
        {
            var _httpClient = _httpClientFactory.CreateClient("TRMSAdmin");

            var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic",
                                Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes($"{_options.Username}:{_options.Password}")));
            var formContent = new FormUrlEncodedContent(new[]
                                                            {
                                                                new KeyValuePair<string, string>("username", _options.TRMSAdminUsername),
                                                                new KeyValuePair<string, string>("password", _options.TRMSAdminPassword),
                                                                new KeyValuePair<string, string>("grant_type", _options.GrantType)
                                                            });
            _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Cache-Control", "no-cache");
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

            var response = await _httpClient.PostAsync(_options.AccessTokenRequestURI, formContent);
            var json = await response.Content.ReadAsStringAsync();
            var trmsTokenResponse = JsonConvert.DeserializeObject<TRMSToken>(json);
            formContent.Dispose();
            return trmsTokenResponse;
        }

        public async Task<(TRMSSummaryPendingNXPFormsResponse Result, string ErrorMessage)> GetSummaryPendingNXPForms(SummaryNXPType summaryNXPType, string instCode, string orderBy = "updatedAt", string sort = "desc", int page = 0, int size = 50, string search = "")
        {
            TRMSSummaryPendingNXPFormsResponse result = null;
            string errorMessage, url, searchParameters;
            errorMessage = url = string.Empty;
            page = string.IsNullOrEmpty(search) ? page : 0;
            searchParameters = $"orderBy={orderBy}&sort={sort}&size={size}&page={page}&gSearch={search}&option=";

            switch (summaryNXPType)
            {
                case SummaryNXPType.PENDING:
                    url = _options.PendingNxpFormsRequestURI + searchParameters;
                    break;
                case SummaryNXPType.PROCESSED:
                    url = _options.ProcessedNxpFormsRequestURI + searchParameters;
                    break;
            }
            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    errorMessage += json + "\n";
                }
                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (result, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<TRMSSummaryPendingNXPFormsResponse>(json);
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(Helper.TRMS.AdminTRMS.TRMSAdminRootResponse Result, string ErrorMessage)> GetAllCurrencyDetails(string option = "", string orderBy = "id", string sort = "DESC", int page = 0, int size = 1000, string gSearch = "")
        {
            Helper.TRMS.AdminTRMS.TRMSAdminRootResponse result = null;
            string errorMessage, url, searchParameters;
            errorMessage = string.Empty;
            searchParameters = $"option={option}&orderBy={orderBy}&sort={sort}&page={page}&size={size}&gSearch={gSearch}";
            url = _options.AdminCurrencyRequestURI + searchParameters;
            try
            {
                var trmsToken = await GetTRMSAdminTokenAsync();

                var _httpClient = _httpClientFactory.CreateClient("TRMSAdmin");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    errorMessage += json + "\n";
                }
                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (result, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<Helper.TRMS.AdminTRMS.TRMSAdminRootResponse>(json);
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSNXPFormDetails Result, string ErrorMessage)> GetNXPFormDetails(string applicationNumber)
        {
            TRMSNXPFormDetails result = null;
            string errorMessage, url;
            errorMessage = url = string.Empty;

            url = _options.NxpFormDetailsRequestURI + applicationNumber;

            try
            {
                var trmsToken = await GetTRMSAdminTokenAsync();

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                response.EnsureSuccessStatusCode();

                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (result, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<TRMSNXPFormDetails>(json);
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSNXPFormDetails Result, string ErrorMessage)> GetNXPFormDetails(string applicationNumber, string instCode)
        {
            TRMSNXPFormDetails result = null;
            string errorMessage, url;
            errorMessage = url = string.Empty;

            url = _options.NxpFormDetailsRequestURI + applicationNumber;

            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();


                if (!response.IsSuccessStatusCode)
                {

                    JObject responseDetails = JObject.Parse(json);

                    return (null, responseDetails["error_description"].ToString());



                }
                //response.EnsureSuccessStatusCode();

                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (result, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<TRMSNXPFormDetails>(json);
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSNXPReviewerResponse Result, string ErrorMessage)> ApproveOrRejectItemsForShipment(PIAType piaType, string applicationNumber, string instCode, TRMSNXPReviewerRequest requestPayload)
        {
            TRMSNXPReviewerResponse result = null;
            string errorMessage, url;
            errorMessage = url = string.Empty;

            switch (piaType)
            {
                case PIAType.OIL:
                    url = _options.OilPIAReviewerApproveOrRejectURI + applicationNumber;
                    break;
                case PIAType.NON_OIL:
                    url = _options.NonOilPIAReviewerApproveOrRejectURI + applicationNumber;
                    break;
            }
            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var jsonPayload = JsonConvert.SerializeObject(requestPayload);
                using (var contents = new StringContent(jsonPayload))
                {
                    contents.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await _httpClient.PostAsync(url, contents);
                    var requestPayLoad = await response.RequestMessage.Content.ReadAsStringAsync();
                    var json = await response.Content.ReadAsStringAsync();
                    response.EnsureSuccessStatusCode();

                    if (json.Length < 80)
                    {
                        JObject responseDetails = JObject.Parse(json);
                        if (responseDetails["responseCode"].ToString() != "200")
                        {
                            errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                            return (result, errorMessage);
                        }
                    }
                    result = JsonConvert.DeserializeObject<TRMSNXPReviewerResponse>(json);
                }
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSSummaryShipmentResponse Result, string ErrorMessage)> GetSummaryShipment(string instCode, string orderBy = "updatedAt", string sort = "desc", int page = 0, int size = 50, string search = "")
        {
            TRMSSummaryShipmentResponse result = null;
            string errorMessage, url, searchParameters;
            errorMessage = string.Empty;
            page = string.IsNullOrEmpty(search) ? page : 0;
            searchParameters = $"orderBy={orderBy}&sort={sort}&size={size}&page={page}&gSearch={search}&option=";
            url = _options.PendingShipmentsRequestURI + searchParameters;

            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();

                response.EnsureSuccessStatusCode();
                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (result, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<TRMSSummaryShipmentResponse>(json);
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSNXPShipmentDetailsResponse Result, string ErrorMessage)> GetNXPShipmentDetails(string shipmentId, string instCode)
        {
            TRMSNXPShipmentDetailsResponse result = null;
            string errorMessage, url;
            errorMessage = url = string.Empty;

            url = _options.NxpShipmentDetailsRequestURI + shipmentId;

            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();

                response.EnsureSuccessStatusCode();
                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (result, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<TRMSNXPShipmentDetailsResponse>(json);
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSNXPShipmentDetailsResponse Result, string ErrorMessage)> ApproveOilAndNonOilShipmentCCI(string shipmentNumber, string instCode, TRMSShipmentApprovalCCIRequest requestPayload)
        {
            TRMSNXPShipmentDetailsResponse result = null;
            string errorMessage, url;
            errorMessage = string.Empty;
            url = _options.ApproveWithCCIRequestURI + shipmentNumber;

            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                using (var contents = new StringContent(JsonConvert.SerializeObject(requestPayload)))
                {
                    contents.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await _httpClient.PostAsync(url, contents);
                    var json = await response.Content.ReadAsStringAsync();
                    response.EnsureSuccessStatusCode();

                    if (json.Length < 80)
                    {
                        JObject responseDetails = JObject.Parse(json);
                        if (responseDetails["responseCode"].ToString() != "200")
                        {
                            errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                            return (result, errorMessage);
                        }
                    }
                    result = JsonConvert.DeserializeObject<TRMSNXPShipmentDetailsResponse>(json);
                }
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSNXPShipmentDetailsResponse Result, string ErrorMessage)> RejectNonOilShipmentCCI(string shipmentNumber, string instCode, string reason)
        {
            TRMSNXPShipmentDetailsResponse result = null;
            string errorMessage, url;
            errorMessage = string.Empty;
            url = _options.RejectWithNCCIRequestURI + shipmentNumber;

            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                using (var contents = new StringContent(JsonConvert.SerializeObject(reason)))
                {
                    contents.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                    var response = await _httpClient.PostAsync(url, contents);
                    response.EnsureSuccessStatusCode();

                    var json = await response.Content.ReadAsStringAsync();
                    if (json.Length < 80)
                    {
                        JObject responseDetails = JObject.Parse(json);
                        if (responseDetails["responseCode"].ToString() != "200")
                        {
                            errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                            return (result, errorMessage);
                        }
                    }
                    result = JsonConvert.DeserializeObject<TRMSNXPShipmentDetailsResponse>(json);
                }
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(List<TRMSRejectionReason> Result, string ErrorMessage)> RefreshAndSaveRejectionReasons(string instCode, int page = 0, int size = 500, bool fetchFromOrigin = false)
        {
            if (fetchFromOrigin == false)
            {
                var dbReasons = _trmsRejReasonRepo.GetAll().Where(x => x.IsActive).ToList();
                return (dbReasons, null);
            }
            TRMSRejectionReasons result = null;
            string errorMessage, url, searchParameters;
            errorMessage = string.Empty;
            searchParameters = $"formType=nxp&size={size}&orderBy=id&sort=DESC&page={page}";
            url = _options.RejectionReasonsRequestURI + searchParameters;

            try
            {
                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (null, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<TRMSRejectionReasons>(json);
                foreach (var rejReason in result.responseResult.content)
                {
                    var trmsRejReason = _rejReasonRepo.GetAll().FirstOrDefault(x => x.TRMSRejectionID == rejReason.id || x.Code == rejReason.code || x.Name == rejReason.name);
                    if (trmsRejReason == null)
                    {
                        await _rejReasonRepo.Insert(new TRMSRejectionReason
                        {
                            TRMSRejectionID = rejReason.id,
                            Code = rejReason.code,
                            Name = rejReason.name,
                            Description = rejReason.description,
                            FormType = rejReason.formType,
                            CreatedDate = DateTime.Now
                        });
                    }
                    else if (trmsRejReason != null)
                    {
                        var trmsRejReasonHasNotChanged = (trmsRejReason.TRMSRejectionID == rejReason.id && trmsRejReason.Code == rejReason.code && trmsRejReason.Name == rejReason.name && trmsRejReason.IsActive);
                        if (!trmsRejReasonHasNotChanged)
                        {
                            trmsRejReason.IsActive = false;
                            trmsRejReason.ModifiedDate = DateTime.Now;
                            await _rejReasonRepo.Update(trmsRejReason);
                            await _rejReasonRepo.Insert(new TRMSRejectionReason
                            {
                                TRMSRejectionID = rejReason.id,
                                Code = rejReason.code,
                                Name = rejReason.name,
                                Description = rejReason.description,
                                FormType = rejReason.formType,
                                CreatedDate = DateTime.Now
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            var reasons = _trmsRejReasonRepo.GetAll().Where(x => x.IsActive).ToList();
            return (reasons, errorMessage);
        }

        public async Task<(TRMSUploadAttachmentResponse Result, string ErrorMessage)> UploadFileAttachment(IFormFile file, string instCode)
        {
            TRMSUploadAttachmentResponse result = null;
            string errorMessage, url;
            errorMessage = string.Empty;
            url = _options.FileUploadRequestURI;
            int maxFileSize = _options.MaxFileSize * 1024 * 1024;

            try
            {
                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var contents = new MultipartFormDataContent();
                using (var fileContent = new StreamContent(file.OpenReadStream()))
                {
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                    contents.Add(
                        content: fileContent,
                        name: "\"file\"",
                        fileName: file.Name);
                    contents.Add(new StringContent("file"), "label");
                    var response = await _httpClient.PostAsync(url, contents);

                    var json = await response.Content.ReadAsStringAsync();
                    if (json.Length < 80)
                    {
                        JObject responseDetails = JObject.Parse(json);
                        if (responseDetails["responseCode"].ToString() != "200")
                        {
                            errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                            return (result, errorMessage);
                        }
                    }
                    result = JsonConvert.DeserializeObject<TRMSUploadAttachmentResponse>(json);
                }
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSUploadAttachmentResponse Result, string ErrorMessage)> UploadFileAttachment(byte[] file, string instCode, string fileName)
        {
            TRMSUploadAttachmentResponse result = null;
            string errorMessage, url;
            errorMessage = string.Empty;
            url = _options.FileUploadRequestURI;
            int maxFileSize = _options.MaxFileSize * 1024 * 1024;

            try
            {
                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var contents = new MultipartFormDataContent();
                using (var fileContent = new StreamContent(new MemoryStream(file)))
                {
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                    contents.Add(
                        content: fileContent,
                        name: "\"file\"",
                        fileName: fileName);
                    contents.Add(new StringContent("file"), "label");
                    var response = await _httpClient.PostAsync(url, contents);
                    var json = await response.Content.ReadAsStringAsync();
                    response.EnsureSuccessStatusCode();

                    if (json.Length < 80)
                    {
                        JObject responseDetails = JObject.Parse(json);
                        if (responseDetails["responseCode"].ToString() != "200")
                        {
                            errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                            return (result, errorMessage);
                        }
                    }
                    result = JsonConvert.DeserializeObject<TRMSUploadAttachmentResponse>(json);
                }
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }

        public async Task<(TRMSFileDownloadResponse Result, string ErrorMessage)> DownloadFileAttachment(string fileId, string instCode)
        {
            TRMSFileDownloadResponse result = null;
            string errorMessage, url;
            errorMessage = url = string.Empty;

            url = _options.DownloadFileRequestURI + fileId;

            try
            {
                var trmsToken = await GetTRMSTokenAsync(instCode);

                var _httpClient = _httpClientFactory.CreateClient("TRMS");

                var _authHeader = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", trmsToken.AccessToken);
                _httpClient.DefaultRequestHeaders.Authorization = _authHeader;
                _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var response = await _httpClient.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();

                response.EnsureSuccessStatusCode();
                if (json.Length < 80)
                {
                    JObject responseDetails = JObject.Parse(json);
                    if (responseDetails["responseCode"].ToString() != "200")
                    {
                        errorMessage = $"responseMessage: {responseDetails["responseMessage"].ToString()}\n";
                        return (result, errorMessage);
                    }
                }
                result = JsonConvert.DeserializeObject<TRMSFileDownloadResponse>(json);
            }
            catch (Exception ex)
            {
                errorMessage += $"error: {ex.Message}";
            }
            return (result, errorMessage);
        }









        public async Task<(RFIDetails RFIDetails,string errormessage) > FetchAndConvertFormNXPDetailsFromTRMSAsync(string applicationNumber, string instCode)
        {
            var result = await GetNXPFormDetails(applicationNumber, instCode);
            TRMSNXPFormDetails formDetails = result.Result;
            var error = result.ErrorMessage;
            if (!string.IsNullOrWhiteSpace(error))
                return (null, error);
            return (formDetails.ConvertToRFIDetails(), null);
        }

        public async Task<(TRMSNXPReviewerResponse Result, string ErrorMessage)> ReturnNXPFormToExporter(int rfidId, string rejectionReasonCode, string note, string instCode, PIAType piaType)
        {
            (TRMSNXPReviewerResponse Result, string ErrorMessage) result;
            var updatedRFID = await _rfiRepo.GetAll().Include(x => x.AssignedPIAUser).Include(x => x.AssignedByPIAUser).Include(x => x.Institution).Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == rfidId);
            var items = new List<TRMSItem>();
            updatedRFID.TaskStatus = nameof(WorkflowStatus.EXPORTER);
            var shipment = updatedRFID.Shipments.FirstOrDefault(x => x.IsActive && x.IsInspectionReport && !x.HasLeftWorkflow);
            if (shipment.Cargos == null)
                return (null, "There are no cargos in this shipment");
            foreach (var item in shipment.Cargos)
            {
                items.Add(new TRMSItem
                {
                    id = item.SplitShipmentItemId.Value,
                    splitId = item.SplitShipmentItemId.Value,
                    quantity = item.Quantity.Value,
                    unitPrice = item.UnitPrice.Value,
                    quality = item.Quality
                });
            }
            if (piaType == PIAType.OIL)
            {
                var requestPayloadOil = new TRMSNXPReviewerOilRequest
                {
                    approved = "false",
                    note = note,
                    rejectionReasonCode = rejectionReasonCode,
                    shipment = new TRMSSplitShipment
                    {
                        items = items,
                        ciNumber = null,
                        ciFileId = null,
                        inspectionNote = string.IsNullOrWhiteSpace(shipment?.InspectionOfficerAppraisal)? HttpUtility.HtmlEncode(updatedRFID.InspectionOfficerAppraisal) : HttpUtility.HtmlEncode(shipment.InspectionOfficerAppraisal),
                        //inspectionNote = HttpUtility.HtmlEncode(updatedRFID.InspectionOfficerAppraisal),
                        inspectionDate = updatedRFID.CommencementDate.Value.ToString("yyyy-MM-dd"),
                    },
                    shipmentsCompleted = updatedRFID.HasSplitShipmentsFinished ? 1 : 0
                };
                result = await ApproveOrRejectItemsForShipment(piaType, updatedRFID.NxpNumber, instCode, requestPayloadOil);
            }
            else
            {
                var requestPayloadNonOil = new TRMSNXPReviewerNonOilRequest
                {
                    approved = "false",
                    note = note,
                    rejectionReasonCode = rejectionReasonCode,
                    shipment = new TRMSSplitShipment
                    {
                        items = items,
                        ciNumber = null,
                        ciFileId = null,
                        inspectionNote = note,
                        inspectionDate = updatedRFID.CommencementDate.Value.ToString("yyyy-MM-dd"),
                    },
                    shipmentsCompleted = updatedRFID.HasSplitShipmentsFinished ? true : false
                };
                result = await ApproveOrRejectItemsForShipment(piaType, updatedRFID.NxpNumber, instCode, requestPayloadNonOil);
            }
            if (string.IsNullOrWhiteSpace(result.ErrorMessage))
            {
                await _rfiRepo.Update(updatedRFID);
            }
            return result;
        }

        public async Task<(TRMSNXPReviewerResponse Result, string ErrorMessage)> ApproveOrRejectNonOilSplit(RFIDetails updatedRFID, bool isApproved, string instCode, string noteToExporter)
        {
            (TRMSNXPReviewerResponse Result, string ErrorMessage) result;
            var shipment = updatedRFID.Shipments.FirstOrDefault(x => !x.HasLeftWorkflow && x.IsActive);
            //var shipment = await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == shipmentId);
            //var updatedRFID = await _rfiRepo.GetAll().Include(x => x.AssignedPIAUser).Include(x => x.AssignedByPIAUser).Include(x => x.Institution).Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == shipment.RFIDetailsId);

            //if(updatedRFID.HasPCIBeenGenerated) 
            //    return (null, null);

            var items = new List<TRMSItem>();

            if (shipment?.Cargos?.Where(x => x.IsActive) == null)
                return (null, "There are no cargos in this shipment");
            foreach (var item in shipment.Cargos.Where(x => x.IsActive))
            {
                items.Add(new TRMSItem
                {
                    id = item.SplitShipmentItemId.Value,
                    splitId = item.SplitShipmentItemId.Value,
                    quantity = item.Quantity.Value,
                    unitPrice = item.UnitPrice.Value,
                    quality = item.Quality
                });
            }
            var requestPayloadNonOil = new TRMSNXPReviewerNonOilRequest
            {
                approved = isApproved ? "true" : "false",
                note = string.IsNullOrWhiteSpace(noteToExporter)? updatedRFID.TaskEndRemark : noteToExporter,
                rejectionReasonCode = isApproved ? null : updatedRFID.RejectionReasonCode,
                shipment = new TRMSSplitShipment
                {
                    items = items,
                    ciNumber = null,
                    ciFileId = null,
                    inspectionNote = string.IsNullOrWhiteSpace(shipment?.InspectionOfficerAppraisal) ? HttpUtility.HtmlEncode(updatedRFID.InspectionOfficerAppraisal) : HttpUtility.HtmlEncode(shipment.InspectionOfficerAppraisal),
                    //inspectionNote = HttpUtility.HtmlEncode(updatedRFID.InspectionOfficerAppraisal),
                    inspectionDate = updatedRFID.CommencementDate.Value.ToString("yyyy-MM-dd"),
                },
                shipmentsCompleted = updatedRFID.HasSplitShipmentsFinished ? true : false
            };

            result = await ApproveOrRejectItemsForShipment(PIAType.OIL, updatedRFID.NxpNumber, instCode, requestPayloadNonOil);

            if (string.IsNullOrWhiteSpace(result.ErrorMessage) || (await CheckForPIA_REVIEWERStatusOnTrmsAsync(instCode, updatedRFID.NxpNumber)) != true)
            {
                if (!isApproved)
                {
                    shipment.DateSentToExporter = DateTime.Now;
                    shipment.TRMSStatus = nameof(TRMSStatus.SENT);
                    updatedRFID.TaskStatus = "EXPORTER";
                }
                else
                {
                    updatedRFID.TaskStatus = nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT);
                    //updatedRFID.TaskStatus = "PIA_APPROVER";
                }
                await _shipmentRepo.Update(shipment);
                await _rfiRepo.Update(updatedRFID);
            }
            return result;
        }

        public async Task<(TRMSNXPReviewerResponse Result, string ErrorMessage)> ApproveOrRejectOilSplit(int shipmentId, bool isApproved, byte[] pci, string instCode, string pciNumber, string noteToExporter)
        {
            (TRMSNXPReviewerResponse Result, string ErrorMessage) result;
            var shipment = await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == shipmentId);
            var updatedRFID = await _rfiRepo.GetAll().Include(x => x.AssignedPIAUser).Include(x => x.AssignedByPIAUser).Include(x => x.Institution).Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == shipment.RFIDetailsId);

            //if(updatedRFID.HasPCIBeenGenerated)
            //    return (null, null);

            var items = new List<TRMSItem>();

            if (shipment.Cargos == null)
                return (null, "There are no cargos in this shipment");
            foreach (var item in shipment.Cargos)
            {
                items.Add(new TRMSItem
                {
                    id = item.SplitShipmentItemId.Value,
                    splitId = item.SplitShipmentItemId.Value,
                    quantity = item.Quantity.Value,
                    unitPrice = item.UnitPrice.Value,
                    quality = item.Quality
                });
            }
            var requestPayloadOil = new TRMSNXPReviewerOilRequest
            {
                approved = isApproved ? "true" : "false",
                note = string.IsNullOrWhiteSpace(noteToExporter) ? updatedRFID.TaskEndRemark : noteToExporter,
                rejectionReasonCode = isApproved ? null : updatedRFID.RejectionReasonCode,
                shipment = new TRMSSplitShipment
                {
                    items = items,
                    ciNumber = null,
                    ciFileId = null,
                    inspectionNote = string.IsNullOrWhiteSpace(shipment?.InspectionOfficerAppraisal) ? HttpUtility.HtmlEncode(updatedRFID.InspectionOfficerAppraisal) : HttpUtility.HtmlEncode(shipment.InspectionOfficerAppraisal),
                    //inspectionNote = HttpUtility.HtmlEncode(updatedRFID.InspectionOfficerAppraisal),
                    inspectionDate = updatedRFID.CommencementDate.Value.ToString("yyyy-MM-dd"),
                },
                shipmentsCompleted = updatedRFID.HasSplitShipmentsFinished ? 1 : 0
            };

            if (pci != null)
            { 
                var uploadResult = await UploadFileAttachment(pci, instCode, "PCI.pdf");
                if (string.IsNullOrWhiteSpace(uploadResult.ErrorMessage))
                {
                    requestPayloadOil.shipment.ciNumber = pciNumber;
                    requestPayloadOil.shipment.ciFileId = uploadResult.Result.responseResult.fileId;
                }
            }
            result = await ApproveOrRejectItemsForShipment(PIAType.OIL, updatedRFID.NxpNumber, instCode, requestPayloadOil);

            if (string.IsNullOrWhiteSpace(result.ErrorMessage))
            {
                if (!isApproved)
                {
                    shipment.DateSentToExporter = DateTime.Now;
                    shipment.TRMSStatus = nameof(TRMSStatus.SENT);
                    shipment.PCIIssuanceDate = DateTime.Now;
                    updatedRFID.TaskStatus = "EXPORTER";
                    await _shipmentRepo.Update(shipment);
                }
                else
                {
                    //updatedRFID.TaskStatus = "PIA_APPROVER";
                    updatedRFID.TaskStatus = nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT);
                    updatedRFID.HasPCIBeenGenerated = true;
                }
                await _rfiRepo.Update(updatedRFID);
            }
            return result;
        }

        public async Task<(TRMSNXPShipmentDetailsResponse Result, string ErrorMessage)> SearchAndRejectNonOilShipmentCCI(int shipmentId, string instCode)
        {
            (TRMSNXPShipmentDetailsResponse Result, string ErrorMessage) result = (null, "");
            var shipment = await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == shipmentId);
            var updatedRFID = await _rfiRepo.GetAll().Include(x => x.AssignedPIAUser).Include(x => x.AssignedByPIAUser).Include(x => x.Institution).Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == shipment.RFIDetailsId);

            if (updatedRFID.HasCCIBeenGenerated)
                return (null, null);

            var items = new List<TRMSItem>();

            if (shipment.Cargos == null)
                return (null, "There are no cargos in this shipment");

            var formDetailsResult = await GetNXPFormDetails(updatedRFID.NxpNumber, instCode);
            result.ErrorMessage += string.IsNullOrWhiteSpace(formDetailsResult.ErrorMessage)? "" : formDetailsResult.ErrorMessage;

            var cargoCount = shipment.Cargos.Count();
            TRMSShipment trmsShipment = null;
            if(formDetailsResult.Result != null)
            {
                var allFormShipments = formDetailsResult.Result.responseResult.shipments.OrderByDescending(x => x.createdAt);
                foreach(var shpmnt in allFormShipments)
                {
                    if (cargoCount != shpmnt.items.Count())
                        continue;
                    if( !shpmnt.items.Select(x => x.originalShipmentItemId)
                        .All(x => shipment.Cargos.Select(y => y.SplitShipmentItemId).Contains(x)))
                        continue;
                    //if( !shpmnt.items.All(x => shipment.Cargos.Where(a => a.SplitShipmentItemId == x.originalShipmentItemId).Any(b => b.Quantity == x.quantity)))
                    //    continue;
                    var shpmtCargos = shipment.Cargos;
                    bool matchUpCorrectly = true;
                    foreach (var trmsCargo in shpmnt.items)
                    {
                        var ashpmt = shpmtCargos.Where(a => a.SplitShipmentItemId == trmsCargo.originalShipmentItemId).FirstOrDefault(x => x.Quantity == trmsCargo.quantity);
                        if (ashpmt != null)
                        {
                            shpmtCargos.Remove(ashpmt);
                        }
                        else
                        {
                            matchUpCorrectly = false;
                        }
                    }
                    if (!matchUpCorrectly) continue;
                    trmsShipment = shpmnt;
                    break;
                }

                if (trmsShipment != null)
                {
                    var ncciResult = await RejectNonOilShipmentCCI(trmsShipment.shipmentNumber, instCode, updatedRFID.TaskEndRemark);
                    result.ErrorMessage += string.IsNullOrWhiteSpace(ncciResult.ErrorMessage) ? "" : ncciResult.ErrorMessage;
                    result.Result = ncciResult.Result;
                }
            }

            if (string.IsNullOrWhiteSpace(result.ErrorMessage))
            {
                updatedRFID.HasNCCIBeenGenerated = true;
                await _rfiRepo.Update(updatedRFID);
            }
            return result;
        }

        public async Task<(TRMSNXPShipmentDetailsResponse Result, string ErrorMessage)> SearchUploadAndApproveOilAndNonOilShipmentCCI(int shipmentId, string instCode, byte[] cci, string cciNumber)
        {
            (TRMSNXPShipmentDetailsResponse Result, string ErrorMessage) result = (null, "");
            var shipment = await _shipmentRepo.GetAll().FirstOrDefaultAsync(x => x.Id == shipmentId);
            var updatedRFID = await _rfiRepo.GetAll().Include(x => x.AssignedPIAUser).Include(x => x.AssignedByPIAUser).Include(x => x.Institution).Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync(x => x.Id == shipment.RFIDetailsId);

            if (updatedRFID.HasCCIBeenGenerated)
                return (null, null);

            var items = new List<TRMSItem>();

            if (shipment.Cargos == null)
                return (null, "There are no cargos in this shipment");
            
            var requestPayload = new TRMSShipmentApprovalCCIRequest
            {
                approved = "true",
                note = updatedRFID.TaskEndRemark,
                rejectionReasonCode = null,
                ciNumber = null,
                ciFileId = null,
                ciType = "CCI"
            };

            var formDetailsResult = await GetNXPFormDetails(updatedRFID.NxpNumber, instCode);
            result.ErrorMessage += string.IsNullOrWhiteSpace(formDetailsResult.ErrorMessage)? "" : formDetailsResult.ErrorMessage;

            var cargos = shipment.Cargos.Where(x => x.IsActive == true).ToList();
            TRMSShipment trmsShipment = null;
            if(formDetailsResult.Result != null)
            {
                var allFormShipments = formDetailsResult.Result.responseResult.shipments.OrderByDescending(x => x.createdAt);
                foreach(var shpmnt in allFormShipments)
                {
                    var cct = shpmnt.items.Count();
                    var cct1 = cargos.Count();
                    if (cargos.Count() != shpmnt.items.Count())
                        continue;
                    if( !shpmnt.items.Select(x => x.originalShipmentItemId)
                        .All(x => cargos.Select(y => y.SplitShipmentItemId).Contains(x)))
                        continue;
                    //if( !shpmnt.items.All(x => shipment.Cargos.Where(a => a.SplitShipmentItemId == x.originalShipmentItemId).All(b => b.Quantity == x.quantity)))
                    //    continue;
                    List<Cargo> shpmtCargos = new List<Cargo>();
                    foreach(var sc in cargos)
                    {
                        shpmtCargos.Add(sc);
                    }                    

                    bool matchUpCorrectly = true;
                    foreach (var trmsCargo in shpmnt.items)
                    {
                        var ashpmt = shpmtCargos.Where(a => a.SplitShipmentItemId == trmsCargo.originalShipmentItemId).FirstOrDefault(x => x.Quantity == trmsCargo.quantity);
                        if (ashpmt != null)
                        {
                            shpmtCargos.Remove(ashpmt);
                        }
                        else
                        {
                            matchUpCorrectly = false;
                        }
                    }
                    if(!matchUpCorrectly) continue;
                    trmsShipment = shpmnt;
                    //shipment.NESSLevyPaid = trmsShipment.nessLevyPaid;
                    //shipment.ExchangeRate = trmsShipment.exchangeRate;
                    break;
                }

                if (trmsShipment != null)
                {
                    if (cci != null)
                    {
                        var uploadResult = await UploadFileAttachment(cci, instCode, "CCI.pdf");
                        if (string.IsNullOrWhiteSpace(uploadResult.ErrorMessage))
                        {
                            requestPayload.ciNumber = cciNumber;
                            requestPayload.ciFileId = uploadResult.Result.responseResult.fileId;
                        }
                        else
                        {
                            result.ErrorMessage += uploadResult.ErrorMessage;
                        }
                    }

                    var cciResult = await ApproveOilAndNonOilShipmentCCI(trmsShipment.shipmentNumber, instCode, requestPayload);
                    result.ErrorMessage += string.IsNullOrWhiteSpace(cciResult.ErrorMessage) ? "" : cciResult.ErrorMessage;
                    result.Result = cciResult.Result;

                    if (string.IsNullOrWhiteSpace(result.ErrorMessage))
                    {
                        shipment.IsApproved = true;
                        shipment.HasLeftWorkflow = true;
                        shipment.CCIIssuanceDate = DateTime.Now;
                        updatedRFID.HasCCIBeenGenerated = true;
                        updatedRFID.AssignedPIAUserId = null;
                        updatedRFID.TaskStatus = nameof(WorkflowStatus.APPROVED);
                        await _shipmentRepo.Update(shipment);
                        await _rfiRepo.Update(updatedRFID);
                    }
                }
                else
                {
                    throw new Exception("Could not find shipment");
                }
            }
            return result;
        }

        public async Task<bool> CheckAndUpdateTRMSStatusForAllItemsAsync(string instCode)
        {
            var rfis = await _rfiRepo.GetAll().Where(x => new List<string> { nameof(WorkflowStatus.EXPORTER), nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT) }.Contains(x.TaskStatus) && x.IsActive && x.IsInspectionReport).ToListAsync();
            if(rfis != null && rfis.Count > 0)
            {
                foreach(var rfi in rfis)
                {
                    var response = await GetSummaryPendingNXPForms(SummaryNXPType.PENDING, instCode, search: rfi.NxpNumber);
                    if(response.Result != null && response.Result.responseResult?.content != null)
                    {
                        if(response.Result.responseResult.content.Count == 1)
                        {
                            if(response.Result.responseResult.content.First().statusCode == "PIA_REVIEWER")
                            {
                                rfi.NxpStatus = "PIA_REVIEWER";
                                rfi.TaskStatus = nameof(WorkflowStatus.PENDING);
                                await _rfiRepo.Update(rfi);
                                return true;
                            }
                            if(response.Result.responseResult.content.First().statusCode == "PIA_REVIEWER_CERTIFICATE")
                            {
                                rfi.NxpStatus = "PIA_REVIEWER_CERTIFICATE";
                                await _rfiRepo.Update(rfi);
                            }
                        }
                    }
                }
            }
            return false;
        }

        public async Task<bool?> CheckAndUpdateTRMSStatusAsync(string instCode, string nxp)
        {
            var response = await GetSummaryPendingNXPForms(SummaryNXPType.PENDING, instCode, search: nxp);
            if (response.Result != null && response.Result.responseResult?.content != null)
            {
                if (response.Result.responseResult.content.Count == 1)
                {
                    if (response.Result.responseResult.content.First().statusCode == "PIA_REVIEWER")
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return null;
        }

        public async Task<(decimal totalQuantity, decimal usedQuantity)> GetRemainingQuantityForSpecifiedCargoOnTrmsAsync(int splitShipmentId, string nxp, string instCode)
        {
            var response = await GetNXPFormDetails(nxp, instCode);
            if (response.Result != null)
            {
                decimal? totalOriginalQuantity = response.Result.responseResult?.initialShipment?
                    .items?.FirstOrDefault(x => x.id == splitShipmentId)?.exporterQuantity;
                decimal? totalSumOfQuantitiesInExistingShipments = response.Result.responseResult?.shipments?
                    .SelectMany(x => x.items)?.Where(x => x.originalShipmentItemId == splitShipmentId)?.Sum(x => x.quantity);
                if (totalOriginalQuantity == null || totalOriginalQuantity == 0)
                    throw new Exception("Could not fetch exporterQuantity from TRMS, kindly reselect the cargo");
                totalSumOfQuantitiesInExistingShipments = totalSumOfQuantitiesInExistingShipments ?? 0;
                //var remainingQuantity = totalOriginalQuantity - totalSumOfQuantitiesInExistingShipments;
                return (totalOriginalQuantity.Value, totalSumOfQuantitiesInExistingShipments.Value);
            }
            throw new Exception("Could not fetch exporterQuantity from TRMS, kindly reselect the cargo");
        }

        public async Task CheckAndUpdateTRMSDetailsStatusForAllItemsAsync(string instCode)
        {
            var rfis = await _rfiRepo.GetAll().Where(x => new List<string> { nameof(WorkflowStatus.EXPORTER), nameof(WorkflowStatus.AWAITING_NESSLEVY_PAYMENT) }.Contains(x.TaskStatus) && x.IsActive && x.IsInspectionReport && x.InstitutionCode == instCode).ToListAsync();
            if(rfis != null && rfis.Count > 0)
            {
                foreach(var rfi in rfis)
                {
                    var response = await GetNXPFormDetails(rfi.NxpNumber, instCode);
                    if(response.Result != null)
                    {
                        if (response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt).FirstOrDefault()?.statusCode == "PIA_REVIEWER")
                        {
                            rfi.NxpStatus = "PIA_REVIEWER";
                            rfi.TaskStatus = nameof(WorkflowStatus.PENDING);
                            await _rfiRepo.Update(rfi);
                        }
                        else if (!string.IsNullOrWhiteSpace(response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt).FirstOrDefault()?.statusCode))
                        {
                            rfi.NxpStatus = response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt).FirstOrDefault()?.statusCode;
                            await _rfiRepo.Update(rfi);

                            var shipment = await _shipmentRepo.GetAll().Include(x => x.Cargos).FirstOrDefaultAsync(x => x.RFIDetailsId == rfi.Id && x.IsActive);
                            var allFormShipments = response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt);
                            foreach (var shpmnt in allFormShipments)
                            {
                                if (shipment.Cargos.Count() != shpmnt.items.Count())
                                    continue;
                                if (!shpmnt.items.Select(x => x.originalShipmentItemId)
                                    .All(x => shipment.Cargos.Select(y => y.SplitShipmentItemId).Contains(x)))
                                    continue;
                                //if (!shpmnt.items.All(x => shipment.Cargos.Where(a => a.SplitShipmentItemId == x.originalShipmentItemId).All(b => b.Quantity == x.quantity)))
                                //    continue;
                                List<Cargo> shpmtCargos = new List<Cargo>();
                                foreach (var sc in shipment.Cargos)
                                {
                                    shpmtCargos.Add(sc);
                                }

                                bool matchUpCorrectly = true;
                                foreach (var trmsCargo in shpmnt.items)
                                {
                                    var ashpmt = shpmtCargos.Where(a => a.SplitShipmentItemId == trmsCargo.originalShipmentItemId).FirstOrDefault(x => x.Quantity == trmsCargo.quantity);
                                    if (ashpmt != null)
                                    {
                                        shpmtCargos.Remove(ashpmt);
                                    }
                                    else
                                    {
                                        matchUpCorrectly = false;
                                    }
                                }
                                if (!matchUpCorrectly) continue;
                                shipment.NESSLevyPaid = shpmnt.nessLevyPaid;
                                shipment.ExchangeRate = shpmnt.exchangeRate;
                                await _shipmentRepo.Update(shipment);
                                break;
                            }
                        }
                        //else
                        //{
                        //    if (!string.IsNullOrWhiteSpace(response.Result.responseResult?.statusCode))
                        //    {
                        //        rfi.NxpStatus = response.Result.responseResult?.statusCode;
                        //        await _rfiRepo.Update(rfi);
                        //    }
                        //}
                    }
                }
            }
        }

        public async Task UpdateTRMSStatusAsync(string instCode, RFIDetails rfi)
        {
            var response = await GetNXPFormDetails(rfi.NxpNumber, instCode);

            if (!string.IsNullOrWhiteSpace(response.ErrorMessage)) 
            {
                throw new Exception(response.ErrorMessage);
            }
            if (response.Result != null)
            {
                if (!string.IsNullOrWhiteSpace(response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt).FirstOrDefault()?.statusCode))
                {
                    rfi.NxpStatus = response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt).FirstOrDefault()?.statusCode;
                    
                    var shipment = await _shipmentRepo.GetAll().Include(x => x.Cargos).FirstOrDefaultAsync(x => x.RFIDetailsId == rfi.Id && x.IsActive);
                    var cargos = shipment.Cargos.Where(x => x.IsActive == true).ToList();
                    var allFormShipments = response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt);
                    foreach (var shpmnt in allFormShipments)
                    {
                        if (cargos.Count() != shpmnt.items.Count())
                            continue;
                        if (!shpmnt.items.Select(x => x.originalShipmentItemId)
                            .All(x => cargos.Select(y => y.SplitShipmentItemId).Contains(x)))
                            continue;
                        //if (!shpmnt.items.All(x => shipment.Cargos.Where(a => a.SplitShipmentItemId == x.originalShipmentItemId).All(b => b.Quantity == x.quantity)))
                        //    continue;
                        List<Cargo> shpmtCargos = new List<Cargo>();
                        foreach (var sc in cargos)
                        {
                            shpmtCargos.Add(sc);
                        }

                        bool matchUpCorrectly = true;
                        foreach (var trmsCargo in shpmnt.items)
                        {
                            var ashpmt = shpmtCargos.Where(a => a.SplitShipmentItemId == trmsCargo.originalShipmentItemId).FirstOrDefault(x => x.Quantity == trmsCargo.quantity);
                            if (ashpmt != null)
                            {
                                shpmtCargos.Remove(ashpmt);
                            }
                            else
                            {
                                matchUpCorrectly = false;
                            }
                        }
                        if (!matchUpCorrectly) continue;
                        shipment.NESSLevyPaid = shpmnt.nessLevyPaid;
                        shipment.ExchangeRate = shpmnt.exchangeRate;
                        await _shipmentRepo.Update(shipment);
                        break;
                    }
                    await _rfiRepo.Update(rfi);
                }
                else if (response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt).FirstOrDefault()?.statusCode == "PIA_REVIEWER")
                {
                    rfi.NxpStatus = "PIA_REVIEWER";
                    rfi.TaskStatus = "PENDING";
                    await _rfiRepo.Update(rfi);
                }
            }
        }

        public async Task<bool?> CheckForPIA_REVIEWERStatusOnTrmsAsync(string instCode, string nxp)
        {
            var response = await GetNXPFormDetails(nxp, instCode);

            //var xx = response.Result.responseResult?.shipments;
            //var xxx = response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt).FirstOrDefault()?.statusCode;
            var rfi = await _rfiRepo.GetAll().AsNoTracking().Where(x => x.NxpNumber == nxp && x.IsInspectionReport && x.IsActive).OrderByDescending(x => x.CreatedDate)
            .Include(x => x.Shipments).ThenInclude(x => x.Cargos).FirstOrDefaultAsync();
            var shipment = rfi.Shipments.Where(x => x.IsActive && x.HasLeftWorkflow == false && x.IsInspectionReport).FirstOrDefault();

            if (response.Result != null)
            {
                //Check if trms response is empty, if so compare top NXP status 
                if (response.Result.responseResult?.shipments == null || response.Result.responseResult?.shipments?.Length == 0)
                {
                    return response.Result.responseResult?.statusCode == "PIA_REVIEWER";
                }
                //check for the matched shipment on trms and compare shipment status else compare top NXP status
                if (shipment != null)
                {
                    var allFormShipments = response.Result.responseResult?.shipments.OrderByDescending(x => x.createdAt);
                    TRMSShipment matchedShipment = null;
                    foreach (var shpmnt in allFormShipments)
                    {
                        if (shipment.Cargos.Count() != shpmnt.items.Count())
                            continue;
                        if (!shpmnt.items.Select(x => x.originalShipmentItemId)
                            .All(x => shipment.Cargos.Select(y => y.SplitShipmentItemId).Contains(x)))
                            continue;                        
                        List<Cargo> shpmtCargos = new List<Cargo>();
                        foreach (var sc in shipment.Cargos)
                        {
                            shpmtCargos.Add(sc);
                        }

                        bool matchUpCorrectly = true;
                        foreach (var trmsCargo in shpmnt.items)
                        {
                            var ashpmt = shpmtCargos.Where(a => a.SplitShipmentItemId == trmsCargo.originalShipmentItemId).FirstOrDefault(x => x.Quantity == trmsCargo.quantity);
                            if (ashpmt != null)
                            {
                                shpmtCargos.Remove(ashpmt);
                            }
                            else
                            {
                                matchUpCorrectly = false;
                            }
                        }
                        if (!matchUpCorrectly) continue;
                        matchedShipment = shpmnt;
                        break;
                    }
                    if(matchedShipment != null)
                    {
                        return matchedShipment.statusCode == "PIA_REVIEWER";
                    }
                    else
                    {
                        return response.Result.responseResult?.statusCode == "PIA_REVIEWER";
                    }
                }
            }
            return null;
        }
    }
}
