using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AIVideoCreator.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVideoProject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VideoProjects",
                columns: table => new
                {
                    GenerationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Topic = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Duration = table.Column<string>(type: "text", nullable: false),
                    VisualStyle = table.Column<string>(type: "text", nullable: false),
                    NarrationLanguage = table.Column<string>(type: "text", nullable: false),
                    NarrationVoice = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoProjects", x => x.GenerationId);
                    table.ForeignKey(
                        name: "FK_VideoProjects_GenerationJobs_GenerationId",
                        column: x => x.GenerationId,
                        principalTable: "GenerationJobs",
                        principalColumn: "GenerationId",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VideoProjects");
        }
    }
}
