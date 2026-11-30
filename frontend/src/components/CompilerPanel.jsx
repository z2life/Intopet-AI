import { useState } from "react";
import { Play } from "lucide-react";
import { api } from "../api/client.js";
import { localizeError, localizeRunStatus, t } from "../i18n.js";

const STARTERS = {
  python: 'print("Hello, world!")',
  javascript: 'console.log("Hello, world!");',
  java: 'public class Main {\n    public static void main(String[] args) {\n        System.out.println("Hello, world!");\n    }\n}',
  cpp: '#include <iostream>\n\nint main() {\n    std::cout << "Hello, world!" << std::endl;\n    return 0;\n}',
};

const LANGUAGES = [
  ["python", "Python"],
  ["javascript", "JavaScript"],
  ["java", "Java"],
  ["cpp", "C++"],
];

export default function CompilerPanel({ language }) {
  const [selectedLanguage, setSelectedLanguage] = useState("python");
  const [sourceCode, setSourceCode] = useState(STARTERS.python);
  const [stdin, setStdin] = useState("");
  const [result, setResult] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const tr = (key) => t(language, key);

  const changeLanguage = (event) => {
    const nextLanguage = event.target.value;
    setSelectedLanguage(nextLanguage);
    setSourceCode(STARTERS[nextLanguage]);
    setResult(null);
    setError("");
  };

  const run = async (event) => {
    event.preventDefault();
    setBusy(true);
    setError("");
    setResult(null);
    try {
      setResult(await api.runCode({ language: selectedLanguage, sourceCode, stdin }));
    } catch (requestError) {
      setError(localizeError(requestError.message, language));
    } finally {
      setBusy(false);
    }
  };

  return (
    <section className="compiler-panel" aria-labelledby="compiler-title">
      <div className="compiler-heading">
        <div>
          <p className="compiler-eyebrow">{tr("onlineCompiler")}</p>
          <h1 id="compiler-title">{tr("compiler")}</h1>
        </div>
        <label className="compiler-language">
          <span>{tr("programmingLanguage")}</span>
          <select value={selectedLanguage} onChange={changeLanguage}>
            {LANGUAGES.map(([value, name]) => <option value={value} key={value}>{name}</option>)}
          </select>
        </label>
      </div>

      <p className="compiler-privacy" role="note">{tr("compilerPrivacy")}</p>
      <form className="compiler-form" onSubmit={run}>
        <label htmlFor="compiler-source">{tr("sourceCode")}</label>
        <textarea
          id="compiler-source"
          className="compiler-source"
          value={sourceCode}
          onChange={(event) => setSourceCode(event.target.value)}
          maxLength={12000}
          spellCheck="false"
          autoCapitalize="off"
          autoComplete="off"
          aria-label={tr("sourceCode")}
          required
        />
        <label htmlFor="compiler-stdin">{tr("stdin")}</label>
        <textarea
          id="compiler-stdin"
          className="compiler-stdin"
          value={stdin}
          onChange={(event) => setStdin(event.target.value)}
          maxLength={4000}
          placeholder={tr("stdinPlaceholder")}
          spellCheck="false"
        />
        <button className="auth-submit compiler-run" type="submit" disabled={busy || !sourceCode.trim()}>
          <Play size={16} /> {busy ? tr("runningCode") : tr("runCode")}
        </button>
      </form>

      {(error || result) && (
        <section className="compiler-result" aria-live="polite">
          <h2>{tr("runOutput")}</h2>
          {error && <p className="compiler-error" role="alert">{error}</p>}
          {result && (
            <>
              <p className="compiler-meta">
                <span>{tr("executionStatus")}: {localizeRunStatus(result.status, language)}</span>
                {result.timeSeconds != null && <span>{tr("executionTime")}: {result.timeSeconds}s</span>}
                {result.memoryKb != null && <span>{tr("memory")}: {result.memoryKb} KB</span>}
              </p>
              {result.output && <pre>{result.output}</pre>}
              {result.error && <div><h3>{tr("runError")}</h3><pre>{result.error}</pre></div>}
              {result.compileOutput && <div><h3>{tr("compileOutput")}</h3><pre>{result.compileOutput}</pre></div>}
              {result.status === "Queued" && <pre>{tr("queueMessage")}</pre>}
              {result.message && result.status !== "Queued" && !result.error && !result.compileOutput && <pre>{result.message}</pre>}
              {!result.output && !result.error && !result.compileOutput && !result.message && <pre>{tr("noOutput")}</pre>}
            </>
          )}
        </section>
      )}
    </section>
  );
}
