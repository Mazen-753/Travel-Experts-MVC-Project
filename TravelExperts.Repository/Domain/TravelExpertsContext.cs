using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace TravelExperts.Repository.Domain
{
    public partial class TravelExpertsContext : DbContext
    {
        public TravelExpertsContext()
        {
        }

        public TravelExpertsContext(DbContextOptions<TravelExpertsContext> options)
            : base(options)
        {
        }

        // columns 
        public virtual DbSet<Agents> Agents { get; set; }
        public virtual DbSet<BookingDetails> BookingDetails { get; set; }
        public virtual DbSet<Bookings> Bookings { get; set; }
        public virtual DbSet<Customers> Customers { get; set; }
        public virtual DbSet<Packages> Packages { get; set; }
        //public virtual DbSet<PackagesProductsSuppliers> PackagesProductsSuppliers { get; set; }
        public virtual DbSet<Regions> Regions { get; set; }
        public virtual DbSet<TripTypes> TripTypes { get; set; }

        // connection with SQl server 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

                optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=travelexperts;Trusted_Connection=True;TrustServerCertificate=True;");

            }
        }

        // relationships & PK & Constraints & Attributes 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "2.2.3-servicing-35854");


            modelBuilder.Entity<Agents>(entity =>
            {
                entity.HasKey(e => e.AgentId);

                entity.Property(e => e.AgtBusPhone).HasMaxLength(20);

                entity.Property(e => e.AgtEmail).HasMaxLength(50);

                entity.Property(e => e.AgtFirstName).HasMaxLength(20);

                entity.Property(e => e.AgtLastName).HasMaxLength(20);

                entity.Property(e => e.AgtPosition).HasMaxLength(20);
            });

            modelBuilder.Entity<BookingDetails>(entity =>
            {
                entity.HasKey(e => e.BookingDetailId)       // ****
                    .HasName("aaaaaBookingDetails_PK");

                entity.HasIndex(e => e.BookingDetailId).IsClustered(false);

                entity.HasIndex(e => e.BookingId)           // ****
                    .HasName("BookingsBookingDetails");

                entity.HasIndex(e => e.ProductSupplierId)
                    .HasName("ProductSupplierId");

                entity.HasIndex(e => e.RegionId)
                    .HasName("DestinationsBookingDetails");

                entity.Property(e => e.AgencyCommission).HasColumnType("money");

                entity.Property(e => e.BasePrice).HasColumnType("money");

                entity.Property(e => e.BookingId).HasDefaultValueSql("((0))");

                entity.Property(e => e.Description).HasMaxLength(255);

                entity.Property(e => e.Destination).HasMaxLength(255);

                entity.Property(e => e.ProductSupplierId).HasDefaultValueSql("((0))");

                entity.Property(e => e.RegionId).HasMaxLength(5);

                entity.Property(e => e.TripEnd).HasColumnType("datetime");

                entity.Property(e => e.TripStart).HasColumnType("datetime");

                // bookingDetails & Booking m-1 
                entity.HasOne(d => d.Booking)
                  .WithMany(p => p.BookingDetails)
                  .HasForeignKey(d => d.BookingId)
                  .OnDelete(DeleteBehavior.Cascade) // if delete booking, bookingdetails deleted
                  .HasConstraintName("FK_BookingDetails_Bookings");

                // bookingDetails & Region m-1 
                entity.HasOne(d => d.Region)
                    .WithMany(p => p.BookingDetails)
                    .HasForeignKey(d => d.RegionId)
                    .HasConstraintName("FK_BookingDetails_Regions");
            });


            modelBuilder.Entity<Bookings>(entity =>
            {
                entity.HasKey(e => e.BookingId)
                    .HasName("aaaaaBookings_PK");

                entity.HasIndex(e => e.BookingId).IsClustered(false);

                entity.HasIndex(e => e.CustomerId)
                    .HasName("CustomersBookings");

                entity.HasIndex(e => e.PackageId)
                    .HasName("PackagesBookings");

                entity.HasIndex(e => e.TripTypeId)
                    .HasName("TripTypesBookings");

                entity.Property(e => e.BookingDate).HasColumnType("datetime");

                entity.Property(e => e.BookingNo).HasMaxLength(50);

                entity.Property(e => e.PackageId).HasDefaultValueSql("((0))");

                entity.Property(e => e.TripTypeId).HasMaxLength(1);

                // Bookings & Customer m-1
                entity.HasOne(d => d.Customer)
                    .WithMany(p => p.Bookings)
                    .HasForeignKey(d => d.CustomerId)
                    .HasConstraintName("Bookings_FK00");

                // Bookings & package m-1
                entity.HasOne(d => d.Package)
                    .WithMany(p => p.Bookings)
                    .HasForeignKey(d => d.PackageId)
                    .HasConstraintName("Bookings_FK01");

                // Bookings & TripType m-1 
                entity.HasOne(d => d.TripType)
                    .WithMany(p => p.Bookings)
                    .HasForeignKey(d => d.TripTypeId)
                    .HasConstraintName("Bookings_FK02");
            });



            modelBuilder.Entity<Customers>(entity =>
            {
                entity.HasKey(e => e.CustomerId)
                    .HasName("aaaaaCustomers_PK");

                entity.HasIndex(e => e.CustomerId).IsClustered(false);

                entity.HasIndex(e => e.AgentId)
                    .HasName("EmployeesCustomers");

                entity.HasIndex(e => e.Username)
                    .HasName("idx_username_notnull")
                    .IsUnique()
                    .HasFilter("([username] IS NOT NULL)");

                entity.Property(e => e.CustAddress)
                    .IsRequired()
                    .HasMaxLength(75);

                entity.Property(e => e.CustCity)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CustCountry).HasMaxLength(25);

                entity.Property(e => e.CustEmail)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CustFirstName)
                    .IsRequired()
                    .HasMaxLength(25);

                entity.Property(e => e.CustLastName)
                    .IsRequired()
                    .HasMaxLength(25);

                entity.Property(e => e.CustHomePhone).IsRequired().HasMaxLength(20);

                entity.Property(e => e.CustBusPhone)
                    .HasMaxLength(20);

                entity.Property(e => e.CustPostal)
                    .IsRequired()
                    .HasMaxLength(7);

                entity.Property(e => e.CustProv)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Password)
                    .HasColumnName("password")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Username)
                    .HasColumnName("username")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                // customer & Agents m-1
                entity.HasOne(d => d.Agent)
                    .WithMany(p => p.Customers)
                    .HasForeignKey(d => d.AgentId)
                    .HasConstraintName("FK_Customers_Agents");
            });


            modelBuilder.Entity<Packages>(entity =>
            {
                entity.HasKey(e => e.PackageId)
                    .HasName("aaaaaPackages_PK");

                entity.HasIndex(e => e.PackageId).IsClustered(false);

                entity.Property(e => e.PkgAgencyCommission)
                    .HasColumnType("money")
                    .HasDefaultValueSql("((0))");

                entity.Property(e => e.PkgBasePrice).HasColumnType("money");

                entity.Property(e => e.PkgDesc).HasMaxLength(50);

                entity.Property(e => e.PkgEndDate).HasColumnType("datetime");

                entity.Property(e => e.PkgStartDate).HasColumnType("datetime");

                entity.Property(e => e.PkgName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            //modelBuilder.Entity<PackagesProductsSuppliers>(entity =>
            //{
            //    entity.ToTable("Packages_Products_Suppliers"); // name in sql

            //    entity.HasIndex(e => e.PackageId)
            //        .HasName("PackagesPackages_Products_Suppliers");
                
            //    entity.HasOne(d => d.Package)
            //        .WithMany(p => p.PackagesProductsSuppliers)
            //        .HasForeignKey(d => d.PackageId)
            //        .OnDelete(DeleteBehavior.ClientSetNull)
            //        .HasConstraintName("Packages_Products_Supplie_FK00");
            //});

            modelBuilder.Entity<Regions>(entity =>
            {
                entity.HasKey(e => e.RegionId)
                    .HasName("aaaaaRegions_PK");

                entity.HasIndex(e => e.RegionId).IsClustered(false);

                entity.Property(e => e.RegionId)
                    .HasMaxLength(5)
                    .ValueGeneratedNever();

                entity.Property(e => e.RegionName).HasMaxLength(25);
            });


            modelBuilder.Entity<TripTypes>(entity =>
            {
                entity.HasKey(e => e.TripTypeId)
                    .HasName("aaaaaTripTypes_PK");

                entity.HasIndex(e => e.TripTypeId).IsClustered(false);

                entity.Property(e => e.TripTypeId)
                    .HasMaxLength(1)
                    .ValueGeneratedNever();

                entity.Property(e => e.Ttname)
                    .HasColumnName("TTName")
                    .HasMaxLength(25);
            });

        }
    }
}
