using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payroll.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialPayroll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "SalaryStructures",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "SalaryStructures",
                newName: "EntryDate");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "SalaryComponents",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "SalaryComponents",
                newName: "EntryDate");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Payslips",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Payslips",
                newName: "EntryDate");

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "SalaryStructures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "SalaryStructures",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "SalaryComponents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "SalaryComponents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "Payslips",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "Payslips",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntryUserId = table.Column<int>(type: "int", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateUserId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "SalaryStructures");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "SalaryStructures");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "SalaryComponents");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "SalaryComponents");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "Payslips");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "Payslips");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "SalaryStructures",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "SalaryStructures",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "SalaryComponents",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "SalaryComponents",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "Payslips",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "Payslips",
                newName: "CreatedAt");
        }
    }
}

