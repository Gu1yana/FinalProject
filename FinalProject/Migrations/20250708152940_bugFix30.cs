using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class bugFix30 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VideoGenres");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "VideoGenres");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "VideoGenres");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VideoGenres");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VideoGenres");

            migrationBuilder.DropColumn(
                name: "UpdatedTime",
                table: "VideoGenres");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "VideoGenres",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "VideoGenres",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "VideoGenres",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VideoGenres",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "VideoGenres",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedTime",
                table: "VideoGenres",
                type: "datetime2",
                nullable: true);
        }
    }
}
