using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PIA_Model.Contexts;
using PIA_Model.Helper.TRMS;
using PIA_Model.Repos;
using PIA_Model.Services;
using SVP_APIs.Authorization;
using SVP_APIs.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SVP_APIs
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
            services.AddLogging();

            services.AddHttpContextAccessor();

            services.AddDbContext<PIADbContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"), opt => opt.EnableRetryOnFailure()));

            services.AddScoped<IJwtUtils, JwtUtils>();
            services.AddScoped<IUserService, UserService>();

            services.AddScoped(typeof(IRepo<>), typeof(BaseRepo<>));

            services.AddScoped<IApplicationVariableRepo, ApplicationVariableRepo>();
            services.AddScoped<IRFIDetailsRepo, RFIDetailsRepo>();
            services.AddScoped<IInstitutionRepo, InstitutionRepo>();
            services.AddScoped<IInstitutionTypeRepo, InstitutionTypeRepo>();
            services.AddScoped<IInspectionAttachmentRepo, InspectionAttachmentRepo>();
            services.AddScoped<IInspectionAttachmentTypeRepo, InspectionAttachmentTypeRepo>();
            services.AddScoped<ICargoTypeRepo, CargoTypeRepo>();
            services.AddScoped<ICargoTypeRegulatorRepo, CargoTypeRegulatorRepo>();
            services.AddScoped<IShipmentRepo, ShipmentRepo>();
            services.AddScoped<IRegulatorCertificateVerificationRepo, RegulatorCertificateVerificationRepo>();
            services.AddScoped<IRegulatorRepo, RegulatorRepo>();
            services.AddScoped<IAuditTrailRepo, AuditTrailRepo>();
            services.AddScoped<ITerminalRepo, TerminalRepo>();
            services.AddScoped<IActualCargoQuantityRepo, ActualCargoQuantityRepo>();
            services.AddScoped<IQualityGradeRepo, QualityGradeRepo>();
            services.AddScoped<IWorkflowCommunicationRepo, WorkflowCommunicationRepo>();
            services.AddScoped<IContainerRepo, ContainerRepo>();
            services.AddScoped<ICargoRepo, CargoRepo>();
            services.AddScoped<ICountryRepo, CountryRepo>();
            services.AddScoped<IContainerTypeRepo, ContainerTypeRepo>();
            services.AddScoped<ITRMSRejectionReasonRepo, TRMSRejectionReasonRepo>();
            services.AddScoped<TRMSService>();

            services.Configure<TRMSServiceOptions>(options =>
            {
                options.Username = Configuration["TRMS:Username"];
                options.Password = Configuration["TRMS:Password"];
                options.FormUsername = Configuration["TRMS:FormUsername"];
                options.FormPassword = Configuration["TRMS:FormPassword"];
                options.GrantType = Configuration["TRMS:Grant_type"];
                options.BaseUrl = Configuration["TRMS:BaseUrl"];
                options.AccessTokenRequestURI = Configuration["TRMS:AccessTokenRequestURI"];
                options.PendingNxpFormsRequestURI = Configuration["TRMS:PendingNxpFormsRequestURI"];
                options.ProcessedNxpFormsRequestURI = Configuration["TRMS:ProcessedNxpFormsRequestURI"];
                options.NxpFormDetailsRequestURI = Configuration["TRMS:NxpFormDetailsRequestURI"];
                options.OilPIAReviewerApproveOrRejectURI = Configuration["TRMS:OilPIAReviewerApproveOrRejectURI"];
                options.NonOilPIAReviewerApproveOrRejectURI = Configuration["TRMS:NonOilPIAReviewerApproveOrRejectURI"];
                options.PendingShipmentsRequestURI = Configuration["TRMS:PendingShipmentsRequestURI"];
                options.NxpShipmentDetailsRequestURI = Configuration["TRMS:NxpShipmentDetailsRequestURI"];
                options.ApproveWithCCIRequestURI = Configuration["TRMS:ApproveWithCCIRequestURI"];
                options.RejectWithNCCIRequestURI = Configuration["TRMS:RejectWithNCCIRequestURI"];
                options.FileUploadRequestURI = Configuration["TRMS:FileUploadRequestURI"];
                options.ViewFileRequestURI = Configuration["TRMS:ViewFileRequestURI"];
                options.DownloadFileRequestURI = Configuration["TRMS:DownloadFileRequestURI"];
                options.RejectionReasonsRequestURI = Configuration["TRMS:RejectionReasonsRequestURI"];
                options.MaxFileSize = Convert.ToInt32(Configuration["TRMS:MaxFileSize"]);
            });

            services.AddHttpClient("TRMS", httpClient =>
            {
                httpClient.BaseAddress = new Uri(Configuration["TRMS:BaseUrl"]);
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                app.UseHsts();
            }

            // global cors policy
            app.UseCors(x => x
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseMvc();
        }
    }
}
