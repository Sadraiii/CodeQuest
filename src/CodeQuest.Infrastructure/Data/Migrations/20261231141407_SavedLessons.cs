using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeQuest.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SavedLessons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SavedLessons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LearnerId = table.Column<int>(type: "INTEGER", nullable: false),
                    TrackSlug = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    LessonSlug = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    SavedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SavedLessons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SavedLessons_Learners_LearnerId",
                        column: x => x.LearnerId,
                        principalTable: "Learners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SavedLessons_LearnerId_TrackSlug_LessonSlug",
                table: "SavedLessons",
                columns: new[] { "LearnerId", "TrackSlug", "LessonSlug" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SavedLessons");
        }
    }
}
