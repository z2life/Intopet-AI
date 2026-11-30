import { useEffect, useRef } from "react";
import { ArrowUp, Mic, Search, Square } from "lucide-react";

export default function Composer({
  value,
  onChange,
  onSend,
  disabled,
  listening,
  onMic,
  micSupported,
  webSearch,
  onToggleWebSearch,
  t,
}) {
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
          placeholder={listening ? t("listeningPlaceholder") : t("messagePlaceholder")}
          aria-label={t("message")}
        />
        <button
          className={`icon-btn web-search ${webSearch ? "on" : ""}`}
          type="button"
          onClick={onToggleWebSearch}
          aria-label={t(webSearch ? "webSearchOn" : "webSearch")}
          aria-pressed={webSearch}
          title={t(webSearch ? "webSearchOn" : "webSearch")}
        >
          <Search size={17} />
        </button>
        <button
          className={`icon-btn mic ${listening ? "on" : ""}`}
          onClick={onMic}
          disabled={!micSupported}
          aria-label={listening ? t("stopListening") : t("startVoiceInput")}
          title={micSupported ? t("voiceInput") : t("voiceInputBrowser")}
        >
          {listening ? <Square size={16} /> : <Mic size={18} />}
        </button>
        <button
          className="icon-btn send"
          onClick={() => value.trim() && onSend(value)}
          disabled={disabled || !value.trim()}
          aria-label={t("sendMessage")}
        >
          <ArrowUp size={18} />
        </button>
      </div>
      {webSearch && <p className="composer-disclosure">{t("webSearchDisclosure")}</p>}
    </div>
  );
}
