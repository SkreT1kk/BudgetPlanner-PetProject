using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetPlanerWeb.Migrations;

/// <inheritdoc />
public partial class _20261219220946_AddFoodExpenses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "foodExpenses",
            table: "BudgetEntries",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "foodExpenses",
            table: "BudgetEntries");
    }
}
