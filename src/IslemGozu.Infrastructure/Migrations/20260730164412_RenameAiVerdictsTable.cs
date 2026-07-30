using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IslemGozu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameAiVerdictsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AiVerdicts",
                table: "AiVerdicts");

            migrationBuilder.RenameTable(
                name: "AiVerdicts",
                newName: "TransactionAiVerdicts");

            migrationBuilder.RenameIndex(
                name: "IX_AiVerdicts_TransactionId",
                table: "TransactionAiVerdicts",
                newName: "IX_TransactionAiVerdicts_TransactionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TransactionAiVerdicts",
                table: "TransactionAiVerdicts",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_TransactionAiVerdicts",
                table: "TransactionAiVerdicts");

            migrationBuilder.RenameTable(
                name: "TransactionAiVerdicts",
                newName: "AiVerdicts");

            migrationBuilder.RenameIndex(
                name: "IX_TransactionAiVerdicts_TransactionId",
                table: "AiVerdicts",
                newName: "IX_AiVerdicts_TransactionId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AiVerdicts",
                table: "AiVerdicts",
                column: "Id");
        }
    }
}
