# Developer 1 — Identity & Case Management Handoff

This is the working implementation note for Module 1. It explains what has been
built and what still needs approval. It does **not** replace the approved
requirements, canonical ERD, or shared module contracts.

## Current status

| Area | Status |
| --- | --- |
| `FAMILY` / `FAMILYMEMBER` persistence | Implemented |
| PII encryption and National ID hashing | Implemented |
| Beneficiary family CRUD endpoints | Implemented |
| Manager deactivation / reactivation | Implemented |
| DocumentReviewer family identity access | Approved for verification; needs, scoring/ranking, financial, and unrelated case data excluded |
| ERD alignment for `DeactivationReason` | Approved and documented |
| Family deactivation audit history | Required; Module 5 integration not implemented |
| `CASE`, `CASESURVEY`, `CASESTATUSHISTORY`, and `CASEAPPROVAL` backend persistence | Implemented |
| Approved case lifecycle and role-scoped case APIs | Backend implementation present; external scoring and final-payout integration remain |
| Family-triggered case pause / resume | Implemented in the Module 1 backend |
| Frontend React pages for Module 1 | Not implemented |
| Family and case endpoint integration tests | Test files added; latest combined test result is not recorded here |

## Approved scope

Module 1 owns `FAMILY`, `FAMILYMEMBER`, `CASE`, `CASESURVEY`,
`CASESTATUSHISTORY`, and `CASEAPPROVAL`. Each Beneficiary Identity user owns exactly one family via
the required unique `FAMILY.PrimaryBeneficiaryUserId` FK. Field Officers do not
register families. Only Manager may deactivate or reactivate a family, and
deactivation requires a recorded reason (FR-CASE-12 / FR-ROLE-10). Manager is
also approved to read the full family identity profile under requirements
Section 4.2, excluding internal identifiers.

All permissions are governed by `docs/requirements/requirements.md` Sections
4–5 and `docs/integration/module-contracts.md`. Frontend visibility and role
names never grant data access.

---

## Implemented changes

### 1. Domain and persistence

| Change | Detail |
| --- | --- |
| `Family.PrimaryBeneficiaryUserId` | Required `string` FK to the existing Identity user; unique index; `DeleteBehavior.Restrict`. |
| `FamilyMember.Family` | Navigation property linking members to their owning family. |
| `AppDbContext` | Added `DbSet<Family>` and `DbSet<FamilyMember>`; applies configurations from the assembly. |
| `FamilyConfiguration` | Maps `Families`; PK; unique beneficiary FK; `CK_Families_SoftDelete`; `DeletedById` FK; global filter `!f.IsDeleted`. |
| `FamilyMemberConfiguration` | Maps `FamilyMembers`; PK; required family FK; unique `NationalIdHash`; `CK_FamilyMembers_SoftDelete`; `DeletedById` FK; global filter `!m.IsDeleted`. |
| `IFamilyRepository` / `FamilyRepository` | Persistence abstraction in Application and EF Core implementation in Infrastructure; includes an include-deleted lookup for reactivation. |
| Migration | `20261129124438_AddFamilyAndFamilyMemberPersistence`. |

### 2. Application services and validation

- Added DTOs and requests: `FamilyDto`, `FamilyMemberDto`, `FamilySummaryDto`,
  `CreateFamilyRequest`, `CreateFamilyMemberRequest`, `AddFamilyMemberRequest`,
  and `DeactivateFamilyRequest`.
- Added `IFamilyService` / `FamilyService`.
- Enforced the one-to-one Beneficiary-to-family ownership rule (DR-14a).
- Rejected future birth dates and duplicate National ID hashes across active and
  soft-deleted members.
- Enforced ownership checks: a Beneficiary may read only their own family.
- Validated Egyptian National IDs as 14 digits.
- Encrypts PII on write, hashes National IDs for uniqueness, and decrypts PII on
  read.
- Response DTOs exclude internal identifiers: `FamilyDto` and
  `FamilySummaryDto` do not return `PrimaryBeneficiaryUserId`, and
  `FamilyMemberDto` does not return `NationalIdHash`.

