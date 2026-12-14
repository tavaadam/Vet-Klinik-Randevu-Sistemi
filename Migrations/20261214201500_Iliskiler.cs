using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetKlinikRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class Iliskiler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Muayene ve Teşhis" },
                    { 2, "Aşı ve Koruma" },
                    { 3, "Cerrahi" },
                    { 4, "Bakım ve Hijyen" }
                });

            migrationBuilder.AddColumn<int>(
                name: "KategoriId",
                table: "Hizmetler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 1,
                column: "KategoriId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 2,
                column: "KategoriId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 3,
                column: "KategoriId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 4,
                column: "KategoriId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 5,
                column: "KategoriId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 6,
                column: "KategoriId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 7,
                column: "KategoriId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 8,
                column: "KategoriId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 9,
                column: "KategoriId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 10,
                column: "KategoriId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 11,
                column: "KategoriId",
                value: 3);

            migrationBuilder.DropColumn(
                name: "Kategori",
                table: "Hizmetler");

            migrationBuilder.DropColumn(
                name: "EvcilHayvanAdi",
                table: "AsiKayitlari");

            migrationBuilder.CreateIndex(
                name: "IX_Hizmetler_KategoriId",
                table: "Hizmetler",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_EvcilHayvanId",
                table: "AsiKayitlari",
                column: "EvcilHayvanId");

            migrationBuilder.AddForeignKey(
                name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanId",
                table: "AsiKayitlari",
                column: "EvcilHayvanId",
                principalTable: "EvcilHayvanlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Hizmetler_Kategoriler_KategoriId",
                table: "Hizmetler",
                column: "KategoriId",
                principalTable: "Kategoriler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanId",
                table: "AsiKayitlari");

            migrationBuilder.DropForeignKey(
                name: "FK_Hizmetler_Kategoriler_KategoriId",
                table: "Hizmetler");

            migrationBuilder.DropIndex(
                name: "IX_Hizmetler_KategoriId",
                table: "Hizmetler");

            migrationBuilder.DropIndex(
                name: "IX_AsiKayitlari_EvcilHayvanId",
                table: "AsiKayitlari");

            migrationBuilder.AddColumn<string>(
                name: "Kategori",
                table: "Hizmetler",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "Muayene ve Teşhis");

            migrationBuilder.AddColumn<string>(
                name: "EvcilHayvanAdi",
                table: "AsiKayitlari",
                type: "TEXT",
                maxLength: 40,
                nullable: false,
                defaultValue: "");

            migrationBuilder.DropColumn(
                name: "KategoriId",
                table: "Hizmetler");

            migrationBuilder.DropTable(
                name: "Kategoriler");
        }
    }
}
