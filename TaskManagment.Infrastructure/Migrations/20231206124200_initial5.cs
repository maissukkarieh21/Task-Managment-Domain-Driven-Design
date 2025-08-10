using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initial5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_tasks_DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks",
                column: "DeveloperId");

            migrationBuilder.AddForeignKey(
                name: "FK_tasks_developers_DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks",
                column: "DeveloperId",
                principalSchema: "TaskManagmentSystem",
                principalTable: "developers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tasks_developers_DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks");

            migrationBuilder.DropIndex(
                name: "IX_tasks_DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks");
        }
    }
}
