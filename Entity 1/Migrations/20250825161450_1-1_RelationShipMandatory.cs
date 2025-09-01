using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity_1.Migrations
{
    /// <inheritdoc />
    public partial class _11_RelationShipMandatory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_Employees_ManagerEmpId",
                table: "Department");

            migrationBuilder.AddColumn<string>(
                name: "EmpAdress_City",
                schema: "dbo",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmpAdress_Country",
                schema: "dbo",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmpAdress_Street",
                schema: "dbo",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Employees_ManagerEmpId",
                table: "Department",
                column: "ManagerEmpId",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Department_Employees_ManagerEmpId",
                table: "Department");

            migrationBuilder.DropColumn(
                name: "EmpAdress_City",
                schema: "dbo",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmpAdress_Country",
                schema: "dbo",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmpAdress_Street",
                schema: "dbo",
                table: "Employees");

            migrationBuilder.AddForeignKey(
                name: "FK_Department_Employees_ManagerEmpId",
                table: "Department",
                column: "ManagerEmpId",
                principalSchema: "dbo",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
