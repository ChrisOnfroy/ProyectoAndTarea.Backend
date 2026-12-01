using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Proyectoandtask.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectImagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenPath",
                table: "Proyectos",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenPath",
                table: "Proyectos");
        }
    }
}
