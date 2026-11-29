using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PsychologyAssistant.Migrations
{
    /// <inheritdoc />
    public partial class PatientFileDiagnosisNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientFiles_Diagnoses_DiagnosisId",
                table: "PatientFiles");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3df7213b-8b5e-4229-8780-cfdaede1640c");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b4f2b493-f10f-43ec-9249-98cd7deb71ca");

            migrationBuilder.AlterColumn<int>(
                name: "DiagnosisId",
                table: "PatientFiles",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "381556ad-978e-435b-b241-fea48be03521", null, "Admin", "ADMIN" },
                    { "d9ed038c-ac89-41f0-b1a6-6cf739b9b223", null, "User", "USER" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_PatientFiles_Diagnoses_DiagnosisId",
                table: "PatientFiles",
                column: "DiagnosisId",
                principalTable: "Diagnoses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientFiles_Diagnoses_DiagnosisId",
                table: "PatientFiles");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "381556ad-978e-435b-b241-fea48be03521");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d9ed038c-ac89-41f0-b1a6-6cf739b9b223");

            migrationBuilder.AlterColumn<int>(
                name: "DiagnosisId",
                table: "PatientFiles",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3df7213b-8b5e-4229-8780-cfdaede1640c", null, "Admin", "ADMIN" },
                    { "b4f2b493-f10f-43ec-9249-98cd7deb71ca", null, "User", "USER" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_PatientFiles_Diagnoses_DiagnosisId",
                table: "PatientFiles",
                column: "DiagnosisId",
                principalTable: "Diagnoses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
