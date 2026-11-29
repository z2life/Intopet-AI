import { useEffect, useRef } from "react";
import MessageBubble from "./MessageBubble.jsx";

export default function ChatWindow({ messages, loading, mode, onStarter, onSpeak }) {
  const endRef = useRef(null);

  useEffect(() => {
    endRef.current?.scrollIntoView({ behavior: "smooth", block: "end" });
  }, [messages, loading]);

  if (messages.length === 0 && !loading) {
    return (
      <div className="empty">
        <h1>{mode ? mode.name : "Intopet AI"}</h1>
        <p>{mode ? mode.description : "Ask anything"}. Type below, or tap the mic and talk.</p>
        <div className="starters">
          {(mode?.starters || []).map((s) => (
            <button key={s} className="starter" onClick={() => onStarter(s)}>{s}</button>
          ))}
        </div>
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
