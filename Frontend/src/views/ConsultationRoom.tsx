import React from 'react';
import { useAppStore } from '../store/useAppStore';
import { VideoCall } from '../components/VideoCall';
import { LiveNotes } from '../components/LiveNotes';
import { ShieldAlert, Activity, ChevronLeft } from 'lucide-react';

export const ConsultationRoom: React.FC = () => {
  const { activeAppointment, endConsultation } = useAppStore();

  if (!activeAppointment) return null;

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 flex flex-col">
      {/* Consultation Room Header */}
      <header className="bg-slate-950 border-b border-ui-dark-border px-6 py-4 flex justify-between items-center shadow-lg shrink-0">
        <div className="flex items-center gap-4">
          <button
            onClick={endConsultation}
            className="p-2 rounded-lg border border-ui-dark-border bg-slate-900 text-slate-400 hover:text-white transition-all cursor-pointer"
            title="Return to Dashboard"
          >
            <ChevronLeft className="w-4 h-4" />
          </button>
          
          <div className="flex items-center gap-2.5">
            <div className="w-8 h-8 bg-sky-500/10 border border-sky-500/30 rounded-lg flex items-center justify-center">
              <Activity className="w-4 h-4 text-sky-400 animate-pulse" />
            </div>
            <div>
              <h1 className="text-sm font-bold text-slate-200">Live Consultation Room</h1>
              <p className="text-[10px] text-slate-500 font-mono uppercase">Room ID: {activeAppointment.roomName}</p>
            </div>
          </div>
        </div>

        <div className="flex items-center gap-3 bg-indigo-950/30 border border-indigo-900/60 rounded-xl px-4 py-2 text-xs font-semibold text-indigo-300">
          <ShieldAlert className="w-4 h-4 text-sky-400 animate-bounce" />
          <span>Patient-Doctor Consultation Encrypted</span>
        </div>
      </header>

      {/* Grid Layout splits Video Call on the left and Live Notes on the right */}
      <main className="flex-1 p-6 grid grid-cols-1 xl:grid-cols-2 gap-6 overflow-hidden max-w-7xl mx-auto w-full h-[calc(100vh-80px)]">
        <div className="h-full overflow-hidden">
          <VideoCall />
        </div>
        <div className="h-full overflow-hidden">
          <LiveNotes />
        </div>
      </main>
    </div>
  );
};
