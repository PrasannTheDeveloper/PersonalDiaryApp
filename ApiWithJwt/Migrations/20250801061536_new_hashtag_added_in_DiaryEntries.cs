using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiWithJwt.Migrations
{
    /// <inheritdoc />
    public partial class new_hashtag_added_in_DiaryEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiaryImage_DiaryEntries_DiaryEntryId",
                table: "DiaryImage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DiaryImage",
                table: "DiaryImage");

            migrationBuilder.RenameTable(
                name: "DiaryImage",
                newName: "DiaryImages");

            migrationBuilder.RenameIndex(
                name: "IX_DiaryImage_DiaryEntryId",
                table: "DiaryImages",
                newName: "IX_DiaryImages_DiaryEntryId");

            migrationBuilder.AlterColumn<string>(
                name: "ProfileImageUrl",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DiaryImages",
                table: "DiaryImages",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "HashTags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaryEntryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HashTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HashTags_DiaryEntries_DiaryEntryId",
                        column: x => x.DiaryEntryId,
                        principalTable: "DiaryEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HashTags_DiaryEntryId",
                table: "HashTags",
                column: "DiaryEntryId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiaryImages_DiaryEntries_DiaryEntryId",
                table: "DiaryImages",
                column: "DiaryEntryId",
                principalTable: "DiaryEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiaryImages_DiaryEntries_DiaryEntryId",
                table: "DiaryImages");

            migrationBuilder.DropTable(
                name: "HashTags");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DiaryImages",
                table: "DiaryImages");

            migrationBuilder.RenameTable(
                name: "DiaryImages",
                newName: "DiaryImage");

            migrationBuilder.RenameIndex(
                name: "IX_DiaryImages_DiaryEntryId",
                table: "DiaryImage",
                newName: "IX_DiaryImage_DiaryEntryId");

            migrationBuilder.AlterColumn<string>(
                name: "ProfileImageUrl",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DiaryImage",
                table: "DiaryImage",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DiaryImage_DiaryEntries_DiaryEntryId",
                table: "DiaryImage",
                column: "DiaryEntryId",
                principalTable: "DiaryEntries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
