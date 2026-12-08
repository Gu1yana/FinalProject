using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Migrations
{
    /// <inheritdoc />
    public partial class AddRemoveProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VideoTags");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "VideoTags");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "VideoTags");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VideoTags");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VideoTags");

            migrationBuilder.DropColumn(
                name: "UpdatedTime",
                table: "VideoTags");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VideoActors");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "VideoActors");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "VideoActors");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VideoActors");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VideoActors");

            migrationBuilder.DropColumn(
                name: "UpdatedTime",
                table: "VideoActors");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "VideoTags",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "VideoTags",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "VideoTags",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VideoTags",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "VideoTags",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedTime",
                table: "VideoTags",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "VideoActors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "VideoActors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "VideoActors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VideoActors",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "VideoActors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedTime",
                table: "VideoActors",
                type: "datetime2",
                nullable: true);
        }
    }
}
