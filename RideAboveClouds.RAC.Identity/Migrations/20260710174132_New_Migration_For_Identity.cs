using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RideAboveClouds.RAC.Identity.Migrations
{
    /// <inheritdoc />
    public partial class New_Migration_For_Identity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GovernorateId = table.Column<int>(type: "int", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    Banned = table.Column<bool>(type: "bit", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", null, "Rider", "RIDER" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", null, "Supervisor", "SUPERVISOR" },
                    { "a4d5451b-2ae5-496d-bae0-81c273759f7f", null, "Company", "COMPANY" },
                    { "d3dcbc1d-12fd-40a1-9366-76bb0961229b", null, "SuperAdmin", "SUPERADMIN" },
                    { "e77f6f84-8791-4d36-9f21-3305a0de2216", null, "PaymentPoint", "PAYMENTPOINT" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", null, "Administrator", "ADMINISTRATOR" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Banned", "ConcurrencyStamp", "Discriminator", "DisplayName", "Email", "EmailConfirmed", "FirstName", "GovernorateId", "IsActive", "LastName", "LockoutEnabled", "LockoutEnd", "NationalId", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "PhotoUrl", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "a0000000-0000-0000-0000-000000000001", 0, false, "e1928a56-d166-45dd-96f3-8cdcbe91c4d0", "ApplicationUser", "Admin 1", "admin1@rac.com", true, "Admin", 1, true, "1", false, null, "10000000001", "ADMIN1@RAC.COM", "ADMIN1@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000001", false, "null", "44e2303b-5132-4a29-bf39-a883e3e4c2b2", false, "admin1@rac.com" },
                    { "a0000000-0000-0000-0000-000000000002", 0, false, "870e52ab-f3e3-44a8-96d1-57442e57aab3", "ApplicationUser", "Admin 2", "admin2@rac.com", true, "Admin", 2, true, "2", false, null, "10000000002", "ADMIN2@RAC.COM", "ADMIN2@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000002", false, "null", "f10a26a3-42a6-48e2-b2a0-5766ccda319f", false, "admin2@rac.com" },
                    { "a0000000-0000-0000-0000-000000000003", 0, false, "320a1bc1-8ded-4ead-8cd6-b60634d7b498", "ApplicationUser", "Admin 3", "admin3@rac.com", true, "Admin", 3, true, "3", false, null, "10000000003", "ADMIN3@RAC.COM", "ADMIN3@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000003", false, "null", "409eff13-8a76-4026-ab39-1d1a346da8d2", false, "admin3@rac.com" },
                    { "a0000000-0000-0000-0000-000000000004", 0, false, "a63008db-f138-49b8-b867-533080b2d061", "ApplicationUser", "Admin 4", "admin4@rac.com", true, "Admin", 4, true, "4", false, null, "10000000004", "ADMIN4@RAC.COM", "ADMIN4@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000004", false, "null", "fdbc1407-384f-4581-9ef3-b20f73a38035", false, "admin4@rac.com" },
                    { "a0000000-0000-0000-0000-000000000005", 0, false, "4a0306f9-a044-4aa3-8a9a-38164f03eeef", "ApplicationUser", "Admin 5", "admin5@rac.com", true, "Admin", 5, true, "5", false, null, "10000000005", "ADMIN5@RAC.COM", "ADMIN5@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000005", false, "null", "fecf64bf-8ea8-4c13-a290-a0beb21c70ad", false, "admin5@rac.com" },
                    { "a0000000-0000-0000-0000-000000000006", 0, false, "fcc6a197-dea8-4f2d-9d6e-f928358ad5cf", "ApplicationUser", "Admin 6", "admin6@rac.com", true, "Admin", 6, true, "6", false, null, "10000000006", "ADMIN6@RAC.COM", "ADMIN6@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000006", false, "null", "c22e80c1-40ec-4480-8565-453f4fadde9f", false, "admin6@rac.com" },
                    { "a0000000-0000-0000-0000-000000000007", 0, false, "da31f7ea-06e1-4a21-b578-f619069f09ce", "ApplicationUser", "Admin 7", "admin7@rac.com", true, "Admin", 7, true, "7", false, null, "10000000007", "ADMIN7@RAC.COM", "ADMIN7@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000007", false, "null", "b823ce6a-5988-42cc-bbb7-724e148bfacd", false, "admin7@rac.com" },
                    { "a0000000-0000-0000-0000-000000000008", 0, false, "808248d1-14fc-4728-b0cd-fbd4f4248c30", "ApplicationUser", "Admin 8", "admin8@rac.com", true, "Admin", 8, true, "8", false, null, "10000000008", "ADMIN8@RAC.COM", "ADMIN8@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000008", false, "null", "27795937-a2be-4592-bcc3-30dca41dde14", false, "admin8@rac.com" },
                    { "a0000000-0000-0000-0000-000000000009", 0, false, "85011543-9b26-4dcd-8c55-7531bcabc0c0", "ApplicationUser", "Admin 9", "admin9@rac.com", true, "Admin", 9, true, "9", false, null, "10000000009", "ADMIN9@RAC.COM", "ADMIN9@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000009", false, "null", "0f5ae9fc-a369-42a0-873e-79479da44fab", false, "admin9@rac.com" },
                    { "a0000000-0000-0000-0000-000000000010", 0, false, "f80bdfdf-584e-47a7-9874-99e5b7ae695e", "ApplicationUser", "Admin 10", "admin10@rac.com", true, "Admin", 10, true, "10", false, null, "10000000010", "ADMIN10@RAC.COM", "ADMIN10@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000010", false, "null", "9db5a39e-fb63-4ecf-926e-c890aa4b02ef", false, "admin10@rac.com" },
                    { "a0000000-0000-0000-0000-000000000011", 0, false, "5abec536-919c-4191-9c86-ee66b64e2f5b", "ApplicationUser", "Admin 11", "admin11@rac.com", true, "Admin", 11, true, "11", false, null, "10000000011", "ADMIN11@RAC.COM", "ADMIN11@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000011", false, "null", "179289a7-1337-4552-baea-6661794d219f", false, "admin11@rac.com" },
                    { "a0000000-0000-0000-0000-000000000012", 0, false, "a6c6eb94-db85-4a17-af01-a696a0ad079d", "ApplicationUser", "Admin 12", "admin12@rac.com", true, "Admin", 12, true, "12", false, null, "10000000012", "ADMIN12@RAC.COM", "ADMIN12@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000012", false, "null", "df3235c5-457e-45ed-98a9-7d182f9b3a93", false, "admin12@rac.com" },
                    { "a0000000-0000-0000-0000-000000000013", 0, false, "3ba350c8-1019-4c25-afe8-9ed90df81d43", "ApplicationUser", "Admin 13", "admin13@rac.com", true, "Admin", 13, true, "13", false, null, "10000000013", "ADMIN13@RAC.COM", "ADMIN13@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000013", false, "null", "4edebcca-58f3-4045-b96a-c1966f33667d", false, "admin13@rac.com" },
                    { "a0000000-0000-0000-0000-000000000014", 0, false, "a035fcc1-1bcf-4677-ad66-da065b9d81d4", "ApplicationUser", "Admin 14", "admin14@rac.com", true, "Admin", 14, true, "14", false, null, "10000000014", "ADMIN14@RAC.COM", "ADMIN14@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01100000014", false, "null", "ead2f4be-6486-4257-9fe8-4351d07afc01", false, "admin14@rac.com" },
                    { "b0000000-0000-0000-0000-000000000101", 0, false, "5ea78eee-6ddd-41ac-b75f-6bec60b31c01", "ApplicationUser", "Supervisor11", "supervisor11@rac.com", true, "Supervisor", 1, true, "11", false, null, "20000000101", "SUPERVISOR11@RAC.COM", "SUPERVISOR11@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000101", false, "null", "eab8f736-a331-431f-82f2-7c3beffd6b49", false, "supervisor11@rac.com" },
                    { "b0000000-0000-0000-0000-000000000102", 0, false, "18cbd568-92e6-4d57-96a3-a009a644e0e2", "ApplicationUser", "Supervisor12", "supervisor12@rac.com", true, "Supervisor", 1, true, "12", false, null, "20000000102", "SUPERVISOR12@RAC.COM", "SUPERVISOR12@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000102", false, "null", "e476a180-5abc-4c3a-947f-18bbcf434893", false, "supervisor12@rac.com" },
                    { "b0000000-0000-0000-0000-000000000103", 0, false, "201c6e31-c7a3-4ba7-8df1-b5cc549a4704", "ApplicationUser", "Supervisor13", "supervisor13@rac.com", true, "Supervisor", 1, true, "13", false, null, "20000000103", "SUPERVISOR13@RAC.COM", "SUPERVISOR13@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000103", false, "null", "64563957-ec15-437c-ad1b-d6624aa0e5a1", false, "supervisor13@rac.com" },
                    { "b0000000-0000-0000-0000-000000000201", 0, false, "b0852af6-8c5d-4692-9d29-ba4932fcfa97", "ApplicationUser", "Supervisor21", "supervisor21@rac.com", true, "Supervisor", 2, true, "21", false, null, "20000000201", "SUPERVISOR21@RAC.COM", "SUPERVISOR21@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000201", false, "null", "cd720f0e-b23d-48ae-828a-23649a463cdf", false, "supervisor21@rac.com" },
                    { "b0000000-0000-0000-0000-000000000202", 0, false, "ba6942b3-9a47-48f2-93af-b7dc676f0093", "ApplicationUser", "Supervisor22", "supervisor22@rac.com", true, "Supervisor", 2, true, "22", false, null, "20000000202", "SUPERVISOR22@RAC.COM", "SUPERVISOR22@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000202", false, "null", "296da985-7ab4-4950-8e51-f1aabd0e8f57", false, "supervisor22@rac.com" },
                    { "b0000000-0000-0000-0000-000000000203", 0, false, "ca3bcfe5-d6ad-452f-be01-63af2fc7162a", "ApplicationUser", "Supervisor23", "supervisor23@rac.com", true, "Supervisor", 2, true, "23", false, null, "20000000203", "SUPERVISOR23@RAC.COM", "SUPERVISOR23@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000203", false, "null", "717cc8fa-a0ca-48d9-b3e8-2c3294ee0138", false, "supervisor23@rac.com" },
                    { "b0000000-0000-0000-0000-000000000301", 0, false, "139461e6-9a42-4d0e-8f33-a5c43c088af8", "ApplicationUser", "Supervisor31", "supervisor31@rac.com", true, "Supervisor", 3, true, "31", false, null, "20000000301", "SUPERVISOR31@RAC.COM", "SUPERVISOR31@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000301", false, "null", "be6b3b3c-bfea-42eb-8635-05fc781468b3", false, "supervisor31@rac.com" },
                    { "b0000000-0000-0000-0000-000000000302", 0, false, "9c9a7586-d2f1-4c3d-92d6-8110b9142ee7", "ApplicationUser", "Supervisor32", "supervisor32@rac.com", true, "Supervisor", 3, true, "32", false, null, "20000000302", "SUPERVISOR32@RAC.COM", "SUPERVISOR32@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000302", false, "null", "bfd21106-622c-4adc-bfb3-2a6f09e7f9f9", false, "supervisor32@rac.com" },
                    { "b0000000-0000-0000-0000-000000000303", 0, false, "7168665c-7ebe-45a0-86bb-2f424869d61a", "ApplicationUser", "Supervisor33", "supervisor33@rac.com", true, "Supervisor", 3, true, "33", false, null, "20000000303", "SUPERVISOR33@RAC.COM", "SUPERVISOR33@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000303", false, "null", "774c5ced-4db1-4ea2-84f0-6a65a0c6a78e", false, "supervisor33@rac.com" },
                    { "b0000000-0000-0000-0000-000000000401", 0, false, "adc9195d-dc23-45ad-a849-764c8befbdff", "ApplicationUser", "Supervisor41", "supervisor41@rac.com", true, "Supervisor", 4, true, "41", false, null, "20000000401", "SUPERVISOR41@RAC.COM", "SUPERVISOR41@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000401", false, "null", "18acc141-1758-4103-b57a-2819014a7948", false, "supervisor41@rac.com" },
                    { "b0000000-0000-0000-0000-000000000402", 0, false, "ec622ced-ef3c-4515-980b-e7af13c9633a", "ApplicationUser", "Supervisor42", "supervisor42@rac.com", true, "Supervisor", 4, true, "42", false, null, "20000000402", "SUPERVISOR42@RAC.COM", "SUPERVISOR42@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000402", false, "null", "4a075495-5e76-4a0c-8388-7b3b6d04f670", false, "supervisor42@rac.com" },
                    { "b0000000-0000-0000-0000-000000000403", 0, false, "9af59e25-ded1-4f3d-864d-c761b37b6e7c", "ApplicationUser", "Supervisor43", "supervisor43@rac.com", true, "Supervisor", 4, true, "43", false, null, "20000000403", "SUPERVISOR43@RAC.COM", "SUPERVISOR43@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000403", false, "null", "690c970e-22f4-4224-a338-0096446e2b2f", false, "supervisor43@rac.com" },
                    { "b0000000-0000-0000-0000-000000000501", 0, false, "b53731eb-bb65-4919-b5af-02c4392b111d", "ApplicationUser", "Supervisor51", "supervisor51@rac.com", true, "Supervisor", 5, true, "51", false, null, "20000000501", "SUPERVISOR51@RAC.COM", "SUPERVISOR51@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000501", false, "null", "679d250d-42d9-4dea-b666-bb51b16ee034", false, "supervisor51@rac.com" },
                    { "b0000000-0000-0000-0000-000000000502", 0, false, "80e1c4a2-acf9-437d-b13c-93263b137c6b", "ApplicationUser", "Supervisor52", "supervisor52@rac.com", true, "Supervisor", 5, true, "52", false, null, "20000000502", "SUPERVISOR52@RAC.COM", "SUPERVISOR52@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000502", false, "null", "160836e5-8779-4c7f-845e-4370767e04ce", false, "supervisor52@rac.com" },
                    { "b0000000-0000-0000-0000-000000000503", 0, false, "764e2293-7d5d-4383-9eba-46a337cbbc47", "ApplicationUser", "Supervisor53", "supervisor53@rac.com", true, "Supervisor", 5, true, "53", false, null, "20000000503", "SUPERVISOR53@RAC.COM", "SUPERVISOR53@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000503", false, "null", "b4cf68d4-6128-4190-8c1f-8fbd9d5d61c9", false, "supervisor53@rac.com" },
                    { "b0000000-0000-0000-0000-000000000601", 0, false, "8248316f-9221-42c9-859f-f10f5412bc99", "ApplicationUser", "Supervisor61", "supervisor61@rac.com", true, "Supervisor", 6, true, "61", false, null, "20000000601", "SUPERVISOR61@RAC.COM", "SUPERVISOR61@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000601", false, "null", "d37989f3-b16e-4821-b96a-ed9d4830b737", false, "supervisor61@rac.com" },
                    { "b0000000-0000-0000-0000-000000000602", 0, false, "bcc0e97d-20e2-4ab4-8d20-ba5e93cffb94", "ApplicationUser", "Supervisor62", "supervisor62@rac.com", true, "Supervisor", 6, true, "62", false, null, "20000000602", "SUPERVISOR62@RAC.COM", "SUPERVISOR62@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000602", false, "null", "c3f53d13-1741-4d45-aa7c-15051ca35fb8", false, "supervisor62@rac.com" },
                    { "b0000000-0000-0000-0000-000000000603", 0, false, "ff551c12-d200-47e1-b5f7-eb8302f00700", "ApplicationUser", "Supervisor63", "supervisor63@rac.com", true, "Supervisor", 6, true, "63", false, null, "20000000603", "SUPERVISOR63@RAC.COM", "SUPERVISOR63@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000603", false, "null", "49a461aa-ca5f-4083-ae31-e57822097306", false, "supervisor63@rac.com" },
                    { "b0000000-0000-0000-0000-000000000701", 0, false, "ed25eff8-ae3e-4ede-96b5-ea3f14182ee0", "ApplicationUser", "Supervisor71", "supervisor71@rac.com", true, "Supervisor", 7, true, "71", false, null, "20000000701", "SUPERVISOR71@RAC.COM", "SUPERVISOR71@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000701", false, "null", "2ea70858-0acb-47ce-88ee-279a03f45096", false, "supervisor71@rac.com" },
                    { "b0000000-0000-0000-0000-000000000702", 0, false, "9759490d-7ea9-43f7-b408-b29867a5466f", "ApplicationUser", "Supervisor72", "supervisor72@rac.com", true, "Supervisor", 7, true, "72", false, null, "20000000702", "SUPERVISOR72@RAC.COM", "SUPERVISOR72@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000702", false, "null", "c3154cc6-28a9-4036-94b3-72c624c7eff3", false, "supervisor72@rac.com" },
                    { "b0000000-0000-0000-0000-000000000703", 0, false, "3243b8ed-47d1-4c05-89c0-c5c61deadba2", "ApplicationUser", "Supervisor73", "supervisor73@rac.com", true, "Supervisor", 7, true, "73", false, null, "20000000703", "SUPERVISOR73@RAC.COM", "SUPERVISOR73@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000703", false, "null", "85453c16-8933-494c-b3f4-ad4674912750", false, "supervisor73@rac.com" },
                    { "b0000000-0000-0000-0000-000000000801", 0, false, "5e1e3d0e-0a4d-4979-90d1-f7cefcfcb553", "ApplicationUser", "Supervisor81", "supervisor81@rac.com", true, "Supervisor", 8, true, "81", false, null, "20000000801", "SUPERVISOR81@RAC.COM", "SUPERVISOR81@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000801", false, "null", "29be86f5-9059-462d-8347-83a27eb81e07", false, "supervisor81@rac.com" },
                    { "b0000000-0000-0000-0000-000000000802", 0, false, "648473d9-6feb-4365-abcc-40d2ebce1f58", "ApplicationUser", "Supervisor82", "supervisor82@rac.com", true, "Supervisor", 8, true, "82", false, null, "20000000802", "SUPERVISOR82@RAC.COM", "SUPERVISOR82@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000802", false, "null", "4d9be9e0-1180-4cac-96de-10350349537c", false, "supervisor82@rac.com" },
                    { "b0000000-0000-0000-0000-000000000803", 0, false, "c1c8765e-c12f-40fe-82ea-a5e19eea7592", "ApplicationUser", "Supervisor83", "supervisor83@rac.com", true, "Supervisor", 8, true, "83", false, null, "20000000803", "SUPERVISOR83@RAC.COM", "SUPERVISOR83@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000803", false, "null", "36946d1a-76ab-4acd-8543-795977d57fe6", false, "supervisor83@rac.com" },
                    { "b0000000-0000-0000-0000-000000000901", 0, false, "c542e77f-4c7b-404d-a0d1-b561eb0aa21d", "ApplicationUser", "Supervisor91", "supervisor91@rac.com", true, "Supervisor", 9, true, "91", false, null, "20000000901", "SUPERVISOR91@RAC.COM", "SUPERVISOR91@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000901", false, "null", "77a769ba-9738-49cc-a1c3-f425bf1f08a4", false, "supervisor91@rac.com" },
                    { "b0000000-0000-0000-0000-000000000902", 0, false, "620d211b-07f8-4dc7-8f75-6a880ed1c29f", "ApplicationUser", "Supervisor92", "supervisor92@rac.com", true, "Supervisor", 9, true, "92", false, null, "20000000902", "SUPERVISOR92@RAC.COM", "SUPERVISOR92@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000902", false, "null", "fddc3506-e560-4ba7-8c9c-b7faffa8695f", false, "supervisor92@rac.com" },
                    { "b0000000-0000-0000-0000-000000000903", 0, false, "9e344c17-3a78-4f3f-bd6f-4ce67943086a", "ApplicationUser", "Supervisor93", "supervisor93@rac.com", true, "Supervisor", 9, true, "93", false, null, "20000000903", "SUPERVISOR93@RAC.COM", "SUPERVISOR93@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200000903", false, "null", "85d0d2bd-c5b2-4aa9-9dba-ac88eba4730d", false, "supervisor93@rac.com" },
                    { "b0000000-0000-0000-0000-000000001001", 0, false, "cd6ec507-2a9d-4c7b-85da-fe9092996cf9", "ApplicationUser", "Supervisor101", "supervisor101@rac.com", true, "Supervisor", 10, true, "101", false, null, "20000001001", "SUPERVISOR101@RAC.COM", "SUPERVISOR101@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001001", false, "null", "31c1e79a-e239-4618-b1d8-07d3457b1d5b", false, "supervisor101@rac.com" },
                    { "b0000000-0000-0000-0000-000000001002", 0, false, "7a7b14b5-a776-44a1-b14f-38417fee41ce", "ApplicationUser", "Supervisor102", "supervisor102@rac.com", true, "Supervisor", 10, true, "102", false, null, "20000001002", "SUPERVISOR102@RAC.COM", "SUPERVISOR102@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001002", false, "null", "e603d6d9-35af-43d5-866a-9c77ea3101f4", false, "supervisor102@rac.com" },
                    { "b0000000-0000-0000-0000-000000001003", 0, false, "efef8659-db13-4abf-a07f-529f040f845b", "ApplicationUser", "Supervisor103", "supervisor103@rac.com", true, "Supervisor", 10, true, "103", false, null, "20000001003", "SUPERVISOR103@RAC.COM", "SUPERVISOR103@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001003", false, "null", "67be1f36-4dc4-4323-b23e-a41e50aa75b6", false, "supervisor103@rac.com" },
                    { "b0000000-0000-0000-0000-000000001101", 0, false, "5dc4db7c-33de-4719-ad2f-d2308e05c145", "ApplicationUser", "Supervisor111", "supervisor111@rac.com", true, "Supervisor", 11, true, "111", false, null, "20000001101", "SUPERVISOR111@RAC.COM", "SUPERVISOR111@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001101", false, "null", "59f288af-30fb-4bd5-8b0b-cb8029c96654", false, "supervisor111@rac.com" },
                    { "b0000000-0000-0000-0000-000000001102", 0, false, "a21f25f9-8d9c-49c7-b953-c842d678b285", "ApplicationUser", "Supervisor112", "supervisor112@rac.com", true, "Supervisor", 11, true, "112", false, null, "20000001102", "SUPERVISOR112@RAC.COM", "SUPERVISOR112@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001102", false, "null", "674df1fc-ada1-4522-bdbe-9db8d4b314a3", false, "supervisor112@rac.com" },
                    { "b0000000-0000-0000-0000-000000001103", 0, false, "1bdc4dfb-7793-4259-898f-162286949f19", "ApplicationUser", "Supervisor113", "supervisor113@rac.com", true, "Supervisor", 11, true, "113", false, null, "20000001103", "SUPERVISOR113@RAC.COM", "SUPERVISOR113@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001103", false, "null", "ab9074fb-b97f-4f5d-b1c2-88ab30974f30", false, "supervisor113@rac.com" },
                    { "b0000000-0000-0000-0000-000000001201", 0, false, "0eca0386-3afb-4abe-b769-c631b0b83dc0", "ApplicationUser", "Supervisor121", "supervisor121@rac.com", true, "Supervisor", 12, true, "121", false, null, "20000001201", "SUPERVISOR121@RAC.COM", "SUPERVISOR121@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001201", false, "null", "7bc5ecba-cdbe-44e1-90d5-beba57e24c14", false, "supervisor121@rac.com" },
                    { "b0000000-0000-0000-0000-000000001202", 0, false, "c0df3b06-687d-4ffa-b256-fe7b5f585f88", "ApplicationUser", "Supervisor122", "supervisor122@rac.com", true, "Supervisor", 12, true, "122", false, null, "20000001202", "SUPERVISOR122@RAC.COM", "SUPERVISOR122@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001202", false, "null", "c87b9c84-9ab6-41fd-abd1-d412e63ff2db", false, "supervisor122@rac.com" },
                    { "b0000000-0000-0000-0000-000000001203", 0, false, "c372bf8a-39d3-4af0-a2bc-90cbbe3aecf2", "ApplicationUser", "Supervisor123", "supervisor123@rac.com", true, "Supervisor", 12, true, "123", false, null, "20000001203", "SUPERVISOR123@RAC.COM", "SUPERVISOR123@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001203", false, "null", "c3956f66-479d-43cf-b571-bfd6a746fee5", false, "supervisor123@rac.com" },
                    { "b0000000-0000-0000-0000-000000001301", 0, false, "f0f40f04-f79e-4b69-b7af-3ee302fbd809", "ApplicationUser", "Supervisor131", "supervisor131@rac.com", true, "Supervisor", 13, true, "131", false, null, "20000001301", "SUPERVISOR131@RAC.COM", "SUPERVISOR131@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001301", false, "null", "ea3a8764-8c6b-4ee9-b0d1-f8b17c436ba6", false, "supervisor131@rac.com" },
                    { "b0000000-0000-0000-0000-000000001302", 0, false, "bf1bae75-3cff-4b23-b401-924dba6485ae", "ApplicationUser", "Supervisor132", "supervisor132@rac.com", true, "Supervisor", 13, true, "132", false, null, "20000001302", "SUPERVISOR132@RAC.COM", "SUPERVISOR132@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001302", false, "null", "608e27af-1ef1-47a8-abe9-9358a432d505", false, "supervisor132@rac.com" },
                    { "b0000000-0000-0000-0000-000000001303", 0, false, "e3cd95a2-f6cb-4e28-9477-d32db3c5e79d", "ApplicationUser", "Supervisor133", "supervisor133@rac.com", true, "Supervisor", 13, true, "133", false, null, "20000001303", "SUPERVISOR133@RAC.COM", "SUPERVISOR133@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001303", false, "null", "54eb711f-db8b-43a0-b9eb-722df5de6f4f", false, "supervisor133@rac.com" },
                    { "b0000000-0000-0000-0000-000000001401", 0, false, "ce130b4f-8e08-42a2-a206-4016988989c3", "ApplicationUser", "Supervisor141", "supervisor141@rac.com", true, "Supervisor", 14, true, "141", false, null, "20000001401", "SUPERVISOR141@RAC.COM", "SUPERVISOR141@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001401", false, "null", "61297ec3-cda8-440f-bd8b-784830b6134a", false, "supervisor141@rac.com" },
                    { "b0000000-0000-0000-0000-000000001402", 0, false, "8b77ad0a-9d30-455b-b0b1-e596f1db6897", "ApplicationUser", "Supervisor142", "supervisor142@rac.com", true, "Supervisor", 14, true, "142", false, null, "20000001402", "SUPERVISOR142@RAC.COM", "SUPERVISOR142@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001402", false, "null", "535e6f8f-2eb2-4bc4-b202-c9016b3f80be", false, "supervisor142@rac.com" },
                    { "b0000000-0000-0000-0000-000000001403", 0, false, "e122ac14-09e2-4544-8842-1f10491b5ff7", "ApplicationUser", "Supervisor143", "supervisor143@rac.com", true, "Supervisor", 14, true, "143", false, null, "20000001403", "SUPERVISOR143@RAC.COM", "SUPERVISOR143@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01200001403", false, "null", "f8510fe2-76be-448a-9c3f-e2332ae14497", false, "supervisor143@rac.com" },
                    { "be95b123-31f7-4311-ae7d-5ebd2199651c", 0, false, "04bf0c8c-0a61-4f56-a777-8064e9e247be", "ApplicationUser", "SuperAdmin", "superadmin@rac.com", true, "System", 2, true, "SuperAdmin", false, null, "01040705236", "SUPERADMIN@RAC.COM", "SUPERADMIN@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01000000000", false, "null", "842457c4-b710-4506-9b27-b0f940cf1846", false, "superadmin@rac.com" },
                    { "c0000000-0000-0000-0000-000000000101", 0, false, "60b4d93b-8cbd-4841-9bc0-3501984f4c4b", "ApplicationUser", "Rider11", "rider11@rac.com", true, "Rider", 1, true, "11", false, null, "30000000101", "RIDER11@RAC.COM", "RIDER11@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000101", false, "null", "9c5b919b-55a0-4357-baf3-b4c9d4be503b", false, "rider11@rac.com" },
                    { "c0000000-0000-0000-0000-000000000102", 0, false, "9f6d7ada-6ef1-4f0d-b0cb-a6722642c36d", "ApplicationUser", "Rider12", "rider12@rac.com", true, "Rider", 1, true, "12", false, null, "30000000102", "RIDER12@RAC.COM", "RIDER12@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000102", false, "null", "459d54a7-5276-4eae-a712-09be0e732f44", false, "rider12@rac.com" },
                    { "c0000000-0000-0000-0000-000000000103", 0, false, "ef391b5a-e606-4060-b2fb-a9c6ecde4452", "ApplicationUser", "Rider13", "rider13@rac.com", true, "Rider", 1, true, "13", false, null, "30000000103", "RIDER13@RAC.COM", "RIDER13@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000103", false, "null", "d980c873-f115-4bb1-af2f-d9993ba5afe5", false, "rider13@rac.com" },
                    { "c0000000-0000-0000-0000-000000000104", 0, false, "37035967-d76e-4b19-b907-e3764c2de1f0", "ApplicationUser", "Rider14", "rider14@rac.com", true, "Rider", 1, true, "14", false, null, "30000000104", "RIDER14@RAC.COM", "RIDER14@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000104", false, "null", "e6cbaa76-28ca-4e64-95ab-0a825f86e246", false, "rider14@rac.com" },
                    { "c0000000-0000-0000-0000-000000000105", 0, false, "04ef9fb9-bcd9-4186-a827-15bedea9ad5b", "ApplicationUser", "Rider15", "rider15@rac.com", true, "Rider", 1, true, "15", false, null, "30000000105", "RIDER15@RAC.COM", "RIDER15@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000105", false, "null", "53a3de81-0266-4032-b0c9-8fa7462bc592", false, "rider15@rac.com" },
                    { "c0000000-0000-0000-0000-000000000201", 0, false, "e3b23f49-caa9-4079-b084-ebf7557bcf0c", "ApplicationUser", "Rider21", "rider21@rac.com", true, "Rider", 2, true, "21", false, null, "30000000201", "RIDER21@RAC.COM", "RIDER21@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000201", false, "null", "137789a3-b900-43ea-b02d-17313b0abf59", false, "rider21@rac.com" },
                    { "c0000000-0000-0000-0000-000000000202", 0, false, "e797314f-486b-4ca7-9574-6f4679fc28e9", "ApplicationUser", "Rider22", "rider22@rac.com", true, "Rider", 2, true, "22", false, null, "30000000202", "RIDER22@RAC.COM", "RIDER22@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000202", false, "null", "d1a8bf97-2648-4023-9615-1a19131f25a0", false, "rider22@rac.com" },
                    { "c0000000-0000-0000-0000-000000000203", 0, false, "ba336ab7-cfec-4f83-9d6c-471cc5bff8ae", "ApplicationUser", "Rider23", "rider23@rac.com", true, "Rider", 2, true, "23", false, null, "30000000203", "RIDER23@RAC.COM", "RIDER23@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000203", false, "null", "ccd74276-7dc6-48c9-881f-bc98831f824d", false, "rider23@rac.com" },
                    { "c0000000-0000-0000-0000-000000000204", 0, false, "87bcd5eb-44c5-42a6-b6c8-7d0b90017851", "ApplicationUser", "Rider24", "rider24@rac.com", true, "Rider", 2, true, "24", false, null, "30000000204", "RIDER24@RAC.COM", "RIDER24@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000204", false, "null", "a34ffe80-b7a3-4e4b-b992-2083d6e373b8", false, "rider24@rac.com" },
                    { "c0000000-0000-0000-0000-000000000205", 0, false, "6510562b-a12c-42a3-8461-6167a755098b", "ApplicationUser", "Rider25", "rider25@rac.com", true, "Rider", 2, true, "25", false, null, "30000000205", "RIDER25@RAC.COM", "RIDER25@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000205", false, "null", "33faa7ca-d089-4159-91ce-57cd4c9d33f8", false, "rider25@rac.com" },
                    { "c0000000-0000-0000-0000-000000000301", 0, false, "7181aaa5-a38e-414c-b65d-c213b921b002", "ApplicationUser", "Rider31", "rider31@rac.com", true, "Rider", 3, true, "31", false, null, "30000000301", "RIDER31@RAC.COM", "RIDER31@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000301", false, "null", "24e69beb-5fcd-4f55-ae06-64209f7a4146", false, "rider31@rac.com" },
                    { "c0000000-0000-0000-0000-000000000302", 0, false, "b7db9d34-6391-4c12-8fe2-fcb605b18614", "ApplicationUser", "Rider32", "rider32@rac.com", true, "Rider", 3, true, "32", false, null, "30000000302", "RIDER32@RAC.COM", "RIDER32@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000302", false, "null", "28e0d0f4-5bbc-45dc-b024-9ef2ff04a214", false, "rider32@rac.com" },
                    { "c0000000-0000-0000-0000-000000000303", 0, false, "b0565732-de18-4fd8-a2b5-3809b3ad194d", "ApplicationUser", "Rider33", "rider33@rac.com", true, "Rider", 3, true, "33", false, null, "30000000303", "RIDER33@RAC.COM", "RIDER33@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000303", false, "null", "4aad9e46-19ac-4e48-9aef-fbd001f0ebe7", false, "rider33@rac.com" },
                    { "c0000000-0000-0000-0000-000000000304", 0, false, "4b85b253-3e75-4a76-b103-1b4f3431e6c0", "ApplicationUser", "Rider34", "rider34@rac.com", true, "Rider", 3, true, "34", false, null, "30000000304", "RIDER34@RAC.COM", "RIDER34@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000304", false, "null", "0d394a05-4358-4eb5-ae34-f912eb652dff", false, "rider34@rac.com" },
                    { "c0000000-0000-0000-0000-000000000305", 0, false, "79205669-ce2e-4368-ba7a-1d9ed628232f", "ApplicationUser", "Rider35", "rider35@rac.com", true, "Rider", 3, true, "35", false, null, "30000000305", "RIDER35@RAC.COM", "RIDER35@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000305", false, "null", "b9232566-a3b3-4568-b53c-2753668147ff", false, "rider35@rac.com" },
                    { "c0000000-0000-0000-0000-000000000401", 0, false, "c98d5285-9910-4334-aa2a-36c0eea8e694", "ApplicationUser", "Rider41", "rider41@rac.com", true, "Rider", 4, true, "41", false, null, "30000000401", "RIDER41@RAC.COM", "RIDER41@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000401", false, "null", "2d1c352b-e3e0-4ec8-bb06-577e6ebc76ff", false, "rider41@rac.com" },
                    { "c0000000-0000-0000-0000-000000000402", 0, false, "0e7dd43e-b3a1-4502-b463-7c8476556001", "ApplicationUser", "Rider42", "rider42@rac.com", true, "Rider", 4, true, "42", false, null, "30000000402", "RIDER42@RAC.COM", "RIDER42@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000402", false, "null", "2dd14b98-0867-4110-bc75-9499f2431ea4", false, "rider42@rac.com" },
                    { "c0000000-0000-0000-0000-000000000403", 0, false, "8e3864c1-2b0a-4a2f-9d1e-7bbbdc93c603", "ApplicationUser", "Rider43", "rider43@rac.com", true, "Rider", 4, true, "43", false, null, "30000000403", "RIDER43@RAC.COM", "RIDER43@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000403", false, "null", "4d53f8ed-7b23-4c9e-92b9-1ed950748b67", false, "rider43@rac.com" },
                    { "c0000000-0000-0000-0000-000000000404", 0, false, "dfd7c5e3-9c10-46da-9e07-b9389aeb0aaa", "ApplicationUser", "Rider44", "rider44@rac.com", true, "Rider", 4, true, "44", false, null, "30000000404", "RIDER44@RAC.COM", "RIDER44@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000404", false, "null", "2ef21f98-7943-4b5f-9d9c-ae85644b45ea", false, "rider44@rac.com" },
                    { "c0000000-0000-0000-0000-000000000405", 0, false, "26b9f7a8-17b2-484d-aa3a-427f86d08cc3", "ApplicationUser", "Rider45", "rider45@rac.com", true, "Rider", 4, true, "45", false, null, "30000000405", "RIDER45@RAC.COM", "RIDER45@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000405", false, "null", "11e4e44d-8d2a-42b4-8c9d-aaab2ae9cbef", false, "rider45@rac.com" },
                    { "c0000000-0000-0000-0000-000000000501", 0, false, "7c222cb2-ca80-44a6-9f5b-a60202c89e0a", "ApplicationUser", "Rider51", "rider51@rac.com", true, "Rider", 5, true, "51", false, null, "30000000501", "RIDER51@RAC.COM", "RIDER51@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000501", false, "null", "9197af86-094b-4328-a564-152b79e4ac0f", false, "rider51@rac.com" },
                    { "c0000000-0000-0000-0000-000000000502", 0, false, "5e05a9bb-0f5e-49f1-99ba-c66919469787", "ApplicationUser", "Rider52", "rider52@rac.com", true, "Rider", 5, true, "52", false, null, "30000000502", "RIDER52@RAC.COM", "RIDER52@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000502", false, "null", "60acd223-a69b-4c9c-9bf8-8f0ea74bc6a4", false, "rider52@rac.com" },
                    { "c0000000-0000-0000-0000-000000000503", 0, false, "2115f273-4cca-4a76-880d-d67196143318", "ApplicationUser", "Rider53", "rider53@rac.com", true, "Rider", 5, true, "53", false, null, "30000000503", "RIDER53@RAC.COM", "RIDER53@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000503", false, "null", "ca54abab-2744-4495-9b00-4b9cc133b1d4", false, "rider53@rac.com" },
                    { "c0000000-0000-0000-0000-000000000504", 0, false, "8f6dae47-5fb1-4a2c-9a14-3849136ce4c1", "ApplicationUser", "Rider54", "rider54@rac.com", true, "Rider", 5, true, "54", false, null, "30000000504", "RIDER54@RAC.COM", "RIDER54@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000504", false, "null", "3065b4f0-8d41-4ce9-83ed-dd81f376fcc2", false, "rider54@rac.com" },
                    { "c0000000-0000-0000-0000-000000000505", 0, false, "6b23a606-0254-48f9-b59e-cb0656558311", "ApplicationUser", "Rider55", "rider55@rac.com", true, "Rider", 5, true, "55", false, null, "30000000505", "RIDER55@RAC.COM", "RIDER55@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000505", false, "null", "64d62e58-f312-4990-bdc9-4da8bcd2f1c0", false, "rider55@rac.com" },
                    { "c0000000-0000-0000-0000-000000000601", 0, false, "e8abff88-0063-4a4a-a159-5b17bffea4fd", "ApplicationUser", "Rider61", "rider61@rac.com", true, "Rider", 6, true, "61", false, null, "30000000601", "RIDER61@RAC.COM", "RIDER61@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000601", false, "null", "0787fa05-8c8a-4f94-a6d2-36cedeb1d47b", false, "rider61@rac.com" },
                    { "c0000000-0000-0000-0000-000000000602", 0, false, "449dff4e-5a74-48ef-b606-8248f5b4a6c6", "ApplicationUser", "Rider62", "rider62@rac.com", true, "Rider", 6, true, "62", false, null, "30000000602", "RIDER62@RAC.COM", "RIDER62@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000602", false, "null", "bf1c3df1-aed0-43d6-83a2-d67ef719f3f0", false, "rider62@rac.com" },
                    { "c0000000-0000-0000-0000-000000000603", 0, false, "27787eaf-566f-4b3d-8540-594baed53ccd", "ApplicationUser", "Rider63", "rider63@rac.com", true, "Rider", 6, true, "63", false, null, "30000000603", "RIDER63@RAC.COM", "RIDER63@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000603", false, "null", "6182f0d8-9cb3-485c-bf89-997bcae0cb19", false, "rider63@rac.com" },
                    { "c0000000-0000-0000-0000-000000000604", 0, false, "85b9df4b-e0da-4e8e-b2c8-706d69439ba1", "ApplicationUser", "Rider64", "rider64@rac.com", true, "Rider", 6, true, "64", false, null, "30000000604", "RIDER64@RAC.COM", "RIDER64@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000604", false, "null", "63f43218-e283-4bc2-aa4f-a442a3c053b0", false, "rider64@rac.com" },
                    { "c0000000-0000-0000-0000-000000000605", 0, false, "2103c862-e17a-49c8-92f9-9a4bd37ecbab", "ApplicationUser", "Rider65", "rider65@rac.com", true, "Rider", 6, true, "65", false, null, "30000000605", "RIDER65@RAC.COM", "RIDER65@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000605", false, "null", "0fee4ef9-c75b-43d3-9480-4af50da2346b", false, "rider65@rac.com" },
                    { "c0000000-0000-0000-0000-000000000701", 0, false, "3009083b-fcfa-4e13-92dd-be87a076cb0e", "ApplicationUser", "Rider71", "rider71@rac.com", true, "Rider", 7, true, "71", false, null, "30000000701", "RIDER71@RAC.COM", "RIDER71@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000701", false, "null", "9554305e-c485-4477-86cc-6ae87cb200ef", false, "rider71@rac.com" },
                    { "c0000000-0000-0000-0000-000000000702", 0, false, "60932f94-1fb0-4aca-915e-12f43da9e94e", "ApplicationUser", "Rider72", "rider72@rac.com", true, "Rider", 7, true, "72", false, null, "30000000702", "RIDER72@RAC.COM", "RIDER72@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000702", false, "null", "14e29049-953b-4eac-b00c-50a2e257b38a", false, "rider72@rac.com" },
                    { "c0000000-0000-0000-0000-000000000703", 0, false, "aa60bd13-3e4c-460e-9962-18f0cbcd5407", "ApplicationUser", "Rider73", "rider73@rac.com", true, "Rider", 7, true, "73", false, null, "30000000703", "RIDER73@RAC.COM", "RIDER73@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000703", false, "null", "3cdad9ae-3c52-4a8b-8ccd-ae36d149ab37", false, "rider73@rac.com" },
                    { "c0000000-0000-0000-0000-000000000704", 0, false, "58a31cc1-a0bf-4202-868b-2b60337af5cb", "ApplicationUser", "Rider74", "rider74@rac.com", true, "Rider", 7, true, "74", false, null, "30000000704", "RIDER74@RAC.COM", "RIDER74@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000704", false, "null", "0d5c66ba-586e-4001-9281-4411834f0952", false, "rider74@rac.com" },
                    { "c0000000-0000-0000-0000-000000000705", 0, false, "05b19e61-053c-43cc-9a3e-390d6a7fa9ad", "ApplicationUser", "Rider75", "rider75@rac.com", true, "Rider", 7, true, "75", false, null, "30000000705", "RIDER75@RAC.COM", "RIDER75@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000705", false, "null", "0889f239-d121-4993-8bc7-24d03c5145c0", false, "rider75@rac.com" },
                    { "c0000000-0000-0000-0000-000000000801", 0, false, "df56189f-db0d-493b-bf43-da22aa706a41", "ApplicationUser", "Rider81", "rider81@rac.com", true, "Rider", 8, true, "81", false, null, "30000000801", "RIDER81@RAC.COM", "RIDER81@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000801", false, "null", "daafadb6-ae1b-41dd-b2a6-2c0dfa63a082", false, "rider81@rac.com" },
                    { "c0000000-0000-0000-0000-000000000802", 0, false, "98be8342-2128-4204-aa02-69278f62be50", "ApplicationUser", "Rider82", "rider82@rac.com", true, "Rider", 8, true, "82", false, null, "30000000802", "RIDER82@RAC.COM", "RIDER82@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000802", false, "null", "6d14685a-7ee6-497f-aa8c-959fef57d86c", false, "rider82@rac.com" },
                    { "c0000000-0000-0000-0000-000000000803", 0, false, "794538fa-ed74-413a-aaad-9647537bb441", "ApplicationUser", "Rider83", "rider83@rac.com", true, "Rider", 8, true, "83", false, null, "30000000803", "RIDER83@RAC.COM", "RIDER83@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000803", false, "null", "d627183e-151c-4b21-86e8-08e4623b8d8f", false, "rider83@rac.com" },
                    { "c0000000-0000-0000-0000-000000000804", 0, false, "322fc309-188d-4da5-8b6f-265bfbaa184a", "ApplicationUser", "Rider84", "rider84@rac.com", true, "Rider", 8, true, "84", false, null, "30000000804", "RIDER84@RAC.COM", "RIDER84@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000804", false, "null", "373639d8-771f-4d65-9cf9-6cfecb0e4fba", false, "rider84@rac.com" },
                    { "c0000000-0000-0000-0000-000000000805", 0, false, "329cd3c7-c07a-4401-b3c4-5a1679f94838", "ApplicationUser", "Rider85", "rider85@rac.com", true, "Rider", 8, true, "85", false, null, "30000000805", "RIDER85@RAC.COM", "RIDER85@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000805", false, "null", "103920c6-7eec-46c8-8fd7-0cbc7f66a722", false, "rider85@rac.com" },
                    { "c0000000-0000-0000-0000-000000000901", 0, false, "55b46a2a-ade4-4566-b28a-96c67708e07d", "ApplicationUser", "Rider91", "rider91@rac.com", true, "Rider", 9, true, "91", false, null, "30000000901", "RIDER91@RAC.COM", "RIDER91@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000901", false, "null", "cd481d3f-fd78-4f34-8ee6-de1020a83004", false, "rider91@rac.com" },
                    { "c0000000-0000-0000-0000-000000000902", 0, false, "b8fad3f4-f3f4-4ed4-8628-62c35b68977d", "ApplicationUser", "Rider92", "rider92@rac.com", true, "Rider", 9, true, "92", false, null, "30000000902", "RIDER92@RAC.COM", "RIDER92@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000902", false, "null", "5d5ecc86-8a63-45b8-9aa3-962e7fc0ee3b", false, "rider92@rac.com" },
                    { "c0000000-0000-0000-0000-000000000903", 0, false, "7695f4dd-1ca0-40c5-a9ed-cc1f3033750e", "ApplicationUser", "Rider93", "rider93@rac.com", true, "Rider", 9, true, "93", false, null, "30000000903", "RIDER93@RAC.COM", "RIDER93@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000903", false, "null", "b798067d-7269-4541-9946-9f53a3a73375", false, "rider93@rac.com" },
                    { "c0000000-0000-0000-0000-000000000904", 0, false, "ab3bfcc3-05af-4770-8355-b9f0e6860eeb", "ApplicationUser", "Rider94", "rider94@rac.com", true, "Rider", 9, true, "94", false, null, "30000000904", "RIDER94@RAC.COM", "RIDER94@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000904", false, "null", "3abcc0d9-2289-4cfc-b3a2-9bf994f4cf45", false, "rider94@rac.com" },
                    { "c0000000-0000-0000-0000-000000000905", 0, false, "edd31077-722f-4651-8578-930fad08d513", "ApplicationUser", "Rider95", "rider95@rac.com", true, "Rider", 9, true, "95", false, null, "30000000905", "RIDER95@RAC.COM", "RIDER95@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500000905", false, "null", "31e48601-de58-41a1-b490-a69bfbde819b", false, "rider95@rac.com" },
                    { "c0000000-0000-0000-0000-000000001001", 0, false, "8bd09fc9-8c05-4186-96f1-546ec8ba9c40", "ApplicationUser", "Rider101", "rider101@rac.com", true, "Rider", 10, true, "101", false, null, "30000001001", "RIDER101@RAC.COM", "RIDER101@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001001", false, "null", "642345cf-7d85-47bd-a177-3d87fb5a6962", false, "rider101@rac.com" },
                    { "c0000000-0000-0000-0000-000000001002", 0, false, "290fcd9a-8929-472a-bedc-aceba6539000", "ApplicationUser", "Rider102", "rider102@rac.com", true, "Rider", 10, true, "102", false, null, "30000001002", "RIDER102@RAC.COM", "RIDER102@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001002", false, "null", "37abda38-643b-4013-8d6b-5bdec8b968e0", false, "rider102@rac.com" },
                    { "c0000000-0000-0000-0000-000000001003", 0, false, "2057b6b0-6eeb-4095-b0a1-ba0823375e38", "ApplicationUser", "Rider103", "rider103@rac.com", true, "Rider", 10, true, "103", false, null, "30000001003", "RIDER103@RAC.COM", "RIDER103@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001003", false, "null", "fd35748c-316c-46cf-a338-f7b0c61b43e7", false, "rider103@rac.com" },
                    { "c0000000-0000-0000-0000-000000001004", 0, false, "4fd5d4ea-2e98-41b1-b8f7-482d38c336a5", "ApplicationUser", "Rider104", "rider104@rac.com", true, "Rider", 10, true, "104", false, null, "30000001004", "RIDER104@RAC.COM", "RIDER104@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001004", false, "null", "0b971947-5a6e-4b82-9cda-1dd02a7dfe0b", false, "rider104@rac.com" },
                    { "c0000000-0000-0000-0000-000000001005", 0, false, "ee7a3815-aaa8-4b2c-8b63-ff8f14b117b1", "ApplicationUser", "Rider105", "rider105@rac.com", true, "Rider", 10, true, "105", false, null, "30000001005", "RIDER105@RAC.COM", "RIDER105@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001005", false, "null", "a0390751-d9a4-431e-9dbe-25ac5372699d", false, "rider105@rac.com" },
                    { "c0000000-0000-0000-0000-000000001101", 0, false, "f04f40fd-522d-4f3a-a78a-a15f854fa3a7", "ApplicationUser", "Rider111", "rider111@rac.com", true, "Rider", 11, true, "111", false, null, "30000001101", "RIDER111@RAC.COM", "RIDER111@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001101", false, "null", "93d84d20-edbc-4d69-872e-f7f64c527f68", false, "rider111@rac.com" },
                    { "c0000000-0000-0000-0000-000000001102", 0, false, "e3e4b90f-dcec-4754-852f-b9c13c212d3d", "ApplicationUser", "Rider112", "rider112@rac.com", true, "Rider", 11, true, "112", false, null, "30000001102", "RIDER112@RAC.COM", "RIDER112@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001102", false, "null", "2619b8b9-5751-4681-9239-74ba6d331c26", false, "rider112@rac.com" },
                    { "c0000000-0000-0000-0000-000000001103", 0, false, "fb5e82f5-e836-45e0-8db6-cb629cb86529", "ApplicationUser", "Rider113", "rider113@rac.com", true, "Rider", 11, true, "113", false, null, "30000001103", "RIDER113@RAC.COM", "RIDER113@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001103", false, "null", "cacaa04a-ad4f-4c68-8268-7446ced4ac09", false, "rider113@rac.com" },
                    { "c0000000-0000-0000-0000-000000001104", 0, false, "6e9266c7-0a90-4b93-816b-31f5a458f48e", "ApplicationUser", "Rider114", "rider114@rac.com", true, "Rider", 11, true, "114", false, null, "30000001104", "RIDER114@RAC.COM", "RIDER114@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001104", false, "null", "85a3430a-5300-4f1d-ad90-7346fba8cd56", false, "rider114@rac.com" },
                    { "c0000000-0000-0000-0000-000000001105", 0, false, "a917a1f0-1d5e-4ca9-8bef-956335bb83e7", "ApplicationUser", "Rider115", "rider115@rac.com", true, "Rider", 11, true, "115", false, null, "30000001105", "RIDER115@RAC.COM", "RIDER115@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001105", false, "null", "d9079432-6e67-4bd0-83c6-36a2a220373c", false, "rider115@rac.com" },
                    { "c0000000-0000-0000-0000-000000001201", 0, false, "e4e7e67a-1e42-452d-b77c-f60263984103", "ApplicationUser", "Rider121", "rider121@rac.com", true, "Rider", 12, true, "121", false, null, "30000001201", "RIDER121@RAC.COM", "RIDER121@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001201", false, "null", "e8c97e19-e45f-4987-b268-721a729e01ec", false, "rider121@rac.com" },
                    { "c0000000-0000-0000-0000-000000001202", 0, false, "0799869e-1dae-4b66-b9ba-933b77bc76fb", "ApplicationUser", "Rider122", "rider122@rac.com", true, "Rider", 12, true, "122", false, null, "30000001202", "RIDER122@RAC.COM", "RIDER122@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001202", false, "null", "65107c37-83ae-48ac-9460-4dadb3e4990b", false, "rider122@rac.com" },
                    { "c0000000-0000-0000-0000-000000001203", 0, false, "b0028212-1149-4875-9733-2343b68a97e0", "ApplicationUser", "Rider123", "rider123@rac.com", true, "Rider", 12, true, "123", false, null, "30000001203", "RIDER123@RAC.COM", "RIDER123@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001203", false, "null", "697f50ac-99a8-42fd-95cd-d71df986f4a6", false, "rider123@rac.com" },
                    { "c0000000-0000-0000-0000-000000001204", 0, false, "e4d3ed83-b1c5-41f1-ac2a-dc4a287cb826", "ApplicationUser", "Rider124", "rider124@rac.com", true, "Rider", 12, true, "124", false, null, "30000001204", "RIDER124@RAC.COM", "RIDER124@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001204", false, "null", "dcdd2a4a-55af-41e7-ab13-8ec44c84ba27", false, "rider124@rac.com" },
                    { "c0000000-0000-0000-0000-000000001205", 0, false, "ddf1c48e-7112-4b80-a910-7c41ed7f70ec", "ApplicationUser", "Rider125", "rider125@rac.com", true, "Rider", 12, true, "125", false, null, "30000001205", "RIDER125@RAC.COM", "RIDER125@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001205", false, "null", "9216c70b-5ebf-4e46-b034-5aa3d74e28f3", false, "rider125@rac.com" },
                    { "c0000000-0000-0000-0000-000000001301", 0, false, "d387fd71-9dbb-4e46-ad70-9004567504a8", "ApplicationUser", "Rider131", "rider131@rac.com", true, "Rider", 13, true, "131", false, null, "30000001301", "RIDER131@RAC.COM", "RIDER131@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001301", false, "null", "5cfe3035-2de2-4ea5-8e72-fb675ce1d7a9", false, "rider131@rac.com" },
                    { "c0000000-0000-0000-0000-000000001302", 0, false, "64a58fad-671c-4208-b703-f1ab468af2f4", "ApplicationUser", "Rider132", "rider132@rac.com", true, "Rider", 13, true, "132", false, null, "30000001302", "RIDER132@RAC.COM", "RIDER132@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001302", false, "null", "30bbcfe5-6a47-4928-92df-e8228e790cb8", false, "rider132@rac.com" },
                    { "c0000000-0000-0000-0000-000000001303", 0, false, "47f1e28f-52d5-49fc-b5b5-7414a8bdaac2", "ApplicationUser", "Rider133", "rider133@rac.com", true, "Rider", 13, true, "133", false, null, "30000001303", "RIDER133@RAC.COM", "RIDER133@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001303", false, "null", "44e3264d-de47-4ad9-a36a-6f5d2c23b386", false, "rider133@rac.com" },
                    { "c0000000-0000-0000-0000-000000001304", 0, false, "429de347-22d1-4f5a-85a9-abb52a30b58e", "ApplicationUser", "Rider134", "rider134@rac.com", true, "Rider", 13, true, "134", false, null, "30000001304", "RIDER134@RAC.COM", "RIDER134@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001304", false, "null", "366262c9-6a13-4a8e-b043-e20b4f573174", false, "rider134@rac.com" },
                    { "c0000000-0000-0000-0000-000000001305", 0, false, "fa4d5336-4292-4ab3-a5ec-5bea189946d0", "ApplicationUser", "Rider135", "rider135@rac.com", true, "Rider", 13, true, "135", false, null, "30000001305", "RIDER135@RAC.COM", "RIDER135@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001305", false, "null", "788ad5b1-4f40-4f31-988a-b5f19221a70a", false, "rider135@rac.com" },
                    { "c0000000-0000-0000-0000-000000001401", 0, false, "90225489-0231-40c7-afff-dc09907a2637", "ApplicationUser", "Rider141", "rider141@rac.com", true, "Rider", 14, true, "141", false, null, "30000001401", "RIDER141@RAC.COM", "RIDER141@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001401", false, "null", "940b54e1-a5d5-4315-815f-bd27f4c80e62", false, "rider141@rac.com" },
                    { "c0000000-0000-0000-0000-000000001402", 0, false, "6963f9cd-8e56-4e0b-963f-27914041ccf8", "ApplicationUser", "Rider142", "rider142@rac.com", true, "Rider", 14, true, "142", false, null, "30000001402", "RIDER142@RAC.COM", "RIDER142@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001402", false, "null", "db612eb7-e6f9-406a-8b92-ed9d816eb6d4", false, "rider142@rac.com" },
                    { "c0000000-0000-0000-0000-000000001403", 0, false, "7279888c-624d-49fc-8aa9-d3f5d8d1f7a1", "ApplicationUser", "Rider143", "rider143@rac.com", true, "Rider", 14, true, "143", false, null, "30000001403", "RIDER143@RAC.COM", "RIDER143@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001403", false, "null", "9bf3a2d3-c1f5-42ad-a0d4-e2a2cba5f8b9", false, "rider143@rac.com" },
                    { "c0000000-0000-0000-0000-000000001404", 0, false, "c28a43fc-22df-4abd-9bfd-eff7ada9262c", "ApplicationUser", "Rider144", "rider144@rac.com", true, "Rider", 14, true, "144", false, null, "30000001404", "RIDER144@RAC.COM", "RIDER144@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001404", false, "null", "dc26929f-b713-45b4-9ad1-dc80c383377a", false, "rider144@rac.com" },
                    { "c0000000-0000-0000-0000-000000001405", 0, false, "8f5efa8a-af2b-4c52-86c3-5ee886a00f39", "ApplicationUser", "Rider145", "rider145@rac.com", true, "Rider", 14, true, "145", false, null, "30000001405", "RIDER145@RAC.COM", "RIDER145@RAC.COM", "AQAAAAIAAYagAAAAEIhEUbLxSHukOxLF9oRriXwr+E5qAhIYyPCUKvQYhKIq9wAG7VM1N7vfwT+nPwbLCw==", "01500001405", false, "null", "3bec1f07-076a-4c9d-828c-0f9b68954b00", false, "rider145@rac.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000001" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000002" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000003" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000004" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000005" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000006" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000007" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000008" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000009" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000010" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000011" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000012" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000013" },
                    { "f40de833-06d3-4a30-bee2-20b25017528e", "a0000000-0000-0000-0000-000000000014" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000101" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000102" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000103" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000201" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000202" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000203" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000301" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000302" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000303" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000401" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000402" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000403" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000501" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000502" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000503" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000601" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000602" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000603" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000701" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000702" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000703" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000801" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000802" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000803" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000901" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000902" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000000903" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001001" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001002" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001003" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001101" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001102" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001103" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001201" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001202" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001203" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001301" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001302" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001303" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001401" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001402" },
                    { "500bd099-acde-4ab5-a043-1a2b48e4ecdf", "b0000000-0000-0000-0000-000000001403" },
                    { "d3dcbc1d-12fd-40a1-9366-76bb0961229b", "be95b123-31f7-4311-ae7d-5ebd2199651c" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000101" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000102" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000103" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000104" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000105" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000201" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000202" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000203" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000204" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000205" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000301" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000302" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000303" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000304" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000305" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000401" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000402" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000403" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000404" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000405" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000501" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000502" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000503" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000504" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000505" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000601" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000602" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000603" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000604" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000605" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000701" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000702" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000703" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000704" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000705" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000801" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000802" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000803" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000804" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000805" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000901" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000902" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000903" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000904" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000000905" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001001" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001002" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001003" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001004" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001005" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001101" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001102" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001103" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001104" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001105" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001201" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001202" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001203" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001204" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001205" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001301" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001302" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001303" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001304" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001305" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001401" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001402" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001403" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001404" },
                    { "3e7462e0-7266-43f5-953a-a7ebba217605", "c0000000-0000-0000-0000-000000001405" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
