using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TKDK.DataAccess.Migrations
{
    /// <inheritdoc />
        public partial class OdemeDokumanlariEkle : Migration
        {
            protected override void Up(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.CreateTable(
                    name: "OdemeDokumanlari",
                    columns: table => new
                    {
                        Id = table.Column<int>(type: "int", nullable: false)
                            .Annotation("SqlServer:Identity", "1, 1"),

                        Baslik = table.Column<string>(
                            type: "nvarchar(250)",
                            maxLength: 250,
                            nullable: false),

                        Aciklama = table.Column<string>(
                            type: "nvarchar(500)",
                            maxLength: 500,
                            nullable: true),

                        DosyaUrl = table.Column<string>(
                            type: "nvarchar(500)",
                            maxLength: 500,
                            nullable: false),

                        Kategori = table.Column<string>(
                            type: "nvarchar(100)",
                            maxLength: 100,
                            nullable: false),

                        YayinTarihi = table.Column<DateTime>(
                            type: "datetime2",
                            nullable: false),

                        Aktif = table.Column<bool>(
                            type: "bit",
                            nullable: false),

                        Sira = table.Column<int>(
                            type: "int",
                            nullable: false)
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey(
                            "PK_OdemeDokumanlari",
                            x => x.Id);
                    });
            }

            protected override void Down(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.DropTable(
                    name: "OdemeDokumanlari");
            }
        }

  
}
