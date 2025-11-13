using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.Migrations
{
    /// <inheritdoc />
    public partial class FormatoCategoriaModel2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoriaCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_Id = table.Column<int>(type: "int", nullable: false),
                    CategoriaName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoriaDescripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categorias_Books_BaBook_Id",
                        column: x => x.BaBook_Id,
                        principalTable: "Books",
                        principalColumn: "BaBook_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Formatos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FormatoCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormatoName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_Id = table.Column<int>(type: "int", nullable: false),
                    FormatoDescripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FormatoExtension = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Formatos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Formatos_Books_BaBook_Id",
                        column: x => x.BaBook_Id,
                        principalTable: "Books",
                        principalColumn: "BaBook_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_BaBook_Id",
                table: "Categorias",
                column: "BaBook_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Formatos_BaBook_Id",
                table: "Formatos",
                column: "BaBook_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Formatos");
        }
    }
}
