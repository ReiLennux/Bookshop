using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bookshop.Books.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class fixAuthorColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BookAuthor",
                table: "Books",
                newName: "AuthorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AuthorId",
                table: "Books",
                newName: "BookAuthor");
        }
    }
}
