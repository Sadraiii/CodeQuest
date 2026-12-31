using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeQuest.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class StableNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "GlobalId",
                table: "Rewards",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "SourceKey",
                table: "Rewards",
                type: "TEXT",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "ReviewCards",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "Quests",
                type: "TEXT",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetAtUtc",
                table: "Learners",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "Learners",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAtUtc",
                table: "ChallengeProgress",
                type: "TEXT",
                nullable: true);

            // Every existing ledger line gets its own random id before the ids must be unique.
            migrationBuilder.Sql(
                """
                UPDATE "Rewards" SET "GlobalId" = upper(
                    hex(randomblob(4)) || '-' || hex(randomblob(2)) || '-4' || substr(hex(randomblob(2)), 2) || '-' ||
                    substr('89AB', 1 + (random() & 3), 1) || substr(hex(randomblob(2)), 2) || '-' || hex(randomblob(6)));
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Rewards_GlobalId",
                table: "Rewards",
                column: "GlobalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quests_Slug",
                table: "Quests",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Rewards_GlobalId",
                table: "Rewards");

            migrationBuilder.DropIndex(
                name: "IX_Quests_Slug",
                table: "Quests");

            migrationBuilder.DropColumn(
                name: "GlobalId",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "SourceKey",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "ReviewCards");

            migrationBuilder.DropColumn(
                name: "Slug",
                table: "Quests");

            migrationBuilder.DropColumn(
                name: "ResetAtUtc",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "Learners");

            migrationBuilder.DropColumn(
                name: "UpdatedAtUtc",
                table: "ChallengeProgress");
        }
    }
}
