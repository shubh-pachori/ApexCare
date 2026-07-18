import { create } from 'zustand';
import * as signalR from '@microsoft/signalr';

export interface User {
  id: string;
  email: string;
  fullName: string;
  role: 'Patient' | 'Doctor';
  timezone: string;
}

export interface Appointment {
  id: string;
  patientId: string;
  doctorId: string;
  patientName: string;
  doctorName: string;
  scheduledStartUtc: string;
  scheduledEndUtc: string;
  status: 'Scheduled' | 'InProgress' | 'Completed' | 'Cancelled';
  roomName: string;
  version: number;
}

export interface ClinicalNote {
  id: string;
  appointmentId: string;
  patientId: string;
  doctorId: string;
  subjective: string;
  objective: string;
  assessment: string;
  plan: string;
  transcriptText: string;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface MedicalDocument {
  id: string;
  patientId: string;
  fileName: string;
  s3Key: string;
  contentType: string;
  uploadedAtUtc: string;
}

interface AppState {
  // Auth state
  user: User | null;
  token: string | null;
  
  // Data state
  appointments: Appointment[];
  activeAppointment: Appointment | null;
  activeNotes: ClinicalNote | null;
  documents: MedicalDocument[];
  searchResults: ClinicalNote[];
  
  // Call / WebRTC State
  callStatus: 'Disconnected' | 'WaitingRoom' | 'Connected' | 'Ended';
  videoMuted: boolean;
  audioMuted: boolean;
  participants: { name: string; role: string }[];
  
  // SignalR
  connection: signalR.HubConnection | null;

  // Actions
  login: (email: string) => Promise<boolean>;
  logout: () => void;
  fetchAppointments: () => Promise<void>;
  bookAppointment: (doctorId: string, startUtc: string, endUtc: string) => Promise<string | null>;
  cancelAppointment: (id: string) => Promise<void>;
  
  // Consultation
  startConsultation: (appointment: Appointment) => Promise<void>;
  endConsultation: () => Promise<void>;
  updateNotes: (subjective: string, objective: string, assessment: string, plan: string) => Promise<void>;
  generateSoapNote: (audioKey: string) => Promise<void>;
  
  // Documents
  fetchDocuments: (patientId: string) => Promise<void>;
  uploadDocument: (patientId: string, file: File) => Promise<void>;
  downloadDocument: (documentId: string) => Promise<string | null>;
  