### 3. Encryption and privacy

Following the project lead decision, encryption lives in the backend:

| Item | Implementation |
| --- | --- |
| Abstraction | `IEncryptionService` in `SANAD.Application.Common`. |
| Implementation | `AesEncryptionService` (AES-256-CBC + HMAC-SHA256) in `SANAD.Infrastructure.Services`. |
| Configuration | `EncryptionOptions` bound and registered in `Program.cs`. |
| DTO behavior | DTOs accept and return plaintext; persistence stores encrypted values. |
| National ID | Stored encrypted, with a separate hash for duplicate detection. |

### 4. API surface

| Method | Endpoint | Authorization | Purpose |
| --- | --- | --- | --- |
| `GET` | `/api/families/me` | Beneficiary | Read own family profile. |
| `POST` | `/api/families` | Beneficiary | Register a family and members. |
| `POST` | `/api/families/me/members` | Beneficiary | Add a member to own family. |
| `GET` | `/api/families/{id}` | Owning Beneficiary, DocumentReviewer, Manager | Read a family profile; Manager and DocumentReviewer receive the approved identity profile, with no needs, scoring/ranking, financial, or unrelated case data. |
| `GET` | `/api/families` | Manager, DocumentReviewer | Paginated active-family summaries without identity fields or internal identifiers. |
| `PATCH` | `/api/families/{id}/deactivate` | Manager | Deactivate a family with a mandatory reason. |
| `PATCH` | `/api/families/{id}/reactivate` | Manager | Reactivate a deactivated family. |

All responses use `ApiResponse<T>`. Missing user identifiers return 401,
forbidden ownership returns 403, and not-found results return 404.
`POST /api/families` returns 201 with `Location: /api/families/{id}`.

### Approved Manager identity-data scope

The project lead approved Manager read access to the full family identity
profile. Manager may receive:

| Entity | Approved fields |
| --- | --- |
| `FAMILY` | `Id`, `HeadFullName`, `Address`, `Phone`, `Governorate`, `CreatedAt` |
| `FAMILYMEMBER` | `Id`, `FamilyId`, `FullName`, `NationalId`, `BirthDate`, `Gender`, `Relation`, `IsProvider` |

The active-family list returns only `Id`, `Governorate`, `CreatedAt`,
`MemberCount`, and active state.

Manager must not receive `FAMILY.PrimaryBeneficiaryUserId` or
`FAMILYMEMBER.NationalIdHash`. This approval does not grant document, raw
document-file, financial, or other-module access.

Manager identity reads and deactivation/reactivation actions must be
audit-logged under FR-ROLE-15. Module 5 owns `AUDITLOG`; the integration is not
implemented, so these audit events are still pending.

### Approved Document Reviewer identity-verification scope

The project lead approved Document Reviewer read access to the family identity
profile needed for National ID and document verification. The approved identity
fields are the same as the Manager fields above, excluding
`PrimaryBeneficiaryUserId` and `NationalIdHash`. The role must not receive needs
assessment, scoring/ranking/priority, eligibility recommendations, financial,
allocation, payout, or unrelated case data. Document metadata and raw document
files are Module 2-owned and must be limited to the specific verification task.
Document Reviewer identity reads must also be audit-logged; that Module 5
integration is pending.

---

## Family deactivation / reactivation

### Approved ERD amendment

The canonical ERD originally omitted the reason required by FR-CASE-12 and
FR-ROLE-10. The project lead approved adding `FAMILY.DeactivationReason` to the
ERD and module contract. It is a nullable `string` (max 500 characters) because
active families have no reason; the deactivation API requires it when a Manager
deactivates a family. This is **not** a new case status and grants no additional
data access.

### Files changed for the amendment

- `backend/src/SANAD.Domain/Entities/Family.cs` — added `DeactivationReason`.
- `backend/src/SANAD.Infrastructure/Persistence/Configurations/FamilyConfiguration.cs` —
  optional `nvarchar(500)` column.
