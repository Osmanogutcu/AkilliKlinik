using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliKlinik.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ilaclar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barkod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EtkenMadde = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ilaclar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kisiler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TCKimlik = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Unvan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Brans = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OdaNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MuayeneUcreti = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    KanGrubu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Alerjiler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KronikHastaliklar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SigortaTuru = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kisiler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<int>(type: "int", nullable: false),
                    DoktorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Kisiler_DoktorId",
                        column: x => x.DoktorId,
                        principalTable: "Kisiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HastaId = table.Column<int>(type: "int", nullable: false),
                    DoktorId = table.Column<int>(type: "int", nullable: false),
                    RandevuTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sikayet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_Kisiler_DoktorId",
                        column: x => x.DoktorId,
                        principalTable: "Kisiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Kisiler_HastaId",
                        column: x => x.HastaId,
                        principalTable: "Kisiler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Muayeneler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RandevuId = table.Column<int>(type: "int", nullable: false),
                    TaniKodu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Teshis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DoktorNotu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MuayeneTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Muayeneler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Muayeneler_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Receteler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MuayeneId = table.Column<int>(type: "int", nullable: false),
                    ReceteKodu = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Receteler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Receteler_Muayeneler_MuayeneId",
                        column: x => x.MuayeneId,
                        principalTable: "Muayeneler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReceteDetaylari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceteId = table.Column<int>(type: "int", nullable: false),
                    IlacId = table.Column<int>(type: "int", nullable: false),
                    Doz = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KullanimSekli = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    SureGun = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceteDetaylari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceteDetaylari_Ilaclar_IlacId",
                        column: x => x.IlacId,
                        principalTable: "Ilaclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReceteDetaylari_Receteler_ReceteId",
                        column: x => x.ReceteId,
                        principalTable: "Receteler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Ilaclar",
                columns: new[] { "Id", "Ad", "Barkod", "EtkenMadde" },
                values: new object[,]
                {
                    { 1, "Augmentin 1000 mg", "8699522090011", "Amoksisilin (Penisilin)" },
                    { 2, "Parol 500 mg", "8699540010012", "Parasetamol" },
                    { 3, "Nurofen 400 mg", "8699569090013", "İbuprofen" },
                    { 4, "Coraspin 100 mg", "8699546010014", "Asetilsalisilik Asit (Aspirin)" },
                    { 5, "Glucophage 1000 mg", "8699502090015", "Metformin" }
                });

            migrationBuilder.InsertData(
                table: "Kisiler",
                columns: new[] { "Id", "Ad", "Brans", "Discriminator", "DogumTarihi", "MuayeneUcreti", "OdaNo", "Soyad", "TCKimlik", "Telefon", "Unvan" },
                values: new object[,]
                {
                    { 1, "Ahmet", "Kardiyoloji", "Doktor", new DateTime(1975, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1500.00m, "101", "Yılmaz", "10000000146", "05321112233", "Prof. Dr." },
                    { 2, "Ayşe", "Dahiliye", "Doktor", new DateTime(1982, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1200.00m, "102", "Kaya", "20000000246", "05332223344", "Uzm. Dr." },
                    { 3, "Mehmet", "Nöroloji", "Doktor", new DateTime(1979, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1400.00m, "201", "Demir", "30000000346", "05343334455", "Doç. Dr." }
                });

            migrationBuilder.InsertData(
                table: "Kisiler",
                columns: new[] { "Id", "Ad", "Alerjiler", "Discriminator", "DogumTarihi", "KanGrubu", "KronikHastaliklar", "SigortaTuru", "Soyad", "TCKimlik", "Telefon" },
                values: new object[,]
                {
                    { 4, "Zeynep", "Penisilin", "Hasta", new DateTime(1990, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "A Rh+", "Hipertansiyon", "SGK", "Arslan", "40000000446", "05414445566" },
                    { 5, "Burak", "Penisilin, Aspirin", "Hasta", new DateTime(1985, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "0 Rh+", "Astım", "Özel Sigorta", "Çelik", "50000000546", "05425556677" },
                    { 6, "Elif", "İbuprofen, Polen", "Hasta", new DateTime(1994, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "B Rh-", "Tip 2 Diyabet", "SGK", "Şahin", "60000000646", "05436667788" }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "DoktorId", "KullaniciAdi", "Rol", "Sifre" },
                values: new object[,]
                {
                    { 1, null, "admin", 0, "1234" },
                    { 2, null, "sekreter", 1, "1234" },
                    { 3, 1, "doktor", 2, "1234" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kisiler_TCKimlik",
                table: "Kisiler",
                column: "TCKimlik",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_DoktorId",
                table: "Kullanicilar",
                column: "DoktorId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciAdi",
                table: "Kullanicilar",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Muayeneler_RandevuId",
                table: "Muayeneler",
                column: "RandevuId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_DoktorId",
                table: "Randevular",
                column: "DoktorId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HastaId",
                table: "Randevular",
                column: "HastaId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceteDetaylari_IlacId",
                table: "ReceteDetaylari",
                column: "IlacId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceteDetaylari_ReceteId",
                table: "ReceteDetaylari",
                column: "ReceteId");

            migrationBuilder.CreateIndex(
                name: "IX_Receteler_MuayeneId",
                table: "Receteler",
                column: "MuayeneId");

            migrationBuilder.CreateIndex(
                name: "IX_Receteler_ReceteKodu",
                table: "Receteler",
                column: "ReceteKodu",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "ReceteDetaylari");

            migrationBuilder.DropTable(
                name: "Ilaclar");

            migrationBuilder.DropTable(
                name: "Receteler");

            migrationBuilder.DropTable(
                name: "Muayeneler");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "Kisiler");
        }
    }
}
