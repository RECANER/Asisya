import React, { useState } from 'react';
import { useAuth } from './hooks/useAuth';
import { LoginPage } from './pages/LoginPage';
import { DashboardPage } from './pages/DashboardPage';
import { CaseTrackingPage } from './pages/CaseTrackingPage';
import { AdminPage } from './pages/AdminPage';

export function App() {
  const { token, username, role, isAdmin, loading, error, login, logout } = useAuth();
  const [activeTab, setActiveTab] = useState<'control' | 'cases' | 'admin'>('control');

  if (!token) {
    return <LoginPage loading={loading} error={error} onLogin={login} />;
  }

  if (activeTab === 'cases') {
    return (
      <CaseTrackingPage
        username={username}
        role={role}
        activeTab={activeTab}
        onTabChange={setActiveTab}
        onLogout={logout}
      />
    );
  }

  if (activeTab === 'admin' && isAdmin) {
    return (
      <AdminPage
        username={username}
        activeTab={activeTab}
        onTabChange={setActiveTab}
        onLogout={logout}
      />
    );
  }

  return (
    <DashboardPage
      username={username}
      role={role}
      activeTab={activeTab}
      onTabChange={setActiveTab}
      onLogout={logout}
    />
  );
}

export default App;
