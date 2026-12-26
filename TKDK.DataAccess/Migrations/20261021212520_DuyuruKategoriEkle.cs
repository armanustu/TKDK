using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TKDK.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class DuyuruKategoriEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Kategori",
                table: "Duyurular",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kategori",
                table: "Duyurular");
        }
    }
}
