# Developer 1 Implementation Notes

This file records implementation changes and open decisions for the Identity
and Case Management assignment. It is intended as a technical handoff for the
team; it does not replace the approved requirements or module contracts.

## Implemented

- Added the required `PrimaryBeneficiaryUserId` string property to the
  `Family` domain entity, linking the family to the existing Identity user.
- Added `Family? Family` navigation property to the `FamilyMember` domain entity.
- Added `IFamilyRepository` persistence abstraction in `SANAD.Application.Features.Families`.
- Configured EF Core entity mappings in `SANAD.Infrastructure.Persistence.Configurations`:
  - `FamilyConfiguration`: maps `Families` table, sets primary key, configures required unique index on `PrimaryBeneficiaryUserId` linked to `AspNetUsers` (`ApplicationUser`) with `DeleteBehavior.Restrict`, soft delete check constraint `CK_Families_SoftDelete`, `DeletedById` FK, and global query filter (`!f.IsDeleted`).
  - `FamilyMemberConfiguration`: maps `FamilyMembers` table, sets primary key, sets foreign key to `Families` (`DeleteBehavior.Restrict`), configures required unique index on `NationalIdHash`, soft delete check constraint `CK_FamilyMembers_SoftDelete`, `DeletedById` FK, and global query filter (`!m.IsDeleted`).
- Updated `AppDbContext` with `DbSet<Family>` and `DbSet<FamilyMember>` and configured `OnModelCreating` to apply configurations from the assembly.
- Implemented `FamilyRepository` in `SANAD.Infrastructure.Persistence.Repositories` implementing `IFamilyRepository`.
- Registered `IFamilyRepository` and `FamilyRepository` in API dependency injection (`Program.cs`).
- Generated EF Core migration `20261129124438_AddFamilyAndFamilyMemberPersistence`.
- Implemented Family Application DTOs and validation (`FamilyDto`, `FamilyMemberDto`, `CreateFamilyRequest`, `CreateFamilyMemberRequest`, `AddFamilyMemberRequest`).
- Implemented `IFamilyService` and `FamilyService` in `SANAD.Application.Features.Families`, enforcing:
  - Account-to-family 1-to-1 ownership (Rule DR-14a: a Beneficiary user can register at most one family).
  - Validation against future birth dates.
  - National ID uniqueness across active and soft-deleted members in the database.
  - Ownership access checks (Beneficiaries only access their own family).
- Implemented `FamiliesController` in `SANAD.API.Controllers`:
  - `GET /api/families/me`: Beneficiary gets own family profile.
  - `POST /api/families`: Beneficiary registers family and members.
  - `POST /api/families/me/members`: Beneficiary adds a member to their family.
  - `GET /api/families/{id}`: Allowed for owning Beneficiary, DocumentReviewer, or Manager.
- Registered `IFamilyService` in API dependency injection (`Program.cs`).
- Implemented Backend Application Encryption (project lead decision):
  - Added `IEncryptionService` in `SANAD.Application.Common` and `AesEncryptionService` (AES-256-CBC + HMAC-SHA256) in `SANAD.Infrastructure.Services`.
  - Updated Family DTOs (`CreateFamilyRequest`, `CreateFamilyMemberRequest`, `AddFamilyMemberRequest`, `FamilyDto`, `FamilyMemberDto`) to accept/return plaintext fields (with Egyptian National ID 14-digit format validation).
  - Updated `FamilyService` to transparently encrypt PII on write, hash National IDs for uniqueness checks, and decrypt PII on read.
  - Bound `EncryptionOptions` and registered `IEncryptionService` in `Program.cs`.

## Verification

- `dotnet build backend/SANAD.sln --no-restore` passed with 0 warnings and 0 errors.
- EF Core migration generation succeeded with no errors.
- Tests have been skipped as requested; they are deferred.

## Proposed, pending approval

- Add `Paused`, `Withdrawn`, and `Closed` to `CASE.Status`.

The current requirements and ERD specify `Draft`, `PendingReview`, `Verified`,
and `Rejected`, and say not to add lifecycle statuses without approval. This
proposal has not been implemented. The current backend does not yet contain a
`Case` entity. Update the requirements and shared module contract before
implementing a revised status set.

## Not yet implemented

- Case, survey, and case-status-history domain, application, and API workflows.
- Frontend React pages and workflows for family and case management.
- Cross-module case-status coordination.
