using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RideAboveClouds.RAC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddnewcolumnforEntityTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Longitude",
                table: "Tracks",
                newName: "StartingAreaLongitude");

            migrationBuilder.RenameColumn(
                name: "Latitude",
                table: "Tracks",
                newName: "StartingAreaLatitude");

            migrationBuilder.AddColumn<double>(
                name: "EndingAreaLatitude",
                table: "Tracks",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "EndingAreaLongitude",
                table: "Tracks",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.CreateIndex(
                name: "IX_PaymentPoints_UserId",
                table: "PaymentPoints",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentPoints_Users_UserId",
                table: "PaymentPoints",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentPoints_Users_UserId",
                table: "PaymentPoints");

            migrationBuilder.DropIndex(
                name: "IX_PaymentPoints_UserId",
                table: "PaymentPoints");

            migrationBuilder.DropColumn(
                name: "EndingAreaLatitude",
                table: "Tracks");

            migrationBuilder.DropColumn(
                name: "EndingAreaLongitude",
                table: "Tracks");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "PaymentPoints");

            migrationBuilder.RenameColumn(
                name: "StartingAreaLongitude",
                table: "Tracks",
                newName: "Longitude");

            migrationBuilder.RenameColumn(
                name: "StartingAreaLatitude",
                table: "Tracks",
                newName: "Latitude");

            migrationBuilder.RenameColumn(
                name: "IsActivePoint",
                table: "PaymentPoints",
                newName: "IsActive");
        }
    }
}
