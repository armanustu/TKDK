using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TKDK.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class BaskanlikGuncellendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Aciklama2",
                table: "Baskanliklar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aciklama2",
                table: "Baskanliklar");
        }
    }
}
