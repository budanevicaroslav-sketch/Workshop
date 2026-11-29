using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Workshop.Migrations
{
    /// <inheritdoc />
    public partial class AddReferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MasterId",
                table: "WorkshopProjects",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductCategoryId",
                table: "WorkshopProjects",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Masters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopProjects_MasterId",
                table: "WorkshopProjects",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkshopProjects_ProductCategoryId",
                table: "WorkshopProjects",
                column: "ProductCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopProjects_Masters_MasterId",
                table: "WorkshopProjects",
                column: "MasterId",
                principalTable: "Masters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkshopProjects_ProductCategories_ProductCategoryId",
                table: "WorkshopProjects",
                column: "ProductCategoryId",
                principalTable: "ProductCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopProjects_Masters_MasterId",
                table: "WorkshopProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkshopProjects_ProductCategories_ProductCategoryId",
                table: "WorkshopProjects");

            migrationBuilder.DropTable(
                name: "Masters");

            migrationBuilder.DropTable(
                name: "ProductCategories");

            migrationBuilder.DropIndex(
                name: "IX_WorkshopProjects_MasterId",
                table: "WorkshopProjects");

            migrationBuilder.DropIndex(
                name: "IX_WorkshopProjects_ProductCategoryId",
                table: "WorkshopProjects");

            migrationBuilder.DropColumn(
                name: "MasterId",
                table: "WorkshopProjects");

            migrationBuilder.DropColumn(
                name: "ProductCategoryId",
                table: "WorkshopProjects");
        }
    }
}
