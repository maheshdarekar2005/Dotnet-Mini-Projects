using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity_Framework_New.Migrations;

/// <inheritdoc />
public partial class _20261204075015_M5 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "No_Of_Pages",
            table: "Books",
            type: "int",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "No_Of_Pages",
            table: "Books");
    }
}
