using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyErp.Entities.Migrations
{
    /// <inheritdoc />
    public partial class _160620250915 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Departments_DepartmentId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Titles_TitleId",
                table: "Users");

            migrationBuilder.CreateTable(
                name: "malzemeGrups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GrupAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_malzemeGrups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OlcuBirimleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    kod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirimAdi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OlcuBirimleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaLzemes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MalzemeGrupId = table.Column<int>(type: "int", nullable: false),
                    OlcuBirimiId = table.Column<int>(type: "int", nullable: false),
                    stokMiktari = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaLzemes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaLzemes_OlcuBirimleri_OlcuBirimiId",
                        column: x => x.OlcuBirimiId,
                        principalTable: "OlcuBirimleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaLzemes_malzemeGrups_MalzemeGrupId",
                        column: x => x.MalzemeGrupId,
                        principalTable: "malzemeGrups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReceteBasliks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MalzemeId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceteBasliks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceteBasliks_MaLzemes_MalzemeId",
                        column: x => x.MalzemeId,
                        principalTable: "MaLzemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReceteDetays",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReceteBaslikId = table.Column<int>(type: "int", nullable: false),
                    KullanilanMalzemeId = table.Column<int>(type: "int", nullable: false),
                    Miktar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OlcuBirimiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceteDetays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceteDetays_MaLzemes_KullanilanMalzemeId",
                        column: x => x.KullanilanMalzemeId,
                        principalTable: "MaLzemes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceteDetays_OlcuBirimleri_OlcuBirimiId",
                        column: x => x.OlcuBirimiId,
                        principalTable: "OlcuBirimleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceteDetays_ReceteBasliks_ReceteBaslikId",
                        column: x => x.ReceteBaslikId,
                        principalTable: "ReceteBasliks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaLzemes_MalzemeGrupId",
                table: "MaLzemes",
                column: "MalzemeGrupId");

            migrationBuilder.CreateIndex(
                name: "IX_MaLzemes_OlcuBirimiId",
                table: "MaLzemes",
                column: "OlcuBirimiId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceteBasliks_MalzemeId",
                table: "ReceteBasliks",
                column: "MalzemeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceteDetays_KullanilanMalzemeId",
                table: "ReceteDetays",
                column: "KullanilanMalzemeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceteDetays_OlcuBirimiId",
                table: "ReceteDetays",
                column: "OlcuBirimiId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceteDetays_ReceteBaslikId",
                table: "ReceteDetays",
                column: "ReceteBaslikId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Departments_DepartmentId",
                table: "Users",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Titles_TitleId",
                table: "Users",
                column: "TitleId",
                principalTable: "Titles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Departments_DepartmentId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Titles_TitleId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "ReceteDetays");

            migrationBuilder.DropTable(
                name: "ReceteBasliks");

            migrationBuilder.DropTable(
                name: "MaLzemes");

            migrationBuilder.DropTable(
                name: "OlcuBirimleri");

            migrationBuilder.DropTable(
                name: "malzemeGrups");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Departments_DepartmentId",
                table: "Users",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Titles_TitleId",
                table: "Users",
                column: "TitleId",
                principalTable: "Titles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
