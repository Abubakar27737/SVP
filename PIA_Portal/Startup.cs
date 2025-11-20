using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PIA_Model.Contexts;
using PIA_Model.Helper.TRMS;
using PIA_Model.Models;
using PIA_Model.Repos;
using PIA_Model.Services;
using PIA_Model.Services.EmailService;
using PIA_Model.Services.PermissionsHelper;
using PIA_Model.Services.ThemeService;
using Sentry;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace PIA_Portal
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
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddHttpContextAccessor();

            services.AddDbContext<PIADbContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"), opt => opt.EnableRetryOnFailure()));

            services.AddIdentity<PIAUser, PIARole>()
                .AddEntityFrameworkStores<PIADbContext>()
                .AddDefaultTokenProviders();
                //.AddClaimsPrincipalFactory<MyUserClaimsPrincipalFactory>();


            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1)
                .AddRazorPagesOptions(options =>
                {
                    options.AllowAreas = true;
                    //options.Conventions.AuthorizeAreaFolder("Identity", "/Account/Manage");
                    //options.Conventions.AuthorizeAreaPage("Identity", "/Account/Logout");
                });

            services.Configure<IdentityOptions>(options =>
            {
                // Password settings.
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;

                // Lockout settings.
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(12);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings.
                options.User.AllowedUserNameCharacters =
                "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;
            });

            services.ConfigureApplicationCookie(options =>
            {
                // Cookie settings
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(1500);

                options.LoginPath = $"/Identity/Account/Login";
                options.LogoutPath = $"/Identity/Account/Logout";
                options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
                options.SlidingExpiration = true;
            });

            services.AddAntiforgery(o => o.HeaderName = "XSRF-TOKEN");
            services.AddLogging();
            services.AddScoped<IMyPrefferedTheme, MyPrefferedTheme>();

            services.AddTransient<IEmailSender, AWSEmailSender>();
            services.AddTransient<SendGridEmailService>();
            services.AddTransient<AWSEmailSender>();
            services.Configure<MailKitEmailSenderOptions>(options =>
            {
                options.Host_Address = Configuration["Email:SendinBlue:MailKit:SMTP:Address"];
                options.Host_Port = Convert.ToInt32(Configuration["Email:SendinBlue:MailKit:SMTP:Port"]);
                options.Host_Username = Configuration["Email:SendinBlue:MailKit:SMTP:Account"];
                options.Host_Password = Configuration["Email:SendinBlue:MailKit:SMTP:Password"];
                options.Sender_EMail = Configuration["Email:SendinBlue:MailKit:SMTP:SenderEmail"];
                options.Sender_Name = Configuration["Email:SendinBlue:MailKit:SMTP:SenderName"];
            });

            services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromDays(1);
            });

            services.AddScoped<IAuthorizationHandler, PermissionHandler>();
            services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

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
            services.AddScoped<IRegulatorCertificateVerificationRepo, RegulatorCertificateVerificationRepo>();
            services.AddScoped<IWorkflowCommunicationRepo, WorkflowCommunicationRepo>();
            services.AddScoped<IContainerRepo, ContainerRepo>();
            services.AddScoped<ICargoRepo, CargoRepo>();
            services.AddScoped<ICountryRepo, CountryRepo>();
            services.AddScoped<IContainerTypeRepo, ContainerTypeRepo>();
            services.AddScoped<ITRMSRejectionReasonRepo, TRMSRejectionReasonRepo>();

            services.AddScoped<IUserManagementService, UserManagementService>();
            services.AddScoped<IRFIDetailsService, RFIDetailsService>();
            services.AddScoped<IApplicationVariableService, ApplicationVariableService>();
            services.AddScoped<IInstitutionService, InstitutionService>();
            services.AddScoped<IInstitutionTypeService, InstitutionTypeService>();
            services.AddScoped<IInspectionAttachmentService, InspectionAttachmentService>();
            services.AddScoped<IInspectionAttachmentTypeService, InspectionAttachmentTypeService>();
            services.AddScoped<ICargoTypeService, CargoTypeService>();
            services.AddScoped<ICargoTypeRegulatorService, CargoTypeRegulatorService>();
            services.AddScoped<IShipmentService, ShipmentService>();
            services.AddScoped<IRegulatorCertificateVerificationService, RegulatorCertificateVerificationService>();
            services.AddScoped<IAuditTrailService, AuditTrailService>();
            services.AddScoped<ITerminalService, TerminalService>();
            services.AddScoped<IActualCargoQuantityService, ActualCargoQuantityService>();
            services.AddScoped<IQualityGradeService, QualityGradeService>();
            services.AddScoped<IRegulatorCertificateVerificationService, RegulatorCertificateVerificationService>();
            services.AddScoped<IRegulatorService, RegulatorService>();
            services.AddScoped<IContainerService, ContainerService>();
            services.AddScoped<IWorkflowCommunicationService, WorkflowCommunicationService>();
            services.AddScoped<IFxRequestService, FxRequestService>();

            services.AddScoped<TRMSService>();
            services.Configure<TRMSServiceOptions>(options =>
            {
                options.Username = Configuration["TRMS:Username"];
                options.Password = Configuration["TRMS:Password"];
                options.FormUsername = Configuration["TRMS:FormUsername"];
                options.FormPassword = Configuration["TRMS:FormPassword"];
                options.TRMSAdminUsername = Configuration["TRMS:TRMSAdminUsername"];
                options.TRMSAdminPassword = Configuration["TRMS:TRMSAdminPassword"];
                options.GrantType = Configuration["TRMS:Grant_type"];
                options.BaseUrl = Configuration["TRMS:BaseUrl"];
                options.AdminBaseUrl = Configuration["TRMS:AdminBaseUrl"];
                options.AccessTokenRequestURI = Configuration["TRMS:AccessTokenRequestURI"];
                options.PendingNxpFormsRequestURI = Configuration["TRMS:PendingNxpFormsRequestURI"];
                options.ProcessedNxpFormsRequestURI = Configuration["TRMS:ProcessedNxpFormsRequestURI"];
                options.AdminCurrencyRequestURI = Configuration["TRMS:AdminCurrencyRequestURI"];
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

            services.AddHttpClient("TRMSAdmin", httpClient =>
            {
                httpClient.BaseAddress = new Uri(Configuration["TRMS:AdminBaseUrl"]);
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseAuthentication();
            //app.Use(async (context, next) => {
            //    if (context.User != null && context.User.Identity.IsAuthenticated)
            //    {
            //        // add claims here 
            //        context.User.Identities.FirstOrDefault().AddClaim(new Claim("your claim", "your field"));
            //    }
            //    await next();
            //});

            app.UseSentryTracing();
            SentrySdk.CaptureMessage("Hello Sentry");

            app.UseMvc();
        }
    }
}
