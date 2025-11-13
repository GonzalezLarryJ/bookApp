using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.Migrations
{
    /// <inheritdoc />
    public partial class Ubicaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ubancaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ubicacionesCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_Id = table.Column<int>(type: "int", nullable: false),
                    UbicacionesRuta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ubicacioneDescripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ubancaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ubancaciones_Books_BaBook_Id",
                        column: x => x.BaBook_Id,
                        principalTable: "Books",
                        principalColumn: "BaBook_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ubancaciones_BaBook_Id",
                table: "Ubancaciones",
                column: "BaBook_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ubancaciones");
        }
    }
}
