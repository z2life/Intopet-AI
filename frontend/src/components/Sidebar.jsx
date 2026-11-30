import { MessageSquarePlus, Trash2 } from "lucide-react";

export default function Sidebar({ sessions, activeId, onSelect, onNew, onDelete, open, onClose, t }) {
  return (
    <>
      <aside className={`sidebar ${open ? "open" : ""}`}>
        <div className="brand">
          <span className="brand-mark" aria-hidden="true">i</span>
          <span className="brand-name">Intopet AI</span>
        </div>

        <button className="btn-new" onClick={() => { onNew(); onClose(); }}>
          <MessageSquarePlus size={16} /> {t("newChat")}
        </button>

        <nav className="history" aria-label={t("chatHistory")}>
          {sessions.length === 0 && <p className="history-empty">{t("historyEmpty")}</p>}
          {sessions.map((s) => (
            <div key={s.id} className={`history-item ${s.id === activeId ? "active" : ""}`}>
              <button className="history-title" onClick={() => { onSelect(s.id); onClose(); }} title={s.title}>
                {s.title}
              </button>
              <button className="history-del" onClick={() => onDelete(s.id)} aria-label={`${t("deleteChat")} ${s.title}`}>
                <Trash2 size={14} />
              </button>
            </div>
          ))}
        </nav>
        <div className="sidebar-footer">
          <span className="sidebar-footer-mark" aria-hidden="true">CI</span>
          <div>
            <span className="sidebar-footer-label">{t("developedBy").toUpperCase()}</span>
            <strong>Coolman Innovations</strong>
            <small>Mohamed Alijas</small>
          </div>
        </div>
      </aside>
      {open && <div className="scrim" onClick={onClose} />}
    </>
  );
}
