using Microsoft.EntityFrameworkCore;

namespace HMS.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Serve> Serves { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Guest>().HasMany(e=> e.serves).WithOne(e=>e.Guest).HasForeignKey(e=>e.GuestId);
            modelBuilder.Entity<Staff>().HasMany(e => e.serves).WithOne(e => e.Staff).HasForeignKey(e => e.StaffId);

            modelBuilder.Entity<Guest>().HasOne(e=>e.Room).WithOne(e=>e.Guest).HasForeignKey<Guest>(e=>e.RoomId);

            modelBuilder.Entity<Department>().HasMany(e => e.Staffs).WithOne(e => e.Department).HasForeignKey(e => e.DepartmentId);

            modelBuilder.Entity<Department>().HasData(
    new Department { Id = 1, Name = "Reception", Description = "Handles guest check-in, check-out and reservations." },
    new Department { Id = 2, Name = "Housekeeping", Description = "Responsible for room cleaning and maintenance." },
    new Department { Id = 3, Name = "Food and Beverage", Description = "Manages restaurant and food services." },
    new Department { Id = 4, Name = "Security", Description = "Ensures the safety of guests and hotel property." },
    new Department { Id = 5, Name = "Maintenance", Description = "Handles hotel equipment and facility repairs." }
);
            modelBuilder.Entity<Staff>().HasData(
    new Staff { Id = 1, Name = "Ahmed Hassan", Email = "ahmed@hotel.com", Phone = "01012345678", DepartmentId = 1 },
    new Staff { Id = 2, Name = "Mariam Ali", Email = "mariam@hotel.com", Phone = "01023456789", DepartmentId = 1 },
    new Staff { Id = 3, Name = "Omar Mohamed", Email = "omar@hotel.com", Phone = "01034567890", DepartmentId = 1 },

    new Staff { Id = 4, Name = "Sara Mahmoud", Email = "sara@hotel.com", Phone = "01045678901", DepartmentId = 2 },
    new Staff { Id = 5, Name = "Youssef Adel", Email = "youssef@hotel.com", Phone = "01056789012", DepartmentId = 2 },
    new Staff { Id = 6, Name = "Nour Samir", Email = "nour@hotel.com", Phone = "01067890123", DepartmentId = 2 },

    new Staff { Id = 7, Name = "Karim Mostafa", Email = "karim@hotel.com", Phone = "01078901234", DepartmentId = 3 },
    new Staff { Id = 8, Name = "Hana Ibrahim", Email = "hana@hotel.com", Phone = "01089012345", DepartmentId = 3 },
    new Staff { Id = 9, Name = "Adam Tarek", Email = "adam@hotel.com", Phone = "01090123456", DepartmentId = 3 },

    new Staff { Id = 10, Name = "Ali Mahmoud", Email = "ali@hotel.com", Phone = "01112345678", DepartmentId = 4 },
    new Staff { Id = 11, Name = "Salma Ahmed", Email = "salma@hotel.com", Phone = "01123456789", DepartmentId = 4 },
    new Staff { Id = 12, Name = "Mostafa Khaled", Email = "mostafa@hotel.com", Phone = "01134567890", DepartmentId = 4 },

    new Staff { Id = 13, Name = "Yara Hassan", Email = "yara@hotel.com", Phone = "01145678901", DepartmentId = 5 },
    new Staff { Id = 14, Name = "Ziad Amr", Email = "ziad@hotel.com", Phone = "01156789012", DepartmentId = 5 },
    new Staff { Id = 15, Name = "Laila Hossam", Email = "laila@hotel.com", Phone = "01167890123", DepartmentId = 5 }
);
            modelBuilder.Entity<Room>().HasData(
    new Room { Id = 1, RoomNumber = "101", Type = "Single" },
    new Room { Id = 2, RoomNumber = "102", Type = "Double" },
    new Room { Id = 3, RoomNumber = "103", Type = "Suite" },
    new Room { Id = 4, RoomNumber = "104", Type = "Single" },
    new Room { Id = 5, RoomNumber = "105", Type = "Double" },
    new Room { Id = 6, RoomNumber = "201", Type = "Suite" },
    new Room { Id = 7, RoomNumber = "202", Type = "Single" },
    new Room { Id = 8, RoomNumber = "203", Type = "Double" },
    new Room { Id = 9, RoomNumber = "204", Type = "Suite" },
    new Room { Id = 10, RoomNumber = "205", Type = "Single" },
    new Room { Id = 11, RoomNumber = "301", Type = "Double" },
    new Room { Id = 12, RoomNumber = "302", Type = "Suite" },
    new Room { Id = 13, RoomNumber = "303", Type = "Single" },
    new Room { Id = 14, RoomNumber = "304", Type = "Double" },
    new Room { Id = 15, RoomNumber = "305", Type = "Suite" }
);
            modelBuilder.Entity<Guest>().HasData(
    new Guest { Id = 1, Name = "John Smith", Email = "john@gmail.com", RoomId = 1 },
    new Guest { Id = 2, Name = "Emma Wilson", Email = "emma@gmail.com", RoomId = 2 },
    new Guest { Id = 3, Name = "Michael Brown", Email = "michael@gmail.com", RoomId = 3 },
    new Guest { Id = 4, Name = "Sophia Davis", Email = "sophia@gmail.com", RoomId = 4 },
    new Guest { Id = 5, Name = "James Miller", Email = "james@gmail.com", RoomId = 5 },
    new Guest { Id = 6, Name = "Olivia Taylor", Email = "olivia@gmail.com", RoomId = 6 },
    new Guest { Id = 7, Name = "William Anderson", Email = "william@gmail.com", RoomId = 7 },
    new Guest { Id = 8, Name = "Isabella Thomas", Email = "isabella@gmail.com", RoomId = 8 },
    new Guest { Id = 9, Name = "Benjamin Jackson", Email = "benjamin@gmail.com", RoomId = 9 },
    new Guest { Id = 10, Name = "Charlotte White", Email = "charlotte@gmail.com", RoomId = 10 },
    new Guest { Id = 11, Name = "Lucas Harris", Email = "lucas@gmail.com", RoomId = 11 },
    new Guest { Id = 12, Name = "Amelia Martin", Email = "amelia@gmail.com", RoomId = 12 },
    new Guest { Id = 13, Name = "Henry Thompson", Email = "henry@gmail.com", RoomId = 13 },
    new Guest { Id = 14, Name = "Mia Garcia", Email = "mia@gmail.com", RoomId = 14 },
    new Guest { Id = 15, Name = "Daniel Martinez", Email = "daniel@gmail.com", RoomId = 15 }
);
            modelBuilder.Entity<Serve>().HasData(
    new Serve { Id = 1, GuestId = 1, StaffId = 1 },
    new Serve { Id = 2, GuestId = 1, StaffId = 4 },
    new Serve { Id = 3, GuestId = 2, StaffId = 2 },
    new Serve { Id = 4, GuestId = 2, StaffId = 7 },
    new Serve { Id = 5, GuestId = 3, StaffId = 3 },
    new Serve { Id = 6, GuestId = 3, StaffId = 8 },
    new Serve { Id = 7, GuestId = 4, StaffId = 4 },
    new Serve { Id = 8, GuestId = 4, StaffId = 9 },
    new Serve { Id = 9, GuestId = 5, StaffId = 5 },
    new Serve { Id = 10, GuestId = 5, StaffId = 10 },
    new Serve { Id = 11, GuestId = 6, StaffId = 6 },
    new Serve { Id = 12, GuestId = 6, StaffId = 11 },
    new Serve { Id = 13, GuestId = 7, StaffId = 7 },
    new Serve { Id = 14, GuestId = 7, StaffId = 12 },
    new Serve { Id = 15, GuestId = 8, StaffId = 8 },
    new Serve { Id = 16, GuestId = 8, StaffId = 13 },
    new Serve { Id = 17, GuestId = 9, StaffId = 9 },
    new Serve { Id = 18, GuestId = 9, StaffId = 14 },
    new Serve { Id = 19, GuestId = 10, StaffId = 10 },
    new Serve { Id = 20, GuestId = 10, StaffId = 15 },
    new Serve { Id = 21, GuestId = 11, StaffId = 1 },
    new Serve { Id = 22, GuestId = 11, StaffId = 11 },
    new Serve { Id = 23, GuestId = 12, StaffId = 2 },
    new Serve { Id = 24, GuestId = 12, StaffId = 12 },
    new Serve { Id = 25, GuestId = 13, StaffId = 3 },
    new Serve { Id = 26, GuestId = 13, StaffId = 13 },
    new Serve { Id = 27, GuestId = 14, StaffId = 4 },
    new Serve { Id = 28, GuestId = 14, StaffId = 14 },
    new Serve { Id = 29, GuestId = 15, StaffId = 5 },
    new Serve { Id = 30, GuestId = 15, StaffId = 15 }
);
        }
    }
}
