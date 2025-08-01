using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiWithJwt.Migrations
{
    /// <inheritdoc />
    public partial class intitalcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Context",
                table: "DiaryEntries");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "DiaryEntries",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "DiaryEntryId",
                table: "DiaryEntries",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "DiaryEntries",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_DiaryEntries_UserId",
                table: "DiaryEntries",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiaryEntries_AspNetUsers_UserId",
                table: "DiaryEntries",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiaryEntries_AspNetUsers_UserId",
                table: "DiaryEntries");

            migrationBuilder.DropIndex(
                name: "IX_DiaryEntries_UserId",
                table: "DiaryEntries");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "DiaryEntries",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "DiaryEntries",
                newName: "DiaryEntryId");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "DiaryEntries",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "Context",
                table: "DiaryEntries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
