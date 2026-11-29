import { Sparkles, Code2, Mic, Terminal, Briefcase } from "lucide-react";

const map = { sparkles: Sparkles, code: Code2, mic: Mic, terminal: Terminal, briefcase: Briefcase };

export function ModeIcon({ name, size = 16 }) {
  const Icon = map[name] || Sparkles;
  return <Icon size={size} aria-hidden="true" />;
}
