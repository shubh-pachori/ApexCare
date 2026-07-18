import React, { useState, useEffect, useRef } from 'react';
import { useAppStore } from '../store/useAppStore';
import { Edit3, Sparkles, RefreshCw, FileText } from 'lucide-react';

export const LiveNotes: React.FC = () => {
  const { 
    activeNotes, 
    user, 
    activeAppointment, 
    updateNotes, 
    generateSoapNote 
  } = useAppStore();

  const isDoctor = user?.role === 'Doctor';

  // Local state for Doctor edits to prevent lagging due to cursor resets
  const [sub, setSub] = useState('');
  const [obj, setObj] = useState('');
  const [ass, setAss] = useState('');
  const [pl, setPl] = useState('');
  const [aiGenerating, setAiGenerating] = useState(false);

  // Sync from store when they change (e.g. initial load or AI generation updates)
  useEffect(() => {
    if (activeNotes) {
      setSub(activeNotes.subjective || '');
      setObj(activeNotes.objective || '');
      setAss(activeNotes.assessment || '');
      setPl(activeNotes.plan || '');
    }
  }, [activeNotes?.subjective, activeNotes?.objective, activeNotes?.assessment, activeNotes?.plan]);

  // Debounced auto-save handler for Doctor typing
  const timeoutRef = useRef<any>(null);

  const handleFieldChange = (field: string, value: string) => {
    if (field === 'sub') setSub(value);
    if (field === 'obj') setObj(value);
    if (field === 'ass') setAss(value);
    if (field === 'pl') setPl(value);

    // Cancel existing timer
    if (timeoutRef.current) {
      clearTimeout(timeoutRef.current);
    }

    // Set new timer to auto-save after 800ms
    timeoutRef.current = setTimeout(() => {
      const updatedSub = field === 'sub' ? value : sub;
      const updatedObj = field === 'obj' ? value : obj;
      const updatedAss = field === 'ass' ? value : ass;
      const updatedPl = field === 'pl' ? value : pl;
      
      updateNotes(updatedSub, updatedObj, updatedAss, updatedPl);
    }, 800);
  };

  useEffect(() => {
    return () => {
      if (timeoutRef.current) clearTimeout(timeoutRef.current);
    };
  }, [sub, obj, ass, pl]);

  const handleAiSummarize = async () => {
    setAiGenerating(true);
    // Trigger using a mock audio recording key
    await generateSoapNote("recordings/consultation_session_0928.mp3");
    setAiGenerating(false);
  };

  if (!activeAppointment || !activeNotes) {
    return (
      <div className="flex items-center justify-center h-full text-slate-500 text-sm italic">
        Loading clinical note context...
      </div>
    );
  }

  return (
    <div className="bg-ui-dark-card border border-ui-dark-border rounded-xl p-5 shadow-2xl flex flex-col h-full overflow-hidden">
      {/* Header */}
      <div className="flex justify-between items-center mb-5 shrink-0">
        <h2 className="text-lg font-bold flex items-center gap-2">
          <Edit3 className="text-sky-400 w-5 h-5" />
          Clinical SOAP Note
          <span className="text-[10px] uppercase font-bold text-slate-400 bg-slate-950 px-2 py-0.5 rounded border border-ui-dark-border">
            {isDoctor ? 'Doctor Editor' : 'Patient Read-Only'}
          </span>
        </h2>

        {isDoctor && (
          <button
            type="button"
            disabled={aiGenerating}
            onClick={handleAiSummarize}
            className="flex items-center gap-1.5 px-3 py-2 bg-gradient-to-r from-sky-500 to-indigo-600 hover:from-sky-400 hover:to-indigo-500 disabled:opacity-50 text-white rounded-lg text-xs font-bold shadow transition-all transform hover:-translate-y-0.5 cursor-pointer"
          >
            {aiGenerating ? (
              <>
                <RefreshCw className="w-3.5 h-3.5 animate-spin" />
                Processing Audio...
              </>
            ) : (
              <>
                <Sparkles className="w-3.5 h-3.5 text-yellow-300 animate-pulse" />
                Generate AI Summary
              </>
            )}
          </button>
        )}
      </div>

      {/* Editor Grid */}
      <div className="flex-1 overflow-y-auto custom-scrollbar space-y-4 pr-1">
        {/* Subjective */}
        <div>
          <label className="text-[10px] text-sky-400 font-bold tracking-wider mb-1 block uppercase">
            Subjective (Patient symptoms, history)
          </label>
          <textarea
            value={isDoctor ? sub : activeNotes.subjective}
            disabled={!isDoctor}
            onChange={(e) => handleFieldChange('sub', e.target.value)}
            placeholder="Patient reports..."
            className="w-full min-h-[90px] bg-slate-950 border border-ui-dark-border text-slate-200 text-xs rounded-lg p-3 focus:outline-none focus:border-sky-500 transition-colors custom-scrollbar disabled:opacity-80"
          />
        </div>

        {/* Objective */}
        <div>
          <label className="text-[10px] text-sky-400 font-bold tracking-wider mb-1 block uppercase">
            Objective (Physical exams, vitals)
          </label>
          <textarea
            value={isDoctor ? obj : activeNotes.objective}
            disabled={!isDoctor}
            onChange={(e) => handleFieldChange('obj', e.target.value)}
            placeholder="Vitals: BP 120/80..."
            className="w-full min-h-[90px] bg-slate-950 border border-ui-dark-border text-slate-200 text-xs rounded-lg p-3 focus:outline-none focus:border-sky-500 transition-colors custom-scrollbar disabled:opacity-80"
          />
        </div>

        {/* Assessment */}
        <div>
          <label className="text-[10px] text-sky-400 font-bold tracking-wider mb-1 block uppercase">
            Assessment (Diagnosis, clinical reasoning)
          </label>
          <textarea
            value={isDoctor ? ass : activeNotes.assessment}
            disabled={!isDoctor}
            onChange={(e) => handleFieldChange('ass', e.target.value)}
            placeholder="Clinical assessment..."
            className="w-full min-h-[90px] bg-slate-950 border border-ui-dark-border text-slate-200 text-xs rounded-lg p-3 focus:outline-none focus:border-sky-500 transition-colors custom-scrollbar disabled:opacity-80"
          />
        </div>

        {/* Plan */}
        <div>
          <label className="text-[10px] text-sky-400 font-bold tracking-wider mb-1 block uppercase">
            Plan (Prescriptions, follow-ups)
          </label>
          <textarea
            value={isDoctor ? pl : activeNotes.plan}
            disabled={!isDoctor}
            onChange={(e) => handleFieldChange('pl', e.target.value)}
            placeholder="Prescribed..."
            className="w-full min-h-[90px] bg-slate-950 border border-ui-dark-border text-slate-200 text-xs rounded-lg p-3 focus:outline-none focus:border-sky-500 transition-colors custom-scrollbar disabled:opacity-80"
          />
        </div>

        {/* Audio Transcript (if generated) */}
        {activeNotes.transcriptText && (
          <div className="pt-4 border-t border-ui-dark-border">
            <label className="text-[10px] text-indigo-400 font-bold tracking-wider mb-1.5 block uppercase flex items-center gap-1">
              <FileText className="w-3 h-3" />
              AWS Transcribe Speech Transcript
            </label>
            <div className="bg-slate-950 border border-ui-dark-border p-3.5 rounded-lg text-[10px] text-slate-400 leading-relaxed font-mono max-h-[120px] overflow-y-auto custom-scrollbar select-all">
              {activeNotes.transcriptText}
            </div>
          </div>
        )}
      </div>

      {isDoctor && (
        <div className="text-[10px] text-slate-500 italic mt-3 shrink-0 flex items-center justify-between">
          <span>Real-time collab connection: Active</span>
          <span>Draft autosaves locally every 800ms</span>
        </div>
      )}
    </div>
  );
};
