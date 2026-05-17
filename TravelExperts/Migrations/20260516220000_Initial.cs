using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelExperts.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agents",
                columns: table => new
                {
                    AgentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgtFirstName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AgtLastName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AgtBusPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AgtEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AgtPosition = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agents", x => x.AgentId);
                });

            migrationBuilder.CreateTable(
                name: "Packages",
                columns: table => new
                {
                    PackageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PkgName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PkgStartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PkgEndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PkgDesc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PkgBasePrice = table.Column<decimal>(type: "money", nullable: false),
                    PkgAgencyCommission = table.Column<decimal>(type: "money", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("aaaaaPackages_PK", x => x.PackageId);
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    RegionId = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    RegionName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("aaaaaRegions_PK", x => x.RegionId);
                });

            migrationBuilder.CreateTable(
                name: "TripTypes",
                columns: table => new
                {
                    TripTypeId = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    TTName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("aaaaaTripTypes_PK", x => x.TripTypeId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustFirstName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CustLastName = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CustAddress = table.Column<string>(type: "nvarchar(75)", maxLength: 75, nullable: false),
                    CustCity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustProv = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustPostal = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    CustCountry = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    CustHomePhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CustBusPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CustEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AgentId = table.Column<int>(type: "int", nullable: true),
                    username = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    password = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("aaaaaCustomers_PK", x => x.CustomerId);
                    table.ForeignKey(
                        name: "FK_Customers_Agents",
                        column: x => x.AgentId,
                        principalTable: "Agents",
                        principalColumn: "AgentId");
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    BookingNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TravelerCount = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    TripTypeId = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    PackageId = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("aaaaaBookings_PK", x => x.BookingId);
                    table.ForeignKey(
                        name: "Bookings_FK00",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                    table.ForeignKey(
                        name: "Bookings_FK01",
                        column: x => x.PackageId,
                        principalTable: "Packages",
                        principalColumn: "PackageId");
                    table.ForeignKey(
                        name: "Bookings_FK02",
                        column: x => x.TripTypeId,
                        principalTable: "TripTypes",
                        principalColumn: "TripTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookingDetails",
                columns: table => new
                {
                    BookingDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItineraryNo = table.Column<double>(type: "float", nullable: true),
                    TripStart = table.Column<DateTime>(type: "datetime", nullable: true),
                    TripEnd = table.Column<DateTime>(type: "datetime", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Destination = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BasePrice = table.Column<decimal>(type: "money", nullable: true),
                    AgencyCommission = table.Column<decimal>(type: "money", nullable: true),
                    BookingId = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))"),
                    RegionId = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    ProductSupplierId = table.Column<int>(type: "int", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("aaaaaBookingDetails_PK", x => x.BookingDetailId);
                    table.ForeignKey(
                        name: "FK_BookingDetails_Bookings",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingDetails_Regions",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "RegionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "BookingsBookingDetails",
                table: "BookingDetails",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "DestinationsBookingDetails",
                table: "BookingDetails",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingDetails_BookingDetailId",
                table: "BookingDetails",
                column: "BookingDetailId")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "ProductSupplierId",
                table: "BookingDetails",
                column: "ProductSupplierId");

            migrationBuilder.CreateIndex(
                name: "CustomersBookings",
                table: "Bookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookingId",
                table: "Bookings",
                column: "BookingId")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "PackagesBookings",
                table: "Bookings",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "TripTypesBookings",
                table: "Bookings",
                column: "TripTypeId");

            migrationBuilder.CreateIndex(
                name: "EmployeesCustomers",
                table: "Customers",
                column: "AgentId");

            migrationBuilder.CreateIndex(
                name: "idx_username_notnull",
                table: "Customers",
                column: "username",
                unique: true,
                filter: "([username] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_CustomerId",
                table: "Customers",
                column: "CustomerId")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_Packages_PackageId",
                table: "Packages",
                column: "PackageId")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_Regions_RegionId",
                table: "Regions",
                column: "RegionId")
                .Annotation("SqlServer:Clustered", false);

            migrationBuilder.CreateIndex(
                name: "IX_TripTypes_TripTypeId",
                table: "TripTypes",
                column: "TripTypeId")
                .Annotation("SqlServer:Clustered", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingDetails");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Regions");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Packages");

            migrationBuilder.DropTable(
                name: "TripTypes");

            migrationBuilder.DropTable(
                name: "Agents");
        }
    }
}
