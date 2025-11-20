using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PIA_Model.Helper.TRMS;
using PIA_Model.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;

namespace PIA_Model.Services.Tests
{
    [TestClass()]
    public class TRMSServiceTests
    {
        private readonly IConfiguration _configuration;

        private readonly TRMSServiceOptions _options;

        public TRMSServiceTests()
        {
            _configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

            _options = new TRMSServiceOptions
            {
                Username = _configuration["TRMS:Username"],
                Password = _configuration["TRMS:Password"],
                FormUsername = _configuration["TRMS:FormUsername"],
                FormPassword = _configuration["TRMS:FormPassword"],
                GrantType = _configuration["TRMS:Grant_type"],
                BaseUrl = _configuration["TRMS:BaseUrl"],
                AccessTokenRequestURI = _configuration["TRMS:AccessTokenRequestURI"],
                PendingNxpFormsRequestURI = _configuration["TRMS:PendingNxpFormsRequestURI"],
                ProcessedNxpFormsRequestURI = _configuration["TRMS:ProcessedNxpFormsRequestURI"],
                NxpFormDetailsRequestURI = _configuration["TRMS:NxpFormDetailsRequestURI"],
                OilPIAReviewerApproveOrRejectURI = _configuration["TRMS:OilPIAReviewerApproveOrRejectURI"],
                NonOilPIAReviewerApproveOrRejectURI = _configuration["TRMS:NonOilPIAReviewerApproveOrRejectURI"],
                PendingShipmentsRequestURI = _configuration["TRMS:PendingShipmentsRequestURI"],
                NxpShipmentDetailsRequestURI = _configuration["TRMS:NxpShipmentDetailsRequestURI"],
                ApproveWithCCIRequestURI = _configuration["TRMS:ApproveWithCCIRequestURI"],
                RejectWithNCCIRequestURI = _configuration["TRMS:RejectWithNCCIRequestURI"],
                FileUploadRequestURI = _configuration["TRMS:FileUploadRequestURI"],
                ViewFileRequestURI = _configuration["TRMS:ViewFileRequestURI"],
                DownloadFileRequestURI = _configuration["TRMS:DownloadFileRequestURI"],
                RejectionReasonsRequestURI = _configuration["TRMS:RejectionReasonsRequestURI"],
                MaxFileSize = Convert.ToInt32(_configuration["TRMS:MaxFileSize"])
            };
        }


        [TestMethod()]
        public void SearchUploadAndApproveOilAndNonOilShipmentCCITest()
        {
            Assert.Fail();
        }
    }
}
