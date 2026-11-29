import { useCallback, useEffect, useRef, useState } from "react";

const SR = typeof window !== "undefined" ? window.SpeechRecognition || window.webkitSpeechRecognition : null;

/** Strip markdown / code so the voice reads naturally. */
export function toSpeakable(md) {
  return md
    .replace(/```[\s\S]*?```/g, " (code shown on screen) ")
    .replace(/`([^`]+)`/g, "$1")
    .replace(/!?\[([^\]]*)\]\([^)]*\)/g, "$1")
    .replace(/[#>*_~|-]{1,}/g, " ")
    .replace(/\s+/g, " ")
    .trim();
}

export function useSpeech(lang) {
  const [listening, setListening] = useState(false);
  const [speaking, setSpeaking] = useState(false);
  const recRef = useRef(null);
  const supportedSTT = Boolean(SR);
  const supportedTTS = typeof window !== "undefined" && "speechSynthesis" in window;

  const stopListening = useCallback(() => {
    recRef.current?.stop();
    setListening(false);
  }, []);

  const startListening = useCallback(
    ({ onInterim, onFinal, onError }) => {
      if (!SR) return onError?.("Voice input is not supported in this browser. Use Chrome or Edge.");
      recRef.current?.abort();
      const rec = new SR();
      rec.lang = lang;
      rec.interimResults = true;
      rec.continuous = false;
      let finalText = "";

      rec.onstart = () => setListening(true);
      rec.onresult = (e) => {
        let text = "";
        for (let i = 0; i < e.results.length; i++) text += e.results[i][0].transcript;
        finalText = text;
        onInterim?.(text);
      };
      rec.onerror = (e) => {
        setListening(false);
        if (e.error === "not-allowed") onError?.("Microphone permission was blocked. Allow it in the address bar.");
        else if (e.error !== "no-speech" && e.error !== "aborted") onError?.(`Voice error: ${e.error}`);
      };
      rec.onend = () => {
        setListening(false);
        if (finalText.trim()) onFinal?.(finalText.trim());
      };
      recRef.current = rec;
      rec.start();
    },
    [lang]
  );

  const speak = useCallback(
    (text, onEnd) => {
      if (!supportedTTS) return onEnd?.();
      window.speechSynthesis.cancel();
      const u = new SpeechSynthesisUtterance(toSpeakable(text));
      u.lang = lang;
      u.rate = 1;
      u.onstart = () => setSpeaking(true);
      u.onend = () => { setSpeaking(false); onEnd?.(); };
      u.onerror = () => { setSpeaking(false); onEnd?.(); };
      window.speechSynthesis.speak(u);
    },
    [lang, supportedTTS]
  );

  const stopSpeaking = useCallback(() => {
    if (supportedTTS) window.speechSynthesis.cancel();
    setSpeaking(false);
  }, [supportedTTS]);

  useEffect(() => () => { recRef.current?.abort(); window.speechSynthesis?.cancel(); }, []);

  return { listening, speaking, supportedSTT, supportedTTS, startListening, stopListening, speak, stopSpeaking };
}
