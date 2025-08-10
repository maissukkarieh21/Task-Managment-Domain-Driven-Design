using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initial1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tasks_developers_DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks");

            migrationBuilder.RenameColumn(
                name: "DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks",
                newName: "DeveloperId1");

            migrationBuilder.RenameIndex(
                name: "IX_tasks_DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks",
                newName: "IX_tasks_DeveloperId1");

            migrationBuilder.AddForeignKey(
                name: "FK_tasks_developers_DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks",
                column: "DeveloperId1",
                principalSchema: "TaskManagmentSystem",
                principalTable: "developers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tasks_developers_DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks");

            migrationBuilder.RenameColumn(
                name: "DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks",
                newName: "DeveloperId");

            migrationBuilder.RenameIndex(
                name: "IX_tasks_DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks",
                newName: "IX_tasks_DeveloperId");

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
    }
}
