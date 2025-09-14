using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AcademyDataAnotation_05._09._25.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    departments_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    departments_financing = table.Column<decimal>(type: "money", nullable: false, defaultValue: 0m),
                    departments_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.departments_id);
                });

            migrationBuilder.CreateTable(
                name: "Faculties",
                columns: table => new
                {
                    faculties_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    faculties_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faculties", x => x.faculties_id);
                });

            migrationBuilder.CreateTable(
                name: "Study_Groups",
                columns: table => new
                {
                    Id_Groups = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Study_Groups", x => x.Id_Groups);
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    teachers_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    teachers_employment_date = table.Column<DateTime>(type: "date", nullable: false),
                    teachers_name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    teachers_premium = table.Column<decimal>(type: "money", nullable: false, defaultValue: 0m),
                    teachers_salary = table.Column<decimal>(type: "money", nullable: false),
                    teachers_surname = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.teachers_id);
                    table.CheckConstraint("CK_Teachers_EmploymentDate", "teachers_employment_date >= '1990-01-01'");
                    table.CheckConstraint("CK_Teachers_Premium", "teachers_premium >= 0");
                    table.CheckConstraint("CK_Teachers_Salary", "teachers_salary > 0");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_departments_name",
                table: "Departments",
                column: "departments_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_faculties_name",
                table: "Faculties",
                column: "faculties_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Study_Groups_Id_Groups_Name",
                table: "Study_Groups",
                columns: new[] { "Id_Groups", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_teachers_name",
                table: "Teachers",
                column: "teachers_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Faculties");

            migrationBuilder.DropTable(
                name: "Study_Groups");

            migrationBuilder.DropTable(
                name: "Teachers");
        }
    }
}
