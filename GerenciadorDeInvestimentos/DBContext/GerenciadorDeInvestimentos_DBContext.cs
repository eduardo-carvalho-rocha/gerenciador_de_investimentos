using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeInvestimentos.DBContext;

public class GerenciadorDeInvestimentos_DBContext: DbContext
{
    public DbSet<Model.PosicaoAtual_Model> PosicaoAtual_Model { get; set; }

    /// <summary>
    /// Tickers (ações e FIIs) importados de uma fonte ou cadastrados à mão, com preço, liquidez e indicadores.
    /// </summary>
    public DbSet<Model.Ticker_Model> Ticker_Model { get; set; }

    /// <summary>
    /// Tickers que o usuário marcou como recomendados (no máximo um registro por ticker).
    /// </summary>
    public DbSet<Model.Recomendado_Model> Recomendado_Model { get; set; }

    /// <summary>
    /// Corretoras cadastradas, inclusive as ocultas.
    /// </summary>
    public DbSet<Model.Corretora_Model> Corretora_Model { get; set; }

    /// <summary>
    /// Tipos de ativo (Ações, FIIs e os que o usuário criar), inclusive os ocultos.
    /// </summary>
    public DbSet<Model.Tipo_Ativo_Model> Tipo_Ativo_Model { get; set; }

    /// <summary>
    /// Custos que podem aparecer numa nota de corretagem (Corretagem, ISS...), inclusive os ocultos.
    /// </summary>
    public DbSet<Model.NotaCorretagem_CustoComum_Model> NotaCorretagem_CustoComum_Model { get; set; }

    /// <summary>
    /// Notas de corretagem.
    /// </summary>
    public DbSet<Model.NotaCorretagem_Model> NotaCorretagem_Model { get; set; }

    /// <summary>
    /// O valor de cada Custo em cada nota.
    /// </summary>
    public DbSet<Model.NotaCorretagem_CustoComum_Detalhe_Model> NotaCorretagem_CustoComum_Detalhe_Model { get; set; }

    /// <summary>
    /// As compras e vendas de cada nota.
    /// </summary>
    public DbSet<Model.NotaCorretagem_Item_Model> NotaCorretagem_Item_Model { get; set; }

    /// <summary>
    /// O Rateio: a parte de cada Custo que cabe a cada Item.
    /// </summary>
    public DbSet<Model.NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model> NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model { get; set; }

    /// <summary>
    /// Contexto usado pelo programa, ligado ao banco em basedados\base.db.
    /// </summary>
    public GerenciadorDeInvestimentos_DBContext()
    {
    }

    /// <summary>
    /// Contexto ligado a outro banco (usado pelos testes).
    /// </summary>
    /// <param name="options">Opções com o provedor e a conexão já configurados.</param>
    public GerenciadorDeInvestimentos_DBContext(DbContextOptions<GerenciadorDeInvestimentos_DBContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Configura o provedor SQLite apontando para basedados\base.db (relativo ao programa),
    /// quando nenhum outro banco foi informado no construtor.
    /// A pasta é criada e o banco antigo é movido, se necessário, antes da conexão.
    /// </summary>
    /// <param name="optionsBuilder">Construtor das opções do contexto.</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite(Helper.CaminhosAplicacao.ObterConnectionString());
    }

    /// <summary>
    /// Configura o mapeamento das entidades para o banco de dados.
    /// </summary>
    /// <param name="modelBuilder">Construtor do modelo usado para definir as regras de mapeamento.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // O tipo do ativo mantém a coluna "TipoAtivo", que já guardava 0 (ações) e 1 (FIIs): a migration cria
        // essas duas linhas em Tipo_Ativo_Model com esses mesmos ids, então nenhum dado foi convertido.
        // Um tipo em uso não pode ser apagado do banco.
        // Uma posição por ticker; um ticker com posição não pode ser apagado do banco.
        modelBuilder.Entity<Model.PosicaoAtual_Model>(posicao =>
        {
            posicao.HasOne(p => p.Ticker).WithMany().HasForeignKey(p => p.TickerId)
                   .OnDelete(DeleteBehavior.Restrict);
            posicao.HasIndex(p => p.TickerId).IsUnique();
        });

