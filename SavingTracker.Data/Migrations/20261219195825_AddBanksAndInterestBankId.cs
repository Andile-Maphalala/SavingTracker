using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SavingTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBanksAndInterestBankId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bank",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bank", x => x.Id);
                });

            migrationBuilder.AddColumn<int>(
                name: "BankId",
                table: "Interest",
                type: "integer",
                nullable: true);

            // Migrate existing free-text bank names into the new Bank table
            migrationBuilder.Sql(@"
                INSERT INTO ""Bank"" (""Name"")
                SELECT DISTINCT ""Bank""
                FROM ""Interest""
                WHERE ""Bank"" IS NOT NULL AND ""Bank"" <> '';

                UPDATE ""Interest"" i
                SET ""BankId"" = b.""Id""
                FROM ""Bank"" b
                WHERE i.""Bank"" = b.""Name"";
            ");

            migrationBuilder.DropColumn(
                name: "Bank",
                table: "Interest");

            migrationBuilder.CreateIndex(
                name: "IX_Interest_BankId",
                table: "Interest",
                column: "BankId");

            migrationBuilder.AddForeignKey(
                name: "FK_Interest_Bank_BankId",
                table: "Interest",
                column: "BankId",
                principalTable: "Bank",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Interest_Bank_BankId",
                table: "Interest");

            migrationBuilder.DropTable(
                name: "Bank");

            migrationBuilder.DropIndex(
                name: "IX_Interest_BankId",
                table: "Interest");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "Interest");

            migrationBuilder.AddColumn<string>(
                name: "Bank",
                table: "Interest",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
