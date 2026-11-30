import { useCallback, useEffect, useRef, useState } from "react";
import { AudioLines, Code2, GraduationCap, LogOut, Menu, Search, Settings2, VolumeX } from "lucide-react";
import { api } from "./api/client.js";
import { useSpeech } from "./hooks/useSpeech.js";
import { localizeError, localizeMode, t } from "./i18n.js";
import AuthScreen from "./components/AuthScreen.jsx";
import Sidebar from "./components/Sidebar.jsx";
import ModeBar from "./components/ModeBar.jsx";
import ChatWindow from "./components/ChatWindow.jsx";
import Composer from "./components/Composer.jsx";
import CompilerPanel from "./components/CompilerPanel.jsx";
import PracticeCenter from "./components/PracticeCenter.jsx";
import SearchPanel from "./components/SearchPanel.jsx";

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
  const [resetLink, setResetLink] = useState(() => new URLSearchParams(window.location.search).has("resetToken"));
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [lang, setLang] = useState("en-US");
  const [uiLanguage, setUiLanguage] = useState(() => localStorage.getItem("intopet.uiLanguage") === "ta" ? "ta" : "en");
  const [showCompiler, setShowCompiler] = useState(false);
  const [showPractice, setShowPractice] = useState(false);
  const [showSearch, setShowSearch] = useState(false);
  const [webSearch, setWebSearch] = useState(false);
  const [initialChallengeSlug, setInitialChallengeSlug] = useState("");
  const [practiceNavigationKey, setPracticeNavigationKey] = useState(0);
  const [voiceMode, setVoiceMode] = useState(false);

  const translate = (key) => t(uiLanguage, key);
  const speech = useSpeech(lang);
  const voiceRef = useRef(false);
  const sendRef = useRef(null);
  const tempId = useRef(-1);
  voiceRef.current = voiceMode;

  const localizedModes = modes.map((mode) => localizeMode(mode, uiLanguage));
  const currentMode = localizedModes.find((m) => m.id === modeId);

  useEffect(() => {
    localStorage.setItem("intopet.uiLanguage", uiLanguage);
    document.documentElement.lang = uiLanguage;
  }, [uiLanguage]);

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
    if (resetLink) {
      setAuthLoading(false);
      return;
    }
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
  }, [loadWorkspace, resetLink]);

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
      onError: (msg) => { setError(localizeError(msg, uiLanguage)); setVoiceMode(false); },
    });
  }, [speech.startListening, uiLanguage]);

  // ---- send message
  const send = useCallback(async (text, options = {}) => {
    const content = text.trim();
    if (!content || loading) return;
    const requestMode = options.mode || modeId;
    const sessionId = options.newSession ? null : activeId;
    const searchWeb = options.searchWeb ?? webSearch;
    setError("");
    setDraft("");
    setMessages((prev) => [...prev, { id: tempId.current--, role: "user", content }]);
    setLoading(true);
    try {
      const res = await api.chat({
        sessionId,
        message: content,
        mode: requestMode,
        language: uiLanguage,
        searchWeb,
      });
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
  }, [activeId, modeId, webSearch, loading, refreshSessions, speech, listen, uiLanguage]);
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
      onError: (msg) => setError(localizeError(msg, uiLanguage)),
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

  const startInterview = (prompt) => {
    setShowPractice(false);
    setShowCompiler(false);
    setModeId("interview");
    setActiveId(null);
    setMessages([]);
    setDraft("");
    setWebSearch(false);
    sendRef.current?.(prompt, { mode: "interview", newSession: true, searchWeb: false });
  };

  const openSearchSession = async (id) => {
    setShowSearch(false);
    setShowPractice(false);
    setShowCompiler(false);
    await openSession(id);
  };

  const openSearchChallenge = (slug) => {
    setShowSearch(false);
    setShowCompiler(false);
    setInitialChallengeSlug(slug);
    setPracticeNavigationKey((value) => value + 1);
    setShowPractice(true);
  };

  const askWithWebSearch = (query) => {
    setShowSearch(false);
    setShowPractice(false);
    setShowCompiler(false);
    setWebSearch(true);
    sendRef.current?.(query, { searchWeb: true });
  };

  if (showSplash) {
    return (
      <div className="splash" role="status" aria-live="polite">
        <div className="splash-content">
          <div className="splash-mark" aria-hidden="true">I</div>
          <p className="splash-eyebrow">{translate("welcomeTo")}</p>
          <h1>Intopet AI</h1>
          <p className="splash-tagline">{translate("tagline")}</p>
          <div className="splash-credit">
            <span>{translate("developedBy")}</span>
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
        <span>{translate("checkingSession")}</span>
      </div>
    );
  }

  if (!user || resetLink) return (
    <AuthScreen
      onAuthenticated={handleAuthenticated}
      serverError={localizeError(authError, uiLanguage)}
      language={uiLanguage}
      onLanguageChange={setUiLanguage}
      onResetComplete={() => setResetLink(false)}
    />
  );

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
        t={translate}
      />

      <main className="main">
        <header className="topbar">
          <div className="topbar-main">
            <button className="icon-btn menu" onClick={() => setSidebarOpen(true)} aria-label={translate("openMenu")}>
              <Menu size={18} />
            </button>
            <ModeBar modes={localizedModes} value={modeId} onChange={setModeId} t={translate} />
          </div>
          <div className="topbar-right">
            <button
              className="pill tool-pill"
              onClick={() => { setShowCompiler((value) => !value); setShowPractice(false); }}
              aria-pressed={showCompiler}
              aria-label={translate(showCompiler ? "chat" : "compiler")}
            >
              <Code2 size={14} /><span>{translate(showCompiler ? "chat" : "compiler")}</span>
            </button>
            <button
              className="pill tool-pill"
              onClick={() => { setShowPractice((value) => !value); setShowCompiler(false); }}
              aria-pressed={showPractice}
              aria-label={translate("practice")}
            >
              <GraduationCap size={15} /><span>{translate("practice")}</span>
            </button>
            <button className="pill tool-pill search-trigger" onClick={() => setShowSearch(true)} aria-label={translate("search")} title={translate("search")}>
              <Search size={15} /><span>{translate("search")}</span>
            </button>
            <details className="preferences">
              <summary className="pill preferences-trigger">
                <Settings2 size={15} /><span>{translate("settings")}</span>
              </summary>
              <div className="preferences-menu" aria-label={translate("settings")}>
                <label className="preferences-field">
                  <span>{translate("language")}</span>
                  <select className="lang" value={uiLanguage} onChange={(event) => setUiLanguage(event.target.value)}>
                    <option value="en">English</option>
                    <option value="ta">தமிழ்</option>
                  </select>
                </label>
                <label className="preferences-field">
                  <span>{translate("voiceLanguage")}</span>
                  <select className="lang" value={lang} onChange={(event) => setLang(event.target.value)}>
                    {LANGS.map((item) => <option key={item.code} value={item.code}>{item.label}</option>)}
                  </select>
                </label>
                <div className="preferences-account">
                  <span className="account-avatar" aria-hidden="true">{user.email.slice(0, 1).toUpperCase()}</span>
                  <span title={user.email}>{user.email}</span>
                </div>
                <div className="preferences-actions">
                  <button className={`pill voice ${voiceMode ? "on" : ""}`} onClick={toggleVoiceMode} aria-pressed={voiceMode}>
                    <AudioLines size={14} /> {voiceMode ? translate("voiceChatOn") : translate("voiceChat")}
                  </button>
                  {speech.speaking && (
                    <button className="pill" onClick={speech.stopSpeaking}>
                      <VolumeX size={14} /> {translate("stopVoice")}
                    </button>
                  )}
                  <button className="pill sign-out" onClick={signOut} aria-label={translate("signOut")}>
                    <LogOut size={14} /><span>{translate("signOut")}</span>
                  </button>
                </div>
              </div>
            </details>
          </div>
        </header>

        {error && (
          <div className="error" role="alert">
            {localizeError(error, uiLanguage)}
            <button onClick={() => setError("")} aria-label={translate("dismiss")}>×</button>
          </div>
        )}

        {showPractice ? (
          <PracticeCenter
            key={practiceNavigationKey}
            language={uiLanguage}
            onStartInterview={startInterview}
            onError={setError}
            initialChallengeSlug={initialChallengeSlug}
          />
        ) : showCompiler ? (
          <CompilerPanel language={uiLanguage} />
        ) : (
          <>
            <ChatWindow
              messages={messages}
              loading={loading}
              mode={currentMode}
              onStarter={send}
              onSpeak={(text) => speech.speak(text)}
              t={translate}
              language={uiLanguage}
            />

            <Composer
              value={draft}
              onChange={setDraft}
              onSend={send}
              disabled={loading}
              listening={speech.listening}
              onMic={toggleMic}
              micSupported={speech.supportedSTT}
              webSearch={webSearch}
              onToggleWebSearch={() => setWebSearch((value) => !value)}
              t={translate}
            />
          </>
        )}
      </main>
      {showSearch && (
        <SearchPanel
          language={uiLanguage}
          onClose={() => setShowSearch(false)}
          onOpenSession={openSearchSession}
          onOpenChallenge={openSearchChallenge}
          onAskWeb={askWithWebSearch}
        />
      )}
    </div>
  );
}
