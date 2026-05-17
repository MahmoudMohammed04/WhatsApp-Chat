using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Project2.Migrations
{
    /// <inheritdoc />
    public partial class MessageSeenDelivered : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeliveredCount",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ExpectedRecipientsCount",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ReadCount",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveredCount",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "ExpectedRecipientsCount",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "ReadCount",
                table: "Messages");
        }
    }
}
