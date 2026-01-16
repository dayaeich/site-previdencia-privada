using Microsoft.EntityFrameworkCore;
using PrevidenciaPrivada.Models;

namespace PrevidenciaPrivada.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IConfiguration configuration)
            : base(options)
        {
            _configuration = configuration;
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<ClienteUsuario> ClienteUsuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.Property(e => e.ValorContribuicao).HasPrecision(18, 2);
            });

            // Criar usuário admin padrão
            var defaultPassword = _configuration["AdminSettings:DefaultPassword"] ?? "admin123";
            modelBuilder.Entity<Administrador>().HasData(
                new Administrador
                {
                    Id = 1,
                    Usuario = "adm",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword(defaultPassword),
                    NomeCompleto = "Administrador do Sistema",
                    Email = "admin@futuroseguro.com.br",
                    DataCriacao = DateTime.Now,
                    Ativo = true
                }
            );
        }
    }
}
