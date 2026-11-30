import { useCallback, useEffect, useState } from "react";
import {
  ArrowLeft,
  ArrowRight,
  Check,
  CircleCheck,
  CircleX,
  Clock3,
  Code2,
  GraduationCap,
  MessageSquareText,
  Play,
  RotateCcw,
  Send,
  Timer,
  Trophy,
} from "lucide-react";
import { api } from "../api/client.js";
import { localizeError, localizeRunStatus, t } from "../i18n.js";

const LANGUAGES = [
  ["python", "Python"],
  ["javascript", "JavaScript"],
  ["java", "Java"],
  ["cpp", "C++"],
];

export default function PracticeCenter({ language, onStartInterview, onError, initialChallengeSlug }) {
  const [tab, setTab] = useState(initialChallengeSlug ? "coding" : "interview");
  const tr = (key) => t(language, key);

  useEffect(() => {
    if (initialChallengeSlug) setTab("coding");
  }, [initialChallengeSlug]);

  const tabs = [
    ["interview", MessageSquareText, tr("aiInterview")],
    ["coding", Code2, tr("codingChallenges")],
    ["test", Timer, tr("timedTest")],
  ];

  return (
    <section className="practice-center">
      <header className="practice-heading">
        <div>
          <p className="practice-eyebrow">{tr("practiceEyebrow")}</p>
          <h1>{tr("practiceTitle")}</h1>
          <p>{tr("practiceIntro")}</p>
        </div>
        <span className="practice-heading-icon" aria-hidden="true"><GraduationCap size={24} /></span>
      </header>

      <nav className="practice-tabs" aria-label={tr("practiceModes")}>
        {tabs.map(([id, Icon, label]) => (
          <button
            type="button"
            className={`practice-tab ${tab === id ? "active" : ""}`}
            key={id}
            onClick={() => setTab(id)}
            aria-pressed={tab === id}
          >
            <Icon size={16} /> {label}
          </button>
        ))}
      </nav>

      {tab === "interview" && (
        <InterviewSetup language={language} onStartInterview={onStartInterview} />
      )}
      {tab === "coding" && (
        <CodingPractice
          language={language}
          onError={onError}
          initialChallengeSlug={initialChallengeSlug}
        />
      )}
      {tab === "test" && (
        <TimedMockTest language={language} onError={onError} />
      )}
    </section>
  );
}

function InterviewSetup({ language, onStartInterview }) {
  const [role, setRole] = useState("");
  const [level, setLevel] = useState("Entry level");
  const [questionCount, setQuestionCount] = useState("5");
  const tr = (key) => t(language, key);

  const start = (event) => {
    event.preventDefault();
    const prompt = `Start a ${questionCount}-question one-on-one mock interview for the role "${role.trim()}" at ${level} level. Begin with question 1 of ${questionCount}; do not evaluate this setup message. After each answer, score it out of 10, give specific strengths, one concrete improvement, a concise model answer, and a transparent running average. Ask exactly one next question each time. After question ${questionCount}, stop asking questions and give a final score out of 10, a short rubric breakdown, and two prioritized next steps.`;
    onStartInterview(prompt);
  };

  return (
    <div className="interview-card">
      <div className="practice-card-icon"><MessageSquareText size={20} /></div>
      <div className="practice-card-copy">
        <h2>{tr("interviewSetupTitle")}</h2>
        <p>{tr("interviewSetupDescription")}</p>
      </div>
      <form className="interview-form" onSubmit={start}>
        <label>
          <span>{tr("targetRole")}</span>
          <input
            value={role}
            onChange={(event) => setRole(event.target.value)}
            maxLength={100}
            placeholder={tr("targetRolePlaceholder")}
            required
          />
        </label>
        <label>
          <span>{tr("experienceLevel")}</span>
          <select value={level} onChange={(event) => setLevel(event.target.value)}>
            <option value="Entry level">{tr("entryLevel")}</option>
            <option value="Mid level">{tr("midLevel")}</option>
            <option value="Senior">{tr("seniorLevel")}</option>
          </select>
        </label>
        <label>
          <span>{tr("interviewLength")}</span>
          <select value={questionCount} onChange={(event) => setQuestionCount(event.target.value)}>
            <option value="5">5 {tr("questions")}</option>
            <option value="8">8 {tr("questions")}</option>
            <option value="10">10 {tr("questions")}</option>
          </select>
        </label>
        <div className="interview-benefits">
          <span><Check size={14} /> {tr("oneQuestionAtATime")}</span>
          <span><Check size={14} /> {tr("feedbackAfterAnswer")}</span>
          <span><Check size={14} /> {tr("savedAsChat")}</span>
        </div>
        <button className="practice-primary" type="submit">
          <Play size={16} /> {tr("startInterview")}
        </button>
      </form>
    </div>
  );
}

