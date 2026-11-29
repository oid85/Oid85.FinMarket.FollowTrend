using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Oid85.FinMarket.FollowTrend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _29112026_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Tickers",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                newName: "Ticker");

            migrationBuilder.RenameColumn(
                name: "EquityCurve",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                newName: "StrategyParamsHash");

            migrationBuilder.AddColumn<double>(
                name: "AverageNetProfit",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "AverageNetProfitPercent",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentPosition",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "CurrentPositionCost",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Drawdown",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "MaxDrawdown",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "NumberPositions",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PortfolioName",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProcessName",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "ProfitFactor",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "StrategyDescription",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "WinningPositions",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "WinningTradesPercent",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Leverage",
                schema: "public",
                table: "PortfolioSettingEntities",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AverageNetProfit",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "AverageNetProfitPercent",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "CurrentPosition",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "CurrentPositionCost",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "Drawdown",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "MaxDrawdown",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "NumberPositions",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "PortfolioName",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "ProcessName",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "ProfitFactor",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "StrategyDescription",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "WinningPositions",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "WinningTradesPercent",
                schema: "public",
                table: "StrategyExecuteResultEntities");

            migrationBuilder.DropColumn(
                name: "Leverage",
                schema: "public",
                table: "PortfolioSettingEntities");

            migrationBuilder.RenameColumn(
                name: "Ticker",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                newName: "Tickers");

            migrationBuilder.RenameColumn(
                name: "StrategyParamsHash",
                schema: "public",
                table: "StrategyExecuteResultEntities",
                newName: "EquityCurve");
        }
    }
}
