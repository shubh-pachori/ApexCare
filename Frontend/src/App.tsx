import { useAppStore } from './store/useAppStore';
import { Login } from './views/Login';
import { Dashboard } from './views/Dashboard';
import { ConsultationRoom } from './views/ConsultationRoom';

function App() {
  const { token, activeAppointment } = useAppStore();

  if (!token) {
    return <Login />;
  }

  if (activeAppointment) {
    return <ConsultationRoom />;
  }

  return <Dashboard />;
}

export default App;
