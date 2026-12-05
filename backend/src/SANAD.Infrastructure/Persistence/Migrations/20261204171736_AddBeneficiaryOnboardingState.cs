using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SANAD.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBeneficiaryOnboardingState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOnboardingComplete",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.Sql(
                """
                UPDATE users
                SET users.IsOnboardingComplete = 0
                FROM AspNetUsers AS users
                WHERE EXISTS (
                    SELECT 1
                    FROM AspNetUserRoles AS userRoles
                    INNER JOIN AspNetRoles AS roles ON roles.Id = userRoles.RoleId
                    WHERE userRoles.UserId = users.Id
                      AND roles.NormalizedName = N'BENEFICIARY')
                  AND NOT EXISTS (
                    SELECT 1
                    FROM Families AS families
                    WHERE families.PrimaryBeneficiaryUserId = users.Id);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsOnboardingComplete",
                table: "AspNetUsers");
        }
    }
}
