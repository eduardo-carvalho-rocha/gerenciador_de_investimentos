using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gerenciador_De_Investimentos.Migrations
{
    /// <inheritdoc />
    public partial class MigracaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Corretora_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false, collation: "NOCASE"),
                    Oculta = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Corretora_Model", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotaCorretagem_CustoComum_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, collation: "NOCASE"),
                    TipoOperacao = table.Column<int>(type: "INTEGER", nullable: false),
                    Oculto = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotaCorretagem_CustoComum_Model", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tipo_Ativo_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false, collation: "NOCASE"),
                    Oculto = table.Column<bool>(type: "INTEGER", nullable: false),
                    PercentualAlvo = table.Column<decimal>(type: "TEXT", nullable: false),
                    Cor = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tipo_Ativo_Model", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotaCorretagem_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataModificacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Data = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Corretora_Fk = table.Column<int>(type: "INTEGER", nullable: false),
                    NumeroCorretagem = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotaCorretagem_Model", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotaCorretagem_Model_Corretora_Model_Corretora_Fk",
                        column: x => x.Corretora_Fk,
                        principalTable: "Corretora_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ticker_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ticker = table.Column<string>(type: "TEXT", nullable: false),
                    Empresa = table.Column<string>(type: "TEXT", nullable: false),
                    TipoAtivo = table.Column<int>(type: "INTEGER", nullable: false),
                    Tipo_Setor = table.Column<string>(type: "TEXT", nullable: false),
                    Fonte = table.Column<string>(type: "TEXT", nullable: false),
                    FII_Vacancia = table.Column<decimal>(type: "TEXT", nullable: true),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PrecoAtual = table.Column<decimal>(type: "TEXT", nullable: true),
                    Liquidez_Diaria = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_VP = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_L = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_Receita = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_EV_EBITDA = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_EV_EBIT = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_EBITDA = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_EBIT = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_Ativo = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_Ativo_Circ_Liq = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_P_Cap_Giro = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_LPA = table.Column<decimal>(type: "TEXT", nullable: true),
                    VALUATION_VPA = table.Column<decimal>(type: "TEXT", nullable: true),
                    EFICIENCIA_Margem_Bruta = table.Column<decimal>(type: "TEXT", nullable: true),
                    EFICIENCIA_Margem_EBITDA = table.Column<decimal>(type: "TEXT", nullable: true),
                    EFICIENCIA_Margem_EBIT = table.Column<decimal>(type: "TEXT", nullable: true),
                    EFICIENCIA_Margem_Liquida = table.Column<decimal>(type: "TEXT", nullable: true),
                    EFICIENCIA_Giro_de_Ativos = table.Column<decimal>(type: "TEXT", nullable: true),
                    RENTABILIDADE_ROE = table.Column<decimal>(type: "TEXT", nullable: true),
                    RENTABILIDADE_ROA = table.Column<decimal>(type: "TEXT", nullable: true),
                    RENTABILIDADE_ROIC = table.Column<decimal>(type: "TEXT", nullable: true),
                    DIVIDENDOS_Dividend_Yield = table.Column<decimal>(type: "TEXT", nullable: true),
                    DIVIDENDOS_Payout = table.Column<decimal>(type: "TEXT", nullable: true),
                    ENDIVIDAMENTO_Liquidez_Corrente = table.Column<decimal>(type: "TEXT", nullable: true),
                    ENDIVIDAMENTO_Divida_Liquida_EBITDA = table.Column<decimal>(type: "TEXT", nullable: true),
                    ENDIVIDAMENTO_Divida_Liquida_EBIT = table.Column<decimal>(type: "TEXT", nullable: true),
                    ENDIVIDAMENTO_Divida_Liquida_Patrimonio = table.Column<decimal>(type: "TEXT", nullable: true),
                    ENDIVIDAMENTO_Divida_Bruta_Por_Patrimonio = table.Column<decimal>(type: "TEXT", nullable: true),
                    ENDIVIDAMENTO_Patrimonio_Por_Ativos = table.Column<decimal>(type: "TEXT", nullable: true),
                    ENDIVIDAMENTO_Passivos_Ativos = table.Column<decimal>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ticker_Model", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ticker_Model_Tipo_Ativo_Model_TipoAtivo",
                        column: x => x.TipoAtivo,
                        principalTable: "Tipo_Ativo_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NotaCorretagem_CustoComum_Detalhe_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NotaCorretagem_Fk = table.Column<int>(type: "INTEGER", nullable: false),
                    NotaCorretagem_CustoComum_Fk = table.Column<int>(type: "INTEGER", nullable: false),
                    Valor = table.Column<decimal>(type: "TEXT", nullable: false),
                    RateioProporcional = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotaCorretagem_CustoComum_Detalhe_Model", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotaCorretagem_CustoComum_Detalhe_Model_NotaCorretagem_CustoComum_Model_NotaCorretagem_CustoComum_Fk",
                        column: x => x.NotaCorretagem_CustoComum_Fk,
                        principalTable: "NotaCorretagem_CustoComum_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NotaCorretagem_CustoComum_Detalhe_Model_NotaCorretagem_Model_NotaCorretagem_Fk",
                        column: x => x.NotaCorretagem_Fk,
                        principalTable: "NotaCorretagem_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NotaCorretagem_Item_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NotaCorretagem_Fk = table.Column<int>(type: "INTEGER", nullable: false),
                    Ticker_Fk = table.Column<int>(type: "INTEGER", nullable: false),
                    TipoOperacao = table.Column<int>(type: "INTEGER", nullable: false),
                    ValorUnitario = table.Column<decimal>(type: "TEXT", nullable: false),
                    Quantidade = table.Column<decimal>(type: "TEXT", nullable: false),
                    Aplicado = table.Column<bool>(type: "INTEGER", nullable: false),
                    TickerAplicadoId = table.Column<int>(type: "INTEGER", nullable: true),
                    OperacaoAplicada = table.Column<int>(type: "INTEGER", nullable: true),
                    QtdAplicada = table.Column<decimal>(type: "TEXT", nullable: false),
                    CustoAplicado = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotaCorretagem_Item_Model", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotaCorretagem_Item_Model_NotaCorretagem_Model_NotaCorretagem_Fk",
                        column: x => x.NotaCorretagem_Fk,
                        principalTable: "NotaCorretagem_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotaCorretagem_Item_Model_Ticker_Model_Ticker_Fk",
                        column: x => x.Ticker_Fk,
                        principalTable: "Ticker_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PosicaoAtual_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TickerId = table.Column<int>(type: "INTEGER", nullable: false),
                    PrecoMedio = table.Column<decimal>(type: "TEXT", nullable: false),
                    Qtd = table.Column<decimal>(type: "TEXT", nullable: false),
                    DtCadastro = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PosicaoAtual_Model", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PosicaoAtual_Model_Ticker_Model_TickerId",
                        column: x => x.TickerId,
                        principalTable: "Ticker_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Recomendado_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TickerId = table.Column<int>(type: "INTEGER", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recomendado_Model", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recomendado_Model_Ticker_Model_TickerId",
                        column: x => x.TickerId,
                        principalTable: "Ticker_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NotaCorretagem_Item_Fk = table.Column<int>(type: "INTEGER", nullable: false),
                    NotaCorretagem_CustoComum_Detalhe_Fk = table.Column<int>(type: "INTEGER", nullable: false),
                    ValorPercentual = table.Column<decimal>(type: "TEXT", nullable: false),
                    ValorMonetario = table.Column<decimal>(type: "TEXT", nullable: false),
                    CalculoManual = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model_NotaCorretagem_CustoComum_Detalhe_Model_NotaCorretagem_CustoComum_Detalhe_Fk",
                        column: x => x.NotaCorretagem_CustoComum_Detalhe_Fk,
                        principalTable: "NotaCorretagem_CustoComum_Detalhe_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model_NotaCorretagem_Item_Model_NotaCorretagem_Item_Fk",
                        column: x => x.NotaCorretagem_Item_Fk,
                        principalTable: "NotaCorretagem_Item_Model",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Corretora_Model_Nome",
                table: "Corretora_Model",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model_NotaCorretagem_CustoComum_Detalhe_Fk",
                table: "NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model",
                column: "NotaCorretagem_CustoComum_Detalhe_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model_NotaCorretagem_Item_Fk",
                table: "NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model",
                column: "NotaCorretagem_Item_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_CustoComum_Detalhe_Model_NotaCorretagem_CustoComum_Fk",
                table: "NotaCorretagem_CustoComum_Detalhe_Model",
                column: "NotaCorretagem_CustoComum_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_CustoComum_Detalhe_Model_NotaCorretagem_Fk_NotaCorretagem_CustoComum_Fk",
                table: "NotaCorretagem_CustoComum_Detalhe_Model",
                columns: new[] { "NotaCorretagem_Fk", "NotaCorretagem_CustoComum_Fk" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_CustoComum_Model_Nome",
                table: "NotaCorretagem_CustoComum_Model",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_Item_Model_NotaCorretagem_Fk",
                table: "NotaCorretagem_Item_Model",
                column: "NotaCorretagem_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_Item_Model_Ticker_Fk",
                table: "NotaCorretagem_Item_Model",
                column: "Ticker_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_NotaCorretagem_Model_Corretora_Fk_Data",
                table: "NotaCorretagem_Model",
                columns: new[] { "Corretora_Fk", "Data" });

            migrationBuilder.CreateIndex(
                name: "IX_PosicaoAtual_Model_TickerId",
                table: "PosicaoAtual_Model",
                column: "TickerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recomendado_Model_TickerId",
                table: "Recomendado_Model",
                column: "TickerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ticker_Model_Ticker",
                table: "Ticker_Model",
                column: "Ticker",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ticker_Model_TipoAtivo",
                table: "Ticker_Model",
                column: "TipoAtivo");

            migrationBuilder.CreateIndex(
                name: "IX_Tipo_Ativo_Model_Nome",
                table: "Tipo_Ativo_Model",
                column: "Nome",
                unique: true);

            // Dados iniciais entram aqui, e não no modelo, para não voltarem depois de excluídos.
            migrationBuilder.InsertData(
                table: "Corretora_Model",
                columns: new[] { "Nome", "Oculta" },
                values: new object[,]
                {
                    { "C6", false },
                    { "XP", false },
                    { "Genial", false },
                    { "Rico", false },
                    { "Clear", false }
                });

            // Ações e FIIs têm ids fixos porque as fontes dependem deles.
            migrationBuilder.InsertData(
                table: "Tipo_Ativo_Model",
                columns: new[] { "Id", "Nome", "Oculto", "PercentualAlvo", "Cor" },
                values: new object[,]
                {
                    { 0, "Ações", false, 0m, "#1F77B4" },
                    { 1, "FIIs", false, 0m, "#FF7F0E" }
                });

            migrationBuilder.InsertData(
                table: "NotaCorretagem_CustoComum_Model",
                columns: new[] { "Nome", "TipoOperacao", "Oculto" },
                values: new object[,]
                {
                    { "Corretagem", 2, false },
                    { "Taxa de liquidação", 2, false },
                    { "Emolumentos", 2, false },
                    { "ISS", 2, false },
                    { "IRRF", 2, false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model");

            migrationBuilder.DropTable(
                name: "PosicaoAtual_Model");

            migrationBuilder.DropTable(
                name: "Recomendado_Model");

            migrationBuilder.DropTable(
                name: "NotaCorretagem_CustoComum_Detalhe_Model");

            migrationBuilder.DropTable(
                name: "NotaCorretagem_Item_Model");

            migrationBuilder.DropTable(
                name: "NotaCorretagem_CustoComum_Model");

            migrationBuilder.DropTable(
                name: "NotaCorretagem_Model");

            migrationBuilder.DropTable(
                name: "Ticker_Model");

            migrationBuilder.DropTable(
                name: "Corretora_Model");

            migrationBuilder.DropTable(
                name: "Tipo_Ativo_Model");
        }
    }
}
