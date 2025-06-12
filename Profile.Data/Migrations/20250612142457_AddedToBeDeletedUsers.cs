using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Profile.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddedToBeDeletedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ToBeDeletedDbos",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    PostDataIsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    InteractionDataIsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToBeDeletedDbos", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ToBeDeletedDbos");
        }
    }
}
