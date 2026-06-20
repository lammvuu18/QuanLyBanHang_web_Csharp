using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;

namespace DAL.Contexts
{
    public class AppDBContext : DbContext
    {
        //DbSet<entity> tên bảng trong db
        public DbSet<Category> Categories { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Staff> Staffs { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = ConfigurationManager.ConnectionStrings["QLBanHangDB"].ConnectionString;
            optionsBuilder.UseSqlServer(connectionString);
        }


        //khai báo quan hệ giữa các bảng
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            //category - product 1 - n
            modelBuilder.Entity<Product>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);  //ko xóa category nếu còn product liên quan

            //invoice - invoicedetail 1 - n
            modelBuilder.Entity<InvoiceDetail>()
                .HasOne<Invoice>()
                .WithMany(i => i.InvoiceDetails!)
                .HasForeignKey(id => id.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade); //1 hóa đơn là nhiều dòng chi tiết, 
                                                   //xóa hóa đơn thì xóa luôn các dòng chi tiết liên quan

            //product - invoicedetail 1 - n
            modelBuilder.Entity<InvoiceDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(id => id.ProductId)
                .OnDelete(DeleteBehavior.Restrict);//ko xóa sp đã từng bán 

            //staff - invoice 1 - n
            modelBuilder.Entity<Invoice>()
                .HasOne<Staff>()
                .WithMany()
                .HasForeignKey(i => i.StaffId)
                .OnDelete(DeleteBehavior.Restrict); //ko xóa nv đã từng lập hóa đơn

            //customer - invoice 1 - n
            modelBuilder.Entity<Invoice>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.SetNull); //xóa khách nhưng hóa đơn vẫn lưu lại, chỉ set null khách hàng
        }
    }
}
