using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TKDK.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddTarimCevreIklimOrganikTarim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TarimCevreIklimOrganikTarimlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SayfaEtiketi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SayfaBasligi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GirisEtiketi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GirisBasligi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GirisAciklamasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResimUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bolum1Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bolum1Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bolum2Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bolum2Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bolum3Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bolum3Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sira = table.Column<int>(type: "int", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TarimCevreIklimOrganikTarimlar", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TarimCevreIklimOrganikTarimlar");
        }
    }
}
