using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ValeraApi.Migrations
{
    /// <inheritdoc />
    public partial class AddValeraName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Valeras",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "Валера");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "Valeras");
        }
    }
}
