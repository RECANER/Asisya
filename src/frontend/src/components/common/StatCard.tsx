import React from 'react';

interface StatCardProps {
  title: string;
  value: string | number;
  subtitle: string;
  valueColorClass?: string;
  icon?: React.ReactNode;
}

export const StatCard: React.FC<StatCardProps> = ({
  title,
  value,
  subtitle,
  valueColorClass = 'text-white',
  icon
}) => {
  return (
    <div className="bg-slate-900/60 border border-slate-800/80 rounded-2xl p-5 shadow-lg">
      <p className="text-xs font-semibold text-slate-400 uppercase tracking-wider">{title}</p>
      <p className={`text-3xl font-extrabold mt-1 ${valueColorClass}`}>{value}</p>
      <p className="text-xs text-slate-400 mt-2 flex items-center gap-1">
        {icon}
        <span>{subtitle}</span>
      </p>
    </div>
  );
};
