using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Migrations
{
    /// <inheritdoc />
    public partial class UniqueUsernameAndEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_username_email",
                schema: "user",
                table: "users");

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                schema: "user",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_username",
                schema: "user",
                table: "users",
                column: "username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_users_email",
                schema: "user",
                table: "users");

            migrationBuilder.DropIndex(
                name: "ix_users_username",
                schema: "user",
                table: "users");

            migrationBuilder.CreateIndex(
                name: "IX_users_username_email",
                schema: "user",
                table: "users",
                columns: new[] { "username", "email" },
                unique: true);
        }
    }
}
