import { useEffect, useRef } from "react";
import { ArrowUp, Mic, Square } from "lucide-react";

export default function Composer({ value, onChange, onSend, disabled, listening, onMic, micSupported }) {
  const ref = useRef(null);

  // auto-grow textarea
  useEffect(() => {
    const el = ref.current;
    if (!el) return;
    el.style.height = "auto";
    el.style.height = Math.min(el.scrollHeight, 180) + "px";
  }, [value]);

  const onKeyDown = (e) => {
    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      if (value.trim() && !disabled) onSend(value);
    }
  };

  return (
    <div className="composer">
      <div className={`composer-box ${listening ? "listening" : ""}`}>
        <textarea
          ref={ref}
          rows={1}
          value={value}
          onChange={(e) => onChange(e.target.value)}
          onKeyDown={onKeyDown}
          placeholder={listening ? "Listening… speak now" : "Ask anything. Shift + Enter for a new line"}
          aria-label="Message"
        />
        <button
          className={`icon-btn mic ${listening ? "on" : ""}`}
          onClick={onMic}
          disabled={!micSupported}
          aria-label={listening ? "Stop listening" : "Start voice input"}
          title={micSupported ? "Voice input" : "Voice input needs Chrome or Edge"}
        >
          {listening ? <Square size={16} /> : <Mic size={18} />}
        </button>
        <button
          className="icon-btn send"
          onClick={() => value.trim() && onSend(value)}
          disabled={disabled || !value.trim()}
          aria-label="Send message"
        >
          <ArrowUp size={18} />
        </button>
      </div>
    </div>
  );
}
