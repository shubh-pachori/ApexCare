import React, { useEffect } from 'react';
import { useAppStore } from '../store/useAppStore';
import { AppointmentScheduler } from '../components/AppointmentScheduler.FC';
import { MedicalHistorySearch } from '../components/MedicalHistorySearch';
import { Activity, LogOut, Video, Calendar, User, Trash2, ArrowUpRight, FolderHeart } from 'lucide-react';

export const Dashboard: React.FC = () => {
  const { 
    user, 
    appointments, 
    fetchAppointments, 
    logout, 
    cancelAppointment, 
    startConsultation 
  } = useAppStore();

  useEffect(() => {
    fetchAppointments();
  }, []);

  const isDoctor = user?.role === 'Doctor';
  const upcomingVisits = appointments.filter(a => a.status === 'Scheduled' || a.status === 'InProgress');

  return (
    <div className="min-h-screen bg-slate-950 text-slate-100 flex flex-col">
      {/* Navbar */}
      <header className="bg-ui-dark-card border-b border-ui-dark-border px-6 py-4 flex justify-between items-center shadow-md">
        <div className="flex items-center gap-2.5">
          <div className="w-9 h-9 bg-gradient-to-tr from-sky-400 to-indigo-600 rounded-lg flex items-center justify-center shadow-[0_0_10px_rgba(56,189,248,0.2)]">
            <Activity className="w-5 h-5 text-white" />
          </div>
          <div>
            <h1 className="text-md font-extrabold tracking-wide">ApexCare</h1>
            <span className="text-[9px] uppercase font-bold text-slate-400">Portal Workspace</span>
          </div>
        </div>

        <div className="flex items-center gap-4">
          <div className="text-right hidden sm:block">
            <p className="text-xs font-bold text-slate-200">{user?.fullName}</p>
            <p className="text-[10px] text-slate-400 uppercase font-semibold">{user?.role} Account</p>
          </div>
          <button
            onClick={logout}
            className="p-2.5 rounded-lg border border-ui-dark-border bg-slate-900 text-rose-400 hover:bg-rose-950/20 hover:border-rose-900/60 transition-all cursor-pointer flex items-center gap-1.5 text-xs font-semibold"
          >
            <LogOut className="w-4 h-4" />
            Sign Out
          </button>
        </div>
      </header>

      {/* Main Container */}
      <main className="flex-1 p-6 max-w-7xl mx-auto w-full grid grid-cols-1 lg:grid-cols-3 gap-6">
        
        {/* Left Side: Schedule / Appointments List */}
        <div className="lg:col-span-2 flex flex-col bg-ui-dark-card border border-ui-dark-border rounded-xl p-5 shadow-xl min-h-[400px] overflow-hidden">
          <h2 className="text-lg font-bold flex items-center gap-2 mb-5">
            <Calendar className="text-sky-400 w-5 h-5" />
            Your Scheduled Consultations
          </h2>

          <div className="flex-1 overflow-y-auto custom-scrollbar space-y-3">
            {upcomingVisits.length === 0 ? (
              <div className="text-center py-16 text-slate-500 text-sm">
                <Video className="w-10 h-10 text-slate-700 mx-auto mb-2" />
                <p>No active or upcoming visits scheduled.</p>
                {!isDoctor && <p className="text-xs text-slate-600 mt-1">Book a slot on the right to schedule a video call.</p>}
              </div>
            ) : (
              upcomingVisits.map((app) => (
                <div 
                  key={app.id} 
                  className="p-4 bg-slate-950 border border-ui-dark-border/40 rounded-xl hover:border-sky-500/20 transition-all flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4"
                >
                  <div className="space-y-1.5">
                    <div className="flex gap-2 items-center">
                      <span className="w-2 h-2 rounded-full bg-sky-400 animate-ping" />
                      <span className="text-[10px] uppercase font-bold text-sky-400 tracking-wider">
                        Virtual Room Active
                      </span>
                    </div>
                    <div className="flex items-center gap-2 text-xs font-bold text-slate-200">
                      <User className="w-3.5 h-3.5 text-indigo-400" />
                      {isDoctor ? `Patient: ${app.patientName}` : `Doctor: ${app.doctorName}`}
                    </div>
                    <div className="text-xs text-slate-400 flex flex-col gap-0.5">
                      <span>Start: {new Date(app.scheduledStartUtc).toLocaleString()}</span>
                      <span>Duration: 30 minutes</span>
                    </div>
                  </div>

                  <div className="flex gap-2 w-full sm:w-auto">
                    <button
                      onClick={() => startConsultation(app)}
                      className="flex-1 sm:flex-initial flex items-center justify-center gap-1.5 px-4 py-2 bg-gradient-to-r from-sky-500 to-indigo-600 hover:from-sky-400 hover:to-indigo-500 text-white rounded-lg text-xs font-bold shadow transition-all cursor-pointer"
                    >
                      <Video className="w-4 h-4" />
                      Join Visit
                    </button>
                    <button
                      onClick={() => cancelAppointment(app.id)}
                      className="p-2 rounded-lg border border-ui-dark-border bg-slate-900 text-slate-500 hover:text-rose-400 hover:border-rose-900/40 transition-all cursor-pointer"
                      title="Cancel Booking"
                    >
                      <Trash2 className="w-4 h-4" />
                    </button>
                  </div>
                </div>
              ))
            )}
          </div>

          {/* Seed/Audit reference footer */}
          <div className="mt-4 pt-4 border-t border-ui-dark-border/50 text-[10px] text-slate-500 flex justify-between">
            <span>Server connection active</span>
            <span>Optimistic Concurrency Control enabled</span>
          </div>
        </div>

        {/* Right Side: Action Panel (Scheduler for Patient, History search for Doctor) */}
        <div className="h-full">
          {isDoctor ? (
            <MedicalHistorySearch />
          ) : (
            <div className="flex flex-col gap-6">
              <AppointmentScheduler />
              
              {/* Document vault shortcut pane */}
              <div className="bg-ui-dark-card border border-ui-dark-border rounded-xl p-5 shadow-xl">
                <h3 className="text-sm font-bold flex items-center gap-1.5 text-slate-200 mb-2">
                  <FolderHeart className="w-4 h-4 text-indigo-400" />
                  Prescriptions & Records
                </h3>
                <p className="text-xs text-slate-400 leading-relaxed mb-3">
                  Upload reports or view clinical documents safely via S3. Vault is accessible during live consultations.
                </p>
                <div className="flex justify-between items-center bg-slate-950 border border-ui-dark-border p-3 rounded-lg text-xs font-bold text-slate-300">
                  <span>Vault status: Secure</span>
                  <span className="text-[10px] text-sky-400 flex items-center gap-0.5">
                    S3 presigning active <ArrowUpRight className="w-3 h-3" />
                  </span>
                </div>
              </div>
            </div>
          )}
        </div>

      </main>
    </div>
  );
};
