using backend.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("202612120001_RestrictAssigneeDeletion")]
public sealed class RestrictAssigneeDeletion : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_activities_users_assignee_user_id",
            table: "activities");

        migrationBuilder.AddForeignKey(
            name: "FK_activities_users_assignee_user_id",
            table: "activities",
            column: "assignee_user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_activities_users_assignee_user_id",
            table: "activities");

        migrationBuilder.AddForeignKey(
            name: "FK_activities_users_assignee_user_id",
            table: "activities",
            column: "assignee_user_id",
            principalTable: "users",
            principalColumn: "id",
            onDelete: ReferentialAction.SetNull);
    }
}
