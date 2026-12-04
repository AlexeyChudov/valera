using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ValeraApi.Data;

#nullable disable

namespace ValeraApi.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261127000000_AddAuthenticationAndOwnership")]
public partial class AddAuthenticationAndOwnership : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Username = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                Role = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Users", x => x.Id));

        migrationBuilder.CreateIndex(name: "IX_Users_Email", table: "Users", column: "Email", unique: true);
        migrationBuilder.AddColumn<int>(name: "OwnerUserId", table: "Valeras", type: "INTEGER", nullable: true);
        migrationBuilder.CreateIndex(name: "IX_Valeras_OwnerUserId", table: "Valeras", column: "OwnerUserId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_Valeras_OwnerUserId", table: "Valeras");
        migrationBuilder.DropColumn(name: "OwnerUserId", table: "Valeras");
        migrationBuilder.DropTable(name: "Users");
    }
}
