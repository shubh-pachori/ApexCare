import React, { useState } from 'react';
import { useAppStore } from '../store/useAppStore';
import { Calendar, Clock, AlertTriangle, CheckCircle, Globe } from 'lucide-react';

export const AppointmentScheduler: React.FC = () => {
  const { bookAppointment } = useAppStore();
  const [selectedDate, setSelectedDate] = useState<string>('');
  const [selectedTime, setSelectedTime] = useState<string>('');
  const [timezone, setTimezone] = useState<string>('America/New_York');
  const [statusMsg, setStatusMsg] = useState<{ type: 'success' | 'error'; text: string } | null>(null);
  const [booking, setBooking] = useState(false);

  // Pre-seeded Doctor ID from ApplicationDbContextSeed
  const doctorId = "d0c00000-0000-0000-0000-000000000001"; 

  const timeSlots = [
    "09:00", "10:00", "11:00", "13:00", "14:00", "15:00", "16:00"
  ];

  const timezones = [
    { name: "Eastern Time (EST/EDT)", value: "America/New_York" },
    { name: "Pacific Time (PST/PDT)", value: "America/Los_Angeles" },
    { name: "London (GMT/BST)", value: "Europe/London" },
    { name: "UTC", value: "UTC" }
  ];

  const handleBook = async () => {
    if (!selectedDate || !selectedTime) {
      setStatusMsg({ type: 'error', text: 'Please select both date and time slot.' });
      return;
    }

    setBooking(true);
    setStatusMsg(null);

    // 1. Construct local DateTime string
    const localDateTimeStr = `${selectedDate}T${selectedTime}:00`;
    
    // 2. Parse date based on selected timezone
    // Note: In a production app, we would use luxon or date-fns-tz. 
    // Here we perform basic timezone translation to generate the correct UTC time.
    const localDate = new Date(localDateTimeStr);
    let offsetMinutes = 0;
    
    if (timezone === "America/New_York") offsetMinutes = 240; // Approx Eastern DST
    else if (timezone === "America/Los_Angeles") offsetMinutes = 480; // Approx Pacific DST
    else if (timezone === "Europe/London") offsetMinutes = -60; // Approx London DST
    
    // Convert local time to UTC by adding offset minutes
    const startUtc = new Date(localDate.getTime() + offsetMinutes * 60 * 1000);
    const endUtc = new Date(startUtc.getTime() + 30 * 60 * 1000); // 30 minute duration

    // 3. Book
    const error = await bookAppointment(doctorId, startUtc.toISOString(), endUtc.toISOString());
    setBooking(false);

    if (error) {
      setStatusMsg({ type: 'error', text: error });
    } else {
      setStatusMsg({ type: 'success', text: 'Appointment booked successfully!' });
      setSelectedTime('');
    }
  };

  return (
    <div className="bg-ui-dark-card border border-ui-dark-border rounded-xl p-6 shadow-2xl relative overflow-hidden">
      <div className="absolute top-0 left-0 w-full h-[3px] bg-gradient-to-r from-sky-500 to-indigo-500" />
      
      <h2 className="text-xl font-bold flex items-center gap-2 mb-6">
        <Calendar className="text-sky-400 w-5 h-5" />
        Schedule a Consultation
      </h2>

      {/* Timezone Selector */}
      <div className="mb-5">
        <label className="text-xs text-slate-400 font-semibold mb-2 block flex items-center gap-1">
          <Globe className="w-3.5 h-3.5 text-sky-400" />
          YOUR TIMEZONE
        </label>
        <select
          value={timezone}
          onChange={(e) => setTimezone(e.target.value)}
          className="w-full bg-slate-900 border border-ui-dark-border text-slate-200 rounded-lg p-2.5 text-sm focus:outline-none focus:border-sky-500 transition-colors"
        >
          {timezones.map(tz => (
            <option key={tz.value} value={tz.value}>{tz.name}</option>
          ))}
        </select>
      </div>

      {/* Date Input */}
      <div className="mb-5">
        <label className="text-xs text-slate-400 font-semibold mb-2 block">SELECT DATE</label>
        <input
          type="date"
          value={selectedDate}
          min={new Date().toISOString().split('T')[0]}
          onChange={(e) => setSelectedDate(e.target.value)}
          className="w-full bg-slate-900 border border-ui-dark-border text-slate-200 rounded-lg p-2.5 text-sm focus:outline-none focus:border-sky-500 transition-colors"
        />
      </div>

      {/* Time Slots */}
      <div className="mb-6">
        <label className="text-xs text-slate-400 font-semibold mb-3 block flex items-center gap-1">
          <Clock className="w-3.5 h-3.5 text-sky-400" />
          AVAILABLE SLOTS (Adjusted to local)
        </label>
        <div className="grid grid-cols-4 gap-2">
          {timeSlots.map(time => (
            <button
              key={time}
              type="button"
              onClick={() => setSelectedTime(time)}
              className={`p-2.5 rounded-lg text-xs font-semibold border transition-all ${
                selectedTime === time
                  ? 'bg-sky-500 border-sky-400 text-white shadow-[0_0_10px_rgba(56,189,248,0.4)]'
                  : 'bg-slate-900 border-ui-dark-border text-slate-300 hover:border-slate-500'
              }`}
            >
              {time}
            </button>
          ))}
        </div>
      </div>

      {/* Status messages */}
      {statusMsg && (
        <div className={`p-4 rounded-lg text-sm flex gap-2 items-start mb-5 border ${
          statusMsg.type === 'success' 
            ? 'bg-emerald-950/40 border-emerald-800 text-emerald-300' 
            : 'bg-rose-950/40 border-rose-800 text-rose-300'
        }`}>
          {statusMsg.type === 'success' ? (
            <CheckCircle className="w-5 h-5 shrink-0" />
          ) : (
            <AlertTriangle className="w-5 h-5 shrink-0" />
          )}
          <span>{statusMsg.text}</span>
        </div>
      )}

      {/* Booking button */}
      <button
        type="button"
        disabled={booking}
        onClick={handleBook}
        className="w-full py-3 px-4 bg-gradient-to-r from-sky-500 to-indigo-600 hover:from-sky-400 hover:to-indigo-500 text-white rounded-lg text-sm font-bold shadow-lg transition-all transform hover:-translate-y-0.5 active:translate-y-0 cursor-pointer disabled:opacity-50"
      >
        {booking ? 'Reserving Slot...' : 'Book Appointment Now'}
      </button>
    </div>
  );
};
