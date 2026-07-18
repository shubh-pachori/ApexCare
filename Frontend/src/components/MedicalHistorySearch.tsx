import React, { useState } from 'react';
import { useAppStore } from '../store/useAppStore';
import { Search, FolderOpen, Calendar, User, Eye, X } from 'lucide-react';

export const MedicalHistorySearch: React.FC = () => {
  const { searchHistory, searchResults } = useAppStore();
  const [query, setQuery] = useState('');
  const [searching, setSearching] = useState(false);
  const [selectedNote, setSelectedNote] = useState<any | null>(null);

  const handleSearch = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!query.trim()) return;

    setSearching(true);
    await searchHistory(query);
    setSearching(false);
  };

  return (
    <div className="bg-ui-dark-card border border-ui-dark-border rounded-xl p-5 shadow-2xl h-full flex flex-col overflow-hidden">
      <h2 className="text-lg font-bold flex items-center gap-2 mb-4 shrink-0">
        <Search className="text-sky-400 w-5 h-5" />
        Clinical Note Search Engine
      </h2>

      {/* Search Input Form */}
      <form onSubmit={handleSearch} className="flex gap-2 mb-5 shrink-0">
        <input
          type="text"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="Search symptoms, diagnoses, plans (e.g. cough, bronchitis)..."
          className="flex-1 bg-slate-950 border border-ui-dark-border text-slate-200 text-xs rounded-lg p-3 focus:outline-none focus:border-sky-500 transition-colors"
        />
        <button
          type="submit"
          disabled={searching}
          className="px-5 bg-sky-500 hover:bg-sky-400 text-white font-bold text-xs rounded-lg transition-all cursor-pointer disabled:opacity-50 flex items-center gap-1.5"
        >
          <Search className="w-3.5 h-3.5" />
          {searching ? 'Querying...' : 'Search'}
        </button>
      </form>

      {/* Results panel */}
      <div className="flex-1 overflow-y-auto custom-scrollbar space-y-3">
        {searchResults.length === 0 ? (
          <div className="text-center py-10 text-slate-500 text-xs">
            <FolderOpen className="w-8 h-8 text-slate-600 mx-auto mb-2" />
            <p>Query patient historical notes instantly.</p>
            <p className="text-[10px] text-slate-600 mt-1">Queries are parsed as tsquery via PostgreSQL GIN indexes.</p>
          </div>
        ) : (
          <div className="space-y-3">
            <label className="text-[10px] text-slate-400 font-bold tracking-wider block uppercase">
              SEARCH RESULTS ({searchResults.length})
            </label>
            {searchResults.map((note) => (
              <div 
                key={note.id} 
                className="p-4 bg-slate-950 border border-ui-dark-border/40 rounded-lg hover:border-sky-500/30 transition-all flex justify-between items-start gap-4"
              >
                <div className="space-y-1">
                  <div className="flex gap-3 text-[10px] text-slate-400 font-semibold mb-1">
                    <span className="flex items-center gap-1">
                      <Calendar className="w-3 h-3 text-sky-400" />
                      {new Date(note.createdAtUtc).toLocaleDateString()}
                    </span>
                    <span className="flex items-center gap-1">
                      <User className="w-3 h-3 text-indigo-400" />
                      ID: {note.patientId.substring(0, 8)}...
                    </span>
                  </div>
                  <h4 className="text-xs font-bold text-slate-200">Assessment:</h4>
                  <p className="text-xs text-slate-400 line-clamp-2 leading-relaxed">
                    {note.assessment || 'No assessment entered.'}
                  </p>
                </div>
                
                <button
                  onClick={() => setSelectedNote(note)}
                  className="px-2.5 py-1.5 rounded bg-slate-900 border border-ui-dark-border text-sky-400 hover:text-sky-300 hover:border-slate-500 transition-all text-[10px] font-bold flex items-center gap-1 shrink-0 cursor-pointer"
                >
                  <Eye className="w-3.5 h-3.5" />
                  View Note
                </button>
              </div>
            ))}
          </div>
        )}
      </div>

      {/* Expanded note Modal */}
      {selectedNote && (
        <div className="fixed inset-0 bg-black/70 backdrop-blur-sm z-50 flex items-center justify-center p-4">
          <div className="bg-ui-dark-card border border-ui-dark-border rounded-xl w-full max-w-2xl max-h-[85vh] flex flex-col overflow-hidden shadow-2xl relative">
            
            {/* Modal Header */}
            <div className="p-4 border-b border-ui-dark-border flex justify-between items-center bg-slate-950">
              <h3 className="text-sm font-bold flex items-center gap-2">
                <FolderOpen className="text-sky-400 w-4 h-4" />
                Historical Note Summary
              </h3>
              <button 
                onClick={() => setSelectedNote(null)}
                className="text-slate-400 hover:text-white transition-colors cursor-pointer"
              >
                <X className="w-5 h-5" />
              </button>
            </div>

            {/* Modal Body */}
            <div className="p-5 overflow-y-auto custom-scrollbar space-y-4">
              <div className="grid grid-cols-2 gap-4 text-[10px] text-slate-400 bg-slate-950 p-3 rounded-lg border border-ui-dark-border">
                <p><span className="font-bold text-sky-400">Date:</span> {new Date(selectedNote.createdAtUtc).toLocaleString()}</p>
                <p><span className="font-bold text-sky-400">Patient ID:</span> {selectedNote.patientId}</p>
                <p><span className="font-bold text-sky-400">Doctor ID:</span> {selectedNote.doctorId}</p>
                <p><span className="font-bold text-sky-400">Appointment ID:</span> {selectedNote.appointmentId}</p>
              </div>

              <div>
                <h4 className="text-[10px] text-sky-400 font-bold uppercase tracking-wider mb-1">Subjective</h4>
                <p className="text-xs text-slate-300 bg-slate-950 p-3 rounded-lg border border-ui-dark-border/40 leading-relaxed min-h-[50px]">
                  {selectedNote.subjective || <span className="italic text-slate-600">None</span>}
                </p>
              </div>

              <div>
                <h4 className="text-[10px] text-sky-400 font-bold uppercase tracking-wider mb-1">Objective</h4>
                <p className="text-xs text-slate-300 bg-slate-950 p-3 rounded-lg border border-ui-dark-border/40 leading-relaxed min-h-[50px]">
                  {selectedNote.objective || <span className="italic text-slate-600">None</span>}
                </p>
              </div>

              <div>
                <h4 className="text-[10px] text-sky-400 font-bold uppercase tracking-wider mb-1">Assessment</h4>
                <p className="text-xs text-slate-300 bg-slate-950 p-3 rounded-lg border border-ui-dark-border/40 leading-relaxed min-h-[50px]">
                  {selectedNote.assessment || <span className="italic text-slate-600">None</span>}
                </p>
              </div>

              <div>
                <h4 className="text-[10px] text-sky-400 font-bold uppercase tracking-wider mb-1">Plan</h4>
                <p className="text-xs text-slate-300 bg-slate-950 p-3 rounded-lg border border-ui-dark-border/40 leading-relaxed min-h-[50px]">
                  {selectedNote.plan || <span className="italic text-slate-600">None</span>}
                </p>
              </div>
            </div>

            {/* Modal Footer */}
            <div className="p-4 border-t border-ui-dark-border bg-slate-950 flex justify-end">
              <button
                onClick={() => setSelectedNote(null)}
                className="px-4 py-2 bg-slate-900 hover:bg-slate-800 border border-ui-dark-border text-slate-300 font-semibold text-xs rounded-lg cursor-pointer"
              >
                Close
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
