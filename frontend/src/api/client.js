const configuredBase =
  import.meta.env.VITE_API_URL?.trim() || import.meta.env.VITE_API_URL1?.trim();
const BASE = (configuredBase || (import.meta.env.DEV ? "http://localhost:5080/api" : "/api"))
  .replace(/\/+$/, "");

async function getCsrfToken() {
  const res = await fetch(`${BASE}/auth/csrf`, { credentials: "include" });
  if (!res.ok) throw new Error("Could not start a secure session. Please try again.");
  const data = await res.json();
  return data.requestToken;
}

async function request(path, options = {}) {
  const method = (options.method || "GET").toUpperCase();
  const headers = { "Content-Type": "application/json", ...options.headers };
  let res;
  try {
    if (!["GET", "HEAD", "OPTIONS"].includes(method))
      headers["X-CSRF-TOKEN"] = await getCsrfToken();

    res = await fetch(`${BASE}${path}`, {
      ...options,
      method,
      headers,
      credentials: "include",
    });
  } catch {
    throw new Error(
      "Cannot reach the API. Check that the backend is running, the API URL is correct, and the backend allows this site's origin."
    );
  }
  if (!res.ok) {
    let msg = `Request failed (${res.status})`;
    try {
      const data = await res.json();
      msg = data.error || data.title || msg;
    } catch { /* ignore */ }
    const error = new Error(msg);
    error.status = res.status;
    throw error;
  }
  return res.status === 204 ? null : res.json();
}

export const api = {
  me: () => request("/auth/me"),
  register: (payload) => request("/auth/register", { method: "POST", body: JSON.stringify(payload) }),
  login: (payload) => request("/auth/login", { method: "POST", body: JSON.stringify(payload) }),
  requestPasswordReset: (payload) => request("/auth/password-reset/request", { method: "POST", body: JSON.stringify(payload) }),
  completePasswordReset: (payload) => request("/auth/password-reset/complete", { method: "POST", body: JSON.stringify(payload) }),
  logout: () => request("/auth/logout", { method: "POST" }),
  runCode: (payload) => request("/compiler/run", { method: "POST", body: JSON.stringify(payload) }),
  modes: () => request("/modes"),
  sessions: () => request("/sessions"),
  messages: (id) => request(`/sessions/${id}/messages`),
  deleteSession: (id) => request(`/sessions/${id}`, { method: "DELETE" }),
  chat: (payload) => request("/chat", { method: "POST", body: JSON.stringify(payload) }),
  search: (payload) => request("/search", { method: "POST", body: JSON.stringify(payload) }),
  practiceChallenges: () => request("/practice/challenges"),
  submitChallenge: (slug, payload) => request(`/practice/challenges/${encodeURIComponent(slug)}/submit`, {
    method: "POST",
    body: JSON.stringify(payload),
  }),
  practiceTests: () => request("/practice/tests"),
  practiceTestHistory: () => request("/practice/tests/history"),
  startMockTest: (testId) => request(`/practice/tests/${encodeURIComponent(testId)}/start`, { method: "POST" }),
  submitMockTest: (payload) => request("/practice/tests/submit", { method: "POST", body: JSON.stringify(payload) }),
};
