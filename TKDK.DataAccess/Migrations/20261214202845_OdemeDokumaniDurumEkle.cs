using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TKDK.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OdemeDokumaniDurumEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Durum",
                table: "OdemeDokumanlari",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Durum",
                table: "OdemeDokumanlari");
        }
    }
}
