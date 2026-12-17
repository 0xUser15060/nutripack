using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NutriTrack.Worker.Migrations
{
    /// <inheritdoc />
    public partial class RemoveNeedsReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM \"NotificationAlerts\" WHERE \"Code\" = 'ItemsNeedReview';");

            migrationBuilder.DropColumn(
                name: "NeedsReview",
                table: "MealItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "NeedsReview",
                table: "MealItems",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
