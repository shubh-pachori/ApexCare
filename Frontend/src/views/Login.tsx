import React, { useState } from 'react';
import { useAppStore } from '../store/useAppStore';
import { Activity, Mail, LogIn, AlertCircle } from 'lucide-react';

export const Login: React.FC = () => {
  const { login } = useAppStore();
  const [email, setEmail] = useState('');
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState('');

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!email) {
      setErrorMsg('Please enter an email address.');
      return;
    }

    setLoading(true);
    setErrorMsg('');
    
    const success = await login(email);
    setLoading(false);
    
    if (!success) {
      setErrorMsg('Failed to connect to ApexCare local backend server. Make sure the API is running on http://localhost:5000.');
    }
  };

  const handleQuickLogin = async (roleEmail: string) => {
    setEmail(roleEmail);
    setLoading(true);
    setErrorMsg('');
    const success = await login(roleEmail);
    setLoading(false);
    if (!success) {
      setErrorMsg('Failed to connect to ApexCare local backend server. Make sure the API is running on http://localhost:5000.');
    }
  };

  return (
    <div className="min-h-screen bg-slate-950 flex items-center justify-center p-4 relative overflow-hidden bg-radial from-slate-900 to-slate-950">
      
      {/* Decorative background glows */}
      <div className="absolute top-1/4 left-1/4 w-80 h-80 rounded-full bg-sky-500/10 blur-[100px] pointer-events-none" />
      <div className="absolute bottom-1/4 right-1/4 w-80 h-80 rounded-full bg-indigo-500/10 blur-[100px] pointer-events-none" />

      {/* Main card */}
      <div className="w-full max-w-md bg-ui-dark-card border border-ui-dark-border rounded-2xl p-8 shadow-2xl relative">
        <div className="absolute top-0 left-0 w-full h-[4px] bg-gradient-to-r from-sky-400 via-indigo-500 to-sky-400" />
        
        {/* Logo */}
        <div className="text-center mb-8">
          <div className="w-12 h-12 bg-gradient-to-br from-sky-400 to-indigo-600 rounded-xl flex items-center justify-center mx-auto mb-3 shadow-[0_0_15px_rgba(56,189,248,0.3)]">
            <Activity className="w-6 h-6 text-white" />
          </div>
          <h1 className="text-2xl font-black bg-gradient-to-r from-white to-slate-400 bg-clip-text text-transparent tracking-wide">
            ApexCare
          </h1>
          <p className="text-xs text-slate-500 mt-1 uppercase font-bold tracking-widest">
            Real-time Telehealth Platform
          </p>
        </div>

        {errorMsg && (
          <div className="mb-6 p-4 rounded-lg bg-rose-950/40 border border-rose-900 text-rose-300 text-xs flex gap-2 items-start leading-relaxed">
            <AlertCircle className="w-4 h-4 shrink-0 mt-0.5" />
            <span>{errorMsg}</span>
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-5">
          <div>
            <label className="text-[10px] text-slate-400 font-bold block mb-2 uppercase tracking-wider">
              EMAIL ADDRESS
            </label>
            <div className="relative">
              <Mail className="w-4 h-4 text-slate-500 absolute left-3.5 top-3.5" />
              <input
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="doctor@apexcare.com"
                className="w-full bg-slate-950 border border-ui-dark-border text-slate-200 text-xs rounded-xl py-3.5 pl-10 pr-4 focus:outline-none focus:border-sky-500 transition-colors"
              />
            </div>
          </div>

          <button
            type="submit"
            disabled={loading}
            className="w-full py-3.5 px-4 bg-gradient-to-r from-sky-500 to-indigo-600 hover:from-sky-400 hover:to-indigo-500 text-white rounded-xl text-xs font-bold tracking-wider uppercase shadow-lg transition-all transform hover:-translate-y-0.5 cursor-pointer disabled:opacity-50 flex items-center justify-center gap-1.5"
          >
            <LogIn className="w-4 h-4" />
            {loading ? 'Authenticating...' : 'Enter Platform'}
          </button>
        </form>

        {/* Quick test credentials */}
        <div className="mt-8 pt-6 border-t border-ui-dark-border/60">
          <label className="text-[9px] text-slate-500 font-bold block mb-3 uppercase tracking-wider text-center">
            DEVELOPER QUICK ACCESS
          </label>
          <div className="grid grid-cols-2 gap-3">
            <button
              onClick={() => handleQuickLogin('doctor@apexcare.com')}
              className="py-2.5 px-3 bg-slate-950 border border-ui-dark-border text-[10px] font-bold text-sky-400 rounded-lg hover:border-sky-500/40 hover:bg-slate-900 transition-all cursor-pointer text-center"
            >
              Sign In as Doctor
            </button>
            <button
              onClick={() => handleQuickLogin('patient@apexcare.com')}
              className="py-2.5 px-3 bg-slate-950 border border-ui-dark-border text-[10px] font-bold text-indigo-400 rounded-lg hover:border-indigo-500/40 hover:bg-slate-900 transition-all cursor-pointer text-center"
            >
              Sign In as Patient
            </button>
          </div>
        </div>
      </div>
    </div>
  );
};
