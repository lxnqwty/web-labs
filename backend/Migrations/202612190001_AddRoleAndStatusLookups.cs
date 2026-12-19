using backend.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("202612190001_AddRoleAndStatusLookups")]
public sealed class AddRoleAndStatusLookups : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "roles",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_roles", x => x.id));

        migrationBuilder.CreateTable(
            name: "statuses",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_statuses", x => x.id));

        migrationBuilder.InsertData(
            table: "roles",
            columns: new[] { "id", "code" },
            values: new object[,]
            {
                { 1, "Student" },
                { 2, "Reviewer" },
                { 3, "Manager" }
            });

        migrationBuilder.InsertData(
            table: "statuses",
            columns: new[] { "id", "code" },
            values: new object[,]
            {
                { 1, "New" },
                { 2, "InProgress" },
                { 3, "Closed" },
                { 4, "Cancelled" }
            });

        migrationBuilder.AddColumn<int>(
            name: "role_id",
            table: "users",
            type: "integer",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE users
            SET role_id = roles.id
            FROM roles
            WHERE roles.code = users.role;
            """);

        migrationBuilder.AlterColumn<int>(
            name: "role_id",
            table: "users",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.AddColumn<int>(
            name: "status_id",
            table: "activities",
            type: "integer",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE activities
            SET status_id = statuses.id
            FROM statuses
            WHERE statuses.code = activities.status;
            """);

        migrationBuilder.AlterColumn<int>(
            name: "status_id",
            table: "activities",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldNullable: true);

        migrationBuilder.DropCheckConstraint(name: "users_role_check", table: "users");
        migrationBuilder.DropCheckConstraint(name: "activities_status_check", table: "activities");
        migrationBuilder.DropColumn(name: "role", table: "users");
        migrationBuilder.DropColumn(name: "status", table: "activities");

        migrationBuilder.CreateIndex(name: "IX_roles_code", table: "roles", column: "code", unique: true);
        migrationBuilder.CreateIndex(name: "IX_users_role_id", table: "users", column: "role_id");
        migrationBuilder.CreateIndex(name: "IX_statuses_code", table: "statuses", column: "code", unique: true);
        migrationBuilder.CreateIndex(name: "activities_status_id_idx", table: "activities", column: "status_id");

        migrationBuilder.AddForeignKey(
            name: "FK_users_roles_role_id",
            table: "users",
            column: "role_id",
            principalTable: "roles",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_activities_statuses_status_id",
            table: "activities",
            column: "status_id",
            principalTable: "statuses",
            principalColumn: "id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('roles', 'id'), (SELECT MAX(id) FROM roles));");
        migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('statuses', 'id'), (SELECT MAX(id) FROM statuses));");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_users_roles_role_id", table: "users");
        migrationBuilder.DropForeignKey(name: "FK_activities_statuses_status_id", table: "activities");
        migrationBuilder.DropIndex(name: "IX_roles_code", table: "roles");
        migrationBuilder.DropIndex(name: "IX_users_role_id", table: "users");
        migrationBuilder.DropIndex(name: "IX_statuses_code", table: "statuses");
        migrationBuilder.DropIndex(name: "activities_status_id_idx", table: "activities");

        migrationBuilder.AddColumn<string>(
            name: "role",
            table: "users",
            type: "character varying(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Student");

        migrationBuilder.Sql("""
            UPDATE users
            SET role = roles.code
            FROM roles
            WHERE roles.id = users.role_id;
            """);

        migrationBuilder.AddColumn<string>(
            name: "status",
            table: "activities",
            type: "character varying(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "New");

        migrationBuilder.Sql("""
            UPDATE activities
            SET status = statuses.code
            FROM statuses
            WHERE statuses.id = activities.status_id;
            """);

        migrationBuilder.DropColumn(name: "role_id", table: "users");
        migrationBuilder.DropColumn(name: "status_id", table: "activities");
        migrationBuilder.DropTable(name: "roles");
        migrationBuilder.DropTable(name: "statuses");

        migrationBuilder.AddCheckConstraint(
            name: "users_role_check",
            table: "users",
            sql: "role IN ('Student', 'Reviewer', 'Manager')");

        migrationBuilder.AddCheckConstraint(
            name: "activities_status_check",
            table: "activities",
            sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
    }
}
