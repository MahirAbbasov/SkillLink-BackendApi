using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Skill_Link__Final_Project_.Migrations
{
    /// <inheritdoc />
    public partial class AddPropertToCommentTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsHidden",
                table: "Comments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsHidden",
                table: "Comments");
        }
    }
}
