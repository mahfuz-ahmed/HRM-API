using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Attendance.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Shifts",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Shifts",
                newName: "EntryDate");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "OvertimeRules",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "OvertimeRules",
                newName: "EntryDate");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "LatePolicies",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "LatePolicies",
                newName: "EntryDate");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "Employees",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Employees",
                newName: "EntryDate");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "BiometricLogs",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "BiometricLogs",
                newName: "EntryDate");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "AttendanceRecords",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "AttendanceRecords",
                newName: "EntryDate");

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "Shifts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "Shifts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "OvertimeRules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "OvertimeRules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "LatePolicies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "LatePolicies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "Employees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "Employees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "BiometricLogs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "BiometricLogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntryUserId",
                table: "AttendanceRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UpdateUserId",
                table: "AttendanceRecords",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "OvertimeRules");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "OvertimeRules");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "LatePolicies");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "LatePolicies");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "BiometricLogs");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "BiometricLogs");

            migrationBuilder.DropColumn(
                name: "EntryUserId",
                table: "AttendanceRecords");

            migrationBuilder.DropColumn(
                name: "UpdateUserId",
                table: "AttendanceRecords");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "Shifts",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "Shifts",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "OvertimeRules",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "OvertimeRules",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "LatePolicies",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "LatePolicies",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "Employees",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "Employees",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "BiometricLogs",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "BiometricLogs",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "AttendanceRecords",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "EntryDate",
                table: "AttendanceRecords",
                newName: "CreatedAt");
        }
    }
}

