using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoanManagement.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserTableAndLoanRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "user_id",
                table: "pengajuan_kredit",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_pengajuan_kredit_user_id",
                table: "pengajuan_kredit",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_pengajuan_kredit_users_user_id",
                table: "pengajuan_kredit",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pengajuan_kredit_users_user_id",
                table: "pengajuan_kredit");

            migrationBuilder.DropIndex(
                name: "IX_pengajuan_kredit_user_id",
                table: "pengajuan_kredit");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "pengajuan_kredit");
        }
    }
}
