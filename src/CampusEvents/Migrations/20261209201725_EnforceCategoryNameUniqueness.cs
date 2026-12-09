using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusEvents.Migrations
{
    /// <inheritdoc />
    public partial class EnforceCategoryNameUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Comprueba los datos existentes antes de reducir la longitud y crear el índice.
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [Categories] WHERE DATALENGTH([Name]) > 200)
                    THROW 50001, 'A category name exceeds 100 characters. Review existing categories before migrating.', 1;

                IF EXISTS (
                    SELECT LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS
                    FROM [Categories]
                    GROUP BY LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS
                    HAVING COUNT(*) > 1
                )
                    THROW 50002, 'Existing category names conflict. Review existing categories before migrating.', 1;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                collation: "SQL_Latin1_General_CP1_CI_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categories_Name",
                table: "Categories");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldCollation: "SQL_Latin1_General_CP1_CI_AS");
        }
    }
}
