using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyectoandtask.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPhotoPath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotoPath",
                table: "AspNetUsers",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoPath",
                table: "AspNetUsers");
        }
    }
}
