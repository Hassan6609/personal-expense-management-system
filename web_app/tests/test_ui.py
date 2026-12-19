"""Headless screen tests for the web version. Run:  python tests/test_ui.py"""
import os, sys, tempfile
os.environ["EXPENSE_DB"] = tempfile.mktemp(suffix=".db")
APP = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "app.py"); os.chdir(os.path.dirname(APP))
from streamlit.testing.v1 import AppTest
ok = fail = 0
def C(name, cond):
    global ok, fail
    print(("PASS " if cond else "FAIL ") + name); ok += cond; fail += (not cond)
at = AppTest.from_file(APP, default_timeout=30).run()
C("login page opens without errors", not at.exception and any("Sign in" in t.label for t in at.tabs))
at.text_input[0].set_value("demo@example.com"); at.text_input[1].set_value("wrong"); at.button[0].click().run()
C("wrong password rejected", any("Incorrect" in e.value for e in at.error))
at.text_input[1].set_value("Demo@1234"); at.button[0].click().run()
C("demo login opens the dashboard", not at.exception and "uid" in at.session_state and at.title[0].value == "Dashboard")
for page in ["Income", "Expenses", "Transactions", "Loans", "Categories", "Monthly Budget", "Reports", "AI Insights", "Settings", "Dashboard"]:
    at.sidebar.radio[0].set_value(page).run()
    C(f"page '{page}' opens without errors", not at.exception and at.title[0].value == page)
at.sidebar.radio[0].set_value("Expenses").run()
# add an expense through the form
at.sidebar.radio[0].set_value("Expenses").run()
amt = [t for t in at.text_input if t.label == "Amount"][0]; amt.set_value("123.45")
[b for b in at.button if b.label == "Save"][0].click().run()
import sqlite3; n = sqlite3.connect(os.environ["EXPENSE_DB"]).execute("select count(*) from transactions where amount=12345").fetchone()[0]
C("expense saved from the form (found in database)", n == 1)
at.sidebar.radio[0].set_value("Dashboard").run()
C("dashboard still works after saving", not at.exception)
at.sidebar.radio[0].set_value("AI Insights").run()
C("AI page shows basic insights and explains missing key", any("GEMINI_API_KEY" in i.value for i in at.info))
print(f"{ok}/{ok+fail} passed")
