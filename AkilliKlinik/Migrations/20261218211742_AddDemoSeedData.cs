using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliKlinik.Migrations
{
    /// <inheritdoc />
    public partial class AddDemoSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Randevular",
                columns: new[] { "Id", "DoktorId", "Durum", "HastaId", "RandevuTarihi", "Sikayet" },
                values: new object[,]
                {
                    { 101, 1, 2, 4, new DateTime(2026, 12, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), "Tansiyon yükselmesi ve baş ağrısı" },
                    { 102, 1, 0, 4, new DateTime(2026, 12, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), "Kontrol muayenesi ve çarpıntı" },
                    { 103, 2, 0, 5, new DateTime(2026, 12, 21, 11, 0, 0, 0, DateTimeKind.Unspecified), "Nefes darlığı ve halsizlik" },
                    { 104, 3, 1, 6, new DateTime(2026, 12, 21, 14, 0, 0, 0, DateTimeKind.Unspecified), "Tekrarlayan migren atağı" }
                });

            migrationBuilder.InsertData(
                table: "Muayeneler",
                columns: new[] { "Id", "DoktorNotu", "MuayeneTarihi", "RandevuId", "TaniKodu", "Teshis" },
                values: new object[] { 101, "Tuz kısıtlaması ve günlük tansiyon takibi önerildi.", new DateTime(2026, 12, 20, 10, 20, 0, 0, DateTimeKind.Unspecified), 101, "I10", "Esansiyel (primer) hipertansiyon" });

            migrationBuilder.InsertData(
                table: "Receteler",
                columns: new[] { "Id", "Aciklama", "MuayeneId", "OlusturmaTarihi", "ReceteKodu" },
                values: new object[] { 101, "Baş ağrısı durumunda tok karnına alınacak.", 101, new DateTime(2026, 12, 20, 10, 25, 0, 0, DateTimeKind.Unspecified), "RCT-20261220-DEMO01" });

            migrationBuilder.InsertData(
                table: "ReceteDetaylari",
                columns: new[] { "Id", "Adet", "Doz", "IlacId", "KullanimSekli", "ReceteId", "SureGun" },
                values: new object[] { 101, 1, "2x1", 2, "Tok karnına", 101, 5 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Randevular",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Randevular",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Randevular",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "ReceteDetaylari",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Receteler",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Muayeneler",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Randevular",
                keyColumn: "Id",
                keyValue: 101);
        }
    }
}
