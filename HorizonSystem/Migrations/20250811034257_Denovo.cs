using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HorizonSystem.Migrations
{
    /// <inheritdoc />
    public partial class Denovo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pessoas_TiposPessoa_Tipo_PessoaId",
                table: "Pessoas");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Pessoas_PessoaId",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pessoas",
                table: "Pessoas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TiposPessoa",
                table: "TiposPessoa");

            migrationBuilder.RenameTable(
                name: "Pessoas",
                newName: "pessoas");

            migrationBuilder.RenameTable(
                name: "Usuarios",
                newName: "usuario");

            migrationBuilder.RenameTable(
                name: "TiposPessoa",
                newName: "tipos_pessoa");

            migrationBuilder.RenameColumn(
                name: "Tipo_PessoaId",
                table: "pessoas",
                newName: "TipoPessoaId");

            migrationBuilder.RenameIndex(
                name: "IX_Pessoas_Tipo_PessoaId",
                table: "pessoas",
                newName: "IX_pessoas_TipoPessoaId");

            migrationBuilder.RenameIndex(
                name: "IX_Usuarios_PessoaId",
                table: "usuario",
                newName: "IX_usuario_PessoaId");

            migrationBuilder.RenameColumn(
                name: "Ds_Tipo_Pessoa",
                table: "tipos_pessoa",
                newName: "Ds_tipo_pessoa");

            migrationBuilder.AlterColumn<string>(
                name: "Telefone",
                table: "pessoas",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "pessoas",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Endereco",
                table: "pessoas",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "pessoas",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Cidade",
                table: "pessoas",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Senha",
                table: "usuario",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Login",
                table: "usuario",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Ds_tipo_pessoa",
                table: "tipos_pessoa",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_pessoas",
                table: "pessoas",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_usuario",
                table: "usuario",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tipos_pessoa",
                table: "tipos_pessoa",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_pessoas_tipos_pessoa_TipoPessoaId",
                table: "pessoas",
                column: "TipoPessoaId",
                principalTable: "tipos_pessoa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_usuario_pessoas_PessoaId",
                table: "usuario",
                column: "PessoaId",
                principalTable: "pessoas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_pessoas_tipos_pessoa_TipoPessoaId",
                table: "pessoas");

            migrationBuilder.DropForeignKey(
                name: "FK_usuario_pessoas_PessoaId",
                table: "usuario");

            migrationBuilder.DropPrimaryKey(
                name: "PK_pessoas",
                table: "pessoas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_usuario",
                table: "usuario");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tipos_pessoa",
                table: "tipos_pessoa");

            migrationBuilder.RenameTable(
                name: "pessoas",
                newName: "Pessoas");

            migrationBuilder.RenameTable(
                name: "usuario",
                newName: "Usuarios");

            migrationBuilder.RenameTable(
                name: "tipos_pessoa",
                newName: "TiposPessoa");

            migrationBuilder.RenameColumn(
                name: "TipoPessoaId",
                table: "Pessoas",
                newName: "Tipo_PessoaId");

            migrationBuilder.RenameIndex(
                name: "IX_pessoas_TipoPessoaId",
                table: "Pessoas",
                newName: "IX_Pessoas_Tipo_PessoaId");

            migrationBuilder.RenameIndex(
                name: "IX_usuario_PessoaId",
                table: "Usuarios",
                newName: "IX_Usuarios_PessoaId");

            migrationBuilder.RenameColumn(
                name: "Ds_tipo_pessoa",
                table: "TiposPessoa",
                newName: "Ds_Tipo_Pessoa");

            migrationBuilder.AlterColumn<string>(
                name: "Telefone",
                table: "Pessoas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Nome",
                table: "Pessoas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Endereco",
                table: "Pessoas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Pessoas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Cidade",
                table: "Pessoas",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Senha",
                table: "Usuarios",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Login",
                table: "Usuarios",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Ds_Tipo_Pessoa",
                table: "TiposPessoa",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pessoas",
                table: "Pessoas",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Usuarios",
                table: "Usuarios",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TiposPessoa",
                table: "TiposPessoa",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pessoas_TiposPessoa_Tipo_PessoaId",
                table: "Pessoas",
                column: "Tipo_PessoaId",
                principalTable: "TiposPessoa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Pessoas_PessoaId",
                table: "Usuarios",
                column: "PessoaId",
                principalTable: "Pessoas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