function CodingPractice({ language, onError, initialChallengeSlug }) {
  const [challenges, setChallenges] = useState([]);
  const [loadingChallenges, setLoadingChallenges] = useState(true);
  const [selectedSlug, setSelectedSlug] = useState("");
  const [selectedLanguage, setSelectedLanguage] = useState("python");
  const [sourceCode, setSourceCode] = useState("");
  const [submission, setSubmission] = useState(null);
  const [submitting, setSubmitting] = useState(false);
  const tr = (key) => t(language, key);
  const challenge = challenges.find((item) => item.slug === selectedSlug);

  useEffect(() => {
    let active = true;
    setLoadingChallenges(true);
    api.practiceChallenges()
      .then((items) => {
        if (!active) return;
        setChallenges(items);
        const preferred = items.find((item) => item.slug === initialChallengeSlug);
        setSelectedSlug(preferred?.slug || items[0]?.slug || "");
      })
      .catch((error) => onError(localizeError(error.message, language)))
      .finally(() => { if (active) setLoadingChallenges(false); });
    return () => { active = false; };
  }, [initialChallengeSlug, language, onError]);

  useEffect(() => {
    if (!challenge) return;
    setSourceCode(challenge.starterCode[selectedLanguage] || "");
    setSubmission(null);
  }, [challenge, selectedLanguage]);

  const submit = async () => {
    if (!challenge || !sourceCode.trim()) return;
    setSubmitting(true);
    setSubmission(null);
    try {
      setSubmission(await api.submitChallenge(challenge.slug, {
        language: selectedLanguage,
        sourceCode,
      }));
    } catch (error) {
      onError(localizeError(error.message, language));
    } finally {
      setSubmitting(false);
    }
  };

  if (loadingChallenges) {
    return <p className="practice-loading" role="status">{tr("loadingChallenges")}</p>;
  }
  if (!challenges.length) return <p className="practice-loading">{tr("noChallengesAvailable")}</p>;

  return (
    <div className="challenge-layout">
      <aside className="challenge-list" aria-label={tr("challengeList")}>
        {challenges.map((item) => (
          <button
            type="button"
            key={item.slug}
            className={`challenge-list-item ${item.slug === selectedSlug ? "active" : ""}`}
            onClick={() => setSelectedSlug(item.slug)}
          >
            <span className="challenge-list-title">{item.title}</span>
            <span className="challenge-difficulty">{item.difficulty}</span>
          </button>
        ))}
      </aside>

      {challenge && (
        <div className="challenge-workspace">
          <div className="challenge-title-row">
            <div>
              <span className={`difficulty-badge ${challenge.difficulty.toLowerCase()}`}>{challenge.difficulty}</span>
              <h2>{challenge.title}</h2>
            </div>
            <label className="compiler-language">
              <span>{tr("programmingLanguage")}</span>
              <select value={selectedLanguage} onChange={(event) => setSelectedLanguage(event.target.value)}>
                {LANGUAGES.map(([value, name]) => <option value={value} key={value}>{name}</option>)}
              </select>
            </label>
          </div>

          <p className="challenge-description">{challenge.description}</p>
          <p className="challenge-privacy">{tr("challengePrivacy")}</p>
          <div className="challenge-tags">
            {challenge.topics.map((topic) => <span key={topic}>{topic}</span>)}
          </div>
          <div className="challenge-format">
            <h3>{tr("inputFormat")}</h3>
            <p>{challenge.inputFormat}</p>
            <h3>{tr("outputFormat")}</h3>
            <p>{challenge.outputFormat}</p>
          </div>
          {challenge.examples.map((example, index) => (
            <div className="challenge-example" key={`${challenge.slug}-${index}`}>
              <strong>{tr("example")} {index + 1}</strong>
              <div><span>{tr("inputFormat")}</span><pre>{example.input}</pre></div>
              <div><span>{tr("outputFormat")}</span><pre>{example.output}</pre></div>
            </div>
          ))}
          <div className="challenge-editor-heading">
            <label htmlFor="challenge-source">{tr("yourSolution")}</label>
            <span>{tr("stdinStdoutNote")}</span>
          </div>
          <textarea
            id="challenge-source"
            className="compiler-source challenge-source"
            value={sourceCode}
            onChange={(event) => { setSourceCode(event.target.value); setSubmission(null); }}
            maxLength={12000}
            spellCheck="false"
            autoCapitalize="off"
            autoComplete="off"
          />
          <div className="challenge-submit-row">
            <p>{tr("hiddenTestsNote").replace("{count}", String(challenge.hiddenTestCount))}</p>
            <button className="practice-primary" type="button" onClick={submit} disabled={submitting || !sourceCode.trim()}>
              <Play size={15} /> {submitting ? tr("submittingSolution") : tr("runSubmit")}
            </button>
          </div>
          {submission && (
            <section className={`challenge-result ${submission.status === "Accepted" ? "accepted" : "rejected"}`} aria-live="polite">
              <div className="challenge-result-heading">
                {submission.status === "Accepted" ? <CircleCheck size={20} /> : <CircleX size={20} />}
                <strong>{localizeRunStatus(submission.status, language)}</strong>
                <span className="challenge-score">{submission.scorePercent}%</span>
                <span>{submission.passed}/{submission.total} {tr("casesPassed")}</span>
              </div>
              {submission.results.map((result) => (
                <div className="challenge-case" key={result.caseNumber}>
                  <span>{result.passed ? <CircleCheck size={14} /> : <CircleX size={14} />} {tr("testCase")} {result.caseNumber}</span>
                  {result.output && <pre>{result.output}</pre>}
                  {result.error && <pre className="challenge-case-error">{result.error}</pre>}
                </div>
              ))}
            </section>
          )}
        </div>
      )}
    </div>
  );
}

