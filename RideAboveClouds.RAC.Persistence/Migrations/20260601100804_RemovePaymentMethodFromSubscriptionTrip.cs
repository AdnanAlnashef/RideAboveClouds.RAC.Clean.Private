using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RideAboveClouds.RAC.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemovePaymentMethodFromSubscriptionTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "SubscriptionTrips");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentMethod",
                table: "SubscriptionTrips",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
