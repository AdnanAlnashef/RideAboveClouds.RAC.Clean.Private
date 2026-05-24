using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RideAboveClouds.RAC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EditEntityCompany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OfficialNumber",
                table: "SponsoringCompanies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OfficialNumber",
                table: "SponsoringCompanies");
        }
    }
}
