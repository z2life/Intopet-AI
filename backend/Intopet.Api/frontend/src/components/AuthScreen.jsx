import { useState } from "react";
import { ArrowRight, LockKeyhole, Mail, Sparkles } from "lucide-react";
import { api } from "../api/client.js";

export default function AuthScreen({ onAuthenticated, serverError }) {
  const [view, setView] = useState("login");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const isRegister = view === "register";

  const submit = async (event) => {
    event.preventDefault();
    setError("");
    setBusy(true);
    try {
      const user = isRegister
        ? await api.register({ email, password })
        : await api.login({ email, password });
      await onAuthenticated(user);
    } catch (e) {
      setError(e.message);
    } finally {
      setBusy(false);
    }
  };

  return (
    <main className="auth-screen">
      <div className="auth-glow auth-glow-one" aria-hidden="true" />
      <div className="auth-glow auth-glow-two" aria-hidden="true" />
      <section className="auth-card" aria-labelledby="auth-title">
        <div className="auth-brand">
          <span className="auth-brand-mark" aria-hidden="true">i</span>
          <span>Intopet AI</span>
        </div>

        <div className="auth-heading">
          <span className="auth-kicker"><Sparkles size={13} /> YOUR PRIVATE AI WORKSPACE</span>
          <h1 id="auth-title">{isRegister ? "Create your account" : "Welcome back"}</h1>
          <p>{isRegister ? "Start a space for your ideas and conversations." : "Sign in to pick up where you left off."}</p>
        </div>

        {(error || serverError) && (
          <p className="auth-alert" role="alert">{error || serverError}</p>
        )}

        <form className="auth-form" onSubmit={submit}>
          <label htmlFor="auth-email">Email address</label>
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

          <div className="auth-password-label">
            <label htmlFor="auth-password">Password</label>
            {isRegister && <span>At least 12 characters</span>}
          </div>
          <div className="auth-input-wrap">
            <LockKeyhole size={17} aria-hidden="true" />
            <input
              id="auth-password"
              type="password"
              autoComplete={isRegister ? "new-password" : "current-password"}
              placeholder={isRegister ? "Create a strong password" : "Enter your password"}
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              minLength={isRegister ? 12 : undefined}
              maxLength={128}
              required
            />
          </div>

          <button className="auth-submit" type="submit" disabled={busy}>
            {busy ? "Please wait…" : isRegister ? "Create account" : "Sign in"}
            {!busy && <ArrowRight size={17} aria-hidden="true" />}
          </button>
        </form>

        <p className="auth-switch">
          {isRegister ? "Already have an account?" : "New to Intopet AI?"}
          <button
            type="button"
            onClick={() => { setView(isRegister ? "login" : "register"); setError(""); }}
          >
            {isRegister ? "Sign in" : "Create account"}
          </button>
        </p>

        <div className="auth-credit">
          <span>Developed by</span>
          <strong>Coolman Innovations</strong>
          <small>Mohamed Alijas</small>
        </div>
      </section>
    </main>
  );
}
