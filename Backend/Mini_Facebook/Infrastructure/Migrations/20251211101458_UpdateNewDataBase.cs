using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mini_Facebook.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNewDataBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MediaFileName",
                table: "Posts",
                newName: "MediaPath");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MediaPath",
                table: "Posts",
                newName: "MediaFileName");
        }
    }
}
