using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestaoResiduos.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PontosColeta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Endereco = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Cidade = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Estado = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false),
                    CEP = table.Column<string>(type: "TEXT", maxLength: 9, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    Telefone = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PontosColeta", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Relatorios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataFim = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalColetadoKg = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    TotalRecicladoKg = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    TotalColetas = table.Column<int>(type: "INTEGER", nullable: false),
                    PontosColetaAtivos = table.Column<int>(type: "INTEGER", nullable: false),
                    TaxaReciclagem = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    EconomiaEmissaoCO2Kg = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    DataGeracao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ObservacoesGerais = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relatorios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposResiduo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CorIdentificacao = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Reciclavel = table.Column<bool>(type: "INTEGER", nullable: false),
                    Perigoso = table.Column<bool>(type: "INTEGER", nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposResiduo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Coletas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PontoColetaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoResiduoId = table.Column<int>(type: "INTEGER", nullable: false),
                    DataAgendamento = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PesoColetadoKg = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Observacoes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    ResponsavelColeta = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    DataCadastro = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coletas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Coletas_PontosColeta_PontoColetaId",
                        column: x => x.PontoColetaId,
                        principalTable: "PontosColeta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Coletas_TiposResiduo_TipoResiduoId",
                        column: x => x.TipoResiduoId,
                        principalTable: "TiposResiduo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TiposResiduosAceitos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PontoColetaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoResiduoId = table.Column<int>(type: "INTEGER", nullable: false),
                    CapacidadeMaximaKg = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    CapacidadeAtualKg = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposResiduosAceitos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TiposResiduosAceitos_PontosColeta_PontoColetaId",
                        column: x => x.PontoColetaId,
                        principalTable: "PontosColeta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TiposResiduosAceitos_TiposResiduo_TipoResiduoId",
                        column: x => x.TipoResiduoId,
                        principalTable: "TiposResiduo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TiposResiduo",
                columns: new[] { "Id", "CorIdentificacao", "DataCadastro", "Descricao", "Nome", "Perigoso", "Reciclavel" },
                values: new object[,]
                {
                    { 1, "Vermelho", new DateTime(2025, 11, 29, 17, 18, 38, 25, DateTimeKind.Utc).AddTicks(6114), "Embalagens plásticas, garrafas PET, sacolas", "Plástico", false, true },
                    { 2, "Azul", new DateTime(2025, 11, 29, 17, 18, 38, 25, DateTimeKind.Utc).AddTicks(6126), "Papéis, papelão, jornais, revistas", "Papel", false, true },
                    { 3, "Verde", new DateTime(2025, 11, 29, 17, 18, 38, 25, DateTimeKind.Utc).AddTicks(6128), "Garrafas, potes, frascos de vidro", "Vidro", false, true },
                    { 4, "Amarelo", new DateTime(2025, 11, 29, 17, 18, 38, 25, DateTimeKind.Utc).AddTicks(6130), "Latas de alumínio, ferro, aço", "Metal", false, true },
                    { 5, "Marrom", new DateTime(2025, 11, 29, 17, 18, 38, 25, DateTimeKind.Utc).AddTicks(6131), "Restos de alimentos, cascas, folhas", "Orgânico", false, false },
                    { 6, "Roxo", new DateTime(2025, 11, 29, 17, 18, 38, 25, DateTimeKind.Utc).AddTicks(6133), "Computadores, celulares, pilhas, baterias", "Eletrônico", true, true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Coletas_PontoColetaId",
                table: "Coletas",
                column: "PontoColetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Coletas_TipoResiduoId",
                table: "Coletas",
                column: "TipoResiduoId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposResiduosAceitos_PontoColetaId",
                table: "TiposResiduosAceitos",
                column: "PontoColetaId");

            migrationBuilder.CreateIndex(
                name: "IX_TiposResiduosAceitos_TipoResiduoId",
                table: "TiposResiduosAceitos",
                column: "TipoResiduoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Coletas");

            migrationBuilder.DropTable(
                name: "Relatorios");

            migrationBuilder.DropTable(
                name: "TiposResiduosAceitos");

            migrationBuilder.DropTable(
                name: "PontosColeta");

            migrationBuilder.DropTable(
                name: "TiposResiduo");
        }
    }
}
