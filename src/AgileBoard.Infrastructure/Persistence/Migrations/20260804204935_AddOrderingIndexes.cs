using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgileBoard.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderingIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Projects_Name",
                table: "Projects",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_BoardTasks_Priority",
                table: "BoardTasks",
                column: "Priority");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Projects_Name",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_BoardTasks_Priority",
                table: "BoardTasks");
        }
    }
}
