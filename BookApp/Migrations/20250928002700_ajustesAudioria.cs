using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.Migrations
{
    /// <inheritdoc />
    public partial class ajustesAudioria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Created_id",
                table: "Resumen");

            migrationBuilder.DropColumn(
                name: "Deleted_id",
                table: "Resumen");

            migrationBuilder.DropColumn(
                name: "Edited_id",
                table: "Resumen");

            migrationBuilder.DropColumn(
                name: "Created_id",
                table: "Autors");

            migrationBuilder.DropColumn(
                name: "Deleted_id",
                table: "Autors");

            migrationBuilder.DropColumn(
                name: "Edited_id",
                table: "Autors");

            migrationBuilder.RenameColumn(
                name: "BaBook_edited_dt",
                table: "Resumen",
                newName: "EditedDate");

            migrationBuilder.RenameColumn(
                name: "BaBook_deleted_dt",
                table: "Resumen",
                newName: "DeletedDate");

            migrationBuilder.RenameColumn(
                name: "BaBook_created_dt",
                table: "Resumen",
                newName: "CreatedDate");

            migrationBuilder.RenameColumn(
                name: "BaBook_edited_dt",
                table: "Autors",
                newName: "EditedDate");

            migrationBuilder.RenameColumn(
                name: "BaBook_deleted_dt",
                table: "Autors",
                newName: "DeletedDate");

            migrationBuilder.RenameColumn(
                name: "BaBook_created_dt",
                table: "Autors",
                newName: "CreatedDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EditedDate",
                table: "Resumen",
                newName: "BaBook_edited_dt");

            migrationBuilder.RenameColumn(
                name: "DeletedDate",
                table: "Resumen",
                newName: "BaBook_deleted_dt");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Resumen",
                newName: "BaBook_created_dt");

            migrationBuilder.RenameColumn(
                name: "EditedDate",
                table: "Autors",
                newName: "BaBook_edited_dt");

            migrationBuilder.RenameColumn(
                name: "DeletedDate",
                table: "Autors",
                newName: "BaBook_deleted_dt");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Autors",
                newName: "BaBook_created_dt");

            migrationBuilder.AddColumn<int>(
                name: "Created_id",
                table: "Resumen",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_id",
                table: "Resumen",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Edited_id",
                table: "Resumen",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Created_id",
                table: "Autors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_id",
                table: "Autors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Edited_id",
                table: "Autors",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
