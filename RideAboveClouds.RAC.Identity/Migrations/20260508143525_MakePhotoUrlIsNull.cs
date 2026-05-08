using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RideAboveClouds.RAC.Identity.Migrations
{
    /// <inheritdoc />
    public partial class MakePhotoUrlIsNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "74a0a61f-0efc-4fb8-8d56-13a63b01cd2c",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "61fe8139-1ae2-4dcc-a4c7-e30f0909c8f5", "AQAAAAIAAYagAAAAEJ8D850ueTwEJ3brASoS0lWuIpnpLvLXkXnBPyHVd8yPX8Isl59yWyjJuvcs84fZrQ==", "238ebb0a-27fc-4fff-a79b-1ce215044b5b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "be95b123-31f7-4311-ae7d-5ebd2199651c",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "f24c933f-1eaa-462b-8b6f-019ad2e397ba", "AQAAAAIAAYagAAAAEBm9C/8FgPCzNodO7tvgm9IqOR7P0hlyPhN7ntbERhujrcqOAEKPnzMQWdsT224r3g==", "2b66d0f7-a087-4d7e-8438-0c9e5c3f4e4f" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "bf5a6e63-bed7-46fb-9445-6d1131ee5066",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "32d3fe81-ef30-4a26-bdb6-1a80d2d6e22f", "AQAAAAIAAYagAAAAEA1w27T4bOsVjmJvAudzsoAhJhElFZnQq3nTi4U1Y/y2eWnhGVo+GFTCwbTjjCgU8w==", "b80d3783-f71f-485d-bc1c-b3d76c9f16e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "74a0a61f-0efc-4fb8-8d56-13a63b01cd2c",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "326b0ccf-a40e-43cc-95ab-ff8282d18ce7", "AQAAAAIAAYagAAAAEGOQpHXyRkhEzNMBRUOG/+5e7AHWDNHYhskU+1Zk+frjN/EcKi/ne/twlzx/Nj5yzg==", "6e53ed8b-1bfe-4bcf-9e6f-9427f2f12076" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "be95b123-31f7-4311-ae7d-5ebd2199651c",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e41c4acf-ea85-41f1-bd52-32fbfcbf8074", "AQAAAAIAAYagAAAAEOqOMJzFxXdKpzkGKQs9iEH4ESjbm0NY9dl8YTpxsUZI81CsOwjXzd7JsswaYOK1Xg==", "292f8d01-5f69-44eb-9bd5-bbd1379a094d" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "bf5a6e63-bed7-46fb-9445-6d1131ee5066",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "212ed37d-f006-4d2d-9625-9b4435f266d5", "AQAAAAIAAYagAAAAECM5Poc27xQo8IVi6HVF2wGhqmcWdU+W58AMhalKoaU39GPNvTQhXf5D3+BgmMIRtw==", "e43c17d7-ddfd-4256-b704-6b6d62912cc6" });
        }
    }
}
