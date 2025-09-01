using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity_1.Migrations
{
    /// <inheritdoc />
    public partial class AddOneToOneManageRelationshipUsingDataAnotaion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_Employees_ManagerId",
                table: "Department");

            migrationBuilder.RenameColumn(
                name: "ManagerId",
                table: "Department",
                newName: "ManagerEmpId");

            migrationBuilder.RenameIndex(
                name: "IX_Department_ManagerId",
                table: "Department",
                newName: "IX_Department_ManagerEmpId");

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Employees_ManagerEmpId",
                table: "Department",
                column: "ManagerEmpId",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_Employees_ManagerEmpId",
                table: "Department");

            migrationBuilder.RenameColumn(
                name: "ManagerEmpId",
                table: "Department",
                newName: "ManagerId");

            migrationBuilder.RenameIndex(
                name: "IX_Department_ManagerEmpId",
                table: "Department",
                newName: "IX_Department_ManagerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Employees_ManagerId",
                table: "Department",
                column: "ManagerId",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
