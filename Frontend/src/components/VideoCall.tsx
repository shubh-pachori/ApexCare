import React, { useState } from 'react';
import { useAppStore } from '../store/useAppStore';
import { Video, VideoOff, Mic, MicOff, PhoneOff, Upload, FileText, Download, ShieldCheck } from 'lucide-react';

export const VideoCall: React.FC = () => {
  const { 
    activeAppointment, 
    participants,
    user,
    documents,
    endConsultation,
    uploadDocument,
    downloadDocument,
    fetchDocuments
  } = useAppStore();

  const [localVideo, setLocalVideo] = useState(true);
  const [localAudio, setLocalAudio] = useState(true);
  const [fileToUpload, setFileToUpload] = useState<File | null>(null);
  const [uploading, setUploading] = useState(false);

  React.useEffect(() => {
    if (activeAppointment) {
      fetchDocuments(activeAppointment.patientId);
    }
  }, [activeAppointment]);

  const handleFileUpload = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!fileToUpload || !activeAppointment) return;

    setUploading(true);
    await uploadDocument(activeAppointment.patientId, fileToUpload);
    setFileToUpload(null);
    setUploading(false);
  };

  const handleDownload = async (docId: string, fileName: string) => {
    const url = await downloadDocument(docId);
    if (url) {
      const a = document.createElement('a');
      a.href = url;
      a.download = fileName;
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
    }
  };

  const partnerRole = user?.role === 'Doctor' ? 'Patient' : 'Doctor';
  const hasConnectedPartner = participants.some(p => p.role === partnerRole);

  return (
    <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 h-full">
      {/* Video streams */}
      <div className="lg:col-span-2 flex flex-col bg-ui-dark-card border border-ui-dark-border rounded-xl overflow-hidden shadow-2xl relative">
        <div className="flex-1 min-h-[400px] bg-slate-950 p-6 flex flex-col md:flex-row gap-4 relative">
          
          {/* Main Feed (Consulting Partner) */}
          <div className="flex-1 bg-slate-900 border border-slate-800 rounded-lg flex items-center justify-center relative overflow-hidden">
            {hasConnectedPartner ? (
              <div className="w-full h-full flex flex-col justify-between p-4 bg-gradient-to-br from-slate-900 via-slate-950 to-sky-950">
                <div className="flex justify-between items-center z-10">
                  <span className="px-3 py-1 rounded bg-black/60 text-xs font-bold border border-sky-500/30 text-sky-400">
                    LIVE
                  </span>
                  <span className="text-xs bg-black/40 px-2 py-1 rounded text-slate-300">
                    Secure WebRTC peer stream
                  </span>
                </div>
                
                {/* Virtual Pulse Soundwave Animation */}
                <div className="flex-1 flex items-center justify-center gap-1.5 h-16">
                  <span className="w-1.5 h-10 bg-sky-400 rounded-full animate-bounce" style={{ animationDelay: '0.1s' }} />
                  <span className="w-1.5 h-16 bg-sky-300 rounded-full animate-bounce" style={{ animationDelay: '0.3s' }} />
                  <span className="w-1.5 h-20 bg-sky-400 rounded-full animate-bounce" style={{ animationDelay: '0.5s' }} />
                  <span className="w-1.5 h-12 bg-indigo-400 rounded-full animate-bounce" style={{ animationDelay: '0.2s' }} />
                  <span className="w-1.5 h-6 bg-sky-400 rounded-full animate-bounce" style={{ animationDelay: '0.4s' }} />
                </div>

                <div className="text-sm font-semibold text-white drop-shadow-md z-10">
                  {user?.role === 'Doctor' ? 'John Doe (Patient)' : 'Dr. Jane Smith (Doctor)'}
                </div>
              </div>
            ) : (
              <div className="text-center p-6">
                <div className="w-16 h-16 mx-auto rounded-full bg-slate-800/80 border border-dashed border-slate-600 flex items-center justify-center mb-4">
                  <span className="w-3 h-3 rounded-full bg-amber-500 animate-ping" />
                </div>
                <h3 className="text-sm font-bold text-slate-300">Waiting for {partnerRole} to enter...</h3>
                <p className="text-xs text-slate-500 mt-1">Consultation room is active. Connection encrypted.</p>
              </div>
            )}
          </div>

          {/* Self Feed (Thumbnail) */}
          <div className="w-full md:w-[180px] h-[135px] md:h-auto bg-slate-900 border border-slate-700/60 rounded-lg flex items-center justify-center md:absolute md:bottom-4 md:right-4 overflow-hidden shadow-2xl">
            {localVideo ? (
              <div className="w-full h-full flex flex-col justify-between p-2.5 bg-gradient-to-tr from-slate-900 to-indigo-950/80">
                <span className="text-[10px] bg-black/60 px-1.5 py-0.5 rounded text-slate-300 w-fit">
                  You
                </span>
                {!localAudio && (
                  <MicOff className="w-4 h-4 text-rose-500 absolute top-2.5 right-2.5 bg-black/40 p-0.5 rounded-full" />
                )}
                <div className="h-6 flex items-center gap-1 justify-center">
                  <span className="w-1 h-3 bg-indigo-500 rounded-full animate-pulse" />
                  <span className="w-1 h-5 bg-indigo-400 rounded-full animate-pulse" />
                  <span className="w-1 h-2 bg-indigo-500 rounded-full animate-pulse" />
                </div>
                <div className="text-[10px] text-slate-400 font-semibold">{user?.fullName}</div>
              </div>
            ) : (
              <div className="text-center p-4">
                <VideoOff className="w-6 h-6 text-slate-600 mx-auto mb-1" />
                <span className="text-[10px] text-slate-500">Camera Off</span>
              </div>
            )}
          </div>
        </div>

        {/* Video Control Bar */}
        <div className="bg-slate-950 p-4 border-t border-ui-dark-border flex justify-between items-center">
          <div className="flex gap-2">
            <button
              onClick={() => setLocalVideo(!localVideo)}
              className={`p-3 rounded-lg border transition-all cursor-pointer ${
                localVideo 
                  ? 'bg-slate-900 border-ui-dark-border text-slate-300 hover:border-slate-500' 
                  : 'bg-rose-950/50 border-rose-900 text-rose-400 hover:bg-rose-900/60'
              }`}
            >
              {localVideo ? <Video className="w-5 h-5" /> : <VideoOff className="w-5 h-5" />}
            </button>
            <button
              onClick={() => setLocalAudio(!localAudio)}
              className={`p-3 rounded-lg border transition-all cursor-pointer ${
                localAudio 
                  ? 'bg-slate-900 border-ui-dark-border text-slate-300 hover:border-slate-500' 
                  : 'bg-rose-950/50 border-rose-900 text-rose-400 hover:bg-rose-900/60'
              }`}
            >
              {localAudio ? <Mic className="w-5 h-5" /> : <MicOff className="w-5 h-5" />}
            </button>
          </div>

          <div className="flex items-center gap-1.5 text-xs text-emerald-400 font-semibold px-3 py-1 bg-emerald-950/50 border border-emerald-800/40 rounded-full">
            <ShieldCheck className="w-3.5 h-3.5" />
            HIPAA COMPLIANT
          </div>

          <button
            onClick={endConsultation}
            className="flex items-center gap-2 px-5 py-2.5 bg-rose-600 hover:bg-rose-500 text-white rounded-lg text-sm font-bold shadow-lg transition-all transform hover:-translate-y-0.5 active:translate-y-0 cursor-pointer"
          >
            <PhoneOff className="w-4 h-4" />
            End Call
          </button>
        </div>
      </div>

      {/* S3 File Sharing Panel */}
      <div className="bg-ui-dark-card border border-ui-dark-border rounded-xl p-5 flex flex-col shadow-2xl h-full max-h-[500px] lg:max-h-none overflow-hidden">
        <h2 className="text-lg font-bold flex items-center gap-2 mb-4">
          <Upload className="text-sky-400 w-5 h-5" />
          Consultation Vault
        </h2>
        
        {/* File upload form */}
        <form onSubmit={handleFileUpload} className="mb-5 pb-5 border-b border-ui-dark-border">
          <div className="bg-slate-950 border border-dashed border-ui-dark-border rounded-lg p-4 text-center hover:border-sky-500/50 transition-colors relative">
            <input
              type="file"
              onChange={(e) => setFileToUpload(e.target.files?.[0] || null)}
              className="absolute inset-0 w-full h-full opacity-0 cursor-pointer"
            />
            <Upload className="w-7 h-7 text-slate-500 mx-auto mb-2" />
            <span className="text-xs text-slate-300 font-semibold block">
              {fileToUpload ? fileToUpload.name : 'Select clinical document'}
            </span>
            <span className="text-[10px] text-slate-500 block mt-1">Prescription, Report, PDF</span>
          </div>

          {fileToUpload && (
            <button
              type="submit"
              disabled={uploading}
              className="w-full mt-3 py-2 bg-sky-500 hover:bg-sky-400 text-white font-bold text-xs rounded-lg transition-all cursor-pointer disabled:opacity-50"
            >
              {uploading ? 'Uploading securely...' : 'Upload securely to S3'}
            </button>
          )}
        </form>

        {/* List of files */}
        <div className="flex-1 overflow-y-auto custom-scrollbar">
          <label className="text-[10px] text-slate-400 font-bold tracking-wider mb-2 block uppercase">SHARED DOCUMENTS</label>
          {documents.length === 0 ? (
            <p className="text-xs text-slate-500 italic mt-2 text-center">No documents shared yet.</p>
          ) : (
            <div className="space-y-2">
              {documents.map((doc) => (
                <div key={doc.id} className="p-3 bg-slate-950 border border-ui-dark-border/40 rounded-lg flex items-center justify-between gap-3 hover:border-sky-500/30 transition-colors">
                  <div className="flex items-center gap-2 min-w-0">
                    <FileText className="w-4 h-4 text-indigo-400 shrink-0" />
                    <div className="min-w-0">
                      <p className="text-xs font-semibold text-slate-200 truncate">{doc.fileName}</p>
                      <p className="text-[9px] text-slate-500">{new Date(doc.uploadedAtUtc).toLocaleDateString()}</p>
                    </div>
                  </div>
                  <button
                    onClick={() => handleDownload(doc.id, doc.fileName)}
                    className="p-1.5 rounded bg-slate-900 border border-ui-dark-border text-sky-400 hover:text-sky-300 hover:border-slate-500 transition-all cursor-pointer"
                    title="Download via S3 presigned URL"
                  >
                    <Download className="w-3.5 h-3.5" />
                  </button>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
