using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManagment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class initial4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tasks_developers_DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks");

            migrationBuilder.DropIndex(
                name: "IX_tasks_DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks");

            migrationBuilder.DropColumn(
                name: "DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks");

            migrationBuilder.AddColumn<int>(
                name: "DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeveloperId",
                schema: "TaskManagmentSystem",
                table: "tasks");

            migrationBuilder.AddColumn<int>(
                name: "DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_tasks_DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks",
                column: "DeveloperId1");

            migrationBuilder.AddForeignKey(
                name: "FK_tasks_developers_DeveloperId1",
                schema: "TaskManagmentSystem",
                table: "tasks",
                column: "DeveloperId1",
                principalSchema: "TaskManagmentSystem",
                principalTable: "developers",
                principalColumn: "Id");
        }
    }
}
