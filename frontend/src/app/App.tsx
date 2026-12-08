import { Navigate, Route, Routes } from 'react-router-dom'
import { AccessDeniedPage } from '../features/access/AccessDeniedPage'
import { CaseDetailsPage } from '../features/cases/CaseDetailsPage'
import { CreateCasePage } from '../features/cases/CreateCasePage'
import { FieldOfficerCasePage } from '../features/cases/FieldOfficerCasePage'
import { MyCasesPage } from '../features/cases/MyCasesPage'
import { DocumentReviewerQueuePage, FieldOfficerQueuePage } from '../features/cases/StaffCaseQueuesPage'
import { CompletedOnboardingRoute } from '../features/auth/CompletedOnboardingRoute'
import { LoginPage } from '../features/auth/LoginPage'
import { ProtectedRoute } from '../features/auth/ProtectedRoute'
import { RegistrationPage } from '../features/auth/RegistrationPage'
import { RoleRoute } from '../features/auth/RoleRoute'
import { FamilyOnboardingPage } from '../features/families/FamilyOnboardingPage'
import { MyFamilyPage } from '../features/families/MyFamilyPage'
import { StaffFamilyDetailsPage } from '../features/families/StaffFamilyDetailsPage'
import { StaffFamilyListPage } from '../features/families/StaffFamilyListPage'
import { DashboardPage } from '../features/dashboard/DashboardPage'
import { ManagerPage } from '../features/manager/ManagerPage'
import { PayoutsPage } from '../features/payouts/PayoutsPage'
import { AppRoles } from '../types/roles'
import { HomeRedirect } from './HomeRedirect'
import { AppLayout } from '../layouts/AppLayout'
import { ScoringRulesPage } from '../features/scoring/ScoringRulesPage'
import { ReviewerCasePage } from '../features/documents/ReviewerCasePage'
import { FieldOfficerNeedsPage } from '../features/needs/FieldOfficerNeedsPage'

export default function App() {
  return (
    <Routes>
      <Route path="login" element={<LoginPage />} />
      <Route path="register" element={<RegistrationPage />} />

      <Route element={<ProtectedRoute />}>
        <Route element={<AppLayout />}>
          <Route path="access-denied" element={<AccessDeniedPage />} />
          <Route
            path="onboarding/family"
            element={<RoleRoute roles={[AppRoles.Beneficiary]}><FamilyOnboardingPage /></RoleRoute>}
          />

          <Route element={<CompletedOnboardingRoute />}>
            <Route index element={<HomeRedirect />} />
            <Route
              path="dashboard"
              element={<RoleRoute roles={[AppRoles.Donor]}><DashboardPage /></RoleRoute>}
            />
            <Route
              path="beneficiary/family"
              element={<RoleRoute roles={[AppRoles.Beneficiary]}><MyFamilyPage /></RoleRoute>}
            />
            <Route
              path="beneficiary/cases"
              element={<RoleRoute roles={[AppRoles.Beneficiary]}><MyCasesPage /></RoleRoute>}
            />
            <Route
              path="beneficiary/cases/new"
              element={<RoleRoute roles={[AppRoles.Beneficiary]}><CreateCasePage /></RoleRoute>}
            />
            <Route
              path="beneficiary/cases/:caseId"
              element={<RoleRoute roles={[AppRoles.Beneficiary]}><CaseDetailsPage /></RoleRoute>}
            />
            <Route path="manager" element={<RoleRoute roles={[AppRoles.Manager]}><ManagerPage /></RoleRoute>} />
            <Route
              path="payouts"
              element={<RoleRoute roles={[AppRoles.Manager, AppRoles.PayoutAuditor, AppRoles.Treasurer]}><PayoutsPage /></RoleRoute>}
            />
            <Route
              path="manager/families/:familyId"
              element={<RoleRoute roles={[AppRoles.Manager]}><StaffFamilyDetailsPage /></RoleRoute>}
            />
	    <Route
              path="scoring-rules"
              element={<RoleRoute roles={[AppRoles.SuperAdmin]}><ScoringRulesPage /></RoleRoute>}
            />
            <Route
              path="reviewer/families"
              element={<RoleRoute roles={[AppRoles.DocumentReviewer]}><StaffFamilyListPage /></RoleRoute>}
            />
            <Route
              path="reviewer/families/:familyId"
              element={<RoleRoute roles={[AppRoles.DocumentReviewer]}><StaffFamilyDetailsPage /></RoleRoute>}
            />
            <Route
              path="reviewer/cases"
              element={<RoleRoute roles={[AppRoles.DocumentReviewer]}><DocumentReviewerQueuePage /></RoleRoute>}
            />
            <Route
              path="reviewer/cases/:caseId"
              element={<RoleRoute roles={[AppRoles.DocumentReviewer]}><ReviewerCasePage /></RoleRoute>}
            />
            <Route
              path="field-officer/cases"
              element={<RoleRoute roles={[AppRoles.FieldOfficer]}><FieldOfficerQueuePage /></RoleRoute>}
            />
            <Route
              path="field-officer/cases/:caseId/needs"
              element={<RoleRoute roles={[AppRoles.FieldOfficer]}><FieldOfficerNeedsPage /></RoleRoute>}
            />
            <Route
              path="field-officer/cases/:caseId"
              element={<RoleRoute roles={[AppRoles.FieldOfficer]}><FieldOfficerCasePage /></RoleRoute>}
            />
          </Route>
        </Route>
      </Route>

      <Route path="*" element={<Navigate to="/login" replace />} />
    </Routes>
  )
}