- `backend/src/SANAD.Infrastructure/Persistence/Migrations/20261130191135_AddFamilyDeactivationReason.cs` —
  adds the column; the down migration drops it.
- `backend/src/SANAD.Application/Features/Families/DeactivateFamilyRequest.cs` —
  required non-empty `Reason`, maximum 500 characters; whitespace-only values
  are rejected by the service.
- `backend/src/SANAD.Application/Features/Families/FamilyService.cs` — stores
  the trimmed reason on deactivation and clears it on reactivation.
- `backend/src/SANAD.API/Controllers/FamiliesController.cs` — Manager-only
  deactivate/reactivate endpoints.
- `docs/architecture/sanad_erd.mermaid` — added the field and constraint note.
- `docs/integration/module-contracts.md` — added the field to the `FAMILY`
  inventory and recorded the amendment.
- `docs/requirements/requirements.md` — recorded the reconciliation in Section
  14.7.

### Current runtime behavior

1. `DeactivateFamilyAsync` requires a Manager user ID.
2. It loads the family through the normal query filter, so an already
   deactivated family is not found.
3. It sets `IsDeleted = true`, `DeletedAt = DateTime.UtcNow`,
   `DeletedById = managerUserId`, and `DeactivationReason = request.Reason.Trim()`.
4. `ReactivateFamilyAsync` bypasses the global filter to find the soft-deleted
   family, rejects already-active families, then clears `IsDeleted`, `DeletedAt`,
   `DeletedById`, and `DeactivationReason`.
5. `FamilyDto` does not expose the reason.

The project lead approved clearing the reason on reactivation and retaining the
history separately. Every deactivation and reactivation must append an immutable
`AUDITLOG` event containing the family ID, actor, event time, action, and
deactivation reason (FR-CASE-12 / DR-24). `AUDITLOG` belongs to Module 5 and is
not implemented yet, so Module 1 currently stores the reason but does not emit
the audit event. This cross-module integration remains pending.

No automated tests existed for deactivation or reactivation before this change;
twelve family endpoint integration tests now cover the identity projection,
internal-field exclusion, DocumentReviewer verification scope, authorization,
reason validation, and the deactivate/reactivate state transition.

---

## Case management backend implementation

Module 1 now implements the backend case slice. The approved workflow is in
requirements Section 5.2; this implementation does not complete the Module 1
frontend or the other modules' workflows.

### Persistence and approval history

- Added `Case`, `CaseSurvey`, `CaseStatusHistory`, and `CaseApproval` domain
  entities, EF Core configurations, repository methods, and `AppDbContext`
  registrations.
- `CASEAPPROVAL` stores the actor, approval step, decision, optional comment,
  and decision time. It is separate from `CASESTATUSHISTORY`, which stores
  status transitions.
- Migration: `20261201061755_AddCaseManagement`.
- The current `CASE.CreatedByUserId` references the existing Identity user;
  no duplicate user entity is introduced.

### Implemented case behavior

- A Beneficiary creates a `Draft` case with a complete survey, then submits it
  to `PendingReview`. A family may have only one active case at a time.
- Approval steps are ordered: Field Officer `FieldAssessment`, Document
  Reviewer `DocumentVerification`, then Manager `Eligibility`. The
  `DocumentVerification` approval moves a case to `Verified`. Rejection at an
  approval step requires a reason and moves the same case to `Rejected`.
- The Beneficiary may return a rejected case to `Draft` for correction and
  resubmission; a submitted case may be withdrawn before payout.
- Beneficiaries may edit the survey in `Draft`. Field Officers may edit it in
  `PendingReview` before their `FieldAssessment` approval. Field Officer
  projections contain non-identifying assessment information; Document
  Reviewer projections do not include survey data and are limited to
  `PendingReview`/`Verified` cases.
- Manager family deactivation pauses the family's active case and records the
  status transition. Reactivation resumes the most recent prior active status
  from history and accumulates paused days.

### Case API surface

