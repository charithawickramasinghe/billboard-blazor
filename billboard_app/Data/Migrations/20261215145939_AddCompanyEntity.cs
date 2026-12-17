using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace billboard_app.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_restaurants",
                table: "restaurants");

            migrationBuilder.RenameTable(
                name: "restaurants",
                newName: "Company");

            migrationBuilder.RenameIndex(
                name: "IX_restaurants_Name",
                table: "Company",
                newName: "IX_Company_Name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Company",
                table: "Company",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Company",
                table: "Company");

            migrationBuilder.RenameTable(
                name: "Company",
                newName: "restaurants");

            migrationBuilder.RenameIndex(
                name: "IX_Company_Name",
                table: "restaurants",
                newName: "IX_restaurants_Name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_restaurants",
                table: "restaurants",
                column: "Id");
        }
    }
}
