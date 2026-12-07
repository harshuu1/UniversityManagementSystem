import React, { Suspense } from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { ToastProvider } from './contexts/ToastContext';
import { ThemeProvider } from './contexts/ThemeContext';
import { AuthProvider, useAuth } from './contexts/AuthContext';
import { PermissionProvider } from './contexts/PermissionContext';
import { I18nProvider } from './contexts/I18nContext';
import { AppLayout } from './components/layout/AppLayout';
import { LoginPage } from './pages/auth/LoginPage';
import { ExpiredPasswordPage } from './pages/auth/ExpiredPasswordPage';
import { SSOProcessingPage } from './pages/auth/SSOProcessingPage';
import { NotificationDisplayPage } from './pages/core/NotificationDisplayPage';
import { UISettingsPage } from './pages/core/UISettingsPage';
import { MasterDetailsPage, MasterListPage } from './pages/masters/MasterResourcePage';
import { MASTER_MODULES } from './pages/masters/mastersCatalog';
import { ChangePasswordPage } from './pages/masters/ChangePasswordPage';
import { PermissionsPage } from './pages/masters/PermissionsPage';
import { RoleDetailsPage } from './pages/masters/RoleDetailsPage';
import { AppUserDetailsPage } from './pages/masters/AppUserDetailsPage';
import { PredefinedQueryDetailsPage } from './pages/masters/PredefinedQueryDetailsPage';
import { ImportProfileDetailsPage } from './pages/masters/ImportProfileDetailsPage';
import { generatedRoutes } from './routes/generatedRoutes';

const ProtectedRoute: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const { isAuthenticated, loading } = useAuth();
  if (loading) return null;
  if (!isAuthenticated) return <Navigate to="/Account/Index" replace />;
  return <>{children}</>;
};

const getMod = (key: string) => MASTER_MODULES.find((m) => m.key === key)!;

