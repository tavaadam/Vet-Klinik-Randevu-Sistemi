using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinikRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class ApiVeMcpDestegi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "McpAnahtari",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 64,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "McpAnahtari",
                table: "AspNetUsers");
        }
    }
}
