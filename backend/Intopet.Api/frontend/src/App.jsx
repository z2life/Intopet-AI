import { useCallback, useEffect, useRef, useState } from "react";
import { AudioLines, LogOut, Menu, VolumeX } from "lucide-react";
import { api } from "./api/client.js";
import { useSpeech } from "./hooks/useSpeech.js";
import AuthScreen from "./components/AuthScreen.jsx";
import Sidebar from "./components/Sidebar.jsx";
import ModeBar from "./components/ModeBar.jsx";
import ChatWindow from "./components/ChatWindow.jsx";
import Composer from "./components/Composer.jsx";

const LANGS = [
  { code: "en-US", label: "English" },
  { code: "ta-IN", label: "தமிழ்" },
  { code: "hi-IN", label: "हिन्दी" },
  { code: "ar-SA", label: "العربية" },
];

export default function App() {
  const [modes, setModes] = useState([]);
  const [sessions, setSessions] = useState([]);
  const [activeId, setActiveId] = useState(null);
  const [messages, setMessages] = useState([]);
  const [modeId, setModeId] = useState("general");
  const [draft, setDraft] = useState("");
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [showSplash, setShowSplash] = useState(true);
  const [user, setUser] = useState(null);
  const [authLoading, setAuthLoading] = useState(true);
  const [authError, setAuthError] = useState("");
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [lang, setLang] = useState("en-US");
  const [voiceMode, setVoiceMode] = useState(false);

  const speech = useSpeech(lang);
  const voiceRef = useRef(false);
  const sendRef = useRef(null);
  const tempId = useRef(-1);
  voiceRef.current = voiceMode;

  const currentMode = modes.find((m) => m.id === modeId);

  // ---- initial load
  useEffect(() => {
    const timer = window.setTimeout(() => setShowSplash(false), 1800);
    return () => window.clearTimeout(timer);
  }, []);

  const loadWorkspace = useCallback(async () => {
    const [availableModes, savedSessions] = await Promise.all([api.modes(), api.sessions()]);
    setModes(availableModes);
    setSessions(savedSessions);
  }, []);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const currentUser = await api.me();
        if (!active) return;
        setUser(currentUser);
        await loadWorkspace();
      } catch (e) {
        if (active && e.status !== 401) setAuthError(e.message);
      } finally {
        if (active) setAuthLoading(false);
      }
    })();
    return () => { active = false; };
  }, [loadWorkspace]);

  const handleAuthenticated = async (authenticatedUser) => {
    setAuthLoading(true);
    setAuthError("");
    setError("");
    setUser(authenticatedUser);
    try {
      await loadWorkspace();
    } catch (e) {
      setError(e.message);
    } finally {
      setAuthLoading(false);
    }
  };

  const signOut = async () => {
    try {
      await api.logout();
      setUser(null);
      setSessions([]);
      setMessages([]);
      setActiveId(null);
      setError("");
    } catch (e) {
      setError(e.message);
    }
  };

  const refreshSessions = useCallback(async () => {
    try { setSessions(await api.sessions()); } catch { /* ignore */ }
  }, []);

  // ---- voice helpers
  const listen = useCallback(() => {
    speech.startListening({
      onInterim: setDraft,
      onFinal: (text) => { if (voiceRef.current) sendRef.current?.(text); },
      onError: (msg) => { setError(msg); setVoiceMode(false); },
    });
  }, [speech.startListening]); // eslint-disable-line react-hooks/exhaustive-deps

  // ---- send message
  const send = useCallback(async (text) => {
    const content = text.trim();
    if (!content || loading) return;
    setError("");
    setDraft("");
    setMessages((prev) => [...prev, { id: tempId.current--, role: "user", content }]);
    setLoading(true);
    try {
      const res = await api.chat({ sessionId: activeId, message: content, mode: modeId });
      setActiveId(res.sessionId);
      setMessages((prev) => [...prev, res.reply]);
      refreshSessions();
      if (voiceRef.current) {
        speech.speak(res.reply.content, () => { if (voiceRef.current) listen(); });
      }
    } catch (e) {
      setError(e.message);
      if (voiceRef.current) setVoiceMode(false);
    } finally {
      setLoading(false);
    }
  }, [activeId, modeId, loading, refreshSessions, speech, listen]);
  sendRef.current = send;

  // ---- sessions
  const openSession = async (id) => {
    try {
      speech.stopSpeaking();
      const [msgs] = await Promise.all([api.messages(id)]);
      const s = sessions.find((x) => x.id === id);
      setActiveId(id);
      setMessages(msgs);
      if (s) setModeId(s.mode);
      setError("");
    } catch (e) { setError(e.message); }
  };

  const newChat = () => {
    speech.stopSpeaking();
    setActiveId(null);
    setMessages([]);
    setDraft("");
    setError("");
  };

  const removeSession = async (id) => {
    try {
      await api.deleteSession(id);
      if (id === activeId) newChat();
      refreshSessions();
    } catch (e) { setError(e.message); }
  };

  // ---- mic + voice mode
  const toggleMic = () => {
    if (speech.listening) return speech.stopListening();
    speech.stopSpeaking();
    speech.startListening({
      onInterim: setDraft,
      onFinal: (t) => { if (voiceRef.current) sendRef.current?.(t); else setDraft(t); },
      onError: setError,
    });
  };

  const toggleVoiceMode = () => {
    if (voiceMode) {
      setVoiceMode(false);
      speech.stopListening();
      speech.stopSpeaking();
    } else {
      setVoiceMode(true);
      voiceRef.current = true;
      listen();
    }
  };

  if (showSplash) {
    return (
      <div className="splash" role="status" aria-live="polite">
        <div className="splash-content">
          <div className="splash-mark" aria-hidden="true">I</div>
          <p className="splash-eyebrow">WELCOME TO</p>
          <h1>Intopet AI</h1>
          <p className="splash-tagline">Your intelligent companion</p>
          <div className="splash-credit">
            <span>Developed by</span>
            <strong>Coolman Innovations</strong>
            <small>Mohamed Alijas</small>
          </div>
          <div className="splash-dots" aria-hidden="true"><i /><i /><i /></div>
        </div>
      </div>
    );
  }

  if (authLoading) {
    return (
      <div className="auth-loading" role="status">
        <span className="splash-mark" aria-hidden="true">I</span>
        <span>Checking your secure session…</span>
      </div>
    );
  }

  if (!user) return <AuthScreen onAuthenticated={handleAuthenticated} serverError={authError} />;

  return (
    <div className="app">
      <Sidebar
        sessions={sessions}
        activeId={activeId}
        onSelect={openSession}
        onNew={newChat}
        onDelete={removeSession}
        open={sidebarOpen}
        onClose={() => setSidebarOpen(false)}
      />

      <main className="main">
        <header className="topbar">
          <button className="icon-btn menu" onClick={() => setSidebarOpen(true)} aria-label="Open menu">
            <Menu size={18} />
          </button>
          <ModeBar modes={modes} value={modeId} onChange={setModeId} />
          <div className="topbar-right">
            <div className="account-chip" title={user.email}>
              <span className="account-avatar" aria-hidden="true">{user.email.slice(0, 1).toUpperCase()}</span>
              <span className="account-email">{user.email}</span>
            </div>
            <select className="lang" value={lang} onChange={(e) => setLang(e.target.value)} aria-label="Voice language">
              {LANGS.map((l) => <option key={l.code} value={l.code}>{l.label}</option>)}
            </select>
            {speech.speaking && (
              <button className="pill" onClick={speech.stopSpeaking}><VolumeX size={14} /> Stop voice</button>
            )}
            <button className={`pill voice ${voiceMode ? "on" : ""}`} onClick={toggleVoiceMode} aria-pressed={voiceMode}>
              <AudioLines size={14} /> {voiceMode ? "Voice chat on" : "Voice chat"}
            </button>
            <button className="pill sign-out" onClick={signOut} aria-label="Sign out" title="Sign out">
              <LogOut size={14} /><span>Sign out</span>
            </button>
          </div>
        </header>

        <ChatWindow
          messages={messages}
          loading={loading}
          mode={currentMode}
          onStarter={send}
          onSpeak={(t) => speech.speak(t)}
        />

        {error && (
          <div className="error" role="alert">
            {error}
            <button onClick={() => setError("")} aria-label="Dismiss">×</button>
          </div>
        )}

        <Composer
          value={draft}
          onChange={setDraft}
          onSend={send}
          disabled={loading}
          listening={speech.listening}
          onMic={toggleMic}
          micSupported={speech.supportedSTT}
        />
      </main>
    </div>
  );
}
