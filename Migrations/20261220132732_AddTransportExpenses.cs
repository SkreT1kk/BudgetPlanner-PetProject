using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BudgetPlanerWeb.Migrations;

/// <inheritdoc />
public partial class _20261220132732_AddTransportExpenses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "foodExpenses",
            table: "BudgetEntries",
            type: "INTEGER",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "INTEGER");

        migrationBuilder.AddColumn<int>(
            name: "transportExpenses",
            table: "BudgetEntries",
            type: "INTEGER",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "transportExpenses",
            table: "BudgetEntries");

        migrationBuilder.AlterColumn<int>(
            name: "foodExpenses",
            table: "BudgetEntries",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0,
            oldClrType: typeof(int),
            oldType: "INTEGER",
            oldNullable: true);
    }
}
