using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kursadarbs_V4.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixDbDelivery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "DeliveryTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "DeliveryTypes");
        }
    }
}
