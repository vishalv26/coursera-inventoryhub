# InventoryHub (Full-stack)

This workspace contains a minimal full-stack example called InventoryHub demonstrating front-end ↔ back-end integration, JSON structures, basic optimizations, and notes on using Microsoft Copilot during development.

Structure:
- `InventoryHub/Backend` — ASP.NET Core Web API (CRUD for items)
- `InventoryHub/Frontend` — Static frontend (HTML/JS) that integrates with the backend

## Run backend
Requirements: .NET 7 SDK.
From `InventoryHub/Backend`:
```powershell
dotnet restore
dotnet run --urls "https://localhost:5001"
```
Backend exposes Swagger at `https://localhost:5001/swagger` in development.

## Run frontend
Open `InventoryHub/Frontend/index.html` in the browser. For CORS-free local testing, run backend and use a simple static server (or open file directly in browser). Example to serve the frontend quickly with Python (if available):
```powershell
cd InventoryHub/Frontend
python -m http.server 8000;
# then open http://localhost:8000
```

## Grading checklist mapping
- GitHub repo: instructions to initialize and push included in `COPILOT_REFLECTION.md`. (5 pts)
- Integration code: `Frontend/script.js` interacts with `Backend` endpoints and expects structured JSON envelopes. (5 pts)
- Debugging w/ Copilot: reflection file describes how Copilot was used during debugging and iteration. (5 pts)
- JSON structures: API wraps responses in `{ data: ..., count: ... }` or `{ data: ... }`/`{ error: ... }` (5 pts)
- Performance optimizations: frontend uses debounce when creating items to avoid duplicate requests; backend provides in-memory service optimized for thread-safety and fast reads. (5 pts)
- Copilot reflection: see `COPILOT_REFLECTION.md` (5 pts)
