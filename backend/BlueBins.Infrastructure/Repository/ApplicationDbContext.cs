using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public partial class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    // change this to a GUID
    private readonly string _userId;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHelperService helper) :
        base(options)
    {
        _userId = helper.GetUserId();
    }
    public virtual DbSet<UserProfile> UserProfiles { get; set; }
    public virtual DbSet<Booking> Bookings { get; set; }
    public virtual DbSet<Location> Locations { get; set; }
    public virtual DbSet<Recycling> Recyclings { get; set; }
    public virtual DbSet<RecycledMaterial> RecycledMaterials { get; set; }
    public virtual DbSet<Schedule> Schedules { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Maps all Identity tables and keys first
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("public");

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_profile_pkey");

            entity.ToTable("user_profile", "booking");
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever(); ;
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.ScheduleId).HasColumnName("schedule_id");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");

            entity.HasOne(d => d.Location)
            .WithMany() // Leaves it unidirectional if Locations doesn't need a List<User>
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.Schedule)
            .WithMany()
            .HasForeignKey(d => d.ScheduleId)
            .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(d => d.Bookings)
            .WithOne()
            .HasForeignKey(d => d.UserProfileId)
            .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Recycling)
            .WithOne()
            .HasForeignKey<UserProfile>(d => d.RecyclingId);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            var utcConverter = new ValueConverter<DateTime, DateTime>(
                toDb => toDb.ToUniversalTime(),
                fromDb =>
                    DateTime.SpecifyKind(fromDb, DateTimeKind.Utc));
            // add global query filter so users can only interact with their bookings
            // sentity.HasQueryFilter(x => x.UserId == _userId);

            entity.HasKey(e => e.Id).HasName("booking_pkey");

            entity.ToTable("booking", "booking");
            entity.Property(e => e.Id)
            .ValueGeneratedOnAdd()
            .HasColumnName("id");
            entity.Property(e => e.UserProfileId).HasColumnName("user_profile_id");
            entity.Property(e => e.LocationId).HasColumnName("location_id");
            entity.Property(e => e.ScheduleId).HasColumnName("schedule_id");
            entity.Property(e => e.Status)
            .HasDefaultValue(BookingStatus.Scheduled)
            .HasColumnName("status");

            entity.Property(e => e.BookingDate).HasColumnName("booking_date");
            entity.Property(e => e.DateCreated)
            .HasConversion(utcConverter)
            // .HasDefaultValueSql("now()")
            // .ValueGeneratedOnAddOrUpdate()
            .HasColumnName("date_created");

            entity.Property(e => e.DateModified)
            .HasColumnName("date_modified")
            // .HasDefaultValue("now()")
            .ValueGeneratedOnUpdate();

            entity.Property(e => e.AdditionalInformation)
            .HasColumnName("additional_information");

            entity.HasOne(d => d.Location) // a booking can have one location
            .WithMany()                     // a location can have many bookings
            .HasForeignKey(d => d.LocationId)
            .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Schedule) // a booking can have one schedule
            .WithMany()                     // a schedule can have many bookings
            .HasForeignKey(d => d.ScheduleId)
            .OnDelete(DeleteBehavior.NoAction);

            entity.HasOne(d => d.Recycling) // a booking has one recycling
            .WithOne(d => d.Booking)        // a recycling can have one booking
            .HasForeignKey<Recycling>(d => d.Id)
            .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("location_pkey");

            entity.ToTable("location", "booking");
            entity.Property(e => e.MapsId).HasMaxLength(256).HasColumnName("maps_id");
            entity.Property(e => e.Address).HasMaxLength(256).HasColumnName("address");
            entity.Property(e => e.Parish).HasMaxLength(32).HasColumnName("parish");
            entity.Property(e => e.Postcode).HasMaxLength(8).HasColumnName("postcode");
            entity.Property(e => e.Latitude)
            .HasColumnName("latitude")
            .HasPrecision(9, 6);
            entity.Property(e => e.Longitude)
            .HasColumnName("longitude")
            .HasPrecision(9, 6);
            entity.Property(e => e.Distance).HasColumnName("distance");

            entity.HasIndex(e => e.Postcode);
            entity.HasIndex(e => e.Address);
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("schedule_pkey");

            entity.ToTable("schedule", "booking");
            entity.Property(e => e.Day).HasColumnName("day");
            entity.Property(e => e.Frequency).HasColumnName("frequency");
        });

        modelBuilder.Entity<Recycling>(entity =>
        {
            entity.ToTable("recycling", "booking");
            entity.HasKey(e => e.Id).HasName("recycling_pkey");

            entity.Property(e => e.Id).HasColumnName("booking_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Volume).HasColumnName("volume");

            entity
            .HasMany(r => r.RecycledMaterials) // recycling has many recycling items
            .WithOne()                          // a recycling item is only in one recycling
            .HasForeignKey(c => c.RecyclingId)
            .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<RecycledMaterial>(entity =>
        {
            entity.HasKey(e => new { e.RecyclingId, e.Material }).HasName("recycled_material_pkey");

            entity.ToTable("recycled_material", "booking");

            entity.Property(e => e.Material).HasColumnName("material");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
        });
    }

}