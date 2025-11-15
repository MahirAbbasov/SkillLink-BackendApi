using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Skill_Link__Final_Project_.Migrations
{
    /// <inheritdoc />
    public partial class RemoveBaseEntityFromUserFollow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "UserFollows");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "UserFollows");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "UserFollows",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "UserFollows",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
