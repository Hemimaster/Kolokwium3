using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kolokwium3.Migrations
{
    /// <inheritdoc />
    public partial class FixPlayerNickname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NickName",
                table: "Player",
                newName: "Nickname");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nickname",
                table: "Player",
                newName: "NickName");
        }
    }
}
