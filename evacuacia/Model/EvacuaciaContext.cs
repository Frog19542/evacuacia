using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace evacuacia
{
    public class EvacuaciaContext : DbContext
    {
        public DbSet<VehicleType> VehicleTypes { get; set; }
        public DbSet<EvacuationReason> EvacuationReasons { get; set; }
        public DbSet<RequestStatus> RequestStatuses { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<StorageLocation> StorageLocations { get; set; }
        public DbSet<TowTruck> TowTrucks { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<EvacuationRequest> EvacuationRequests { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderService> OrderServices { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RequestHistory> RequestHistories { get; set; }
        public DbSet<ServicePriceHistory> ServicePriceHistories { get; set; }

        public DbSet<VActiveRequest> VActiveRequests { get; set; }
        public DbSet<VTowTruckStat> VTowTruckStats { get; set; }
        public DbSet<VClientDetail> VClientDetails { get; set; }
        public DbSet<VFinancialReport> VFinancialReports { get; set; }
        public DbSet<VRequestTimeline> VRequestTimelines { get; set; }
        public DbSet<VStorageOccupancy> VStorageOccupancies { get; set; }
        public DbSet<VReasonStatistic> VReasonStatistics { get; set; }
        public DbSet<VDailyStatistic> VDailyStatistics { get; set; }
        public DbSet<VDriverPerformance> VDriverPerformances { get; set; }
        public DbSet<VServicePopularity> VServicePopularities { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseNpgsql("Host=localhost;Database=evacuation_system;Username=postgres;Password=123;Include Error Detail = true")
            //  .UseSnakeCaseNamingConvention();

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql(
                    "Host=localhost;Database=evacuation_system;Username=postgres;Password=123;Include Error Detail=true")
                    .UseSnakeCaseNamingConvention()
                    .EnableSensitiveDataLogging()      
                    .LogTo(Console.WriteLine,          
                        new[] { DbLoggerCategory.Database.Command.Name },
                        LogLevel.Information);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<VehicleType>().ToTable("vehicle_type");
            modelBuilder.Entity<EvacuationReason>().ToTable("evacuation_reason");
            modelBuilder.Entity<RequestStatus>().ToTable("request_status");
            modelBuilder.Entity<Service>().ToTable("service");
            modelBuilder.Entity<UserRole>().ToTable("user_role");
            modelBuilder.Entity<Client>().ToTable("client");
            modelBuilder.Entity<Vehicle>().ToTable("vehicle");
            modelBuilder.Entity<StorageLocation>().ToTable("storage_location");
            modelBuilder.Entity<TowTruck>().ToTable("tow_truck");
            modelBuilder.Entity<Driver>().ToTable("driver");
            modelBuilder.Entity<EvacuationRequest>().ToTable("evacuation_request");
            modelBuilder.Entity<Order>().ToTable("order"); 
            modelBuilder.Entity<User>().ToTable("user");  
            modelBuilder.Entity<RequestHistory>().ToTable("request_history");
            modelBuilder.Entity<ServicePriceHistory>().ToTable("service_price_history");

            modelBuilder.Entity<TowTruck>().Ignore(t => t.StatusColor);
            modelBuilder.Entity<Client>().Ignore(c => c.FullName);

            modelBuilder.Entity<Client>(entity =>
            {
                entity.Property(c => c.CreatedAt).HasColumnName("created_at");
                entity.Property(c => c.BirthDate).HasColumnName("birth_date");
            });
            modelBuilder.Entity<Vehicle>().Ignore(v => v.FullName);

            modelBuilder.Entity<OrderService>()
                .HasKey(os => new { os.OrderId, os.ServiceId });
            modelBuilder.Entity<OrderService>()
                .ToTable("order_services");
            modelBuilder.Entity<OrderService>()
                .Property(os => os.OrderId)
                .HasColumnName("order_id");

            modelBuilder.Entity<OrderService>()
                .Property(os => os.ServiceId)
                .HasColumnName("service_id");

            modelBuilder.Entity<OrderService>()
                .Property(os => os.Quantity)
                .HasColumnName("quantity");

            modelBuilder.Entity<OrderService>()
                .Property(os => os.PricePerUnit)
                .HasColumnName("price_per_unit");

            modelBuilder.Entity<OrderService>()
                .Property(os => os.Total)
                .HasColumnName("total");

            modelBuilder.Entity<OrderService>()
                .HasOne(os => os.Order)
                .WithMany(o => o.OrderServices)
                .HasForeignKey(os => os.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderService>()
                .HasOne(os => os.Service)
                .WithMany(s => s.OrderServices)
                .HasForeignKey(os => os.ServiceId)
                .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<OrderService>()
                .HasOne(os => os.Service)
                .WithMany(s => s.OrderServices)
                .HasForeignKey(os => os.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
             
            modelBuilder.Entity<Order>()
                .ToTable("order")
                .HasKey(o => o.Id);

            modelBuilder.Entity<Order>()
                .Property(o => o.Id)
                .HasColumnName("id");

            modelBuilder.Entity<Order>()
                .Property(o => o.OrderNumber)
                .HasColumnName("order_number");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnName("total_amount");

            modelBuilder.Entity<Order>()
                .Property(o => o.CreatedDate)
                .HasColumnName("created_date");

            modelBuilder.Entity<Order>()
                .Property(o => o.PaymentStatus)
                .HasColumnName("payment_status");

            modelBuilder.Entity<Order>()
                .Property(o => o.RequestId)
                .HasColumnName("request_id");

            modelBuilder.Entity<User>()
                .ToTable("user");

            modelBuilder.Entity<Vehicle>()
                .HasIndex(v => v.LicensePlate)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Phone)
                .IsUnique();

            modelBuilder.Entity<TowTruck>()
                .HasIndex(t => t.LicensePlate)
                .IsUnique();

            modelBuilder.Entity<EvacuationRequest>()
                .HasOne(e => e.Client)
                .WithMany(c => c.EvacuationRequests)
                .HasForeignKey(e => e.ClientId);

            modelBuilder.Entity<EvacuationRequest>()
                .HasOne(e => e.Vehicle)
                .WithMany(v => v.EvacuationRequests)
                .HasForeignKey(e => e.VehicleId);

            modelBuilder.Entity<EvacuationRequest>()
                .HasOne(e => e.EvacuationReason)
                .WithMany(r => r.EvacuationRequests)
                .HasForeignKey(e => e.ReasonId);

            modelBuilder.Entity<EvacuationRequest>()
                .HasOne(e => e.RequestStatus)
                .WithMany(s => s.EvacuationRequests)
                .HasForeignKey(e => e.StatusId);

            modelBuilder.Entity<EvacuationRequest>()
                .HasOne(e => e.TowTruck)
                .WithMany(t => t.EvacuationRequests)
                .HasForeignKey(e => e.TowTruckId);

            modelBuilder.Entity<EvacuationRequest>()
                .HasOne(e => e.StorageLocation)
                .WithMany(s => s.EvacuationRequests)
                .HasForeignKey(e => e.StorageLocationId);

            modelBuilder.Entity<EvacuationRequest>()
                .HasOne(e => e.Order)
                .WithOne(o => o.EvacuationRequest)
                .HasForeignKey<Order>(o => o.RequestId);

            modelBuilder.Entity<RequestHistory>()
                .HasOne(h => h.EvacuationRequest)
                .WithMany(r => r.RequestHistories)
                .HasForeignKey(h => h.RequestId);

            modelBuilder.Entity<RequestHistory>()
                .HasOne(h => h.OldStatus)
                .WithMany(s => s.RequestHistoriesAsOld)
                .HasForeignKey(h => h.OldStatusId);

            modelBuilder.Entity<RequestHistory>()
                .HasOne(h => h.NewStatus)
                .WithMany(s => s.RequestHistoriesAsNew)
                .HasForeignKey(h => h.NewStatusId);

            modelBuilder.Entity<RequestHistory>()
                .HasOne(h => h.ChangedByUser)
                .WithMany(u => u.RequestHistories)
                .HasForeignKey(h => h.ChangedByUserId);

            modelBuilder.Entity<OrderService>()
                .HasOne(os => os.Order)
                .WithMany(o => o.OrderServices)
                .HasForeignKey(os => os.OrderId);

            modelBuilder.Entity<OrderService>()
                .HasOne(os => os.Service)
                .WithMany(s => s.OrderServices)
                .HasForeignKey(os => os.ServiceId);

            modelBuilder.Entity<Driver>()
                .HasOne(d => d.TowTruck)
                .WithOne(t => t.Driver)
                .HasForeignKey<Driver>(d => d.TowTruckId);

            modelBuilder.Entity<ServicePriceHistory>()
                .HasOne(s => s.Service)
                .WithMany()
                .HasForeignKey(s => s.ServiceId);

            modelBuilder.Entity<VActiveRequest>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_active_requests");

            });

            modelBuilder.Entity<VTowTruckStat>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_tow_truck_stats");
            });

            modelBuilder.Entity<VClientDetail>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_client_details");
            });

            modelBuilder.Entity<VFinancialReport>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_financial_report");
            });

            modelBuilder.Entity<VRequestTimeline>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_request_timeline");
            });

            modelBuilder.Entity<VStorageOccupancy>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_storage_occupancy");
            });

            modelBuilder.Entity<VReasonStatistic>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_reason_statistics");
            });

            modelBuilder.Entity<VDailyStatistic>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_daily_statistics");
            });

            modelBuilder.Entity<VDriverPerformance>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_driver_performance");
            });

            modelBuilder.Entity<VServicePopularity>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("v_service_popularity");
            });

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);
        }
    }
}