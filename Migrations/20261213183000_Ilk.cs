using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetKlinikRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class Ilk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EvcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    EvcilHayvanAdi = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    AsiAdi = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    YapildigiTarih = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SonrakiDozTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Notlar = table.Column<string>(type: "TEXT", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EvcilHayvanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Tur = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Irk = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Kilo = table.Column<decimal>(type: "TEXT", nullable: false),
                    SahipAdSoyad = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    SahipTelefon = table.Column<string>(type: "TEXT", maxLength: 15, nullable: true),
                    KlinikOnayliMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvcilHayvanlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Kategori = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    SureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                    Ucret = table.Column<decimal>(type: "TEXT", nullable: false),
                    AktifMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Veterinerler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Uzmanlik = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Eposta = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CalismaSaatleri = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    DeneyimYili = table.Column<int>(type: "INTEGER", nullable: false),
                    BugunMusaitMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinerler", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "AsiKayitlari",
                columns: new[] { "Id", "AsiAdi", "EvcilHayvanAdi", "EvcilHayvanId", "Notlar", "SonrakiDozTarihi", "YapildigiTarih" },
                values: new object[,]
                {
                    { 1, "Kedi Karma Aşısı (1. Doz)", "Pamuk", 1, "Herhangi bir yan etki gözlenmedi.", new DateTime(2027, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Kuduz Aşısı", "Pamuk", 1, "Yıllık tekrar dozu yaklaşıyor.", new DateTime(2027, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Köpek Karma Aşısı", "Karabaş", 2, "Genel kontrol ile birlikte uygulandı.", new DateTime(2027, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "EvcilHayvanlar",
                columns: new[] { "Id", "Ad", "DogumTarihi", "Irk", "Kilo", "KlinikOnayliMi", "SahipAdSoyad", "SahipTelefon", "Tur" },
                values: new object[,]
                {
                    { 1, "Pamuk", new DateTime(2023, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Tekir", 4.2m, true, "Ayşe Demir", "05321234567", "Kedi" },
                    { 2, "Karabaş", new DateTime(2021, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Golden Retriever", 28.5m, true, "Mehmet Çelik", "05439876543", "Köpek" },
                    { 3, "Limon", new DateTime(2024, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Muhabbet Kuşu", 0.1m, false, "Elif Şahin", null, "Kuş" },
                    { 4, "Duman", new DateTime(2022, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "British Shorthair", 5.4m, true, "Ayşe Demir", "05321234567", "Kedi" },
                    { 5, "Tarçın", new DateTime(2023, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cocker", 13.8m, true, "Caner Aydın", "05551112233", "Köpek" }
                });

            migrationBuilder.InsertData(
                table: "Hizmetler",
                columns: new[] { "Id", "Aciklama", "Ad", "AktifMi", "Kategori", "SureDakika", "Ucret" },
                values: new object[,]
                {
                    { 1, "Evcil hayvanınızın genel sağlık kontrolü, kilo takibi ve fiziksel muayenesi.", "Genel Muayene", true, "Muayene ve Teşhis", 30, 750m },
                    { 2, "Kedi ve köpekler için koruyucu karma aşı uygulaması ve aşı takvimi planlaması.", "Karma Aşı Uygulaması", true, "Aşı ve Koruma", 20, 900m },
                    { 3, "Anestezi altında cerrahi kısırlaştırma işlemi ve operasyon sonrası ilk kontrol.", "Kısırlaştırma Operasyonu", true, "Cerrahi", 90, 4500m },
                    { 4, "Ağız ve diş sağlığı kontrolü ile ultrasonik diş taşı temizliği.", "Diş Taşları Temizliği", true, "Bakım ve Hijyen", 45, 2000m },
                    { 5, "Tüy bakımı, makas veya makine tıraşı, tırnak kesimi ve kulak temizliği.", "Tıraş ve Genel Bakım", true, "Bakım ve Hijyen", 60, 1100m },
                    { 6, "Mevsimsel iç ve dış parazit damla veya tablet uygulaması.", "İç ve Dış Parazit Uygulaması", true, "Aşı ve Koruma", 15, 650m },
                    { 7, "Yıllık zorunlu kuduz aşısı uygulaması ve resmi kayıt işlemi.", "Kuduz Aşısı Uygulaması", true, "Aşı ve Koruma", 20, 750m },
                    { 8, "Deri altı mikroçip yerleştirilmesi ve evcil hayvan kimlik belgesi düzenlenmesi.", "Mikroçip ve Pasaport Kaydı", true, "Aşı ve Koruma", 20, 900m },
                    { 9, "Tam kan sayımı (hemogram) ve temel organ fonksiyonlarını ölçen biyokimya analizi.", "Kan ve Biyokimya Tahlili", true, "Muayene ve Teşhis", 35, 1400m },
                    { 10, "Batın ultrasonografisi ve dijital röntgen görüntüleme hizmeti.", "Ultrason ve Röntgen Çekimi", true, "Muayene ve Teşhis", 40, 1850m },
                    { 11, "Kesik, apse veya deri altı kitlelerinin lokal ya da genel anestezi ile operasyonu.", "Yumuşak Doku ve Yara Cerrahisi", true, "Cerrahi", 75, 3600m }
                });

            migrationBuilder.InsertData(
                table: "Veterinerler",
                columns: new[] { "Id", "AdSoyad", "BugunMusaitMi", "CalismaSaatleri", "DeneyimYili", "Eposta", "Uzmanlik" },
                values: new object[,]
                {
                    { 1, "Dr. Ahmet Yılmaz", true, "09:00 - 17:00", 9, "ahmet.yilmaz@pativeteriner.com", "Cerrahi ve Küçük Hayvan" },
                    { 2, "Dr. Zeynep Kaya", true, "09:30 - 18:00", 6, "zeynep.kaya@pativeteriner.com", "Dahiliye ve Aşılama" },
                    { 3, "Dr. Murat Demir", false, "10:00 - 18:30", 5, "murat.demir@pativeteriner.com", "Dermatoloji ve Egzotik Hayvan" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Veterinerler_Eposta",
                table: "Veterinerler",
                column: "Eposta",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiKayitlari");

            migrationBuilder.DropTable(
                name: "EvcilHayvanlar");

            migrationBuilder.DropTable(
                name: "Hizmetler");

            migrationBuilder.DropTable(
                name: "Veterinerler");
        }
    }
}
