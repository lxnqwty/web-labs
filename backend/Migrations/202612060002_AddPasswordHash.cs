using backend.Data;using Microsoft.EntityFrameworkCore.Infrastructure;using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace backend.Migrations;
[DbContext(typeof(AppDbContext))][Migration("202612060002_AddPasswordHash")]
public sealed class AddPasswordHash:Migration{protected override void Up(MigrationBuilder m)=>m.AddColumn<string>(name:"password_hash",table:"users",type:"character varying(500)",maxLength:500,nullable:false,defaultValue:"");protected override void Down(MigrationBuilder m)=>m.DropColumn(name:"password_hash",table:"users");}
