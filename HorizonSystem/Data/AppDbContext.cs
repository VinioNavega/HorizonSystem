using HorizonSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HorizonSystem.Data 
{ 

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }        
        public DbSet<TipoPessoa> TiposPessoa { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TipoPessoa>().ToTable("tipos_pessoa");
            modelBuilder.Entity<TipoPessoa>().Property(t => t.Ds_tipo_pessoa).HasColumnName("Ds_tipo_pessoa");

            modelBuilder.Entity<Pessoa>().ToTable("pessoas");
            modelBuilder.Entity<Pessoa>().Property(p => p.Tipo_Pessoa_Id).HasColumnName("Tipo_Pessoa_Id");

            modelBuilder.Entity<Usuario>().ToTable("usuario");
            modelBuilder.Entity<Usuario>().Property(u => u.Pessoa_Id).HasColumnName("Pessoa_Id");
            modelBuilder.Entity<Usuario>().Property(u => u.Data_Cadastro).HasColumnName("Data_Cadastro");
            modelBuilder.Entity<Usuario>().Property(u => u.Data_Ultimo_Login).HasColumnName("Data_Ultimo_Login");
        }
    }


}
