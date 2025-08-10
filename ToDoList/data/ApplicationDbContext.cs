using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ToDoList.models;

namespace ToDoList.data
{
   public class ApplicationDbContext : DbContext
    {

        public DbSet<Uzytkownik> Uzytkownicy { get; set; }
        public DbSet<Adres> Adresy { get; set; }
        public DbSet<Zadanie> Zadania { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=PATRYK\SQLEXPRESS;Database=ToDoListDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Uzytkownik>()
                .HasOne(u => u.Adres)
                .WithMany() // jeśli Adres nie ma listy użytkowników
                .HasForeignKey(u => u.IdAdres);

      

            base.OnModelCreating(modelBuilder);
        }

    }
}
