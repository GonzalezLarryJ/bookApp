using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.Migrations
{
    /// <inheritdoc />
    public partial class resumenAutor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Users_Created_id",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_Created_id",
                table: "Books");

            migrationBuilder.CreateTable(
                name: "Autors",
                columns: table => new
                {
                    AutorsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AutorsCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BooksId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    ResumenId = table.Column<int>(type: "int", nullable: false),
                    AutorsPhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AutorWweb = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AutorBiography = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_created_dt = table.Column<DateOnly>(type: "date", nullable: false),
                    Edited_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_edited_dt = table.Column<DateOnly>(type: "date", nullable: false),
                    Deleted_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_deleted_dt = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autors", x => x.AutorsId);
                    table.ForeignKey(
                        name: "FK_Autors_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "BaPerson_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Resumen",
                columns: table => new
                {
                    ResumenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResumeCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResumenName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    Created_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_created_dt = table.Column<DateOnly>(type: "date", nullable: false),
                    Edited_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_edited_dt = table.Column<DateOnly>(type: "date", nullable: false),
                    Deleted_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_deleted_dt = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resumen", x => x.ResumenId);
                    table.ForeignKey(
                        name: "FK_Resumen_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "BaBook_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Autors_PersonId",
                table: "Autors",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Resumen_BookId",
                table: "Resumen",
                column: "BookId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Autors");

            migrationBuilder.DropTable(
                name: "Resumen");

            migrationBuilder.CreateIndex(
                name: "IX_Books_Created_id",
                table: "Books",
                column: "Created_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Users_Created_id",
                table: "Books",
                column: "Created_id",
                principalTable: "Users",
                principalColumn: "BaUser_Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
