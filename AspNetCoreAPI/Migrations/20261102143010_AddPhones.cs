using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AspNetCoreAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPhones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Phones",
                columns: table => new
                {
                    PhoneId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Prefix = table.Column<string>(type: "TEXT", nullable: false),
                    Number = table.Column<string>(type: "TEXT", nullable: false),
                    PersonId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phones", x => x.PhoneId);
                    table.ForeignKey(
                        name: "FK_Phones_Persons_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Persons",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "PersonId", "Age", "Name", "SerialNumber", "Surname" },
                values: new object[,]
                {
                    { 1005, 35, "Chiara", "5", "Bianchi" },
                    { 1006, 52, "Luca", "6", "Verdi" },
                    { 1007, 29, "Sara", "7", "Neri" },
                    { 1008, 38, "Marco", "8", "Ferrari" },
                    { 1009, 24, "Giulia", "9", "Romano" },
                    { 1010, 61, "Paolo", "10", "Colombo" },
                    { 1011, 33, "Francesca", "11", "Ricci" },
                    { 1012, 45, "Davide", "12", "Marino" },
                    { 1013, 31, "Laura", "13", "Greco" },
                    { 1014, 57, "Stefano", "14", "Bruno" },
                    { 1015, 26, "Anna", "15", "Gallo" }
                });

            migrationBuilder.InsertData(
                table: "Phones",
                columns: new[] { "PhoneId", "Number", "PersonId", "Prefix" },
                values: new object[,]
                {
                    { 1, "3300000000", 1001, "+39" },
                    { 2, "3307654321", 1001, "+44" },
                    { 3, "3301111111", 1002, "+44" },
                    { 4, "3308765432", 1002, "+1" },
                    { 5, "3302222222", 1003, "+1" },
                    { 6, "3309876543", 1003, "+33" },
                    { 7, "3303333333", 1004, "+33" },
                    { 8, "3310987654", 1004, "+49" },
                    { 9, "3304444444", 1005, "+49" },
                    { 10, "3312098765", 1005, "+39" },
                    { 11, "3305555555", 1006, "+39" },
                    { 12, "3313209876", 1006, "+44" },
                    { 13, "3306666666", 1007, "+44" },
                    { 14, "3314320987", 1007, "+1" },
                    { 15, "3307777777", 1008, "+1" },
                    { 16, "3315432098", 1008, "+33" },
                    { 17, "3308888888", 1009, "+33" },
                    { 18, "3316543209", 1009, "+49" },
                    { 19, "3309999999", 1010, "+49" },
                    { 20, "3317654320", 1010, "+39" },
                    { 21, "3311111110", 1011, "+39" },
                    { 22, "3318765431", 1011, "+44" },
                    { 23, "3312222221", 1012, "+44" },
                    { 24, "3319876542", 1012, "+1" },
                    { 25, "3313333332", 1013, "+1" },
                    { 26, "3320987653", 1013, "+33" },
                    { 27, "3314444443", 1014, "+33" },
                    { 28, "3322098764", 1014, "+49" },
                    { 29, "3315555554", 1015, "+49" },
                    { 30, "3323209875", 1015, "+39" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Phones_PersonId",
                table: "Phones",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Phones");

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1014);

            migrationBuilder.DeleteData(
                table: "Persons",
                keyColumn: "PersonId",
                keyValue: 1015);
        }
    }
}
