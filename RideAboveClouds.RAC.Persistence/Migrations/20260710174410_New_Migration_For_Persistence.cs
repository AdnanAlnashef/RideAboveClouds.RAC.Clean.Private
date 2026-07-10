using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RideAboveClouds.RAC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class New_Migration_For_Persistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Governorates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Governorates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiderPackagePlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationInDays = table.Column<int>(type: "int", nullable: false),
                    TripNumber = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    ConfirmationCode = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiderPackagePlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShopePachagePlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DurationInDays = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    ConfirmationCode = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopePachagePlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExperianceYears = table.Column<int>(type: "int", nullable: false),
                    ApplicationUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GovernorateId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Areas_Governorates_GovernorateId",
                        column: x => x.GovernorateId,
                        principalTable: "Governorates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BanRiderRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    ReasonForReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RiderId = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BanRiderRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BanRiderRequests_Users_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BanRiderRequests_Users_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BanRiderRequests_Users_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PaymentPoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChashPointName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WalletBalance = table.Column<double>(type: "float", nullable: false),
                    TotalCommissionEarned = table.Column<double>(type: "float", nullable: false),
                    CommissionRate = table.Column<double>(type: "float", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActivePoint = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentPoints_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Penalties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PenaltyType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Penalties", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Penalties_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReportType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    ReportingId = table.Column<int>(type: "int", nullable: false),
                    ReportedId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reports_Users_ReportedId",
                        column: x => x.ReportedId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reports_Users_ReportingId",
                        column: x => x.ReportingId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RiderPackages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    DurationInDays = table.Column<int>(type: "int", nullable: false),
                    TripNumber = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    RiderId = table.Column<int>(type: "int", nullable: false),
                    RiderPackagePlanId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiderPackages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiderPackages_RiderPackagePlans_RiderPackagePlanId",
                        column: x => x.RiderPackagePlanId,
                        principalTable: "RiderPackagePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RiderPackages_Users_RiderId",
                        column: x => x.RiderId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SponsoringCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailOfficial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OfficialNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CommercialRegistrationNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyActorId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SponsoringCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SponsoringCompanies_Users_CompanyActorId",
                        column: x => x.CompanyActorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Shopes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LinksSocialMedia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShopePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shopes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shopes_Areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tracks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartingAreaLongitude = table.Column<double>(type: "float", nullable: false),
                    StartingAreaLatitude = table.Column<double>(type: "float", nullable: false),
                    EndingAreaLongitude = table.Column<double>(type: "float", nullable: false),
                    EndingAreaLatitude = table.Column<double>(type: "float", nullable: false),
                    TotalDistance = table.Column<double>(type: "float", nullable: false),
                    ExpectedTime = table.Column<double>(type: "float", nullable: false),
                    StartingPointId = table.Column<int>(type: "int", nullable: false),
                    EndingPointId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tracks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tracks_Areas_EndingPointId",
                        column: x => x.EndingPointId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tracks_Areas_StartingPointId",
                        column: x => x.StartingPointId,
                        principalTable: "Areas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReportingDecisions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Decision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReportId = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportingDecisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportingDecisions_Reports_ReportId",
                        column: x => x.ReportId,
                        principalTable: "Reports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReportingDecisions_Users_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProccesPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaidValue = table.Column<double>(type: "float", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    PaymentType = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    RefrencesId = table.Column<int>(type: "int", nullable: false),
                    ShopeId = table.Column<int>(type: "int", nullable: true),
                    PaymentPointId = table.Column<int>(type: "int", nullable: true),
                    CashPointConfirmationCode = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BankTransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProccesPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProccesPayments_PaymentPoints_PaymentPointId",
                        column: x => x.PaymentPointId,
                        principalTable: "PaymentPoints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProccesPayments_Shopes_ShopeId",
                        column: x => x.ShopeId,
                        principalTable: "Shopes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProccesPayments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShopePackages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    DurationInDays = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false),
                    ShopeId = table.Column<int>(type: "int", nullable: false),
                    ShopePachagePlanId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShopePackages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ShopePackages_ShopePachagePlans_ShopePachagePlanId",
                        column: x => x.ShopePachagePlanId,
                        principalTable: "ShopePachagePlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShopePackages_Shopes_ShopeId",
                        column: x => x.ShopeId,
                        principalTable: "Shopes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RangeRiders = table.Column<int>(type: "int", nullable: false),
                    Cost = table.Column<double>(type: "float", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    TripType = table.Column<int>(type: "int", nullable: false),
                    ConfirmationCode = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrginatorId = table.Column<int>(type: "int", nullable: false),
                    TrackId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trips_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trips_Users_OrginatorId",
                        column: x => x.OrginatorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SponsorshipRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SponsorshipLevel = table.Column<int>(type: "int", nullable: false),
                    Cost = table.Column<double>(type: "float", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    PaymentStatus = table.Column<bool>(type: "bit", nullable: false),
                    ReasonForReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SponsoringCompanyId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SponsorshipRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SponsorshipRequests_SponsoringCompanies_SponsoringCompanyId",
                        column: x => x.SponsoringCompanyId,
                        principalTable: "SponsoringCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SponsorshipRequests_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SponsorshipRequests_Users_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubscriptionTrips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    SubscriberId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubscriptionTrips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubscriptionTrips_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubscriptionTrips_Users_SubscriberId",
                        column: x => x.SubscriberId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupervisorMissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    ReasonForReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TripId = table.Column<int>(type: "int", nullable: false),
                    SupervisorId = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupervisorMissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupervisorMissions_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupervisorMissions_Users_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupervisorMissions_Users_SupervisorId",
                        column: x => x.SupervisorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    ReasonForReject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripRequests_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripRequests_Users_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TripReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StarsNumber = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubscriberId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripReviews_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripReviews_Users_SubscriberId",
                        column: x => x.SubscriberId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Governorates",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "Damascus" },
                    { 2, null, null, null, null, "Rif Dimashq" },
                    { 3, null, null, null, null, "Aleppo" },
                    { 4, null, null, null, null, "Idlib" },
                    { 5, null, null, null, null, "Latakia" },
                    { 6, null, null, null, null, "Tartus" },
                    { 7, null, null, null, null, "Homs" },
                    { 8, null, null, null, null, "Hama" },
                    { 9, null, null, null, null, "Raqqa" },
                    { 10, null, null, null, null, "Deir ez-Zor" },
                    { 11, null, null, null, null, "Hasakah" },
                    { 12, null, null, null, null, "Quneitra" },
                    { 13, null, null, null, null, "As-Suwayda" },
                    { 14, null, null, null, null, "Daraa" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "ApplicationUserId", "CreatedBy", "CreatedDate", "ExperianceYears", "ModifiedBy", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "be95b123-31f7-4311-ae7d-5ebd2199651c", null, null, 0, null, null },
                    { 2, "a0000000-0000-0000-0000-000000000001", null, null, 0, null, null },
                    { 3, "a0000000-0000-0000-0000-000000000002", null, null, 0, null, null },
                    { 4, "a0000000-0000-0000-0000-000000000003", null, null, 0, null, null },
                    { 5, "a0000000-0000-0000-0000-000000000004", null, null, 0, null, null },
                    { 6, "a0000000-0000-0000-0000-000000000005", null, null, 0, null, null },
                    { 7, "a0000000-0000-0000-0000-000000000006", null, null, 0, null, null },
                    { 8, "a0000000-0000-0000-0000-000000000007", null, null, 0, null, null },
                    { 9, "a0000000-0000-0000-0000-000000000008", null, null, 0, null, null },
                    { 10, "a0000000-0000-0000-0000-000000000009", null, null, 0, null, null },
                    { 11, "a0000000-0000-0000-0000-000000000010", null, null, 0, null, null },
                    { 12, "a0000000-0000-0000-0000-000000000011", null, null, 0, null, null },
                    { 13, "a0000000-0000-0000-0000-000000000012", null, null, 0, null, null },
                    { 14, "a0000000-0000-0000-0000-000000000013", null, null, 0, null, null },
                    { 15, "a0000000-0000-0000-0000-000000000014", null, null, 0, null, null },
                    { 16, "b0000000-0000-0000-0000-000000000101", null, null, 0, null, null },
                    { 17, "b0000000-0000-0000-0000-000000000102", null, null, 0, null, null },
                    { 18, "b0000000-0000-0000-0000-000000000103", null, null, 0, null, null },
                    { 19, "b0000000-0000-0000-0000-000000000201", null, null, 0, null, null },
                    { 20, "b0000000-0000-0000-0000-000000000202", null, null, 0, null, null },
                    { 21, "b0000000-0000-0000-0000-000000000203", null, null, 0, null, null },
                    { 22, "b0000000-0000-0000-0000-000000000301", null, null, 0, null, null },
                    { 23, "b0000000-0000-0000-0000-000000000302", null, null, 0, null, null },
                    { 24, "b0000000-0000-0000-0000-000000000303", null, null, 0, null, null },
                    { 25, "b0000000-0000-0000-0000-000000000401", null, null, 0, null, null },
                    { 26, "b0000000-0000-0000-0000-000000000402", null, null, 0, null, null },
                    { 27, "b0000000-0000-0000-0000-000000000403", null, null, 0, null, null },
                    { 28, "b0000000-0000-0000-0000-000000000501", null, null, 0, null, null },
                    { 29, "b0000000-0000-0000-0000-000000000502", null, null, 0, null, null },
                    { 30, "b0000000-0000-0000-0000-000000000503", null, null, 0, null, null },
                    { 31, "b0000000-0000-0000-0000-000000000601", null, null, 0, null, null },
                    { 32, "b0000000-0000-0000-0000-000000000602", null, null, 0, null, null },
                    { 33, "b0000000-0000-0000-0000-000000000603", null, null, 0, null, null },
                    { 34, "b0000000-0000-0000-0000-000000000701", null, null, 0, null, null },
                    { 35, "b0000000-0000-0000-0000-000000000702", null, null, 0, null, null },
                    { 36, "b0000000-0000-0000-0000-000000000703", null, null, 0, null, null },
                    { 37, "b0000000-0000-0000-0000-000000000801", null, null, 0, null, null },
                    { 38, "b0000000-0000-0000-0000-000000000802", null, null, 0, null, null },
                    { 39, "b0000000-0000-0000-0000-000000000803", null, null, 0, null, null },
                    { 40, "b0000000-0000-0000-0000-000000000901", null, null, 0, null, null },
                    { 41, "b0000000-0000-0000-0000-000000000902", null, null, 0, null, null },
                    { 42, "b0000000-0000-0000-0000-000000000903", null, null, 0, null, null },
                    { 43, "b0000000-0000-0000-0000-000000001001", null, null, 0, null, null },
                    { 44, "b0000000-0000-0000-0000-000000001002", null, null, 0, null, null },
                    { 45, "b0000000-0000-0000-0000-000000001003", null, null, 0, null, null },
                    { 46, "b0000000-0000-0000-0000-000000001101", null, null, 0, null, null },
                    { 47, "b0000000-0000-0000-0000-000000001102", null, null, 0, null, null },
                    { 48, "b0000000-0000-0000-0000-000000001103", null, null, 0, null, null },
                    { 49, "b0000000-0000-0000-0000-000000001201", null, null, 0, null, null },
                    { 50, "b0000000-0000-0000-0000-000000001202", null, null, 0, null, null },
                    { 51, "b0000000-0000-0000-0000-000000001203", null, null, 0, null, null },
                    { 52, "b0000000-0000-0000-0000-000000001301", null, null, 0, null, null },
                    { 53, "b0000000-0000-0000-0000-000000001302", null, null, 0, null, null },
                    { 54, "b0000000-0000-0000-0000-000000001303", null, null, 0, null, null },
                    { 55, "b0000000-0000-0000-0000-000000001401", null, null, 0, null, null },
                    { 56, "b0000000-0000-0000-0000-000000001402", null, null, 0, null, null },
                    { 57, "b0000000-0000-0000-0000-000000001403", null, null, 0, null, null },
                    { 58, "c0000000-0000-0000-0000-000000000101", null, null, 0, null, null },
                    { 59, "c0000000-0000-0000-0000-000000000102", null, null, 0, null, null },
                    { 60, "c0000000-0000-0000-0000-000000000103", null, null, 0, null, null },
                    { 61, "c0000000-0000-0000-0000-000000000104", null, null, 0, null, null },
                    { 62, "c0000000-0000-0000-0000-000000000105", null, null, 0, null, null },
                    { 63, "c0000000-0000-0000-0000-000000000201", null, null, 0, null, null },
                    { 64, "c0000000-0000-0000-0000-000000000202", null, null, 0, null, null },
                    { 65, "c0000000-0000-0000-0000-000000000203", null, null, 0, null, null },
                    { 66, "c0000000-0000-0000-0000-000000000204", null, null, 0, null, null },
                    { 67, "c0000000-0000-0000-0000-000000000205", null, null, 0, null, null },
                    { 68, "c0000000-0000-0000-0000-000000000301", null, null, 0, null, null },
                    { 69, "c0000000-0000-0000-0000-000000000302", null, null, 0, null, null },
                    { 70, "c0000000-0000-0000-0000-000000000303", null, null, 0, null, null },
                    { 71, "c0000000-0000-0000-0000-000000000304", null, null, 0, null, null },
                    { 72, "c0000000-0000-0000-0000-000000000305", null, null, 0, null, null },
                    { 73, "c0000000-0000-0000-0000-000000000401", null, null, 0, null, null },
                    { 74, "c0000000-0000-0000-0000-000000000402", null, null, 0, null, null },
                    { 75, "c0000000-0000-0000-0000-000000000403", null, null, 0, null, null },
                    { 76, "c0000000-0000-0000-0000-000000000404", null, null, 0, null, null },
                    { 77, "c0000000-0000-0000-0000-000000000405", null, null, 0, null, null },
                    { 78, "c0000000-0000-0000-0000-000000000501", null, null, 0, null, null },
                    { 79, "c0000000-0000-0000-0000-000000000502", null, null, 0, null, null },
                    { 80, "c0000000-0000-0000-0000-000000000503", null, null, 0, null, null },
                    { 81, "c0000000-0000-0000-0000-000000000504", null, null, 0, null, null },
                    { 82, "c0000000-0000-0000-0000-000000000505", null, null, 0, null, null },
                    { 83, "c0000000-0000-0000-0000-000000000601", null, null, 0, null, null },
                    { 84, "c0000000-0000-0000-0000-000000000602", null, null, 0, null, null },
                    { 85, "c0000000-0000-0000-0000-000000000603", null, null, 0, null, null },
                    { 86, "c0000000-0000-0000-0000-000000000604", null, null, 0, null, null },
                    { 87, "c0000000-0000-0000-0000-000000000605", null, null, 0, null, null },
                    { 88, "c0000000-0000-0000-0000-000000000701", null, null, 0, null, null },
                    { 89, "c0000000-0000-0000-0000-000000000702", null, null, 0, null, null },
                    { 90, "c0000000-0000-0000-0000-000000000703", null, null, 0, null, null },
                    { 91, "c0000000-0000-0000-0000-000000000704", null, null, 0, null, null },
                    { 92, "c0000000-0000-0000-0000-000000000705", null, null, 0, null, null },
                    { 93, "c0000000-0000-0000-0000-000000000801", null, null, 0, null, null },
                    { 94, "c0000000-0000-0000-0000-000000000802", null, null, 0, null, null },
                    { 95, "c0000000-0000-0000-0000-000000000803", null, null, 0, null, null },
                    { 96, "c0000000-0000-0000-0000-000000000804", null, null, 0, null, null },
                    { 97, "c0000000-0000-0000-0000-000000000805", null, null, 0, null, null },
                    { 98, "c0000000-0000-0000-0000-000000000901", null, null, 0, null, null },
                    { 99, "c0000000-0000-0000-0000-000000000902", null, null, 0, null, null },
                    { 100, "c0000000-0000-0000-0000-000000000903", null, null, 0, null, null },
                    { 101, "c0000000-0000-0000-0000-000000000904", null, null, 0, null, null },
                    { 102, "c0000000-0000-0000-0000-000000000905", null, null, 0, null, null },
                    { 103, "c0000000-0000-0000-0000-000000001001", null, null, 0, null, null },
                    { 104, "c0000000-0000-0000-0000-000000001002", null, null, 0, null, null },
                    { 105, "c0000000-0000-0000-0000-000000001003", null, null, 0, null, null },
                    { 106, "c0000000-0000-0000-0000-000000001004", null, null, 0, null, null },
                    { 107, "c0000000-0000-0000-0000-000000001005", null, null, 0, null, null },
                    { 108, "c0000000-0000-0000-0000-000000001101", null, null, 0, null, null },
                    { 109, "c0000000-0000-0000-0000-000000001102", null, null, 0, null, null },
                    { 110, "c0000000-0000-0000-0000-000000001103", null, null, 0, null, null },
                    { 111, "c0000000-0000-0000-0000-000000001104", null, null, 0, null, null },
                    { 112, "c0000000-0000-0000-0000-000000001105", null, null, 0, null, null },
                    { 113, "c0000000-0000-0000-0000-000000001201", null, null, 0, null, null },
                    { 114, "c0000000-0000-0000-0000-000000001202", null, null, 0, null, null },
                    { 115, "c0000000-0000-0000-0000-000000001203", null, null, 0, null, null },
                    { 116, "c0000000-0000-0000-0000-000000001204", null, null, 0, null, null },
                    { 117, "c0000000-0000-0000-0000-000000001205", null, null, 0, null, null },
                    { 118, "c0000000-0000-0000-0000-000000001301", null, null, 0, null, null },
                    { 119, "c0000000-0000-0000-0000-000000001302", null, null, 0, null, null },
                    { 120, "c0000000-0000-0000-0000-000000001303", null, null, 0, null, null },
                    { 121, "c0000000-0000-0000-0000-000000001304", null, null, 0, null, null },
                    { 122, "c0000000-0000-0000-0000-000000001305", null, null, 0, null, null },
                    { 123, "c0000000-0000-0000-0000-000000001401", null, null, 0, null, null },
                    { 124, "c0000000-0000-0000-0000-000000001402", null, null, 0, null, null },
                    { 125, "c0000000-0000-0000-0000-000000001403", null, null, 0, null, null },
                    { 126, "c0000000-0000-0000-0000-000000001404", null, null, 0, null, null },
                    { 127, "c0000000-0000-0000-0000-000000001405", null, null, 0, null, null }
                });

            migrationBuilder.InsertData(
                table: "Areas",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "GovernorateId", "ModifiedBy", "ModifiedDate", "Name" },
                values: new object[,]
                {
                    { 1, null, null, 1, null, null, "Al-Salihhia" },
                    { 2, null, null, 1, null, null, "Old-City" },
                    { 3, null, null, 1, null, null, "Umayyad-Square" },
                    { 4, null, null, 1, null, null, "Al-Hamidiyah Souq" },
                    { 5, null, null, 1, null, null, "Bab Touma" },
                    { 6, null, null, 1, null, null, "Bab Sharqi" },
                    { 7, null, null, 1, null, null, "Mount Qasioun" },
                    { 8, null, null, 1, null, null, "Mazzeh" },
                    { 9, null, null, 1, null, null, "Al-Midan" },
                    { 10, null, null, 1, null, null, "Sarouja" },
                    { 11, null, null, 1, null, null, "Abu Rummaneh" },
                    { 12, null, null, 1, null, null, "Kafr Sousa" },
                    { 13, null, null, 1, null, null, "Barzeh" },
                    { 14, null, null, 1, null, null, "Ruken Al-Din" },
                    { 15, null, null, 1, null, null, "Jobar" },
                    { 16, null, null, 1, null, null, "Qaboun" },
                    { 17, null, null, 1, null, null, "Dummar" },
                    { 18, null, null, 1, null, null, "Mezzeh HighWay" },
                    { 19, null, null, 1, null, null, "Yarmouk Camp" },
                    { 20, null, null, 1, null, null, "Marjeh Square" },
                    { 21, null, null, 1, null, null, "Tishreen Park" },
                    { 22, null, null, 1, null, null, "Al-Naser Street" },
                    { 23, null, null, 1, null, null, "Al-Thawra Street" },
                    { 24, null, null, 1, null, null, "Victoria Bridge" },
                    { 25, null, null, 1, null, null, "Muhafaza Square" },
                    { 26, null, null, 1, null, null, "Sabaa Bahrat Square" },
                    { 27, null, null, 1, null, null, "Al-Jalaa Street" },
                    { 28, null, null, 1, null, null, "Baghdad Street" },
                    { 29, null, null, 1, null, null, "Malki" },
                    { 30, null, null, 1, null, null, "Rawda Square" },
                    { 31, null, null, 1, null, null, "Al-Jisr Al-Abyad" },
                    { 32, null, null, 2, null, null, "Douma" },
                    { 33, null, null, 2, null, null, "Harasta" },
                    { 34, null, null, 2, null, null, "Daheat Qudsaya" },
                    { 35, null, null, 2, null, null, "Al-Tall" },
                    { 36, null, null, 2, null, null, "Darayya" },
                    { 37, null, null, 2, null, null, "Kiswah" },
                    { 38, null, null, 2, null, null, "Yabroud" },
                    { 39, null, null, 2, null, null, "Maaloula" },
                    { 40, null, null, 2, null, null, "Al-Nabek" },
                    { 41, null, null, 2, null, null, "Deir Attiyeh" },
                    { 42, null, null, 2, null, null, "Qatana" },
                    { 43, null, null, 2, null, null, "Artouz" },
                    { 44, null, null, 2, null, null, "Zabadani" },
                    { 45, null, null, 2, null, null, "Madaya" },
                    { 46, null, null, 2, null, null, "Serghaya" },
                    { 47, null, null, 2, null, null, "Jaramana" },
                    { 48, null, null, 2, null, null, "Sahnaya" },
                    { 49, null, null, 2, null, null, "Kafr Batna" },
                    { 50, null, null, 2, null, null, "Zamalka" },
                    { 51, null, null, 2, null, null, "Irbin" },
                    { 52, null, null, 2, null, null, "Beit Sahm" },
                    { 53, null, null, 2, null, null, "Babbila" },
                    { 54, null, null, 2, null, null, "Yalda" },
                    { 55, null, null, 2, null, null, "Al-Malihah" },
                    { 56, null, null, 2, null, null, "Khan Al-Shih" },
                    { 57, null, null, 2, null, null, "Bloudan" },
                    { 58, null, null, 2, null, null, "Rankous" },
                    { 59, null, null, 2, null, null, "Assal Al-Ward" },
                    { 60, null, null, 3, null, null, "Old City" },
                    { 61, null, null, 3, null, null, "Al-Madina Souq" },
                    { 62, null, null, 3, null, null, "Baron Hotel" },
                    { 63, null, null, 3, null, null, "Al-Jdeida" },
                    { 64, null, null, 4, null, null, "Idlib City Center" },
                    { 65, null, null, 4, null, null, "Maarat al-Numan" },
                    { 66, null, null, 4, null, null, "Tell Mardikh" },
                    { 67, null, null, 4, null, null, "Jist Al-Shoughur" },
                    { 68, null, null, 10, null, null, "Al-Bukamal" },
                    { 69, null, null, 10, null, null, "Al-Mayadin" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Areas_GovernorateId",
                table: "Areas",
                column: "GovernorateId");

            migrationBuilder.CreateIndex(
                name: "IX_BanRiderRequests_AdminId",
                table: "BanRiderRequests",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_BanRiderRequests_RiderId",
                table: "BanRiderRequests",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_BanRiderRequests_SupervisorId",
                table: "BanRiderRequests",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentPoints_UserId",
                table: "PaymentPoints",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Penalties_UserId",
                table: "Penalties",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProccesPayments_PaymentPointId",
                table: "ProccesPayments",
                column: "PaymentPointId");

            migrationBuilder.CreateIndex(
                name: "IX_ProccesPayments_ShopeId",
                table: "ProccesPayments",
                column: "ShopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProccesPayments_UserId",
                table: "ProccesPayments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportingDecisions_AdminId",
                table: "ReportingDecisions",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_ReportingDecisions_ReportId",
                table: "ReportingDecisions",
                column: "ReportId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReportedId",
                table: "Reports",
                column: "ReportedId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_ReportingId",
                table: "Reports",
                column: "ReportingId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderPackages_RiderId",
                table: "RiderPackages",
                column: "RiderId");

            migrationBuilder.CreateIndex(
                name: "IX_RiderPackages_RiderPackagePlanId",
                table: "RiderPackages",
                column: "RiderPackagePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopePackages_ShopeId",
                table: "ShopePackages",
                column: "ShopeId");

            migrationBuilder.CreateIndex(
                name: "IX_ShopePackages_ShopePachagePlanId",
                table: "ShopePackages",
                column: "ShopePachagePlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Shopes_AreaId",
                table: "Shopes",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_SponsoringCompanies_CompanyActorId",
                table: "SponsoringCompanies",
                column: "CompanyActorId");

            migrationBuilder.CreateIndex(
                name: "IX_SponsorshipRequests_AdminId",
                table: "SponsorshipRequests",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_SponsorshipRequests_SponsoringCompanyId",
                table: "SponsorshipRequests",
                column: "SponsoringCompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SponsorshipRequests_TripId",
                table: "SponsorshipRequests",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionTrips_SubscriberId",
                table: "SubscriptionTrips",
                column: "SubscriberId");

            migrationBuilder.CreateIndex(
                name: "IX_SubscriptionTrips_TripId",
                table: "SubscriptionTrips",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorMissions_AdminId",
                table: "SupervisorMissions",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorMissions_SupervisorId",
                table: "SupervisorMissions",
                column: "SupervisorId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorMissions_TripId",
                table: "SupervisorMissions",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_EndingPointId",
                table: "Tracks",
                column: "EndingPointId");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_StartingPointId",
                table: "Tracks",
                column: "StartingPointId");

            migrationBuilder.CreateIndex(
                name: "IX_TripRequests_AdminId",
                table: "TripRequests",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_TripRequests_TripId",
                table: "TripRequests",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_TripReviews_SubscriberId",
                table: "TripReviews",
                column: "SubscriberId");

            migrationBuilder.CreateIndex(
                name: "IX_TripReviews_TripId",
                table: "TripReviews",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_OrginatorId",
                table: "Trips",
                column: "OrginatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_TrackId",
                table: "Trips",
                column: "TrackId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BanRiderRequests");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Penalties");

            migrationBuilder.DropTable(
                name: "ProccesPayments");

            migrationBuilder.DropTable(
                name: "ReportingDecisions");

            migrationBuilder.DropTable(
                name: "RiderPackages");

            migrationBuilder.DropTable(
                name: "ShopePackages");

            migrationBuilder.DropTable(
                name: "SponsorshipRequests");

            migrationBuilder.DropTable(
                name: "SubscriptionTrips");

            migrationBuilder.DropTable(
                name: "SupervisorMissions");

            migrationBuilder.DropTable(
                name: "TripRequests");

            migrationBuilder.DropTable(
                name: "TripReviews");

            migrationBuilder.DropTable(
                name: "PaymentPoints");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "RiderPackagePlans");

            migrationBuilder.DropTable(
                name: "ShopePachagePlans");

            migrationBuilder.DropTable(
                name: "Shopes");

            migrationBuilder.DropTable(
                name: "SponsoringCompanies");

            migrationBuilder.DropTable(
                name: "Trips");

            migrationBuilder.DropTable(
                name: "Tracks");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Areas");

            migrationBuilder.DropTable(
                name: "Governorates");
        }
    }
}
