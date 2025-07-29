using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SafeServe360.Migrations
{
    /// <inheritdoc />
    public partial class FixUserIdTypeInCertification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "Certifications");

            migrationBuilder.AddColumn<string>(
                name: "IssuedBy",
                table: "Certifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IssuedBy",
                table: "Certifications");

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "Certifications",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
