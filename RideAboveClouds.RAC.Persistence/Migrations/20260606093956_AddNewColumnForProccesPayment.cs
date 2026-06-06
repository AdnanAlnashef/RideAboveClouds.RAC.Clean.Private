using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RideAboveClouds.RAC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNewColumnForProccesPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "ProccesPayments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "ShopeId",
                table: "ProccesPayments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProccesPayments_ShopeId",
                table: "ProccesPayments",
                column: "ShopeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProccesPayments_Shopes_ShopeId",
                table: "ProccesPayments",
                column: "ShopeId",
                principalTable: "Shopes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProccesPayments_Shopes_ShopeId",
                table: "ProccesPayments");

            migrationBuilder.DropIndex(
                name: "IX_ProccesPayments_ShopeId",
                table: "ProccesPayments");

            migrationBuilder.DropColumn(
                name: "ShopeId",
                table: "ProccesPayments");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "ProccesPayments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
