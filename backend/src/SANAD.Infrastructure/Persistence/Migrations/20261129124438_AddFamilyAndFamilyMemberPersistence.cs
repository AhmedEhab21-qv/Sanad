using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SANAD.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFamilyAndFamilyMemberPersistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Families",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrimaryBeneficiaryUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    HeadFullNameEnc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    AddressEnc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PhoneEnc = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Governorate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Families", x => x.Id);
                    table.CheckConstraint("CK_Families_SoftDelete", "([IsDeleted] = 1 AND [DeletedAt] IS NOT NULL) OR ([IsDeleted] = 0 AND [DeletedAt] IS NULL)");
                    table.ForeignKey(
                        name: "FK_Families_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Families_AspNetUsers_PrimaryBeneficiaryUserId",
                        column: x => x.PrimaryBeneficiaryUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FamilyMembers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullNameEnc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NationalIdEnc = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NationalIdHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Relation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsProvider = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedById = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyMembers", x => x.Id);
                    table.CheckConstraint("CK_FamilyMembers_SoftDelete", "([IsDeleted] = 1 AND [DeletedAt] IS NOT NULL) OR ([IsDeleted] = 0 AND [DeletedAt] IS NULL)");
                    table.ForeignKey(
                        name: "FK_FamilyMembers_AspNetUsers_DeletedById",
                        column: x => x.DeletedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FamilyMembers_Families_FamilyId",
                        column: x => x.FamilyId,
                        principalTable: "Families",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Families_DeletedById",
                table: "Families",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_Families_PrimaryBeneficiaryUserId",
                table: "Families",
                column: "PrimaryBeneficiaryUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FamilyMembers_DeletedById",
                table: "FamilyMembers",
                column: "DeletedById");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyMembers_FamilyId",
                table: "FamilyMembers",
                column: "FamilyId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyMembers_NationalIdHash",
                table: "FamilyMembers",
                column: "NationalIdHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FamilyMembers");

            migrationBuilder.DropTable(
                name: "Families");
        }
    }
}
