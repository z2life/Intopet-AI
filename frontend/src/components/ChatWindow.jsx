import { useEffect, useRef } from "react";
import { ArrowUpRight, Sparkles } from "lucide-react";
import MessageBubble from "./MessageBubble.jsx";

export default function ChatWindow({ messages, loading, mode, onStarter, onSpeak }) {
  const endRef = useRef(null);
  const trackPointer = (event) => {
    const bounds = event.currentTarget.getBoundingClientRect();
    event.currentTarget.style.setProperty("--pointer-x", `${event.clientX - bounds.left}px`);
    event.currentTarget.style.setProperty("--pointer-y", `${event.clientY - bounds.top}px`);
  };

  useEffect(() => {
    endRef.current?.scrollIntoView({ behavior: "smooth", block: "end" });
  }, [messages, loading]);

  if (messages.length === 0 && !loading) {
    return (
      <div className="empty">
        <div className="empty-kicker"><Sparkles size={14} /> YOUR AI WORKSPACE</div>
        <h1>{mode ? mode.name : "What would you like to explore?"}</h1>
        <p>{mode ? mode.description : "A thoughtful companion for learning, creating, and moving forward."}</p>
        <div className="starters">
          {(mode?.starters || []).map((s) => (
            <button key={s} className="starter" onClick={() => onStarter(s)} onPointerMove={trackPointer}>
              <span>{s}</span><ArrowUpRight size={17} aria-hidden="true" />
            </button>
          ))}
        </div>
        <p className="empty-hint">Choose a prompt to begin, or write your own below.</p>
      </div>
    );
  }

  return (
    <div className="messages" aria-live="polite">
      <div className="messages-inner">
        {messages.map((m) => (
          <MessageBubble key={m.id} message={m} onSpeak={onSpeak} />
        ))}
        {loading && (
          <div className="msg bot">
            <span className="avatar" aria-hidden="true">i</span>
            <div className="typing" aria-label="Intopet is thinking"><i /><i /><i /></div>
          </div>
        )}
        <div ref={endRef} />
      </div>
    </div>
  );
}
