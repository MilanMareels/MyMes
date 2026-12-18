using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyMes.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExternalMessagesQue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExternalMessagesQues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JSON = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalMessagesQues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalMessagesQueSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Timer = table.Column<int>(type: "int", nullable: false),
                    Items = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalMessagesQueSettings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExternalMessagesQues");

            migrationBuilder.DropTable(
                name: "ExternalMessagesQueSettings");
        }
    }
}
