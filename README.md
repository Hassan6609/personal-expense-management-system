# Personal Expense Management System

Track income, expenses, monthly budgets and loans - with optional AI spending insights.

Pak Angels Generative & Agentic AI Training (Cohort 12) - Midterm Hackathon.

| | |
|---|---|
| **Live app (GitHub Pages)** | https://hassan6609.github.io/personal-expense-management-system/ |
| **GitHub repository (Code link)** | https://github.com/Hassan6609/personal-expense-management-system |
| **PRD Document** | [View PRD (Google Docs)](https://docs.google.com/document/d/1mP4ky7ueO1yi8u_58cOSPUYNwb8BbwMX/edit?usp=drivesdk&ouid=114648017627852286492&rtpof=true&sd=true) |
| **Presentation Slides** | https://docs.google.com/presentation/d/1aCSjFX0mwrfdMglVnpdhqCNVokAU_CMB8cxNu_W-UqI/edit?usp=drivesdk |
| **Presentation Video** | https://drive.google.com/file/d/1DmKMbMN3FqW-o6ivgc6-2AO_PDrf-aqx/view?usp=drive_link |
| **Streamlit version (optional AI coach)** | _Optional / not yet deployed_ |
| **Demo account** | `demo@example.com` / `Demo@1234` |
| **Team leader** | Hassan Arshid |

## Team

| Name | Role | Contribution |
| **Hassan Arshid** (Team Leader) | Deployment, GitHub & Final Submission Lead | Project idea, database design, Windows desktop app, web conversion & GitHub Pages deployment, public GitHub repository, and final submission |
| **Banadi Ali** (Member 2) | PRD Document Lead | Product Requirements Document (Finance, Requirements, Tools & Technologies, and Scope) on Google Docs |
| **Usman** (Member 3) | Presentation Slides Lead | Project presentation slides (Problem Statement, Solution, Tech Stack, High-Level Architecture Diagram, and Team details) |
| **Usman Zahoor** (Member 4) | Presentation Video & QA Lead | 4–5 minute presentation & live demo video and incognito link/quality verification |

## Three versions of the same project

| Location | What it is |
|---|---|
| `index.html` | Single-file HTML app (no server, no install). Data is saved in the browser. This is the main hackathon deployment. |
| `web_app/` | Streamlit version (Python + SQLite) with the optional Gemini AI coach. |
| `desktop_app/` | Original Windows desktop version (C#, Windows Forms, .NET 10, MySQL 8.0). |

## Deploy `index.html` on GitHub Pages

1. Push this repository to GitHub.
2. Open **Settings > Pages**.
3. Under **Build and deployment**, choose **Deploy from a branch**, branch `main`, folder `/ (root)`, then **Save**.
4. After about one minute the app is live at `https://<your-username>.github.io/<repository-name>/`.

Open `index.html` directly in a browser to run it locally. The demo account is `demo@example.com` / `Demo@1234`.

## Features

- Register and sign in (BCrypt password hashes, each user sees only their own data)
- Income and expenses with categories, payment method, notes, search, edit, delete
- Monthly budget with a warning at 90% and an alert at 100%
- Loans with friends (borrowed or lent) and part payments, never more than what is left
- Dashboard, reports by date range and CSV download
- AI Insights page: basic insights always, optional Gemini AI coach

## Run the Streamlit version

```bash
cd web_app
pip install -r requirements.txt
streamlit run app.py
```

Sign in with the demo account or create a new account.

### Optional: switch on the AI coach

1. Get a free API key from Google AI Studio.
2. Copy `.streamlit/secrets.toml.example` to `.streamlit/secrets.toml` and paste the key.
3. Restart the app. The AI Insights page now shows the "Ask the AI coach" button.

If the AI call fails, the app shows the basic insights instead.

## Deploy on Streamlit Community Cloud

1. Push this repository to GitHub (public).
2. Open share.streamlit.io, click **Create app**, choose this repository.
3. Set **Main file path** to `web_app/app.py`.
4. In **Advanced settings > Secrets**, paste `GEMINI_API_KEY = "..."` (optional).
5. Click **Deploy** and copy the app link.

The SQLite file can reset when the free hosting restarts the app. The demo account and its sample data are created again automatically.

## Run the tests

```bash
cd web_app
python tests/test_core.py   # 35 logic checks
python tests/test_ui.py     # 16 headless screen checks
```

## Run the desktop version

See `desktop_app/README.md` (needs Windows, Visual Studio with .NET 10 and MySQL 8.0).
