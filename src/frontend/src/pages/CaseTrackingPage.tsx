import React from 'react';
import { Navbar } from '../components/common/Navbar';
import { CaseTrackingTab } from '../components/cases/CaseTrackingTab';
import { useCases } from '../hooks/useCases';

interface CaseTrackingPageProps {
  username: string;
  role: string;
  activeTab: 'control' | 'cases' | 'admin';
  onTabChange: (tab: 'control' | 'cases' | 'admin') => void;
  onLogout: () => void;
}

export const CaseTrackingPage: React.FC<CaseTrackingPageProps> = ({
  username,
  role,
  activeTab,
  onTabChange,
  onLogout
}) => {
  const { cases, loading, errorMsg, loadCases, advanceStatus } = useCases();

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 flex flex-col font-sans">
      <Navbar
        username={username}
        role={role}
        activeTab={activeTab}
        onTabChange={onTabChange}
        isConnected={!errorMsg}
        providerCount={cases.length}
        apiUrl={localStorage.getItem('asisya_api_url') || 'http://localhost:5000/api/v1'}
        onApiUrlChange={(newUrl) => {
          localStorage.setItem('asisya_api_url', newUrl);
          loadCases();
        }}
        onLogout={onLogout}
      />

      <main className="flex-1 max-w-7xl w-full mx-auto p-6 space-y-6">
        {errorMsg && (
          <div className="bg-rose-950/60 border border-rose-500/40 rounded-2xl p-4 text-xs text-rose-300">
            {errorMsg}
          </div>
        )}

        <CaseTrackingTab
          cases={cases}
          loading={loading}
          onRefresh={loadCases}
          onAdvanceStatus={advanceStatus}
        />
      </main>
    </div>
  );
};
