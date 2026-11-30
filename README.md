# Intopet AI

Chat + voice AI assistant (Python tutor, interview coach, code helper, career guide).
React (Vite) + .NET 8 Web API + MySQL. 100% free to run.

## Structure
```
Intopet-AI/
├── database/schema.sql              (optional, tables auto-create)
├── backend/Intopet.Api/
│   ├── Controllers/  Chat, Sessions, Modes
│   ├── Models/       ChatSession, ChatMessage, AiOptions
│   ├── DTOs/         ChatDtos
│   ├── Services/     AiService, ChatService, PromptCatalog
│   ├── Data/         AppDbContext
│   ├── Program.cs
│   └── appsettings.json
└── frontend/
    └── src/ api, hooks, components, App.jsx, index.css
```

## Run
1. MySQL: create password for root, put it in `appsettings.json` -> ConnectionStrings:Default
2. Free AI key: https://console.groq.com/keys  -> set Ai:ApiKey
   (store safely: `dotnet user-secrets init` then `dotnet user-secrets set "Ai:ApiKey" "gsk_..."`)
3. Backend:  `cd backend/Intopet.Api && dotnet restore && dotnet run --launch-profile Intopet.Api`   (http://localhost:5080/swagger)
4. Frontend: `cd frontend && npm install && npm run dev`               (http://localhost:5173). In development, Vite proxies `/api` to the backend so sign-in cookies and CSRF tokens stay same-origin.

## Accounts and Render
- Users can register and sign in with email and a password of at least 12 characters. Authentication uses secure HTTP-only cookies; there is no OTP or JWT flow.
- On Render, set `VITE_API_URL` on the frontend Static Site to `https://<api-service>.onrender.com/api`. This is a Vite build-time variable: set it before building and redeploy after changing it. `VITE_API_URL1` is also accepted as a legacy alias.
- Set `Cors__Origins__0` on the API Web Service to the frontend's exact origin, such as `https://<frontend-site>.onrender.com` (no path or trailing slash).
- The API reads `X-Forwarded-Proto` from its hosting proxy so HTTPS requests remain recognized as secure when TLS terminates before reaching the app.
- Set `ConnectionStrings__Default` and `Ai__ApiKey` as API environment variables. Do not commit production credentials.
- Use a persistent external MySQL-compatible database. Existing anonymous chat sessions are not assigned to new accounts.

## Switch AI provider (only appsettings.json)
- Groq (default): BaseUrl https://api.groq.com/openai/v1 , Model llama-3.3-70b-versatile
- Gemini free:    BaseUrl https://generativelanguage.googleapis.com/v1beta/openai , Model gemini-2.0-flash
- Ollama local:   BaseUrl http://localhost:11434/v1 , ApiKey empty , Model llama3.2
