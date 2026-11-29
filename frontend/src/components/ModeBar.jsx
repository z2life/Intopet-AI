import { ModeIcon } from "./icons.jsx";

export default function ModeBar({ modes, value, onChange }) {
  return (
    <div className="modebar" role="tablist" aria-label="AI agent">
      {modes.map((m) => (
        <button
          key={m.id}
          role="tab"
          aria-selected={m.id === value}
          className={`mode ${m.id === value ? "active" : ""}`}
          onClick={() => onChange(m.id)}
          title={m.description}
        >
          <ModeIcon name={m.icon} /> {m.name}
        </button>
      ))}
    </div>
  );
}
