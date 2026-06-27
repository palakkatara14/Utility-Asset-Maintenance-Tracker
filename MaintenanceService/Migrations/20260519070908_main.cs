using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaintenanceService.Migrations
{
    /// <inheritdoc />
    public partial class main : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceTasks_MaintenancePlans_MaintenancePlanPlanID",
                table: "MaintenanceTasks");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceTasks_MaintenancePlanPlanID",
                table: "MaintenanceTasks");

            migrationBuilder.DropColumn(
                name: "MaintenancePlanPlanID",
                table: "MaintenanceTasks");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceTasks_PlanID",
                table: "MaintenanceTasks",
                column: "PlanID");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceTasks_MaintenancePlans_PlanID",
                table: "MaintenanceTasks",
                column: "PlanID",
                principalTable: "MaintenancePlans",
                principalColumn: "PlanID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceTasks_MaintenancePlans_PlanID",
                table: "MaintenanceTasks");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceTasks_PlanID",
                table: "MaintenanceTasks");

            migrationBuilder.AddColumn<int>(
                name: "MaintenancePlanPlanID",
                table: "MaintenanceTasks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceTasks_MaintenancePlanPlanID",
                table: "MaintenanceTasks",
                column: "MaintenancePlanPlanID");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceTasks_MaintenancePlans_MaintenancePlanPlanID",
                table: "MaintenanceTasks",
                column: "MaintenancePlanPlanID",
                principalTable: "MaintenancePlans",
                principalColumn: "PlanID");
        }
    }
}
