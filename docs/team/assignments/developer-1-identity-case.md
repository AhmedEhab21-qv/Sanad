# Developer 1 — Identity & Case Management

## 1. Purpose and responsibilities

Own family registration and case management: families, family members, case
creation, case surveys, case lifecycle coordination, immutable status history,
and append-only case approval decisions. The core case workflow is approved in
requirements Sections 5.2–5.3. Document-level proof lifecycle, detailed
scoring, and allocation/payout integration decisions remain pending.

Role boundary: Beneficiaries register only their own family and track only
their own cases. Each Beneficiary Identity user owns exactly one family through
the required unique `FAMILY.PrimaryBeneficiaryUserId` string FK to the existing
Identity user; each family has exactly one primary Beneficiary. Field Officers
do not perform family registration and must receive only non-identifying
assessment information. Only Manager may deactivate/reactivate a family
account, with a mandatory deactivation reason. The reason reflects the current
deactivation state and is cleared on reactivation; deactivation and reactivation
events must be retained in the immutable audit record. Manager is approved to
read the full family identity profile under requirements Section 4.2, excluding
the internal `PrimaryBeneficiaryUserId` and `NationalIdHash` fields; that access
must be audit-logged. Document Reviewers are approved to read the same identity
fields under requirements Section 4.3 for National ID and document verification
only; they must not receive needs, scoring/ranking, financial, allocation,
payout, or unrelated case data. Implement no role or data permission beyond
Sections 4–5 of the requirements.

## 2. Entity ownership and ERD relationships

Own exactly:

- `FAMILY`
- `FAMILYMEMBER`
- `CASE`
- `CASESURVEY`
- `CASESTATUSHISTORY`
- `CASEAPPROVAL`

Key relationships include family-to-members, family-to-cases, case-to-survey
(one-to-one), case-to-status-history, and Identity-user references for case
creation and status review. `FAMILY.PrimaryBeneficiaryUserId` references the
existing Identity user ID, not a duplicate user entity. `FAMILYMEMBER` remains
owned by its family. `CASE` is consumed by Modules 2, 4, and 5.
`CASESTATUSHISTORY` records every status transition; `CASEAPPROVAL` separately
records the ordered `FieldAssessment`, `DocumentVerification`, and `Eligibility`
decisions and is append-only. Follow the approved ERD for fields, keys,
cardinalities, and selective soft deletion. The approved `CASE.Status` values
are `Draft`, `PendingReview`, `Verified`, `Rejected`, `Paused`, `Withdrawn`, and
`Closed`. Beneficiary submission moves a complete Draft case to PendingReview;
the ordered review steps, rejection/correction path, family pause/resume, and
case-level role projections are defined in requirements Section 5.2.

## 3. Complete user-facing workflows

The approved requirements establish the case lifecycle and core transition
authorization. Deliver the backend APIs and persistence with the corresponding
Arabic RTL frontend pages, forms, navigation, API calls, and user feedback. Do
not deliver isolated APIs or frontend mockups. Document-level proof states and
retention, detailed scoring behavior, and cross-module allocation/payout
integration remain unresolved; do not invent those rules.

## 4. Backend deliverables and API surface

Implement the approved Domain entities/rules, Application use cases, services,
DTOs and validation, Infrastructure configurations and persistence, API
endpoints and authorization, and focused backend tests. The implemented case
API contract includes:

- `POST /api/cases`, `GET /api/cases/me`, `GET /api/cases`, and
  `GET /api/cases/{id}`
- `POST /api/cases/{id}/submit` and `PUT /api/cases/{id}/survey`
- `POST /api/cases/{id}/approvals`, `POST /api/cases/{id}/return-to-draft`,
  and `POST /api/cases/{id}/withdraw`

Preserve the existing controller, DTO, validation, `ApiResponse<T>`,
authorization, and error-handling conventions. Do not invent endpoints for
unresolved document-level or financial workflows.

## 5. Frontend deliverables

Implement the required case-management pages and routes, module-specific
components and forms, Axios API integration, role-aware UI access, and loading,
empty, error, success, and validation states. Use Arabic text and RTL layout
across the workflow, and preserve Unicode names and comments. Use the existing React structure,
layouts, navigation, auth context, shared components, and TypeScript types.
Frontend checks are UX only; backend authorization is authoritative.

## 6. Shared frontend integration and dependencies

Use existing Identity user IDs as string values; do not create authentication
entities. Module 1 owns the `CASE` lifecycle and `CASEAPPROVAL`. Module 2 owns
`DOCUMENT` and records its DocumentVerification decision through the agreed
Module 1 case-approval contract; Module 2 also consumes case identifiers for
scoring and needs. Module 4 references cases for allocations and payouts.
Module 5 may consume case events and owns generic audit records.

Consume other modules through agreed APIs and identifiers; do not duplicate
their backend logic, entities, or authentication. Coordinate any changes to
shared layouts, navigation, authentication integration, components, or global
types with the project lead. Final cross-module integration must use actual
agreed APIs rather than temporary mocks.

## 7. Required backend and frontend tests

Add focused backend unit and integration tests for approved family/case rules,
validation, authorization, case-survey cardinality, status-history immutability,
soft-deletion visibility, and cross-module case references. Add frontend
component/integration tests for the approved pages, forms, routes, API states,
and role-aware UX. Test with local SQL Server migrations and the integrated
`develop` branch as required by the shared workflow.

## 8. Mandatory backend implementation order

Follow **Analyze → Domain → Application → Infrastructure → API → Testing →
Review**. Only create layers and classes required by the approved feature.
Follow [backend instructions](../../../backend/AGENTS.md) and the
[backend feature skill](../../../.agents/skills/backend-feature/SKILL.md).

## 9. Git and EF Core migration workflow

Work on `feature/*`, create required migrations on that branch, apply them in
order to your local SQL Server, merge the latest `develop` before opening the
PR, and reconcile code/migration/snapshot conflicts with the project lead. Open
the PR against `develop`; never push directly to `develop` or `main`.

## 10. Definition of Done

- Approved requirements and module contract are satisfied.
- Owned entities/configurations follow the ERD and Identity key rules.
- Required backend and frontend workflows are integrated end to end.
- Frontend uses shared conventions and actual agreed APIs.
- Cross-module `CASE` and `CASEAPPROVAL` contracts are documented and coordinated.
- Validation, authorization, privacy, and historical behavior are covered.
- Local migrations apply sequentially and the local database is verified.
- Relevant unit/integration tests pass before and after merging `develop`.
- PR targets `develop` and contains no unrelated changes.

## 11. Unresolved decisions

Document-level proof statuses, replacement and retention rules, detailed
scoring decisions, how to preserve both the scoring recommendation and the
Manager's final eligibility decision, allocation/payout API and event contracts,
and reopening a case beyond the approved rejected-case correction path still
require decisions.
The case-level status graph, ordered approvals, rejection/correction path,
survey timing, and role-scoped case read rules are approved in requirements
Sections 5.2–5.3. Do not treat unresolved module integration details as shared
ownership of Module 1 entities.
