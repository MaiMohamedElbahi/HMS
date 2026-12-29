using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HMS.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Staffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Staffs_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Guests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Guests_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Serves",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuestId = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Serves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Serves_Guests_GuestId",
                        column: x => x.GuestId,
                        principalTable: "Guests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Serves_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Handles guest check-in, check-out and reservations.", "Reception" },
                    { 2, "Responsible for room cleaning and maintenance.", "Housekeeping" },
                    { 3, "Manages restaurant and food services.", "Food and Beverage" },
                    { 4, "Ensures the safety of guests and hotel property.", "Security" },
                    { 5, "Handles hotel equipment and facility repairs.", "Maintenance" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "RoomNumber", "Type" },
                values: new object[,]
                {
                    { 1, "101", "Single" },
                    { 2, "102", "Double" },
                    { 3, "103", "Suite" },
                    { 4, "104", "Single" },
                    { 5, "105", "Double" },
                    { 6, "201", "Suite" },
                    { 7, "202", "Single" },
                    { 8, "203", "Double" },
                    { 9, "204", "Suite" },
                    { 10, "205", "Single" },
                    { 11, "301", "Double" },
                    { 12, "302", "Suite" },
                    { 13, "303", "Single" },
                    { 14, "304", "Double" },
                    { 15, "305", "Suite" }
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "RoomId" },
                values: new object[,]
                {
                    { 1, "john@gmail.com", "John Smith", 1 },
                    { 2, "emma@gmail.com", "Emma Wilson", 2 },
                    { 3, "michael@gmail.com", "Michael Brown", 3 },
                    { 4, "sophia@gmail.com", "Sophia Davis", 4 },
                    { 5, "james@gmail.com", "James Miller", 5 },
                    { 6, "olivia@gmail.com", "Olivia Taylor", 6 },
                    { 7, "william@gmail.com", "William Anderson", 7 },
                    { 8, "isabella@gmail.com", "Isabella Thomas", 8 },
                    { 9, "benjamin@gmail.com", "Benjamin Jackson", 9 },
                    { 10, "charlotte@gmail.com", "Charlotte White", 10 },
                    { 11, "lucas@gmail.com", "Lucas Harris", 11 },
                    { 12, "amelia@gmail.com", "Amelia Martin", 12 },
                    { 13, "henry@gmail.com", "Henry Thompson", 13 },
                    { 14, "mia@gmail.com", "Mia Garcia", 14 },
                    { 15, "daniel@gmail.com", "Daniel Martinez", 15 }
                });

            migrationBuilder.InsertData(
                table: "Staffs",
                columns: new[] { "Id", "DepartmentId", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, 1, "ahmed@hotel.com", "Ahmed Hassan", "01012345678" },
                    { 2, 1, "mariam@hotel.com", "Mariam Ali", "01023456789" },
                    { 3, 1, "omar@hotel.com", "Omar Mohamed", "01034567890" },
                    { 4, 2, "sara@hotel.com", "Sara Mahmoud", "01045678901" },
                    { 5, 2, "youssef@hotel.com", "Youssef Adel", "01056789012" },
                    { 6, 2, "nour@hotel.com", "Nour Samir", "01067890123" },
                    { 7, 3, "karim@hotel.com", "Karim Mostafa", "01078901234" },
                    { 8, 3, "hana@hotel.com", "Hana Ibrahim", "01089012345" },
                    { 9, 3, "adam@hotel.com", "Adam Tarek", "01090123456" },
                    { 10, 4, "ali@hotel.com", "Ali Mahmoud", "01112345678" },
                    { 11, 4, "salma@hotel.com", "Salma Ahmed", "01123456789" },
                    { 12, 4, "mostafa@hotel.com", "Mostafa Khaled", "01134567890" },
                    { 13, 5, "yara@hotel.com", "Yara Hassan", "01145678901" },
                    { 14, 5, "ziad@hotel.com", "Ziad Amr", "01156789012" },
                    { 15, 5, "laila@hotel.com", "Laila Hossam", "01167890123" }
                });

            migrationBuilder.InsertData(
                table: "Serves",
                columns: new[] { "Id", "GuestId", "StaffId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 4 },
                    { 3, 2, 2 },
                    { 4, 2, 7 },
                    { 5, 3, 3 },
                    { 6, 3, 8 },
                    { 7, 4, 4 },
                    { 8, 4, 9 },
                    { 9, 5, 5 },
                    { 10, 5, 10 },
                    { 11, 6, 6 },
                    { 12, 6, 11 },
                    { 13, 7, 7 },
                    { 14, 7, 12 },
                    { 15, 8, 8 },
                    { 16, 8, 13 },
                    { 17, 9, 9 },
                    { 18, 9, 14 },
                    { 19, 10, 10 },
                    { 20, 10, 15 },
                    { 21, 11, 1 },
                    { 22, 11, 11 },
                    { 23, 12, 2 },
                    { 24, 12, 12 },
                    { 25, 13, 3 },
                    { 26, 13, 13 },
                    { 27, 14, 4 },
                    { 28, 14, 14 },
                    { 29, 15, 5 },
                    { 30, 15, 15 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Guests_RoomId",
                table: "Guests",
                column: "RoomId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomNumber",
                table: "Rooms",
                column: "RoomNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Serves_GuestId",
                table: "Serves",
                column: "GuestId");

            migrationBuilder.CreateIndex(
                name: "IX_Serves_StaffId",
                table: "Serves",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_DepartmentId",
                table: "Staffs",
                column: "DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Serves");

            migrationBuilder.DropTable(
                name: "Guests");

            migrationBuilder.DropTable(
                name: "Staffs");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
