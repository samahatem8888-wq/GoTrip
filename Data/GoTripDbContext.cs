using GoTrip.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GoTrip.Data;

/// <summary>
/// The Entity Framework Core view of the existing MySQL database.
///
/// Nothing here creates a new database: every table, column, index and foreign
/// key below has exactly the name and type it already has in gotrip.sql, so the
/// tables can still be shown in phpMyAdmin and the sample data does not have to
/// be rebuilt. The configuration is written with the fluent API so the mapping
/// is visible in one place instead of being hidden in attributes.
/// </summary>
public class GoTripDbContext : DbContext
{
    public GoTripDbContext(DbContextOptions<GoTripDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();

    public DbSet<Destination> Destinations => Set<Destination>();

    public DbSet<DestinationHighlight> DestinationHighlights => Set<DestinationHighlight>();

    public DbSet<Activity> Activities => Set<Activity>();

    public DbSet<Flight> Flights => Set<Flight>();

    public DbSet<Hotel> Hotels => Set<Hotel>();

    public DbSet<HotelFeature> HotelFeatures => Set<HotelFeature>();

    public DbSet<Favorite> Favorites => Set<Favorite>();

    public DbSet<Trip> Trips => Set<Trip>();

    public DbSet<TripActivity> TripActivities => Set<TripActivity>();

    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        /* gotrip.sql creates every table with CHARSET=utf8mb4 and
           COLLATE=utf8mb4_unicode_ci. Saying so here means a database created by
           "dotnet ef database update" matches the one created by phpMyAdmin,
           including how Arabic text is compared and sorted. */
        modelBuilder.HasCharSet("utf8mb4");
        modelBuilder.UseCollation("utf8mb4_unicode_ci");

        /* ------------------------------------------------------------ users -- */
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("int unsigned").ValueGeneratedOnAdd();
            entity.Property(e => e.FullName).HasColumnName("full_name").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasColumnType("varchar(120)").HasMaxLength(120).IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone").HasColumnType("varchar(20)").HasMaxLength(20);
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasColumnType("varchar(255)").HasMaxLength(255).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Email).IsUnique().HasDatabaseName("uq_users_email");
        });

        /* ----------------------------------------------------- destinations -- */
        modelBuilder.Entity<Destination>(entity =>
        {
            entity.ToTable("destinations");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("varchar(40)").HasMaxLength(40);
            entity.Property(e => e.Name).HasColumnName("name").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Country).HasColumnName("country").HasColumnType("varchar(60)").HasMaxLength(60).IsRequired();
            entity.Property(e => e.Region).HasColumnName("region").HasColumnType("varchar(60)").HasMaxLength(60).IsRequired();
            entity.Property(e => e.TravelType).HasColumnName("travel_type").HasColumnType("varchar(30)").HasMaxLength(30).IsRequired();
            entity.Property(e => e.Budget).HasColumnName("budget").HasColumnType("varchar(20)").HasMaxLength(20).IsRequired();
            entity.Property(e => e.DailyBudget).HasColumnName("daily_budget").HasColumnType("decimal(8,2)");
            entity.Property(e => e.Image).HasColumnName("image").HasColumnType("varchar(255)").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasColumnType("text").IsRequired();
            entity.Property(e => e.SortOrder).HasColumnName("sort_order").HasColumnType("smallint unsigned").HasDefaultValue((short)0);

            entity.HasIndex(e => e.TravelType).HasDatabaseName("idx_destinations_type");
            entity.HasIndex(e => e.Budget).HasDatabaseName("idx_destinations_budget");
            entity.HasIndex(e => e.Name).HasDatabaseName("idx_destinations_name");
        });

        /* ------------------------------------------- destination_highlights -- */
        modelBuilder.Entity<DestinationHighlight>(entity =>
        {
            entity.ToTable("destination_highlights");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("int unsigned").ValueGeneratedOnAdd();
            entity.Property(e => e.DestinationId).HasColumnName("destination_id").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Position).HasColumnName("position").HasColumnType("tinyint unsigned").HasDefaultValue((byte)0);
            entity.Property(e => e.Highlight).HasColumnName("highlight").HasColumnType("varchar(120)").HasMaxLength(120).IsRequired();

            entity.HasIndex(e => e.DestinationId).HasDatabaseName("idx_highlights_destination");

            entity.HasOne(e => e.Destination)
                .WithMany(d => d.Highlights)
                .HasForeignKey(e => e.DestinationId)
                .HasConstraintName("fk_highlights_destination")
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* ------------------------------------------------------- activities -- */
        modelBuilder.Entity<Activity>(entity =>
        {
            entity.ToTable("activities");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("varchar(60)").HasMaxLength(60);
            entity.Property(e => e.DestinationId).HasColumnName("destination_id").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasColumnType("varchar(120)").HasMaxLength(120).IsRequired();
            entity.Property(e => e.Category).HasColumnName("category").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Duration).HasColumnName("duration").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(8,2)");
            entity.Property(e => e.Description).HasColumnName("description").HasColumnType("text").IsRequired();
            entity.Property(e => e.Image).HasColumnName("image").HasColumnType("varchar(255)").HasMaxLength(255).IsRequired();

            entity.HasIndex(e => e.DestinationId).HasDatabaseName("idx_activities_destination");

            entity.HasOne(e => e.Destination)
                .WithMany(d => d.Activities)
                .HasForeignKey(e => e.DestinationId)
                .HasConstraintName("fk_activities_destination")
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* ---------------------------------------------------------- flights -- */
        modelBuilder.Entity<Flight>(entity =>
        {
            entity.ToTable("flights");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("varchar(60)").HasMaxLength(60);
            entity.Property(e => e.DestinationId).HasColumnName("destination_id").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Airline).HasColumnName("airline").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Code).HasColumnName("code").HasColumnType("varchar(60)").HasMaxLength(60).IsRequired();
            entity.Property(e => e.FromCity).HasColumnName("from_city").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();
            entity.Property(e => e.ToCity).HasColumnName("to_city").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Depart).HasColumnName("depart").HasColumnType("char(5)").IsRequired();
            entity.Property(e => e.Arrive).HasColumnName("arrive").HasColumnType("char(5)").IsRequired();
            entity.Property(e => e.Duration).HasColumnName("duration").HasColumnType("varchar(20)").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Stops).HasColumnName("stops").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(8,2)");
            entity.Property(e => e.Image).HasColumnName("image").HasColumnType("varchar(255)").HasMaxLength(255).IsRequired();

            entity.HasIndex(e => e.DestinationId).HasDatabaseName("idx_flights_destination");

            entity.HasOne(e => e.Destination)
                .WithMany()
                .HasForeignKey(e => e.DestinationId)
                .HasConstraintName("fk_flights_destination")
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* ----------------------------------------------------------- hotels -- */
        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.ToTable("hotels");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("varchar(60)").HasMaxLength(60);
            entity.Property(e => e.DestinationId).HasColumnName("destination_id").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasColumnType("varchar(120)").HasMaxLength(120).IsRequired();
            entity.Property(e => e.City).HasColumnName("city").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Stars).HasColumnName("stars").HasColumnType("tinyint unsigned");
            entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(8,2)");
            entity.Property(e => e.Rating).HasColumnName("rating").HasColumnType("decimal(2,1)");
            entity.Property(e => e.Tag).HasColumnName("tag").HasColumnType("varchar(60)").HasMaxLength(60).IsRequired();
            entity.Property(e => e.Image).HasColumnName("image").HasColumnType("varchar(255)").HasMaxLength(255).IsRequired();

            entity.HasIndex(e => e.DestinationId).HasDatabaseName("idx_hotels_destination");

            entity.HasOne(e => e.Destination)
                .WithMany()
                .HasForeignKey(e => e.DestinationId)
                .HasConstraintName("fk_hotels_destination")
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* ---------------------------------------------------- hotel_features -- */
        modelBuilder.Entity<HotelFeature>(entity =>
        {
            entity.ToTable("hotel_features");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("int unsigned").ValueGeneratedOnAdd();
            entity.Property(e => e.HotelId).HasColumnName("hotel_id").HasColumnType("varchar(60)").HasMaxLength(60).IsRequired();
            entity.Property(e => e.Position).HasColumnName("position").HasColumnType("tinyint unsigned").HasDefaultValue((byte)0);
            entity.Property(e => e.Feature).HasColumnName("feature").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();

            entity.HasIndex(e => e.HotelId).HasDatabaseName("idx_features_hotel");

            entity.HasOne(e => e.Hotel)
                .WithMany(h => h.Features)
                .HasForeignKey(e => e.HotelId)
                .HasConstraintName("fk_features_hotel")
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* -------------------------------------------------------- favorites -- */
        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.ToTable("favorites");
            entity.HasKey(e => new { e.UserId, e.DestinationId });

            entity.Property(e => e.UserId).HasColumnName("user_id").HasColumnType("int unsigned");
            entity.Property(e => e.DestinationId).HasColumnName("destination_id").HasColumnType("varchar(40)").HasMaxLength(40);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.DestinationId).HasDatabaseName("idx_favorites_destination");

            entity.HasOne(e => e.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(e => e.UserId)
                .HasConstraintName("fk_favorites_user")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Destination)
                .WithMany()
                .HasForeignKey(e => e.DestinationId)
                .HasConstraintName("fk_favorites_destination")
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* ------------------------------------------------------------ trips -- */
        modelBuilder.Entity<Trip>(entity =>
        {
            entity.ToTable("trips");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("int unsigned").ValueGeneratedOnAdd();
            entity.Property(e => e.UserId).HasColumnName("user_id").HasColumnType("int unsigned");
            entity.Property(e => e.DestinationId).HasColumnName("destination_id").HasColumnType("varchar(40)").HasMaxLength(40).IsRequired();
            entity.Property(e => e.FlightId).HasColumnName("flight_id").HasColumnType("varchar(60)").HasMaxLength(60);
            entity.Property(e => e.HotelId).HasColumnName("hotel_id").HasColumnType("varchar(60)").HasMaxLength(60);
            entity.Property(e => e.TripDate).HasColumnName("trip_date").HasColumnType("date");
            entity.Property(e => e.Days).HasColumnName("days").HasColumnType("tinyint unsigned");
            entity.Property(e => e.Travelers).HasColumnName("travelers").HasColumnType("tinyint unsigned");
            entity.Property(e => e.Total).HasColumnName("total").HasColumnType("decimal(10,2)").HasDefaultValue(0.00m);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.UserId).HasDatabaseName("idx_trips_user");
            entity.HasIndex(e => e.DestinationId).HasDatabaseName("idx_trips_destination");
            entity.HasIndex(e => e.FlightId).HasDatabaseName("idx_trips_flight");
            entity.HasIndex(e => e.HotelId).HasDatabaseName("idx_trips_hotel");

            entity.HasOne(e => e.User)
                .WithMany(u => u.Trips)
                .HasForeignKey(e => e.UserId)
                .HasConstraintName("fk_trips_user")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Destination)
                .WithMany()
                .HasForeignKey(e => e.DestinationId)
                .HasConstraintName("fk_trips_destination")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Flight)
                .WithMany()
                .HasForeignKey(e => e.FlightId)
                .HasConstraintName("fk_trips_flight")
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Hotel)
                .WithMany()
                .HasForeignKey(e => e.HotelId)
                .HasConstraintName("fk_trips_hotel")
                .OnDelete(DeleteBehavior.SetNull);
        });

        /* -------------------------------------------------- trip_activities -- */
        modelBuilder.Entity<TripActivity>(entity =>
        {
            entity.ToTable("trip_activities");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("int unsigned").ValueGeneratedOnAdd();
            entity.Property(e => e.TripId).HasColumnName("trip_id").HasColumnType("int unsigned");
            entity.Property(e => e.DayNumber).HasColumnName("day_number").HasColumnType("tinyint unsigned");
            entity.Property(e => e.ActivityId).HasColumnName("activity_id").HasColumnType("varchar(60)").HasMaxLength(60);
            entity.Property(e => e.Position).HasColumnName("position").HasColumnType("tinyint unsigned").HasDefaultValue((byte)0);

            entity.HasIndex(e => new { e.TripId, e.ActivityId }).IsUnique().HasDatabaseName("uq_trip_activity");
            entity.HasIndex(e => e.ActivityId).HasDatabaseName("idx_trip_activities_activity");

            entity.HasOne(e => e.Trip)
                .WithMany(t => t.TripActivities)
                .HasForeignKey(e => e.TripId)
                .HasConstraintName("fk_trip_activities_trip")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Activity)
                .WithMany()
                .HasForeignKey(e => e.ActivityId)
                .HasConstraintName("fk_trip_activities_activity")
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* -------------------------------------------------- contact_messages -- */
        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.ToTable("contact_messages");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("id").HasColumnType("int unsigned").ValueGeneratedOnAdd();
            entity.Property(e => e.FullName).HasColumnName("full_name").HasColumnType("varchar(80)").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Email).HasColumnName("email").HasColumnType("varchar(120)").HasMaxLength(120).IsRequired();
            entity.Property(e => e.Subject).HasColumnName("subject").HasColumnType("varchar(120)").HasMaxLength(120).IsRequired();
            entity.Property(e => e.Message).HasColumnName("message").HasColumnType("text").IsRequired();
            entity.Property(e => e.IpAddress).HasColumnName("ip_address").HasColumnType("varchar(45)").HasMaxLength(45);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.CreatedAt).HasDatabaseName("idx_contact_created");
        });
    }
}