  // Search
  searchHistory: (query: string) => Promise<void>;
}

const API_BASE = 'http://localhost:5000/api';

export const useAppStore = create<AppState>((set, get) => ({
  user: null,
  token: null,
  appointments: [],
  activeAppointment: null,
  activeNotes: null,
  documents: [],
  searchResults: [],
  callStatus: 'Disconnected',
  videoMuted: false,
  audioMuted: false,
  participants: [],
  connection: null,

  login: async (email: string) => {
    try {
      const res = await fetch(`${API_BASE}/auth/mock-login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email })
      });
      if (!res.ok) return false;
      const data = await res.json();
      
      set({ user: data.user, token: data.token });
      
      // Initialize SignalR Hub Connection
      const connection = new signalR.HubConnectionBuilder()
        .withUrl('http://localhost:5000/hubs/consultation', {
          accessTokenFactory: () => data.token
        })
        .withAutomaticReconnect()
        .build();

      // Listen for Live Note updates (collaborative edit)
      connection.on('ReceiveNoteUpdate', (subjective, objective, assessment, plan) => {
        set((state) => ({
          activeNotes: state.activeNotes 
            ? { ...state.activeNotes, subjective, objective, assessment, plan }
            : null
        }));
      });

      // Listen for participant entries / exits
      connection.on('ReceiveCallState', (status, participantName, role) => {
        if (status === 'ParticipantJoined') {
          set((state) => ({
            participants: [...state.participants.filter(p => p.name !== participantName), { name: participantName, role }],
            callStatus: state.callStatus === 'WaitingRoom' && role === 'Doctor' ? 'Connected' : state.callStatus
          }));
        } else if (status === 'ParticipantLeft') {
          set((state) => ({
            participants: state.participants.filter(p => p.name !== participantName)
          }));
        }
      });

      await connection.start();
      set({ connection });

      await get().fetchAppointments();
      return true;
    } catch (err) {
      console.error('Login error:', err);
      return false;
    }
  },

  logout: () => {
    const { connection } = get();
    if (connection) {
      connection.stop();
    }
    set({
      user: null,
      token: null,
      appointments: [],
      activeAppointment: null,
      activeNotes: null,
      documents: [],
      searchResults: [],
      callStatus: 'Disconnected',
      connection: null,
      participants: []
    });
  },

  fetchAppointments: async () => {
    const { token } = get();
    if (!token) return;
    try {
      const res = await fetch(`${API_BASE}/appointments`, {
        headers: { Authorization: `Bearer ${token}` }
      });
      if (res.ok) {
        const data = await res.json();
        set({ appointments: data });
      }
    } catch (err) {
      console.error('Fetch appointments failed:', err);
    }
  },

  bookAppointment: async (doctorId: string, startUtc: string, endUtc: string) => {
    const { token } = get();
    if (!token) return 'Auth token missing';
    try {
      const res = await fetch(`${API_BASE}/appointments`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({ doctorId, scheduledStartUtc: startUtc, scheduledEndUtc: endUtc })
      });
      if (res.status === 409) {
        const errData = await res.json();
        return errData.message || 'Overlap conflict detected.';
      }
      if (!res.ok) {
        return 'Booking failed due to an unexpected error.';
      }
      await get().fetchAppointments();
      return null; // Success
    } catch (err) {
      console.error('Booking failed:', err);
      return 'Server unreachable.';
    }
  },

  cancelAppointment: async (id: string) => {
    const { token } = get();
    if (!token) return;
    try {
      const res = await fetch(`${API_BASE}/appointments/${id}/cancel`, {
        method: 'PUT',
        headers: { Authorization: `Bearer ${token}` }
      });
      if (res.ok) {
        await get().fetchAppointments();
      }
    } catch (err) {
      console.error('Cancel appointment failed:', err);
    }
  },

  startConsultation: async (appointment: Appointment) => {
    const { token, connection } = get();
    if (!token) return;
    try {
      // 1. Fetch existing notes
      const res = await fetch(`${API_BASE}/consultations/${appointment.id}/notes`, {
        headers: { Authorization: `Bearer ${token}` }
      });
      let notes = null;
      if (res.ok) {
        notes = await res.json();
      }
      
      set({ 
        activeAppointment: appointment, 
        activeNotes: notes, 
        callStatus: 'WaitingRoom',
        participants: []
      });

      // 2. Join SignalR Room
      if (connection) {
        await connection.invoke('JoinRoom', appointment.id);
      }
    } catch (err) {
      console.error('Start consultation failed:', err);
    }
  },

  endConsultation: async () => {
    const { token, activeAppointment, connection } = get();
    if (!token || !activeAppointment) return;
    try {
      // 1. Leave SignalR room
      if (connection) {
        await connection.invoke('LeaveRoom', activeAppointment.id);
      }
      
      set({ 
        activeAppointment: null, 
        activeNotes: null, 
        callStatus: 'Disconnected',
        participants: []
      });
      
      await get().fetchAppointments();
    } catch (err) {
      console.error('End consultation failed:', err);
    }
  },

  updateNotes: async (subjective: string, objective: string, assessment: string, plan: string) => {
    const { token, activeAppointment } = get();
    if (!token || !activeAppointment) return;
    try {
      const res = await fetch(`${API_BASE}/consultations/${activeAppointment.id}/notes`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({ subjective, objective, assessment, plan })
      });
      if (res.ok) {
        const data = await res.json();
        set({ activeNotes: data });
      }
    } catch (err) {
      console.error('Update notes failed:', err);
    }
  },

  generateSoapNote: async (audioKey: string) => {
    const { token, activeAppointment } = get();
    if (!token || !activeAppointment) return;
    try {
      const res = await fetch(`${API_BASE}/consultations/${activeAppointment.id}/generate-soap`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({ audioS3Key: audioKey })
      });
      if (res.ok) {
        const data = await res.json();
        set({ activeNotes: data });
      }
    } catch (err) {
      console.error('AI SOAP generation failed:', err);
    }
  },

  fetchDocuments: async (patientId: string) => {
    const { token } = get();
    if (!token) return;
    try {
      const res = await fetch(`${API_BASE}/documents/patient/${patientId}`, {
        headers: { Authorization: `Bearer ${token}` }
      });
      if (res.ok) {
        const data = await res.json();
        set({ documents: data });
      }
    } catch (err) {
      console.error('Fetch documents failed:', err);
    }
  },

  uploadDocument: async (patientId: string, file: File) => {
    const { token } = get();
    if (!token) return;
    try {
      // 1. Request presigned upload URL
      const presignedRes = await fetch(`${API_BASE}/documents/upload-url`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({ fileName: file.name, contentType: file.type })
      });
      if (!presignedRes.ok) throw new Error('Could not get upload URL');
      const { uploadUrl, s3Key } = await presignedRes.json();

      // 2. Perform the upload (sends to local mock endpoint or AWS S3 direct)
      const formData = new FormData();
      formData.append('file', file);
      
      const uploadRes = await fetch(uploadUrl, {
        method: 'POST',
        body: formData
      });
      if (!uploadRes.ok) throw new Error('File upload transit failed');

      // 3. Register document in database
      const registerRes = await fetch(`${API_BASE}/documents`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({
          patientId,
          fileName: file.name,
          s3Key,
          contentType: file.type
        })
      });
      if (registerRes.ok) {
        await get().fetchDocuments(patientId);
      }
    } catch (err) {
      console.error('Upload document failed:', err);
    }
  },

  downloadDocument: async (documentId: string) => {
    const { token } = get();
    if (!token) return null;
    try {
      const res = await fetch(`${API_BASE}/documents/${documentId}/download-url`, {
        headers: { Authorization: `Bearer ${token}` }
      });
      if (res.ok) {
        const { downloadUrl } = await res.json();
        return downloadUrl;
      }
      return null;
    } catch (err) {
      console.error('Download document request failed:', err);
      return null;
    }
  },

  searchHistory: async (query: string) => {
    const { token } = get();
    if (!token) return;
    try {
      const res = await fetch(`${API_BASE}/search/history?q=${encodeURIComponent(query)}`, {
        headers: { Authorization: `Bearer ${token}` }
      });
      if (res.ok) {
        const data = await res.json();
        set({ searchResults: data });
      }
    } catch (err) {
      console.error('Search query failed:', err);
    }
  }
}));
