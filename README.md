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
1. MySQL: start the server and configure `ConnectionStrings:Default` using .NET user-secrets or an environment variable. From `backend/Intopet.Api`, for example: `dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=intopet_db;User=root;Password=YOUR_PASSWORD;"`. Do not put database passwords in `appsettings.json`.
2. Free AI key: https://console.groq.com/keys -> set `Ai:ApiKey` with `dotnet user-secrets set "Ai:ApiKey" "gsk_..."`.
3. Backend:  `cd backend/Intopet.Api && dotnet restore && dotnet run --launch-profile Intopet.Api`   (http://localhost:5080/swagger)
4. Frontend: `cd frontend && npm install && npm run dev`               (http://localhost:5173). In development, Vite proxies `/api` to the backend so sign-in cookies and CSRF tokens stay same-origin.

## Accounts and Render
- Users can register and sign in with email and a password of at least 12 characters. Authentication uses secure HTTP-only cookies; there is no OTP or JWT flow.
- Accounts and password hashes live in MySQL, not browser storage. Deleting the database deletes the accounts; startup recreates tables but cannot restore deleted users. Use a persistent managed database with automated backups, and restore a backup after accidental deletion.
- Password reset uses SMTP. Configure `Email__SmtpHost`, `Email__SmtpPort`, `Email__UseSsl`, `Email__Username`, `Email__Password`, `Email__FromAddress`, and `Email__FrontendUrl` as API environment variables. Keep credentials out of source control. The reset email link is valid for 30 minutes.
- The coding compiler sends source code and standard input to a configured Judge0-compatible sandbox. The default endpoint is `https://ce.judge0.com`; configure `CodeRunner__BaseUrl` and, if required by the provider, `CodeRunner__ApiKey` on the API. The UI warns users before submission.
- Practice Studio includes configurable, scored one-on-one AI interview chats; coding challenges scored across all visible and hidden tests; and a ten-minute timed developer fundamentals assessment. Each assessment draws a fresh, balanced set of ten questions from a topic bank, returns a percentage and topic breakdown, and saves recent scores in the automatically created `mock_test_attempts` table.
- Workspace search covers the signed-in user's conversations and coding challenge catalog. Web search uses Tavily; set `Search__ApiKey` on the API server. The `Search__Endpoint` setting defaults to `https://api.tavily.com/search` and must use HTTPS. Search queries and retrieved excerpts are sent to the configured search and AI providers; web answers include source links. The composer search toggle enables web-grounded answers.
- The website language toggle translates the interface between English and Tamil and sets the AI response language for new messages. The preference is saved locally in the browser; it is not an account credential.
- On Render, set `VITE_API_URL` on the frontend Static Site to `https://<api-service>.onrender.com/api`. This is a Vite build-time variable: set it before building and redeploy after changing it. `VITE_API_URL1` is also accepted as a legacy alias.
- Set `Cors__Origins__0` on the API Web Service to the frontend's exact origin, such as `https://<frontend-site>.onrender.com` (no path or trailing slash).
- The API reads `X-Forwarded-Proto` from its hosting proxy so HTTPS requests remain recognized as secure when TLS terminates before reaching the app.
- Set `ConnectionStrings__Default` and `Ai__ApiKey` as API environment variables. Do not commit production credentials.
- Use a persistent external MySQL-compatible database. Existing anonymous chat sessions are not assigned to new accounts.

## Switch AI provider (only appsettings.json)
- Groq (default): BaseUrl https://api.groq.com/openai/v1 , Model llama-3.3-70b-versatile
- Gemini free:    BaseUrl https://generativelanguage.googleapis.com/v1beta/openai , Model gemini-2.0-flash
- Ollama local:   BaseUrl http://localhost:11434/v1 , ApiKey empty , Model llama3.2
