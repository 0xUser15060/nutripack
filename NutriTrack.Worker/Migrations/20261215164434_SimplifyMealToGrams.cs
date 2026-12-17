using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriTrack.Worker.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyMealToGrams : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RawText",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "Meals");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "MealItems");

            migrationBuilder.DropColumn(
                name: "DensityGPerMl",
                table: "FoodReferences");

            migrationBuilder.DropColumn(
                name: "GramsPerPiece",
                table: "FoodReferences");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "MealItems");

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "MealItems",
                type: "TEXT",
                nullable: false,
                defaultValue: "Local");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Source",
                table: "MealItems");

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "MealItems",
                type: "TEXT",
                nullable: false,
                defaultValue: "g");

            migrationBuilder.AddColumn<string>(
                name: "RawText",
                table: "Meals",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "Meals",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "Quantity",
                table: "MealItems",
                type: "REAL",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DensityGPerMl",
                table: "FoodReferences",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "GramsPerPiece",
                table: "FoodReferences",
                type: "REAL",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 150.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 125.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 140.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000004"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 140.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000005"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 150.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000006"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 40.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000007"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 60.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000008"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 33.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000009"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { 1.03, 125.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000010"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { 1.03, 100.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000011"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { 1.03, 125.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000012"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { 1.03, null });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000013"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 30.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000014"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 30.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000015"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000016"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000017"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000018"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 35.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000019"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 150.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000020"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 180.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000021"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000022"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 120.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000023"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 150.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000024"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000025"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000026"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 200.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000027"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 120.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000028"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { 0.91000000000000003, 10.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000029"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 15.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000030"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 30.0 });

            migrationBuilder.UpdateData(
                table: "FoodReferences",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000031"),
                columns: new[] { "DensityGPerMl", "GramsPerPiece" },
                values: new object[] { null, 10.0 });
        }
    }
}
