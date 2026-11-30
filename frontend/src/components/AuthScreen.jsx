import { useState } from "react";
import { ArrowRight, LockKeyhole, Mail, Sparkles } from "lucide-react";
import { api } from "../api/client.js";
import { localizeError, t } from "../i18n.js";

export default function AuthScreen({
  onAuthenticated,
  serverError,
  language,
  onLanguageChange,
  onResetComplete,
}) {
  const search = new URLSearchParams(window.location.search);
  const [view, setView] = useState(search.has("resetToken") ? "reset" : "login");
  const [resetToken] = useState(search.get("resetToken") || "");
  const [email, setEmail] = useState(search.get("email") || "");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [busy, setBusy] = useState(false);
  const isRegister = view === "register";
  const needsPassword = ["login", "register", "reset"].includes(view);
  const tr = (key) => t(language, key);

  const changeView = (nextView) => {
    setView(nextView);
    setError("");
    setNotice("");
    setPassword("");
    setConfirmPassword("");
  };

  const submit = async (event) => {
    event.preventDefault();
    setError("");
    setNotice("");
    setBusy(true);
    try {
      if (view === "login" || view === "register") {
        const user = view === "register"
          ? await api.register({ email, password })
          : await api.login({ email, password });
        await onAuthenticated(user);
      } else if (view === "forgot") {
        await api.requestPasswordReset({ email });
        setNotice(tr("resetSent"));
        setView("login");
      } else {
        if (password !== confirmPassword) {
          setError(tr("passwordsDoNotMatch"));
          return;
        }
        await api.completePasswordReset({ email, token: resetToken, newPassword: password });
        window.history.replaceState({}, "", window.location.pathname);
        onResetComplete();
        setNotice(tr("resetComplete"));
        changeView("login");
        setNotice(tr("resetComplete"));
      }
    } catch (e) {
      setError(localizeError(e.message, language));
    } finally {
      setBusy(false);
    }
  };

  const heading = {
    login: [tr("welcomeBack"), tr("loginIntro")],
    register: [tr("createAccount"), tr("createIntro")],
    forgot: [tr("forgotPassword"), tr("forgotIntro")],
    reset: [tr("resetPassword"), tr("resetIntro")],
  }[view];

  const submitLabel = view === "login" ? tr("signIn")
    : view === "register" ? tr("createAccount")
      : view === "forgot" ? tr("sendResetLink")
        : tr("resetPassword");

  return (
    <main className="auth-screen">
      <div className="auth-glow auth-glow-one" aria-hidden="true" />
      <div className="auth-glow auth-glow-two" aria-hidden="true" />
      <section className="auth-card" aria-labelledby="auth-title">
        <div className="auth-card-top">
          <div className="auth-brand">
            <span className="auth-brand-mark" aria-hidden="true">i</span>
            <span>Intopet AI</span>
          </div>
          <label className="language-control">
            <span className="sr-only">{tr("language")}</span>
            <select value={language} onChange={(event) => onLanguageChange(event.target.value)} aria-label={tr("language")}>
              <option value="en">English</option>
              <option value="ta">தமிழ்</option>
            </select>
          </label>
        </div>

        <div className="auth-heading">
          <span className="auth-kicker"><Sparkles size={13} /> {tr("signInKicker")}</span>
          <h1 id="auth-title">{heading[0]}</h1>
          <p>{heading[1]}</p>
        </div>

        {(error || serverError) && (
          <p className="auth-alert" role="alert">{error || serverError}</p>
        )}
        {notice && <p className="auth-notice" role="status">{notice}</p>}

        <form className="auth-form" onSubmit={submit}>
          <label htmlFor="auth-email">{tr("email")}</label>
          <div className="auth-input-wrap">
            <Mail size={17} aria-hidden="true" />
            <input
              id="auth-email"
              type="email"
              autoComplete="email"
              placeholder="you@example.com"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              maxLength={254}
              required
            />
          </div>

          {needsPassword && (
            <>
              <div className="auth-password-label">
                <label htmlFor="auth-password">{view === "reset" ? tr("newPassword") : tr("password")}</label>
                {(isRegister || view === "reset") && <span>{tr("passwordMin")}</span>}
              </div>
              <div className="auth-input-wrap">
                <LockKeyhole size={17} aria-hidden="true" />
                <input
                  id="auth-password"
                  type="password"
                  autoComplete={isRegister || view === "reset" ? "new-password" : "current-password"}
                  placeholder={isRegister ? tr("createPassword") : view === "reset" ? tr("newPassword") : tr("enterPassword")}
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  minLength={isRegister || view === "reset" ? 12 : undefined}
                  maxLength={128}
                  required
                />
              </div>
            </>
          )}

          {view === "reset" && (
            <>
              <div className="auth-password-label">
                <label htmlFor="auth-confirm-password">{tr("confirmPassword")}</label>
              </div>
              <div className="auth-input-wrap">
                <LockKeyhole size={17} aria-hidden="true" />
                <input
                  id="auth-confirm-password"
                  type="password"
                  autoComplete="new-password"
                  placeholder={tr("confirmPassword")}
                  value={confirmPassword}
                  onChange={(event) => setConfirmPassword(event.target.value)}
                  minLength={12}
                  maxLength={128}
                  required
                />
              </div>
            </>
          )}

          {view === "login" && (
            <button className="auth-inline-link" type="button" onClick={() => changeView("forgot")}>
              {tr("forgotPassword")}
            </button>
          )}

          <button className="auth-submit" type="submit" disabled={busy}>
            {busy ? tr("pleaseWait") : submitLabel}
            {!busy && <ArrowRight size={17} aria-hidden="true" />}
          </button>
        </form>

        <p className="auth-switch">
          {view === "register" ? tr("alreadyAccount") : tr("newUser")}
          <button type="button" onClick={() => changeView(view === "register" ? "login" : "register")}>
            {view === "register" ? tr("signIn") : tr("createAccount")}
          </button>
        </p>
        {view !== "login" && (
          <p className="auth-switch auth-secondary-switch">
            <button type="button" onClick={() => changeView("login")}>{tr("backToSignIn")}</button>
          </p>
        )}

        <div className="auth-credit">
          <span>{tr("developedBy")}</span>
          <strong>Coolman Innovations</strong>
          <small>Mohamed Alijas</small>
        </div>
      </section>
    </main>
  );
}
