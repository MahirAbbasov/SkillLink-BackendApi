using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Skill_Link__Final_Project_.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertyCommentIdToNotificationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CommentId",
                table: "Notifications",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommentId",
                table: "Notifications");
        }
    }
}