export const App: React.FC = () => {
  return (
    <ToastProvider>
      <ThemeProvider>
        <AuthProvider>
          <PermissionProvider>
            <I18nProvider>
              <BrowserRouter>
                <Suspense fallback={<div className="p-4 text-muted">Loading...</div>}>
                  <Routes>
                    <Route path="/Account/Index" element={<LoginPage />} />
                    <Route path="/Account/Login" element={<LoginPage />} />
                    <Route path="/Account/SSOProcessing" element={<SSOProcessingPage />} />
                    <Route path="/AppUser/ExpiredPassword" element={<ExpiredPasswordPage />} />

                    <Route
                      path="/"
                      element={
                        <ProtectedRoute>
                          <AppLayout />
                        </ProtectedRoute>
                      }
                    >
                      <Route index element={<Navigate to="/Notification/NotificationDisplay" replace />} />
                      <Route path="/Notification/NotificationDisplay" element={<NotificationDisplayPage />} />
                      <Route path="/Kpi/KpiDisplay" element={<NotificationDisplayPage />} />
                      <Route path="/Link/LinkDiaplay" element={<NotificationDisplayPage />} />
                      <Route path="/Home/UISettings" element={<UISettingsPage />} />
                      <Route path="/AppUser/ChangePassword" element={<ChangePasswordPage />} />

                      {/* Role, User, PredefinedQuery, ImportProfile Rich Multi-Tab Masters */}
                      <Route path="/Role/RoleDetails" element={<RoleDetailsPage />} />
                      <Route path="/Role/RoleDetails/:id" element={<RoleDetailsPage />} />
                      <Route path="/Role/RoleDetail" element={<RoleDetailsPage />} />
                      <Route path="/Role/RoleDetail/:id" element={<RoleDetailsPage />} />

                      <Route path="/AppUser/AppUserDetails" element={<AppUserDetailsPage />} />
                      <Route path="/AppUser/AppUserDetails/:id" element={<AppUserDetailsPage />} />
                      <Route path="/AppUser/AppUserDetail" element={<AppUserDetailsPage />} />
                      <Route path="/AppUser/AppUserDetail/:id" element={<AppUserDetailsPage />} />

                      <Route path="/PredefinedQuery/PredefinedQueryDetails" element={<PredefinedQueryDetailsPage />} />
                      <Route path="/PredefinedQuery/PredefinedQueryDetails/:id" element={<PredefinedQueryDetailsPage />} />
                      <Route path="/PredefinedQuery/PredefinedQuerylist" element={<MasterListPage config={getMod('PredefinedQuery')} />} />

                      <Route path="/ImportProfile/ImportProfileDetails" element={<ImportProfileDetailsPage />} />
                      <Route path="/ImportProfile/ImportProfileDetails/:id" element={<ImportProfileDetailsPage />} />

                      {/* Menu & Form Permissions */}
                      <Route path="/MenuPermission/MenuPermission" element={<PermissionsPage mode="menu" />} />
                      <Route path="/MenuPermission/MenuPermissionList" element={<PermissionsPage mode="menu" />} />
                      <Route path="/FormPermission/FormPermissionList" element={<PermissionsPage mode="form" />} />
                      <Route path="/FormPermission/FormPermissionDetail" element={<PermissionsPage mode="form" />} />
                      <Route path="/FormPermission/FormPermissionDetails" element={<PermissionsPage mode="form" />} />

                      {/* Pre-built Static Masters */}
                      {MASTER_MODULES.map((mod) => (
                        <React.Fragment key={mod.key}>
                          <Route path={mod.listRoute} element={<MasterListPage config={mod} />} />
                          {mod.detailsRoute &&
                            !['Role', 'AppUser', 'PredefinedQuery', 'ImportProfile'].includes(mod.key) && (
                              <>
                                <Route path={mod.detailsRoute} element={<MasterDetailsPage config={mod} />} />
                                <Route path={`${mod.detailsRoute}/:id`} element={<MasterDetailsPage config={mod} />} />
                              </>
                            )}
                        </React.Fragment>
                      ))}

                      {/* Singular MVC Route Aliases */}
                      <Route path="/AppSetting/AppSettingDetail" element={<MasterDetailsPage config={getMod('AppSetting')} />} />
                      <Route path="/AppSetting/AppSettingDetail/:id" element={<MasterDetailsPage config={getMod('AppSetting')} />} />
                      <Route path="/PasswordPolicy/PasswordPolicyDetail" element={<MasterDetailsPage config={getMod('PasswordPolicy')} />} />
                      <Route path="/PasswordPolicy/PasswordPolicyDetail/:id" element={<MasterDetailsPage config={getMod('PasswordPolicy')} />} />
                      <Route path="/Notification/NotificationDetail" element={<MasterDetailsPage config={getMod('Notification')} />} />
                      <Route path="/Notification/NotificationDetail/:id" element={<MasterDetailsPage config={getMod('Notification')} />} />
                      <Route path="/DashboardProfile/DashboardProfileDetail" element={<MasterDetailsPage config={getMod('DashboardProfile')} />} />
                      <Route path="/DashboardProfile/DashboardProfileDetail/:id" element={<MasterDetailsPage config={getMod('DashboardProfile')} />} />
                      <Route path="/Report/ReportDetail" element={<MasterDetailsPage config={getMod('Report')} />} />
                      <Route path="/Report/ReportDetail/:id" element={<MasterDetailsPage config={getMod('Report')} />} />
                      <Route path="/ReportCategory/ReportCategoryDetail" element={<MasterDetailsPage config={getMod('ReportCategory')} />} />
                      <Route path="/ReportCategory/ReportCategoryDetail/:id" element={<MasterDetailsPage config={getMod('ReportCategory')} />} />
                      <Route path="/PdfReportConfiguration/PdfReportConfigurationDetail" element={<MasterDetailsPage config={getMod('PdfReportConfiguration')} />} />
                      <Route path="/PdfReportConfiguration/PdfReportConfigurationDetail/:id" element={<MasterDetailsPage config={getMod('PdfReportConfiguration')} />} />

                      {/* Integration Route Aliases matching MVC */}
                      <Route path="/FileIntegration/HeaderConfigurationList" element={<MasterListPage config={getMod('FileIntegration')} />} />
                      <Route path="/FileIntegration/HeaderConfiguration" element={<MasterDetailsPage config={getMod('FileIntegration')} />} />
                      <Route path="/RestPullIntegration/HeaderConfigurationList" element={<MasterListPage config={getMod('RestPullIntegration')} />} />
                      <Route path="/RestPullIntegration/HeaderConfiguration" element={<MasterDetailsPage config={getMod('RestPullIntegration')} />} />
                      <Route path="/RestPushIntegration/HeaderConfigurationList" element={<MasterListPage config={getMod('RestPushIntegration')} />} />
                      <Route path="/RestPushIntegration/HeaderConfiguration" element={<MasterDetailsPage config={getMod('RestPushIntegration')} />} />
                      <Route path="/XmlIntegrations/xmlIntegrationList" element={<MasterListPage config={getMod('XmlIntegrations')} />} />
                      <Route path="/XmlIntegrations/xmlIntegrationsDetails" element={<MasterDetailsPage config={getMod('XmlIntegrations')} />} />

                      {/* Dynamically Generated Module Routes */}
                      {generatedRoutes.map((r, idx) => (
                        <Route key={r.path || idx} path={r.path} element={r.element} />
                      ))}
                    </Route>

                    <Route path="*" element={<Navigate to="/Notification/NotificationDisplay" replace />} />
                  </Routes>
                </Suspense>
              </BrowserRouter>
            </I18nProvider>
          </PermissionProvider>
        </AuthProvider>
      </ThemeProvider>
    </ToastProvider>
  );
};

export default App;
