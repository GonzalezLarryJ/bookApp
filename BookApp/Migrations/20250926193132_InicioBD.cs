using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApp.Migrations
{
    /// <inheritdoc />
    public partial class InicioBD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    BaPerson_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaPerson_code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaPerson_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaPerson_profesion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaPerson_direction = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.BaPerson_Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    BaUser_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaUser_Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaUser_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaPerson_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.BaUser_Id);
                    table.ForeignKey(
                        name: "FK_Users_Persons_BaPerson_Id",
                        column: x => x.BaPerson_Id,
                        principalTable: "Persons",
                        principalColumn: "BaPerson_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    BaBook_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BaBook_Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_pageNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_Language = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaBook_active = table.Column<int>(type: "int", nullable: false),
                    BaBook_visible = table.Column<int>(type: "int", nullable: false),
                    BaBook_publisher = table.Column<DateOnly>(type: "date", nullable: false),
                    BaBook_Where_buy_Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_created_dt = table.Column<DateOnly>(type: "date", nullable: false),
                    Edited_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_edited_dt = table.Column<DateOnly>(type: "date", nullable: false),
                    Deleted_id = table.Column<int>(type: "int", nullable: false),
                    BaBook_deleted_dt = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.BaBook_Id);
                    table.ForeignKey(
                        name: "FK_Books_Users_Created_id",
                        column: x => x.Created_id,
                        principalTable: "Users",
                        principalColumn: "BaUser_Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_Created_id",
                table: "Books",
                column: "Created_id");

            migrationBuilder.CreateIndex(
                name: "IX_Users_BaPerson_Id",
                table: "Users",
                column: "BaPerson_Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Persons");
        }
    }
}
