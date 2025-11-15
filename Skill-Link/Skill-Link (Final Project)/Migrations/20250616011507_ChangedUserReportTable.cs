using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Skill_Link__Final_Project_.Migrations
{
    /// <inheritdoc />
    public partial class ChangedUserReportTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RelatedComment",
                table: "UserReports",
                newName: "RelatedPostId");

            migrationBuilder.AddColumn<string>(
                name: "RelatedCommentId",
                table: "UserReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetType",
                table: "UserReports",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RelatedCommentId",
                table: "UserReports");

            migrationBuilder.DropColumn(
                name: "TargetType",
                table: "UserReports");

            migrationBuilder.RenameColumn(
                name: "RelatedPostId",
                table: "UserReports",
                newName: "RelatedComment");
        }
    }
}
