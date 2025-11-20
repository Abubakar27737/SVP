using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PIA_Model.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "PIA");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "PIA",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    Name = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    InWorkflow = table.Column<bool>(nullable: false),
                    ExternalOnly = table.Column<bool>(nullable: false),
                    ParentId = table.Column<string>(nullable: true),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                schema: "PIA",
                columns: table => new
                {
                    Id = table.Column<string>(nullable: false),
                    UserName = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                    Email = table.Column<string>(maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(nullable: false),
                    PasswordHash = table.Column<string>(nullable: true),
                    SecurityStamp = table.Column<string>(nullable: true),
                    ConcurrencyStamp = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                    LockoutEnabled = table.Column<bool>(nullable: false),
                    AccessFailedCount = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    EmployeeId = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    Department = table.Column<string>(nullable: true),
                    InstitutionCode = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    LastModifiedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    IsInternalUser = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    LastDateModified = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PIAPermission",
                schema: "PIA",
                columns: table => new
                {
                    SEQ_ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    MaxLevel = table.Column<int>(nullable: true),
                    Actionable = table.Column<bool>(nullable: false),
                    IsWorkflowActivated = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIAPermission", x => x.SEQ_ID);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                schema: "PIA",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "PIA",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationVariable",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    VariableName = table.Column<string>(nullable: true),
                    Category = table.Column<string>(nullable: true),
                    Type = table.Column<string>(nullable: true),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationVariable", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationVariable_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationVariable_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "PIA",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(nullable: false),
                    ClaimType = table.Column<string>(nullable: true),
                    ClaimValue = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "PIA",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(nullable: false),
                    ProviderKey = table.Column<string>(nullable: false),
                    ProviderDisplayName = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "PIA",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    RoleId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "PIA",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "PIA",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    LoginProvider = table.Column<string>(nullable: false),
                    Name = table.Column<string>(nullable: false),
                    Value = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuditTrail",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<string>(nullable: true),
                    AccessedModule = table.Column<string>(nullable: true),
                    OldValue = table.Column<string>(nullable: true),
                    NewValue = table.Column<string>(nullable: true),
                    ActivityDetail = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditTrail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditTrail_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditTrail_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditTrail_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CargoType",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    HsCode = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargoType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CargoType_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CargoType_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContainerType",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContainerType", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ContainerType_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContainerType_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Country_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Country_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InspectionAttachmentType",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionAttachmentType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionAttachmentType_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionAttachmentType_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionType",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstitutionType_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstitutionType_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Regulator",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regulator", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Regulator_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Regulator_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PIARolePermission",
                schema: "PIA",
                columns: table => new
                {
                    SEQ_ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(nullable: true),
                    PermissionId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIARolePermission", x => x.SEQ_ID);
                    table.ForeignKey(
                        name: "FK_PIARolePermission_PIAPermission_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "PIA",
                        principalTable: "PIAPermission",
                        principalColumn: "SEQ_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PIARolePermission_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "PIA",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PIAWorkFlow",
                schema: "PIA",
                columns: table => new
                {
                    SEQ_ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RoleId = table.Column<string>(nullable: true),
                    PermissionId = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    LevelNumber = table.Column<int>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateModified = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIAWorkFlow", x => x.SEQ_ID);
                    table.ForeignKey(
                        name: "FK_PIAWorkFlow_PIAPermission_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "PIA",
                        principalTable: "PIAPermission",
                        principalColumn: "SEQ_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PIAWorkFlow_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "PIA",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityGrade",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Quality = table.Column<string>(nullable: true),
                    CargoTypeId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityGrade", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityGrade_CargoType_CargoTypeId",
                        column: x => x.CargoTypeId,
                        principalSchema: "PIA",
                        principalTable: "CargoType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QualityGrade_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityGrade_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Terminal",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CountryID = table.Column<int>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Terminal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Terminal_Country_CountryID",
                        column: x => x.CountryID,
                        principalSchema: "PIA",
                        principalTable: "Country",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Terminal_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Terminal_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Institution",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    InstitutionCode = table.Column<string>(maxLength: 15, nullable: false),
                    Address = table.Column<string>(maxLength: 250, nullable: true),
                    Name = table.Column<string>(maxLength: 250, nullable: true),
                    ShortName = table.Column<string>(maxLength: 3, nullable: true),
                    InstitutionTypeId = table.Column<int>(nullable: false),
                    Email = table.Column<string>(maxLength: 250, nullable: true),
                    PhoneNumber = table.Column<string>(maxLength: 250, nullable: true),
                    LastRFINumber = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Institution", x => x.InstitutionCode);
                    table.ForeignKey(
                        name: "FK_Institution_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Institution_InstitutionType_InstitutionTypeId",
                        column: x => x.InstitutionTypeId,
                        principalSchema: "PIA",
                        principalTable: "InstitutionType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Institution_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CargoTypeRegulator",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    CargoTypeId = table.Column<int>(nullable: false),
                    RegulatorId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargoTypeRegulator", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CargoTypeRegulator_CargoType_CargoTypeId",
                        column: x => x.CargoTypeId,
                        principalSchema: "PIA",
                        principalTable: "CargoType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CargoTypeRegulator_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CargoTypeRegulator_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CargoTypeRegulator_Regulator_RegulatorId",
                        column: x => x.RegulatorId,
                        principalSchema: "PIA",
                        principalTable: "Regulator",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProcessFlow",
                schema: "PIA",
                columns: table => new
                {
                    SEQ_ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    WorkFlowId = table.Column<int>(nullable: false),
                    CaseId = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    IsOpen = table.Column<bool>(nullable: false),
                    Subject = table.Column<string>(nullable: true),
                    Comment = table.Column<string>(nullable: true),
                    FileLocation = table.Column<string>(nullable: true),
                    DateAndTime = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessFlow", x => x.SEQ_ID);
                    table.ForeignKey(
                        name: "FK_ProcessFlow_PIAWorkFlow_WorkFlowId",
                        column: x => x.WorkFlowId,
                        principalSchema: "PIA",
                        principalTable: "PIAWorkFlow",
                        principalColumn: "SEQ_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RFIDetails",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    NXPNumber = table.Column<string>(nullable: true),
                    HasCCIBeenGenerated = table.Column<bool>(nullable: false),
                    NXPStatus = table.Column<string>(nullable: true),
                    NXPExpiryPeriod = table.Column<decimal>(nullable: true),
                    NXPCreationDate = table.Column<long>(nullable: true),
                    RFINumber = table.Column<string>(nullable: true),
                    ExporterName = table.Column<string>(nullable: true),
                    ExporterAddress = table.Column<string>(nullable: true),
                    ConsigneeName = table.Column<string>(nullable: true),
                    ConsigneeAddress = table.Column<string>(nullable: true),
                    ConsigneeEmailAddress = table.Column<string>(nullable: true),
                    ConsigneePhoneNumber = table.Column<string>(nullable: true),
                    TotalFOBExporter = table.Column<decimal>(nullable: true),
                    Quantity = table.Column<decimal>(nullable: true),
                    InspectionOfficerAppraisal = table.Column<string>(nullable: true),
                    DocumentationOfficerAppraisal = table.Column<string>(nullable: true),
                    HasCompletedRFIFormRegistration = table.Column<bool>(nullable: false),
                    HasSplitShipments = table.Column<bool>(nullable: false),
                    HasSplitShipmentsFinished = table.Column<bool>(nullable: false),
                    ExportTerminal = table.Column<string>(nullable: true),
                    VesselIMONumber = table.Column<string>(nullable: true),
                    VesselName = table.Column<string>(nullable: true),
                    LoadingReferenceNumber = table.Column<string>(nullable: true),
                    ShippingAgent = table.Column<string>(nullable: true),
                    ShippingDate = table.Column<DateTime>(nullable: true),
                    RegistryPort = table.Column<string>(nullable: true),
                    DischargePoint = table.Column<string>(nullable: true),
                    ExportRepresentativeName = table.Column<string>(nullable: true),
                    ExportRepresentativePosition = table.Column<string>(nullable: true),
                    ModeofTransportation = table.Column<string>(nullable: true),
                    PreLiftingDate = table.Column<DateTime>(nullable: true),
                    PreLiftingMeetingDate = table.Column<DateTime>(nullable: true),
                    ExpectedInspectionDate = table.Column<DateTime>(nullable: true),
                    InspectionDate = table.Column<DateTime>(nullable: true),
                    Is_IP_ASTM_Standards_Applied = table.Column<bool>(nullable: false),
                    ImporterName = table.Column<string>(nullable: true),
                    ImporterAddress = table.Column<string>(nullable: true),
                    AssignedPIAUserId = table.Column<string>(nullable: true),
                    AssignedByUserId = table.Column<string>(nullable: true),
                    TaskStatus = table.Column<string>(nullable: true),
                    InstitutionCode = table.Column<string>(nullable: true),
                    TaskEndRemark = table.Column<string>(nullable: true),
                    IsInspectionReport = table.Column<bool>(nullable: false),
                    InspectionVesselName = table.Column<string>(nullable: true),
                    TerminalId = table.Column<int>(nullable: true),
                    VesselAgent = table.Column<string>(nullable: true),
                    Consignor = table.Column<string>(nullable: true),
                    Consignee = table.Column<string>(nullable: true),
                    BillOfLadingDate = table.Column<string>(nullable: true),
                    BillOfLadingNo = table.Column<string>(nullable: true),
                    Destination = table.Column<string>(nullable: true),
                    CommencementDate = table.Column<DateTime>(nullable: true),
                    CompletionDate = table.Column<DateTime>(nullable: true),
                    CommencedLoadingDate = table.Column<DateTime>(nullable: true),
                    CompletedLoadingDate = table.Column<DateTime>(nullable: true),
                    SailingDate = table.Column<DateTime>(nullable: true),
                    GrossVolume = table.Column<decimal>(nullable: true),
                    NetVolume = table.Column<decimal>(nullable: true),
                    GrossWeight = table.Column<decimal>(nullable: true),
                    NetWeight = table.Column<decimal>(nullable: true),
                    GrossAPI = table.Column<decimal>(nullable: true),
                    NetAPI = table.Column<decimal>(nullable: true),
                    GrossSpecificGravity = table.Column<decimal>(nullable: true),
                    NetSpecificGravity = table.Column<decimal>(nullable: true),
                    BS_W = table.Column<string>(nullable: true),
                    RCNumber = table.Column<string>(nullable: true),
                    DesignatedBank = table.Column<string>(nullable: true),
                    ProcessingBank = table.Column<string>(nullable: true),
                    CurrencyCode = table.Column<string>(nullable: true),
                    CurrencySellRate = table.Column<decimal>(nullable: true),
                    InvoiceNumber = table.Column<string>(nullable: true),
                    InvoiceDate = table.Column<DateTime>(nullable: true),
                    TotalInvoiceValue = table.Column<decimal>(nullable: true),
                    NESSLevy = table.Column<decimal>(nullable: true),
                    FreightCharges = table.Column<decimal>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RFIDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RFIDetails_AspNetUsers_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RFIDetails_AspNetUsers_AssignedPIAUserId",
                        column: x => x.AssignedPIAUserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RFIDetails_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RFIDetails_Institution_InstitutionCode",
                        column: x => x.InstitutionCode,
                        principalSchema: "PIA",
                        principalTable: "Institution",
                        principalColumn: "InstitutionCode",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RFIDetails_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RFIDetails_Terminal_TerminalId",
                        column: x => x.TerminalId,
                        principalSchema: "PIA",
                        principalTable: "Terminal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActualCargoQuantity",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RFIDetailsId = table.Column<int>(nullable: false),
                    CargoQuantity = table.Column<decimal>(nullable: true),
                    CargoName = table.Column<string>(nullable: true),
                    CargoType = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActualCargoQuantity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActualCargoQuantity_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActualCargoQuantity_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActualCargoQuantity_RFIDetails_RFIDetailsId",
                        column: x => x.RFIDetailsId,
                        principalSchema: "PIA",
                        principalTable: "RFIDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Shipment",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RFIDetailsId = table.Column<int>(nullable: true),
                    TotalQuantity = table.Column<decimal>(nullable: false),
                    DischargePoint = table.Column<string>(nullable: true),
                    ExpectedShippingDate = table.Column<DateTime>(nullable: true),
                    ToTalFOB = table.Column<decimal>(nullable: false),
                    GrossWeight = table.Column<decimal>(nullable: false),
                    NetWeight = table.Column<decimal>(nullable: false),
                    IsInspectionReport = table.Column<bool>(nullable: false),
                    VesselName = table.Column<string>(nullable: true),
                    CCINumber = table.Column<string>(nullable: true),
                    PCINumber = table.Column<string>(nullable: true),
                    NCCINumber = table.Column<string>(nullable: true),
                    InspectionOfficerAppraisal = table.Column<string>(nullable: true),
                    DocumentationAppraisal = table.Column<string>(nullable: true),
                    DestinationPort = table.Column<string>(nullable: true),
                    HasCertificateBeenGenerated = table.Column<bool>(nullable: false),
                    HasLeftInspection = table.Column<bool>(nullable: false),
                    HasLeftWorkflow = table.Column<bool>(nullable: false),
                    HasSplitShipment = table.Column<bool>(nullable: false),
                    IsApproved = table.Column<bool>(nullable: false),
                    IsRejected = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shipment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shipment_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipment_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipment_RFIDetails_RFIDetailsId",
                        column: x => x.RFIDetailsId,
                        principalSchema: "PIA",
                        principalTable: "RFIDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkflowCommunication",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RFIDetailsId = table.Column<int>(nullable: false),
                    FromUserId = table.Column<string>(nullable: true),
                    ToUserId = table.Column<string>(nullable: true),
                    Subject = table.Column<string>(nullable: true),
                    Message = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowCommunication", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowCommunication_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowCommunication_AspNetUsers_FromUserId",
                        column: x => x.FromUserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowCommunication_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkflowCommunication_RFIDetails_RFIDetailsId",
                        column: x => x.RFIDetailsId,
                        principalSchema: "PIA",
                        principalTable: "RFIDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowCommunication_AspNetUsers_ToUserId",
                        column: x => x.ToUserId,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cargo",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    ShipmentId = table.Column<int>(nullable: true),
                    CargoTypeId = table.Column<int>(nullable: true),
                    ShipmentCode = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    HSCode = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Quantity = table.Column<decimal>(nullable: true),
                    Quality = table.Column<string>(nullable: true),
                    QualityDescription = table.Column<string>(nullable: true),
                    UnitPrice = table.Column<decimal>(nullable: true),
                    MeasurementUnit = table.Column<string>(nullable: true),
                    GrossWeight = table.Column<decimal>(nullable: false),
                    NetWeight = table.Column<decimal>(nullable: false),
                    IsInspectionReport = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cargo_CargoType_CargoTypeId",
                        column: x => x.CargoTypeId,
                        principalSchema: "PIA",
                        principalTable: "CargoType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cargo_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cargo_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cargo_Shipment_ShipmentId",
                        column: x => x.ShipmentId,
                        principalSchema: "PIA",
                        principalTable: "Shipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Container",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Number = table.Column<string>(nullable: true),
                    ContainerTypeID = table.Column<int>(nullable: false),
                    ShipmentID = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Container", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Container_ContainerType_ContainerTypeID",
                        column: x => x.ContainerTypeID,
                        principalSchema: "PIA",
                        principalTable: "ContainerType",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Container_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Container_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Container_Shipment_ShipmentID",
                        column: x => x.ShipmentID,
                        principalSchema: "PIA",
                        principalTable: "Shipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InspectionAttachment",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(nullable: true),
                    FileLocation = table.Column<string>(nullable: true),
                    rfiDetailsId = table.Column<int>(nullable: false),
                    ShipmentId = table.Column<int>(nullable: false),
                    InspectionAttachmentTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionAttachment_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionAttachment_InspectionAttachmentType_InspectionAttachmentTypeId",
                        column: x => x.InspectionAttachmentTypeId,
                        principalSchema: "PIA",
                        principalTable: "InspectionAttachmentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionAttachment_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionAttachment_Shipment_ShipmentId",
                        column: x => x.ShipmentId,
                        principalSchema: "PIA",
                        principalTable: "Shipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectionAttachment_RFIDetails_rfiDetailsId",
                        column: x => x.rfiDetailsId,
                        principalSchema: "PIA",
                        principalTable: "RFIDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RegulatorCertificateVerification",
                schema: "PIA",
                columns: table => new
                {
                    CreatedDate = table.Column<DateTime>(nullable: true),
                    ModifiedDate = table.Column<DateTime>(nullable: true),
                    ModifiedBy = table.Column<string>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false),
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RFIDetailsId = table.Column<int>(nullable: false),
                    RegulatorId = table.Column<int>(nullable: false),
                    ShipmentId = table.Column<int>(nullable: false),
                    IsVerified = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegulatorCertificateVerification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegulatorCertificateVerification_AspNetUsers_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegulatorCertificateVerification_AspNetUsers_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "PIA",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RegulatorCertificateVerification_RFIDetails_RFIDetailsId",
                        column: x => x.RFIDetailsId,
                        principalSchema: "PIA",
                        principalTable: "RFIDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RegulatorCertificateVerification_Regulator_RegulatorId",
                        column: x => x.RegulatorId,
                        principalSchema: "PIA",
                        principalTable: "Regulator",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RegulatorCertificateVerification_Shipment_ShipmentId",
                        column: x => x.ShipmentId,
                        principalSchema: "PIA",
                        principalTable: "Shipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActualCargoQuantity_CreatedBy",
                schema: "PIA",
                table: "ActualCargoQuantity",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ActualCargoQuantity_ModifiedBy",
                schema: "PIA",
                table: "ActualCargoQuantity",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ActualCargoQuantity_RFIDetailsId",
                schema: "PIA",
                table: "ActualCargoQuantity",
                column: "RFIDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationVariable_CreatedBy",
                schema: "PIA",
                table: "ApplicationVariable",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationVariable_ModifiedBy",
                schema: "PIA",
                table: "ApplicationVariable",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "PIA",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "PIA",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "PIA",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "PIA",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "PIA",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "PIA",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "PIA",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_CreatedBy",
                schema: "PIA",
                table: "AuditTrail",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_ModifiedBy",
                schema: "PIA",
                table: "AuditTrail",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_AuditTrail_UserId",
                schema: "PIA",
                table: "AuditTrail",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Cargo_CargoTypeId",
                schema: "PIA",
                table: "Cargo",
                column: "CargoTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Cargo_CreatedBy",
                schema: "PIA",
                table: "Cargo",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Cargo_ModifiedBy",
                schema: "PIA",
                table: "Cargo",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Cargo_ShipmentId",
                schema: "PIA",
                table: "Cargo",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CargoType_CreatedBy",
                schema: "PIA",
                table: "CargoType",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CargoType_ModifiedBy",
                schema: "PIA",
                table: "CargoType",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CargoTypeRegulator_CargoTypeId",
                schema: "PIA",
                table: "CargoTypeRegulator",
                column: "CargoTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CargoTypeRegulator_CreatedBy",
                schema: "PIA",
                table: "CargoTypeRegulator",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CargoTypeRegulator_ModifiedBy",
                schema: "PIA",
                table: "CargoTypeRegulator",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CargoTypeRegulator_RegulatorId",
                schema: "PIA",
                table: "CargoTypeRegulator",
                column: "RegulatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Container_ContainerTypeID",
                schema: "PIA",
                table: "Container",
                column: "ContainerTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Container_CreatedBy",
                schema: "PIA",
                table: "Container",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Container_ModifiedBy",
                schema: "PIA",
                table: "Container",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Container_ShipmentID",
                schema: "PIA",
                table: "Container",
                column: "ShipmentID");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerType_CreatedBy",
                schema: "PIA",
                table: "ContainerType",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ContainerType_ModifiedBy",
                schema: "PIA",
                table: "ContainerType",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Country_CreatedBy",
                schema: "PIA",
                table: "Country",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Country_ModifiedBy",
                schema: "PIA",
                table: "Country",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionAttachment_CreatedBy",
                schema: "PIA",
                table: "InspectionAttachment",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionAttachment_InspectionAttachmentTypeId",
                schema: "PIA",
                table: "InspectionAttachment",
                column: "InspectionAttachmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionAttachment_ModifiedBy",
                schema: "PIA",
                table: "InspectionAttachment",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionAttachment_ShipmentId",
                schema: "PIA",
                table: "InspectionAttachment",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionAttachment_rfiDetailsId",
                schema: "PIA",
                table: "InspectionAttachment",
                column: "rfiDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionAttachmentType_CreatedBy",
                schema: "PIA",
                table: "InspectionAttachmentType",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionAttachmentType_ModifiedBy",
                schema: "PIA",
                table: "InspectionAttachmentType",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Institution_CreatedBy",
                schema: "PIA",
                table: "Institution",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Institution_InstitutionTypeId",
                schema: "PIA",
                table: "Institution",
                column: "InstitutionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Institution_ModifiedBy",
                schema: "PIA",
                table: "Institution",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionType_CreatedBy",
                schema: "PIA",
                table: "InstitutionType",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionType_ModifiedBy",
                schema: "PIA",
                table: "InstitutionType",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PIARolePermission_PermissionId",
                schema: "PIA",
                table: "PIARolePermission",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_PIARolePermission_RoleId",
                schema: "PIA",
                table: "PIARolePermission",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_PIAWorkFlow_PermissionId",
                schema: "PIA",
                table: "PIAWorkFlow",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_PIAWorkFlow_RoleId",
                schema: "PIA",
                table: "PIAWorkFlow",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessFlow_WorkFlowId",
                schema: "PIA",
                table: "ProcessFlow",
                column: "WorkFlowId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityGrade_CargoTypeId",
                schema: "PIA",
                table: "QualityGrade",
                column: "CargoTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityGrade_CreatedBy",
                schema: "PIA",
                table: "QualityGrade",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_QualityGrade_ModifiedBy",
                schema: "PIA",
                table: "QualityGrade",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Regulator_CreatedBy",
                schema: "PIA",
                table: "Regulator",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Regulator_ModifiedBy",
                schema: "PIA",
                table: "Regulator",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RegulatorCertificateVerification_CreatedBy",
                schema: "PIA",
                table: "RegulatorCertificateVerification",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RegulatorCertificateVerification_ModifiedBy",
                schema: "PIA",
                table: "RegulatorCertificateVerification",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RegulatorCertificateVerification_RFIDetailsId",
                schema: "PIA",
                table: "RegulatorCertificateVerification",
                column: "RFIDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_RegulatorCertificateVerification_RegulatorId",
                schema: "PIA",
                table: "RegulatorCertificateVerification",
                column: "RegulatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RegulatorCertificateVerification_ShipmentId",
                schema: "PIA",
                table: "RegulatorCertificateVerification",
                column: "ShipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RFIDetails_AssignedByUserId",
                schema: "PIA",
                table: "RFIDetails",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RFIDetails_AssignedPIAUserId",
                schema: "PIA",
                table: "RFIDetails",
                column: "AssignedPIAUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RFIDetails_CreatedBy",
                schema: "PIA",
                table: "RFIDetails",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RFIDetails_InstitutionCode",
                schema: "PIA",
                table: "RFIDetails",
                column: "InstitutionCode");

            migrationBuilder.CreateIndex(
                name: "IX_RFIDetails_ModifiedBy",
                schema: "PIA",
                table: "RFIDetails",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_RFIDetails_TerminalId",
                schema: "PIA",
                table: "RFIDetails",
                column: "TerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_Shipment_CreatedBy",
                schema: "PIA",
                table: "Shipment",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Shipment_ModifiedBy",
                schema: "PIA",
                table: "Shipment",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Shipment_RFIDetailsId",
                schema: "PIA",
                table: "Shipment",
                column: "RFIDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_CountryID",
                schema: "PIA",
                table: "Terminal",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_CreatedBy",
                schema: "PIA",
                table: "Terminal",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Terminal_ModifiedBy",
                schema: "PIA",
                table: "Terminal",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowCommunication_CreatedBy",
                schema: "PIA",
                table: "WorkflowCommunication",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowCommunication_FromUserId",
                schema: "PIA",
                table: "WorkflowCommunication",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowCommunication_ModifiedBy",
                schema: "PIA",
                table: "WorkflowCommunication",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowCommunication_RFIDetailsId",
                schema: "PIA",
                table: "WorkflowCommunication",
                column: "RFIDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowCommunication_ToUserId",
                schema: "PIA",
                table: "WorkflowCommunication",
                column: "ToUserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActualCargoQuantity",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "ApplicationVariable",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AuditTrail",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "Cargo",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "CargoTypeRegulator",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "Container",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "InspectionAttachment",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "PIARolePermission",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "ProcessFlow",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "QualityGrade",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "RegulatorCertificateVerification",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "WorkflowCommunication",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "ContainerType",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "InspectionAttachmentType",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "PIAWorkFlow",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "CargoType",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "Regulator",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "Shipment",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "PIAPermission",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AspNetRoles",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "RFIDetails",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "Institution",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "Terminal",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "InstitutionType",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "Country",
                schema: "PIA");

            migrationBuilder.DropTable(
                name: "AspNetUsers",
                schema: "PIA");
        }
    }
}
