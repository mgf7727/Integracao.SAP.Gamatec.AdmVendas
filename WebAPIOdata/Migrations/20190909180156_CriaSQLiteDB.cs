using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace WebAPIOdata.Migrations
{
    public partial class CriaSQLiteDB : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LogApi",
                columns: table => new
                {
                    LogId = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateTime>(nullable: false),
                    ApiToken = table.Column<string>(nullable: true),
                    ApiName = table.Column<string>(nullable: true),
                    ApiAction = table.Column<string>(nullable: true),
                    AppFilter = table.Column<string>(nullable: true),
                    AppReturnRegisterNumber = table.Column<string>(nullable: true),
                    UserName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogApi", x => x.LogId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LogApi");
        }
    }
}
