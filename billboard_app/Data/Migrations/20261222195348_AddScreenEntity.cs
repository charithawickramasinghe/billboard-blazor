using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace billboard_app.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddScreenEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_outlets_CompanyId_Id",
                table: "outlets",
                columns: new[] { "CompanyId", "Id" });

            migrationBuilder.CreateTable(
                name: "screens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    OutletId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Location = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Orientation = table.Column<int>(type: "integer", nullable: false),
                    ResolutionWidth = table.Column<int>(type: "integer", nullable: true),
                    ResolutionHeight = table.Column<int>(type: "integer", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    LastSeenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_screens", x => x.Id);
                    table.CheckConstraint("CK_screens_orientation", "\"Orientation\" IN (0, 1)");
                    table.CheckConstraint("CK_screens_resolution", "(\n    \"ResolutionWidth\" IS NULL\n    AND \"ResolutionHeight\" IS NULL\n)\nOR\n(\n    \"ResolutionWidth\" IS NOT NULL\n    AND \"ResolutionHeight\" IS NOT NULL\n    AND \"ResolutionWidth\" > 0\n    AND \"ResolutionHeight\" > 0\n)");
                    table.ForeignKey(
                        name: "FK_screens_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_screens_outlets_CompanyId_OutletId",
                        columns: x => new { x.CompanyId, x.OutletId },
                        principalTable: "outlets",
                        principalColumns: new[] { "CompanyId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_screens_CompanyId",
                table: "screens",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_screens_CompanyId_OutletId_Name",
                table: "screens",
                columns: new[] { "CompanyId", "OutletId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_screens_OutletId",
                table: "screens",
                column: "OutletId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "screens");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_outlets_CompanyId_Id",
                table: "outlets");
        }
    }
}
