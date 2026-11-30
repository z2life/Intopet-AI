import { useState } from "react";
import ReactMarkdown from "react-markdown";
import remarkGfm from "remark-gfm";
import { Check, Copy, Volume2 } from "lucide-react";

function CodeBlock({ className, children, t }) {
  const [copied, setCopied] = useState(false);
  const lang = /language-(\w+)/.exec(className || "")?.[1] || "code";
  const text = String(children).replace(/\n$/, "");

  const copy = async () => {
    await navigator.clipboard.writeText(text);
    setCopied(true);
    setTimeout(() => setCopied(false), 1500);
  };

  return (
    <div className="codeblock">
      <div className="codeblock-head">
        <span>{lang}</span>
        <button onClick={copy} aria-label={t("copyCode")}>
          {copied ? <><Check size={13} /> {t("copied")}</> : <><Copy size={13} /> {t("copyCode")}</>}
        </button>
      </div>
      <pre><code>{text}</code></pre>
    </div>
  );
}

const markdownComponents = (t) => ({
  code({ className, children, ...rest }) {
    const isBlock = /language-/.test(className || "") || String(children).includes("\n");
    return isBlock
      ? <CodeBlock className={className} t={t}>{children}</CodeBlock>
      : <code className="inline-code" {...rest}>{children}</code>;
  },
  pre: ({ children }) => <>{children}</>,
});

export default function MessageBubble({ message, onSpeak, t }) {
  const isUser = message.role === "user";
  return (
    <div className={`msg ${isUser ? "user" : "bot"}`}>
      {!isUser && <span className="avatar" aria-hidden="true">i</span>}
      <div className="msg-body">
        {isUser ? (
          <p className="user-text">{message.content}</p>
        ) : (
          <>
            <div className="md">
              <ReactMarkdown remarkPlugins={[remarkGfm]} components={markdownComponents(t)}>{message.content}</ReactMarkdown>
            </div>
            <button className="msg-action" onClick={() => onSpeak(message.content)} aria-label={t("readAloud")}>
              <Volume2 size={14} /> {t("readAloud")}
            </button>
          </>
        )}
      </div>
    </div>
  );
}