        modelBuilder.Entity<Model.Ticker_Model>(ticker =>
        {
            ticker.Property(t => t.TipoAtivoId).HasColumnName("TipoAtivo");
            ticker.HasOne(t => t.TipoAtivo).WithMany().HasForeignKey(t => t.TipoAtivoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Não há dois tipos com o mesmo nome, mesmo que mude só a caixa das letras.
        modelBuilder.Entity<Model.Tipo_Ativo_Model>(tipo =>
        {
            tipo.Property(t => t.Nome).UseCollation("NOCASE");
            tipo.HasIndex(t => t.Nome).IsUnique();
        });

        // O Ticker é a chave natural usada no upsert da importação:
        // o índice único impede dois registros para o mesmo código de negociação.
        modelBuilder.Entity<Model.Ticker_Model>()
                    .HasIndex(t => t.Ticker)
                    .IsUnique();

        // Não há duas corretoras com o mesmo nome, mesmo que mude só a caixa das letras.
        modelBuilder.Entity<Model.Corretora_Model>(corretora =>
        {
            corretora.Property(c => c.Nome).UseCollation("NOCASE");
            corretora.HasIndex(c => c.Nome).IsUnique();
        });

        ConfigurarNotasDeCorretagem(modelBuilder);

        // Um ticker é recomendado no máximo uma vez, e não pode ser excluído enquanto estiver recomendado.
        modelBuilder.Entity<Model.Recomendado_Model>()
                    .HasOne(r => r.Ticker)
                    .WithOne()
                    .HasForeignKey<Model.Recomendado_Model>(r => r.TickerId)
                    .OnDelete(DeleteBehavior.Restrict);
    }

    /// <summary>
    /// Configura as tabelas da nota de corretagem: nomes das colunas, índices e o que acontece ao apagar.
    /// Apagar uma nota apaga tudo que é dela; uma Corretora, um Ticker ou um Custo em uso não podem ser apagados.
    /// </summary>
    /// <param name="modelBuilder">Construtor do modelo usado para definir as regras de mapeamento.</param>
    private static void ConfigurarNotasDeCorretagem(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Model.NotaCorretagem_CustoComum_Model>(custo =>
        {
            custo.Property(c => c.Nome).HasMaxLength(50).UseCollation("NOCASE");
            custo.HasIndex(c => c.Nome).IsUnique();
        });

        modelBuilder.Entity<Model.NotaCorretagem_Model>(nota =>
        {
            nota.Property(n => n.CorretoraId).HasColumnName("Corretora_Fk");
            nota.HasOne(n => n.Corretora).WithMany().HasForeignKey(n => n.CorretoraId)
                .OnDelete(DeleteBehavior.Restrict);
            nota.HasIndex(n => new { n.CorretoraId, n.Data });
        });

        modelBuilder.Entity<Model.NotaCorretagem_CustoComum_Detalhe_Model>(detalhe =>
        {
            detalhe.Property(d => d.NotaCorretagemId).HasColumnName("NotaCorretagem_Fk");
            detalhe.Property(d => d.CustoComumId).HasColumnName("NotaCorretagem_CustoComum_Fk");
            detalhe.HasOne(d => d.NotaCorretagem).WithMany(n => n.Custos).HasForeignKey(d => d.NotaCorretagemId)
                   .OnDelete(DeleteBehavior.Cascade);
            detalhe.HasOne(d => d.CustoComum).WithMany().HasForeignKey(d => d.CustoComumId)
                   .OnDelete(DeleteBehavior.Restrict);
            detalhe.HasIndex(d => new { d.NotaCorretagemId, d.CustoComumId }).IsUnique();
        });

        modelBuilder.Entity<Model.NotaCorretagem_Item_Model>(item =>
        {
            item.Property(i => i.NotaCorretagemId).HasColumnName("NotaCorretagem_Fk");
            item.Property(i => i.TickerId).HasColumnName("Ticker_Fk");
            item.HasOne(i => i.NotaCorretagem).WithMany(n => n.Itens).HasForeignKey(i => i.NotaCorretagemId)
                .OnDelete(DeleteBehavior.Cascade);
            item.HasOne(i => i.Ticker).WithMany().HasForeignKey(i => i.TickerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Model.NotaCorretagem_CustoComum_Compartilhado_Detalhe_Model>(rateio =>
        {
            rateio.Property(r => r.ItemId).HasColumnName("NotaCorretagem_Item_Fk");
            rateio.Property(r => r.CustoDetalheId).HasColumnName("NotaCorretagem_CustoComum_Detalhe_Fk");
            rateio.HasOne(r => r.Item).WithMany(i => i.Rateios).HasForeignKey(r => r.ItemId)
                  .OnDelete(DeleteBehavior.Cascade);
            rateio.HasOne(r => r.CustoDetalhe).WithMany(d => d.Rateios).HasForeignKey(r => r.CustoDetalheId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
