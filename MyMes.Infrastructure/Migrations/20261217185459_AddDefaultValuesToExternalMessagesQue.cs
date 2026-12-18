using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyMes.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultValuesToExternalMessagesQue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExternalMessagesQueStatus",
                table: "ExternalMessagesQues",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsError",
                table: "ExternalMessagesQues",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsProcessed",
                table: "ExternalMessagesQues",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExternalMessagesQueStatus",
                table: "ExternalMessagesQues");

            migrationBuilder.DropColumn(
                name: "IsError",
                table: "ExternalMessagesQues");

            migrationBuilder.DropColumn(
                name: "IsProcessed",
                table: "ExternalMessagesQues");
        }
    }
}
