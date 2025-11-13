using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.Migrations
{
    /// <inheritdoc />
    public partial class Editoriales2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "BaBook_created_dt",
            //    table: "Books");

            //migrationBuilder.DropColumn(
            //    name: "BaBook_deleted_dt",
            //    table: "Books");

            //migrationBuilder.DropColumn(
            //    name: "BaBook_edited_dt",
            //    table: "Books");

            //migrationBuilder.DropColumn(
            //    name: "Created_id",
            //    table: "Books");

            //migrationBuilder.DropColumn(
            //    name: "Deleted_id",
            //    table: "Books");

            //migrationBuilder.DropColumn(
            //    name: "Edited_id",
            //    table: "Books");

            //migrationBuilder.AddColumn<string>(
            //    name: "ResumenContents",
            //    table: "Resumen",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "");

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "CreatedDate",
            //    table: "Books",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "DeletedDate",
            //    table: "Books",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "EditedDate",
            //    table: "Books",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Editoriales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EditorialCode = table.Column<int>(type: "int", nullable: false),
                    BaBook_Id = table.Column<int>(type: "int", nullable: false),
                    EditorialName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EditorialWeb = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EditorialCountry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EditorialCity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Editoriales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Editoriales_Books_BaBook_Id",
                        column: x => x.BaBook_Id,
                        principalTable: "Books",
                        principalColumn: "BaBook_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Editoriales_BaBook_Id",
                table: "Editoriales",
                column: "BaBook_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Editoriales");

            migrationBuilder.DropColumn(
                name: "ResumenContents",
                table: "Resumen");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "DeletedDate",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "EditedDate",
                table: "Books");

            migrationBuilder.AddColumn<DateOnly>(
                name: "BaBook_created_dt",
                table: "Books",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "BaBook_deleted_dt",
                table: "Books",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<DateOnly>(
                name: "BaBook_edited_dt",
                table: "Books",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "Created_id",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_id",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Edited_id",
                table: "Books",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
