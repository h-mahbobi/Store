using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Configuration;

namespace store
{
    public class Ctx : DbContext
    {
        public static string cns = ConfigurationManager.ConnectionStrings["Ctx"].ConnectionString;
        public DbSet<store.Models.Business> businesss { get; set; }
        public DbSet<store.Models.regulation> regulations { get; set; }
        public DbSet<store.Models.howtowork> howtoworks { get; set; }
        public DbSet<Log> Logs { get; set; }
        public DbSet<SearchLog> SearchLogs { get; set; }
        public DbSet<store.Models.About> abouts { get; set; }
        public DbSet<store.Models.Contact> Contacts { get; set; }
        public DbSet<store.Models.NewsLeter> newsLeter { get; set; }
        public DbSet<slider> Sliders { get; set; }
        //public DbSet<AboutUs> Abouts { get; set; }
        public DbSet<GroupProduct> GroupProducts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Factor> Factor { get; set; }
        public DbSet<FactorDetails> FactorDetails { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Law> Laws { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }

        public DbSet<Files> Files { get; set; }

        public DbSet<Feature> Features { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<Comment> Comments { get; set; }
        public DbSet<Tax> Taxes { get; set; }
        public DbSet<ProductRequest> ProductRequests { get; set; }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                    .HasOptional(o => o.GroupProduct)
                    .WithMany(m => m.Products)
                    .HasForeignKey(k => k.GroupProductId)
                    .WillCascadeOnDelete(false);
        }

    }
}