using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExpensoTrack.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: true),
                    Action = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    EntityId = table.Column<int>(type: "INTEGER", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IpAddress = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    MaxLimit = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApprovalWorkflows",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ExpenseId = table.Column<int>(type: "INTEGER", nullable: false),
                    ApproverId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Comments = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ActionedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalWorkflows", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    BudgetLimit = table.Column<double>(type: "REAL", nullable: false),
                    ManagerId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Role = table.Column<int>(type: "INTEGER", nullable: false),
                    DepartmentId = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RefreshToken = table.Column<string>(type: "TEXT", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Amount = table.Column<double>(type: "REAL", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ReceiptUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expenses_ExpenseCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Expenses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "BudgetLimit", "ManagerId", "Name" },
                values: new object[,]
                {
                    { 1, 50000.0, null, "Engineering" },
                    { 2, 30000.0, null, "Marketing" },
                    { 3, 25000.0, null, "Finance" }
                });

            migrationBuilder.InsertData(
                table: "ExpenseCategories",
                columns: new[] { "Id", "MaxLimit", "Name" },
                values: new object[,]
                {
                    { 1, 5000.0, "Travel" },
                    { 2, 1000.0, "Office Supplies" },
                    { 3, 3000.0, "Software Licenses" },
                    { 4, 4000.0, "Training" },
                    { 5, 2000.0, "Meals & Entertainment" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "DepartmentId", "Email", "FirstName", "LastName", "PasswordHash", "RefreshToken", "RefreshTokenExpiryTime", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "admin@expensotrack.com", "System", "Admin", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 2 },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "john.manager@expensotrack.com", "John", "Smith", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 1 },
                    { 3, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), 1, "alice@expensotrack.com", "Alice", "Johnson", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 0 },
                    { 4, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "bob@expensotrack.com", "Bob", "Williams", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 0 },
                    { 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "sarah.manager@expensotrack.com", "Sarah", "Davis", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 1 },
                    { 6, new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), 2, "mike@expensotrack.com", "Mike", "Brown", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 0 },
                    { 7, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "emma@expensotrack.com", "Emma", "Wilson", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 0 },
                    { 8, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "david.manager@expensotrack.com", "David", "Taylor", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 1 },
                    { 9, new DateTime(2024, 3, 15, 0, 0, 0, 0, DateTimeKind.Utc), 3, "lisa@expensotrack.com", "Lisa", "Anderson", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 0 },
                    { 10, new DateTime(2024, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "chris@expensotrack.com", "Chris", "Thomas", "AQAAAAIAAYagAAAAEH0vMAbl9YxvMnSCq5G0p4xJnlPWDE5YVqOF5iv0/LzaKHRNYIe2TP7lGnS/Vnx8Xw==", null, null, 0 }
                });

            migrationBuilder.InsertData(
                table: "Expenses",
                columns: new[] { "Id", "Amount", "ApprovedAt", "CategoryId", "Description", "ReceiptUrl", "Status", "SubmittedAt", "Title", "UserId" },
                values: new object[,]
                {
                    { 1, 684.08000000000004, null, 1, "Expense item 1 for business purposes", null, 1, new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Domain Renewal #1", 7 },
                    { 2, 831.42999999999995, null, 4, "Expense item 2 for business purposes", null, 2, new DateTime(2024, 7, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Team Lunch #2", 4 },
                    { 3, 1221.0999999999999, null, 3, "Expense item 3 for business purposes", null, 4, new DateTime(2024, 7, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Conference Pass #3", 3 },
                    { 4, 455.50999999999999, null, 4, "Expense item 4 for business purposes", null, 3, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Client Dinner #4", 9 },
                    { 5, 4127.96, null, 4, "Expense item 5 for business purposes", null, 1, new DateTime(2024, 1, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Client Dinner #5", 7 },
                    { 6, 3744.79, null, 1, "Expense item 6 for business purposes", null, 4, new DateTime(2024, 9, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop Stand #6", 7 },
                    { 7, 168.53, null, 1, "Expense item 7 for business purposes", null, 3, new DateTime(2024, 2, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Client Dinner #7", 9 },
                    { 8, 1353.23, null, 4, "Expense item 8 for business purposes", null, 1, new DateTime(2024, 8, 14, 0, 0, 0, 0, DateTimeKind.Utc), "Printer Paper #8", 4 },
                    { 9, 1941.6500000000001, null, 4, "Expense item 9 for business purposes", null, 1, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Flight to NYC #9", 8 },
                    { 10, 358.97000000000003, null, 4, "Expense item 10 for business purposes", null, 2, new DateTime(2024, 1, 22, 0, 0, 0, 0, DateTimeKind.Utc), "AWS Credits #10", 3 },
                    { 11, 2360.73, null, 3, "Expense item 11 for business purposes", null, 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Uber Rides #11", 3 },
                    { 12, 2993.6399999999999, null, 1, "Expense item 12 for business purposes", null, 4, new DateTime(2024, 6, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Flight to NYC #12", 10 },
                    { 13, 250.0, null, 2, "Expense item 13 for business purposes", null, 2, new DateTime(2024, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Marketing Ads #13", 4 },
                    { 14, 1388.1800000000001, null, 5, "Expense item 14 for business purposes", null, 3, new DateTime(2024, 1, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Uber Rides #14", 7 },
                    { 15, 1547.75, null, 4, "Expense item 15 for business purposes", null, 1, new DateTime(2024, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Cab to Airport #15", 4 },
                    { 16, 718.47000000000003, null, 1, "Expense item 16 for business purposes", null, 3, new DateTime(2024, 7, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Printer Paper #16", 4 },
                    { 17, 3074.1900000000001, null, 4, "Expense item 17 for business purposes", null, 3, new DateTime(2024, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Printer Paper #17", 5 },
                    { 18, 1604.3299999999999, null, 5, "Expense item 18 for business purposes", null, 1, new DateTime(2024, 4, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Flight to NYC #18", 3 },
                    { 19, 2715.52, null, 3, "Expense item 19 for business purposes", null, 4, new DateTime(2024, 2, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Office Chairs #19", 3 },
                    { 20, 1507.28, null, 4, "Expense item 20 for business purposes", null, 1, new DateTime(2024, 1, 23, 0, 0, 0, 0, DateTimeKind.Utc), "AWS Credits #20", 9 },
                    { 21, 1121.3299999999999, null, 5, "Expense item 21 for business purposes", null, 2, new DateTime(2024, 7, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Parking Fee #21", 9 },
                    { 22, 915.38999999999999, null, 2, "Expense item 22 for business purposes", null, 1, new DateTime(2024, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Marketing Ads #22", 4 },
                    { 23, 3567.3699999999999, null, 1, "Expense item 23 for business purposes", null, 1, new DateTime(2024, 4, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Cab to Airport #23", 10 },
                    { 24, 3256.1599999999999, null, 1, "Expense item 24 for business purposes", null, 2, new DateTime(2024, 11, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop Stand #24", 7 },
                    { 25, 4387.0900000000001, null, 3, "Expense item 25 for business purposes", null, 4, new DateTime(2024, 10, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Conference Pass #25", 7 },
                    { 26, 62.789999999999999, null, 1, "Expense item 26 for business purposes", null, 3, new DateTime(2024, 5, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Hotel Stay #26", 10 },
                    { 27, 612.26999999999998, null, 5, "Expense item 27 for business purposes", null, 4, new DateTime(2024, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Uber Rides #27", 10 },
                    { 28, 2821.6900000000001, null, 5, "Expense item 28 for business purposes", null, 3, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop Stand #28", 9 },
                    { 29, 3669.3099999999999, null, 2, "Expense item 29 for business purposes", null, 3, new DateTime(2024, 3, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Team Lunch #29", 10 },
                    { 30, 3801.2800000000002, null, 4, "Expense item 30 for business purposes", null, 2, new DateTime(2024, 10, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Office Chairs #30", 3 },
                    { 31, 4340.1400000000003, null, 5, "Expense item 31 for business purposes", null, 4, new DateTime(2024, 12, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Printer Paper #31", 6 },
                    { 32, 1000.58, null, 4, "Expense item 32 for business purposes", null, 3, new DateTime(2024, 2, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop Stand #32", 7 },
                    { 33, 2395.4699999999998, null, 4, "Expense item 33 for business purposes", null, 3, new DateTime(2024, 10, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Conference Pass #33", 4 },
                    { 34, 4256.3500000000004, null, 1, "Expense item 34 for business purposes", null, 1, new DateTime(2024, 4, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Client Dinner #34", 3 },
                    { 35, 1267.97, null, 5, "Expense item 35 for business purposes", null, 2, new DateTime(2024, 6, 21, 0, 0, 0, 0, DateTimeKind.Utc), "AWS Credits #35", 6 },
                    { 36, 4547.0200000000004, null, 2, "Expense item 36 for business purposes", null, 2, new DateTime(2024, 3, 26, 0, 0, 0, 0, DateTimeKind.Utc), "Marketing Ads #36", 9 },
                    { 37, 2807.75, null, 2, "Expense item 37 for business purposes", null, 1, new DateTime(2024, 6, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop Stand #37", 10 },
                    { 38, 4187.0500000000002, null, 5, "Expense item 38 for business purposes", null, 1, new DateTime(2024, 4, 16, 0, 0, 0, 0, DateTimeKind.Utc), "AWS Credits #38", 10 },
                    { 39, 4058.5799999999999, null, 3, "Expense item 39 for business purposes", null, 3, new DateTime(2024, 12, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Flight to NYC #39", 8 },
                    { 40, 3434.9699999999998, null, 1, "Expense item 40 for business purposes", null, 3, new DateTime(2024, 1, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Cab to Airport #40", 5 },
                    { 41, 1692.3099999999999, null, 2, "Expense item 41 for business purposes", null, 3, new DateTime(2024, 8, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Team Lunch #41", 4 },
                    { 42, 3043.4000000000001, null, 1, "Expense item 42 for business purposes", null, 4, new DateTime(2024, 4, 27, 0, 0, 0, 0, DateTimeKind.Utc), "AWS Credits #42", 4 },
                    { 43, 52.93, null, 3, "Expense item 43 for business purposes", null, 1, new DateTime(2024, 3, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Conference Pass #43", 5 },
                    { 44, 4301.6099999999997, null, 1, "Expense item 44 for business purposes", null, 1, new DateTime(2024, 8, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Hotel Stay #44", 8 },
                    { 45, 1653.04, null, 4, "Expense item 45 for business purposes", null, 2, new DateTime(2024, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), "Training Course #45", 6 },
                    { 46, 2468.9000000000001, null, 4, "Expense item 46 for business purposes", null, 3, new DateTime(2024, 12, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Laptop Stand #46", 6 },
                    { 47, 1451.1400000000001, null, 3, "Expense item 47 for business purposes", null, 3, new DateTime(2024, 4, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Office Chairs #47", 9 },
                    { 48, 2081.8299999999999, null, 5, "Expense item 48 for business purposes", null, 4, new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Printer Paper #48", 7 },
                    { 49, 786.40999999999997, null, 3, "Expense item 49 for business purposes", null, 1, new DateTime(2024, 12, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Uber Rides #49", 6 },
                    { 50, 2229.0799999999999, null, 4, "Expense item 50 for business purposes", null, 1, new DateTime(2024, 3, 22, 0, 0, 0, 0, DateTimeKind.Utc), "AWS Credits #50", 6 },
                    { 51, 4132.3000000000002, null, 5, "Expense item 51 for business purposes", null, 1, new DateTime(2024, 12, 24, 0, 0, 0, 0, DateTimeKind.Utc), "Uber Rides #51", 7 },
                    { 52, 2929.1999999999998, null, 5, "Expense item 52 for business purposes", null, 2, new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Marketing Ads #52", 7 },
                    { 53, 2864.8099999999999, null, 5, "Expense item 53 for business purposes", null, 1, new DateTime(2024, 5, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Parking Fee #53", 7 },
                    { 54, 542.54999999999995, null, 1, "Expense item 54 for business purposes", null, 1, new DateTime(2024, 3, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Conference Pass #54", 8 },
                    { 55, 3766.02, null, 2, "Expense item 55 for business purposes", null, 1, new DateTime(2024, 10, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Training Course #55", 7 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalWorkflows_ApproverId",
                table: "ApprovalWorkflows",
                column: "ApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalWorkflows_ExpenseId",
                table: "ApprovalWorkflows",
                column: "ExpenseId");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_ManagerId",
                table: "Departments",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CategoryId",
                table: "Expenses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_UserId",
                table: "Expenses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId",
                table: "Users",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalWorkflows_Expenses_ExpenseId",
                table: "ApprovalWorkflows",
                column: "ExpenseId",
                principalTable: "Expenses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalWorkflows_Users_ApproverId",
                table: "ApprovalWorkflows",
                column: "ApproverId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Users_ManagerId",
                table: "Departments",
                column: "ManagerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Users_ManagerId",
                table: "Departments");

            migrationBuilder.DropTable(
                name: "ApprovalWorkflows");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DropTable(
                name: "ExpenseCategories");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
