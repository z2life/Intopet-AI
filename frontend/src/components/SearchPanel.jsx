import { useEffect, useState } from "react";
import { ExternalLink, MessageSquare, Search, X } from "lucide-react";
import { api } from "../api/client.js";
import { localizeError, t } from "../i18n.js";

export default function SearchPanel({
  language,
  onClose,
  onOpenSession,
  onOpenChallenge,
  onAskWeb,
}) {
  const [query, setQuery] = useState("");
  const [includeWeb, setIncludeWeb] = useState(true);
  const [results, setResults] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const tr = (key) => t(language, key);

  useEffect(() => {
    const handleKeyDown = (event) => {
      if (event.key === "Escape") onClose();
    };
    window.addEventListener("keydown", handleKeyDown);
    return () => window.removeEventListener("keydown", handleKeyDown);
  }, [onClose]);

  useEffect(() => {
    const text = query.trim();
    if (text.length < 2) {
      setResults(null);
      setError("");
      setLoading(false);
      return undefined;
    }

    let active = true;
    const timer = window.setTimeout(async () => {
      setLoading(true);
      setError("");
      setResults(null);
      try {
        const response = await api.search({ query: text, includeWeb });
        if (active) setResults(response);
      } catch (requestError) {
        if (active) setError(localizeError(requestError.message, language));
      } finally {
        if (active) setLoading(false);
      }
    }, 350);

    return () => {
      active = false;
      window.clearTimeout(timer);
    };
  }, [includeWeb, language, query]);

  return (
    <div className="search-overlay" role="presentation" onMouseDown={(event) => {
      if (event.target === event.currentTarget) onClose();
    }}>
      <section className="search-dialog" role="dialog" aria-modal="true" aria-labelledby="search-title">
        <header className="search-dialog-header">
          <div>
            <p className="practice-eyebrow">{tr("searchWorkspace")}</p>
            <h2 id="search-title">{tr("searchTitle")}</h2>
          </div>
          <button className="icon-btn search-close" type="button" onClick={onClose} aria-label={tr("closeSearch")}>
            <X size={18} />
          </button>
        </header>

        <label className="search-input-wrap">
          <Search size={18} aria-hidden="true" />
          <input
            autoFocus
            value={query}
            onChange={(event) => setQuery(event.target.value)}
            maxLength={200}
            placeholder={tr("searchPlaceholder")}
            aria-label={tr("searchTitle")}
          />
          {query && <button type="button" onClick={() => setQuery("")} aria-label={tr("clearSearch")}><X size={15} /></button>}
        </label>

        <div className="search-options">
          <label>
            <input type="checkbox" checked={includeWeb} onChange={(event) => setIncludeWeb(event.target.checked)} />
            <span>{tr("includeWebSearch")}</span>
          </label>
          <span>{tr(includeWeb ? "webSearchDisclosure" : "appSearchOnly")}</span>
        </div>

        {query.trim().length < 2 && <p className="search-hint">{tr("searchHint")}</p>}
        {loading && <p className="search-hint" role="status">{tr("searching")}</p>}
        {error && <p className="search-error" role="alert">{error}</p>}

        {query.trim().length >= 2 && (
          <button className="search-ask-ai" type="button" onClick={() => onAskWeb(query.trim())}>
            <MessageSquare size={16} /> {tr("askAiWeb")}
          </button>
        )}

        {results && (
          <div className="search-results">
            <section>
              <h3>{tr("inAppResults")}</h3>
              {results.appResults.length === 0 ? (
                <p className="search-empty">{tr("noAppResults")}</p>
              ) : results.appResults.map((item) => (
                <button
                  type="button"
                  className="search-result"
                  key={`${item.type}-${item.sessionId || item.challengeSlug}`}
                  onClick={() => item.type === "chat"
                    ? onOpenSession(item.sessionId)
                    : onOpenChallenge(item.challengeSlug)}
                >
                  <span className="search-result-type">{tr(item.type === "chat" ? "conversation" : "codingChallenge")}</span>
                  <strong>{item.title}</strong>
                  <span>{item.snippet}</span>
                </button>
              ))}
            </section>
            {includeWeb && (
              <section>
                <h3>{tr("webResults")}</h3>
                {!results.webResults.length ? (
                  <p className="search-empty">{tr("noWebResults")}</p>
                ) : results.webResults.map((item) => (
                  <a
                    className="search-result web"
                    href={item.url}
                    key={item.url}
                    target="_blank"
                    rel="noreferrer noopener"
                  >
                    <span className="search-result-type">{new URL(item.url).hostname}</span>
                    <strong>{item.title} <ExternalLink size={13} /></strong>
                    <span>{item.snippet}</span>
                  </a>
                ))}
              </section>
            )}
          </div>
        )}
      </section>
    </div>
  );
}