function TimedMockTest({ language, onError }) {
  const [test, setTest] = useState(null);
  const [history, setHistory] = useState([]);
  const [attempt, setAttempt] = useState(null);
  const [answers, setAnswers] = useState({});
  const [index, setIndex] = useState(0);
  const [remaining, setRemaining] = useState(0);
  const [result, setResult] = useState(null);
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);
  const [autoSubmitAttempted, setAutoSubmitAttempted] = useState(false);
  const tr = (key) => t(language, key);

  useEffect(() => {
    let active = true;
    Promise.all([api.practiceTests(), api.practiceTestHistory()])
      .then(([tests, attempts]) => {
        if (!active) return;
        setTest(tests[0] || null);
        setHistory(attempts);
      })
      .catch((error) => onError(localizeError(error.message, language)))
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [language, onError]);

  const submitTest = useCallback(async () => {
    if (!attempt || submitting || result) return;
    setSubmitting(true);
    try {
      const submitted = await api.submitMockTest({ attemptId: attempt.attemptId, answers });
      setResult(submitted);
      setHistory(await api.practiceTestHistory());
    } catch (error) {
      onError(localizeError(error.message, language));
    } finally {
      setSubmitting(false);
    }
  }, [answers, attempt, language, onError, result, submitting]);

  useEffect(() => {
    if (!attempt || result) return undefined;
    const updateRemaining = () => {
      const elapsed = Math.floor((Date.now() - new Date(attempt.startedAtUtc).getTime()) / 1000);
      setRemaining(Math.max(0, attempt.durationSeconds - elapsed));
    };
    updateRemaining();
    const timer = window.setInterval(updateRemaining, 1000);
    return () => window.clearInterval(timer);
  }, [attempt, result]);

  useEffect(() => {
    if (attempt && remaining === 0 && !result && !submitting && !autoSubmitAttempted) {
      setAutoSubmitAttempted(true);
      submitTest();
    }
  }, [attempt, remaining, result, submitting, autoSubmitAttempted, submitTest]);

  const start = async () => {
    if (!test) return;
    setLoading(true);
    try {
      const started = await api.startMockTest(test.id);
      setAttempt(started);
      setAnswers({});
      setIndex(0);
      setResult(null);
      setRemaining(started.durationSeconds);
      setAutoSubmitAttempted(false);
    } catch (error) {
      onError(localizeError(error.message, language));
    } finally {
      setLoading(false);
    }
  };

  if (loading && !attempt) return <p className="practice-loading" role="status">{tr("loadingTest")}</p>;
  if (!attempt) {
    return (
      <div className="test-intro-card">
        <span className="practice-card-icon"><Timer size={20} /></span>
        <p className="practice-eyebrow">{tr("timedAssessment")}</p>
        <h2>{test?.title || tr("noTestsAvailable")}</h2>
        <p>{test?.description || tr("tryAgainLater")}</p>
        {test && (
          <>
            <div className="test-facts">
              <span><Clock3 size={15} /> {Math.ceil(test.durationSeconds / 60)} {tr("minutes")}</span>
              <span><GraduationCap size={15} /> {test.questionCount} {tr("questions")}</span>
              <span><RotateCcw size={15} /> {tr("freshQuestionsEachTime")}</span>
            </div>
            {history.length > 0 && (
              <section className="test-history" aria-label={tr("recentScores")}>
                <h3>{tr("recentScores")}</h3>
                {history.slice(0, 5).map((item) => (
                  <div className="test-history-item" key={item.attemptId}>
                    <span>{new Date(item.submittedAtUtc).toLocaleDateString(language === "ta" ? "ta-IN" : "en-US")}</span>
                    <strong>{item.scorePercent}%</strong>
                    <span>{item.score}/{item.total}</span>
                  </div>
                ))}
              </section>
            )}
            <button className="practice-primary" type="button" onClick={start} disabled={loading}>
              <Play size={15} /> {tr("startTest")}
            </button>
          </>
        )}
      </div>
    );
  }

  if (result) {
    const categoryScores = result.questions.reduce((scores, question) => {
      const current = scores[question.category] || { correct: 0, total: 0 };
      current.total += 1;
      if (question.correct) current.correct += 1;
      scores[question.category] = current;
      return scores;
    }, {});
    return (
      <div className="test-result-card">
        <span className="test-score-icon"><Trophy size={22} /></span>
        <p className="practice-eyebrow">{tr(result.timedOut ? "testTimeEnded" : "testComplete")}</p>
        <h2>{result.scorePercent}<span>%</span></h2>
        <p className="test-score-detail">{result.score} / {result.total} {tr("answersCorrect")} · {tr(result.scorePercent >= 85 ? "excellent" : result.scorePercent >= 70 ? "goodResult" : "keepPracticing")}</p>
        <div className="test-score-stats">
          <span><strong>{result.score}</strong>{tr("correct")}</span>
          <span><strong>{result.total - result.score - result.unanswered}</strong>{tr("incorrect")}</span>
          <span><strong>{result.unanswered}</strong>{tr("unanswered")}</span>
        </div>
        <section className="test-breakdown" aria-label={tr("topicBreakdown")}>
          <h3>{tr("topicBreakdown")}</h3>
          {Object.entries(categoryScores).map(([category, score]) => (
            <div className="topic-score" key={category}>
              <span>{tr(categoryKey(category))}</span>
              <span>{score.correct}/{score.total}</span>
              <div className="topic-progress"><span style={{ width: `${(score.correct / score.total) * 100}%` }} /></div>
            </div>
          ))}
        </section>
        <div className="test-review">
          {result.questions.map((question, questionIndex) => (
            <article key={question.id} className={question.correct ? "correct" : "incorrect"}>
              <strong>
                {tr("question")} {questionIndex + 1} · {tr(categoryKey(question.category))} · {question.difficulty} · {question.correct ? tr("correct") : tr("reviewAnswer")}
              </strong>
              {!question.correct && <p>{tr("correctAnswer")}: {question.correctAnswer}</p>}
              <p>{question.explanation}</p>
            </article>
          ))}
        </div>
        <button className="practice-primary" type="button" onClick={() => {
          setAttempt(null);
          setResult(null);
          setAnswers({});
        }}>
          <RotateCcw size={15} /> {tr("tryAgain")}
        </button>
      </div>
    );
  }

  const question = attempt.questions[index];

  return (
    <div className="test-session">
      <header className="test-session-header">
        <div>
          <p className="practice-eyebrow">{test?.title}</p>
          <h2>{tr("question")} {index + 1} <span>/ {attempt.questions.length}</span></h2>
        </div>
        <div className={`test-timer ${remaining < 60 ? "urgent" : ""}`} role="timer" aria-live="polite">
          <Clock3 size={16} /> {formatTime(remaining)}
        </div>
      </header>
      <div className="test-progress" aria-valuemin={0} aria-valuemax={attempt.questions.length} aria-valuenow={index + 1} role="progressbar">
        <span style={{ width: `${((index + 1) / attempt.questions.length) * 100}%` }} />
      </div>
      <fieldset className="test-question">
        <legend>{question.prompt}</legend>
        {Object.entries(question.options).map(([key, text]) => (
          <label className={`test-option ${answers[question.id] === key ? "selected" : ""}`} key={key}>
            <input
              type="radio"
              name={question.id}
              value={key}
              checked={answers[question.id] === key}
              onChange={() => setAnswers((previous) => ({ ...previous, [question.id]: key }))}
            />
            <span className="test-option-key">{key}</span>
            <span>{text}</span>
          </label>
        ))}
      </fieldset>
      <div className="test-navigation">
        <button type="button" className="practice-secondary" onClick={() => setIndex((value) => Math.max(0, value - 1))} disabled={index === 0}>
          <ArrowLeft size={15} /> {tr("previous")}
        </button>
        {index < attempt.questions.length - 1 ? (
          <button type="button" className="practice-primary" onClick={() => setIndex((value) => value + 1)}>
            {tr("nextQuestion")} <ArrowRight size={15} />
          </button>
        ) : (
          <button type="button" className="practice-primary" onClick={submitTest} disabled={submitting}>
            <Send size={15} /> {submitting ? tr("submittingTest") : tr("submitTest")}
          </button>
        )}
      </div>
    </div>
  );
}

function categoryKey(category) {
  return ({
    Algorithms: "algorithms",
    "Data Structures": "dataStructures",
    "Web & HTTP": "webAndHttp",
    Databases: "databases",
    Git: "versionControl",
  })[category] || category;
}

function formatTime(seconds) {
  const minutes = Math.floor(seconds / 60);
  const rest = seconds % 60;
  return `${String(minutes).padStart(2, "0")}:${String(rest).padStart(2, "0")}`;
}
