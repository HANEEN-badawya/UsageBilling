using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsageBilling.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUsageIdempotencyIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "CachedInputTokens",
                table: "UsageEvents",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "InputTokens",
                table: "UsageEvents",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "OutputTokens",
                table: "UsageEvents",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "ReasoningTokens",
                table: "UsageEvents",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CachedInputTokens",
                table: "UsageEvents");

            migrationBuilder.DropColumn(
                name: "InputTokens",
                table: "UsageEvents");

            migrationBuilder.DropColumn(
                name: "OutputTokens",
                table: "UsageEvents");

            migrationBuilder.DropColumn(
                name: "ReasoningTokens",
                table: "UsageEvents");
        }
    }
}