| Method | Endpoint | Access / purpose |
| --- | --- | --- |
| `POST` | `/api/cases` | Beneficiary creates a Draft case with a complete survey. |
| `GET` | `/api/cases/me` | Beneficiary lists their family's cases. |
| `GET` | `/api/cases` | Manager, Document Reviewer, and Field Officer receive role-scoped queues. |
| `GET` | `/api/cases/{id}` | Returns the case projection approved for the caller's role. |
| `POST` | `/api/cases/{id}/submit` | Beneficiary submits a Draft case. |
| `PUT` | `/api/cases/{id}/survey` | Beneficiary/Field Officer edits are restricted by case status and approval state. |
| `POST` | `/api/cases/{id}/approvals` | Records an ordered FieldAssessment, DocumentVerification, or Eligibility decision. |
| `POST` | `/api/cases/{id}/return-to-draft` | Beneficiary returns a rejected case for correction. |
| `POST` | `/api/cases/{id}/withdraw` | Beneficiary withdraws a case before payout. |

### Cross-module boundary

Module 1 owns case state, status history, and case approvals. Module 2 owns
documents and supplies its decision through the `DocumentVerification`
approval step. Module 2 scoring and Module 4 allocation/payout remain separate
workflows. A case is intended to close after final payout, but the Module 4
final-payout integration is not implemented. Module 5's required audit events
for family identity reads and family deactivation/reactivation also remain
pending.

---

## Verification

- The previous recorded family-slice run passed `dotnet build
  backend/SANAD.sln --no-restore` with 0 warnings/errors and
  `dotnet test backend/SANAD.sln` with 12 unit and 44 integration tests. Those
  results predate the case-management additions and do not verify the current
  combined worktree.
- `FamiliesEndpointTests.cs` and `CasesEndpointTests.cs` are present. The
  latest build/test results for the combined family and case changes, and
  applying the new migration to local SQL Server, are not recorded here.
- Migration generation for `AddFamilyDeactivationReason` was previously
  recorded as successful. The case migration is
  `20261201061755_AddCaseManagement`.

## Remaining work and module boundaries

The remaining work is **not all shared with other modules**. Developer 1 owns
the Module 1 implementation; other developers own their own entities and
coordinate only the specific references and events they consume.

| Remaining work | Owner | Cross-module coordination |
| --- | --- | --- |
| Build Arabic RTL family and case pages, forms, navigation, API integration, and user feedback | Developer 1 | Coordinate only changes to shared navigation, layouts, or global frontend components. |
| Integrate the Document Reviewer decision with actual document workflows and Module 2-owned records | Developers 1 and 2 | Module 2 owns `DOCUMENT`; the `DocumentVerification` decision is recorded through Module 1's `CASEAPPROVAL` contract. |
| Connect scoring results and Manager eligibility to Module 2 workflows | Developers 1 and 2 | Module 1 owns the approval record; Module 2 owns scoring and assessment. |
| Close a case after the final payout is confirmed | Developers 1 and 4 | Module 4 owns payout execution and must coordinate the final-payout signal with Module 1. |
| Emit required audit events for identity reads and family deactivation/reactivation | Developers 1 and 5 | Module 5 owns `AUDITLOG`; coordinate event fields and append-only behavior. |
| Run current backend tests, verify migration against local SQL Server, and integrate with latest `develop` | Developer 1 | Coordinate shared migration/snapshot conflicts with the project lead. |
| Implement consumer workflows that reference cases or consume case events | Each consuming module | Module 2 uses cases for documents, scoring, and needs; Module 4 for allocations and payouts; Module 5 for notifications/audit. Developer 1 retains ownership of `CASE`. |

The approved case workflow does not leave its core transition graph pending.
Still unresolved are document-level proof states and retention/replacement,
detailed scoring formulas, how the scoring recommendation and Manager's final
eligibility decision are both persisted, allocation/payout API and event
contracts, and reopening beyond the approved rejected-case correction path.

The last row describes consumer integration, not a transfer of Module 1
ownership. No other module should duplicate or independently reshape Module 1
entities.
