using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Entity_1.Migrations
{
    /// <inheritdoc />
    public partial class ManyMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseStudent_Courses_StudentCoursesId",
                table: "CourseStudent");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseStudent_Students_CourseStudentsId",
                table: "CourseStudent");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseStudent",
                table: "CourseStudent");

            migrationBuilder.RenameTable(
                name: "CourseStudent",
                newName: "StudentCourse");

            migrationBuilder.RenameIndex(
                name: "IX_CourseStudent_StudentCoursesId",
                table: "StudentCourse",
                newName: "IX_StudentCourse_StudentCoursesId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentCourse",
                table: "StudentCourse",
                columns: new[] { "CourseStudentsId", "StudentCoursesId" });

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Courses_StudentCoursesId",
                table: "StudentCourse",
                column: "StudentCoursesId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentCourse_Students_CourseStudentsId",
                table: "StudentCourse",
                column: "CourseStudentsId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Courses_StudentCoursesId",
                table: "StudentCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentCourse_Students_CourseStudentsId",
                table: "StudentCourse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentCourse",
                table: "StudentCourse");

            migrationBuilder.RenameTable(
                name: "StudentCourse",
                newName: "CourseStudent");

            migrationBuilder.RenameIndex(
                name: "IX_StudentCourse_StudentCoursesId",
                table: "CourseStudent",
                newName: "IX_CourseStudent_StudentCoursesId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseStudent",
                table: "CourseStudent",
                columns: new[] { "CourseStudentsId", "StudentCoursesId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CourseStudent_Courses_StudentCoursesId",
                table: "CourseStudent",
                column: "StudentCoursesId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseStudent_Students_CourseStudentsId",
                table: "CourseStudent",
                column: "CourseStudentsId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
