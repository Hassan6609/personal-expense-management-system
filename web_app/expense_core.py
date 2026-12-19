"""Personal Expense Management System - web version (core logic and database).

Student: Hassan Arshid | Roll No: [Student ID]
Same design as the Windows version (users, categories, transactions,
monthly budgets, loans, loan payments) but stored in SQLite so it can be
deployed online without an external database server.
Money is stored as whole paisa (integer) so amounts stay exact.
"""
import json
import os
import re
import sqlite3
import urllib.request
from datetime import date, datetime, timedelta
from decimal import Decimal, ROUND_HALF_UP

import bcrypt

DB_PATH = os.environ.get("EXPENSE_DB", "expenses.db")
MAX_AMOUNT = Decimal("9999999999.99")

DEFAULT_CATEGORIES = [
    ("Food", "Expense"), ("Transport", "Expense"), ("Bills", "Expense"), ("Shopping", "Expense"),
    ("Education", "Expense"), ("Health", "Expense"), ("Entertainment", "Expense"), ("Other", "Expense"),
    ("Salary", "Income"), ("Allowance", "Income"), ("Freelance", "Income"), ("Other", "Income"),
]
PAYMENT_METHODS = ["Cash", "Debit Card", "Credit Card", "Bank Transfer", "Mobile Wallet", "Other"]

SCHEMA = """
CREATE TABLE IF NOT EXISTS users (
    user_id INTEGER PRIMARY KEY AUTOINCREMENT,
    full_name TEXT NOT NULL,
    email TEXT NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    currency_label TEXT NOT NULL DEFAULT 'Rs',
    created_at TEXT DEFAULT CURRENT_TIMESTAMP
);
CREATE TABLE IF NOT EXISTS categories (
    category_id INTEGER PRIMARY KEY AUTOINCREMENT,
    user_id INTEGER NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    category_name TEXT NOT NULL,
    category_type TEXT NOT NULL CHECK (category_type IN ('Income','Expense')),
    is_default INTEGER NOT NULL DEFAULT 0,
    UNIQUE (user_id, category_name, category_type),
    UNIQUE (category_id, user_id)
);
CREATE TABLE IF NOT EXISTS transactions (
    transaction_id INTEGER PRIMARY KEY AUTOINCREMENT,
    user_id INTEGER NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    category_id INTEGER NOT NULL,
    transaction_type TEXT NOT NULL CHECK (transaction_type IN ('Income','Expense')),
    amount INTEGER NOT NULL CHECK (amount > 0),
    transaction_date TEXT NOT NULL,
    payment_method TEXT DEFAULT 'Cash',
    note TEXT,
    FOREIGN KEY (category_id, user_id) REFERENCES categories(category_id, user_id)
);
CREATE TABLE IF NOT EXISTS monthly_budgets (
    budget_id INTEGER PRIMARY KEY AUTOINCREMENT,
    user_id INTEGER NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    budget_month TEXT NOT NULL,
    budget_amount INTEGER NOT NULL CHECK (budget_amount >= 0),
    UNIQUE (user_id, budget_month)
);
CREATE TABLE IF NOT EXISTS loans (
    loan_id INTEGER PRIMARY KEY AUTOINCREMENT,
    user_id INTEGER NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    person_name TEXT NOT NULL,
    loan_type TEXT NOT NULL CHECK (loan_type IN ('Borrowed','Lent')),
    amount INTEGER NOT NULL CHECK (amount > 0),
    loan_date TEXT NOT NULL,
    due_date TEXT,
    note TEXT
);
CREATE TABLE IF NOT EXISTS loan_payments (
    payment_id INTEGER PRIMARY KEY AUTOINCREMENT,
    loan_id INTEGER NOT NULL REFERENCES loans(loan_id) ON DELETE CASCADE,
    user_id INTEGER NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    amount INTEGER NOT NULL CHECK (amount > 0),
    payment_date TEXT NOT NULL,
    note TEXT
);
"""


# ---------- helpers ----------
def connect():
    conn = sqlite3.connect(DB_PATH)
    conn.row_factory = sqlite3.Row
    conn.execute("PRAGMA foreign_keys = ON")
    return conn


def init_db():
    with connect() as c:
        c.executescript(SCHEMA)


def to_paisa(value):
    """Text or number -> integer paisa. Returns None when the amount is not valid."""
    try:
        d = Decimal(str(value).replace(",", "").strip()).quantize(Decimal("0.01"), ROUND_HALF_UP)
    except Exception:
        return None
    return int(d * 100) if 0 < d <= MAX_AMOUNT else None


def money(paisa, label="Rs"):
    return f"{label} {Decimal(paisa) / 100:,.2f}"


def month_start(d):
    return date(d.year, d.month, 1)


def next_month(d):
    return date(d.year + (d.month == 12), d.month % 12 + 1, 1)


def prev_month(d):
    return date(d.year - (d.month == 1), (d.month - 2) % 12 + 1, 1)


def is_valid_email(email):
    return bool(re.fullmatch(r"[^@\s]+@[^@\s]+\.[^@\s]+", email.strip()))


def password_problem(pw):
    """Same rule as the Windows app: 8+ characters, upper-case, digit and symbol."""
    if len(pw) < 8:
        return "Password must be at least 8 characters."
    if not any(ch.isupper() for ch in pw):
        return "Password needs at least one upper-case letter (A-Z)."
    if not any(ch.isdigit() for ch in pw):
        return "Password needs at least one number (0-9)."
    if all(ch.isalnum() for ch in pw):
        return "Password needs at least one symbol, for example ! @ # $ %."
    return ""


def budget_level(budget, spent):
    """Returns (percent, level). Warning at 90%, over budget at 100% (same as the Windows app)."""
    if budget <= 0:
        return 0.0, "none"
    pct = spent / budget * 100
    return pct, "over" if pct >= 100 else "warning" if pct >= 90 else "ok"


# ---------- users ----------
def register(name, email, password):
    """Returns '' on success or an error message."""
    name, email = name.strip(), email.strip().lower()
    if len(name) < 2:
        return "Please enter your full name."
    if not is_valid_email(email):
        return "Please enter a valid email address."
    problem = password_problem(password)
    if problem:
        return problem
    hashed = bcrypt.hashpw(password.encode(), bcrypt.gensalt(11)).decode()
    try:
        with connect() as c:
            uid = c.execute("INSERT INTO users (full_name, email, password_hash) VALUES (?,?,?)",
                            (name, email, hashed)).lastrowid
            c.executemany("INSERT INTO categories (user_id, category_name, category_type, is_default) VALUES (?,?,?,1)",
                          [(uid, n, t) for n, t in DEFAULT_CATEGORIES])
    except sqlite3.IntegrityError:
        return "An account with this email already exists."
    return ""


def login(email, password):
    with connect() as c:
        row = c.execute("SELECT * FROM users WHERE email=?", (email.strip().lower(),)).fetchone()
    if row and password and bcrypt.checkpw(password.encode(), row["password_hash"].encode()):
        return dict(row)
    return None


def get_user(uid):
    with connect() as c:
        return dict(c.execute("SELECT * FROM users WHERE user_id=?", (uid,)).fetchone())


def update_profile(uid, name, currency):
    if len(name.strip()) < 2 or not currency.strip():
        return "Please enter a name and a currency label."
    with connect() as c:
        c.execute("UPDATE users SET full_name=?, currency_label=? WHERE user_id=?",
                  (name.strip(), currency.strip()[:10], uid))
    return ""


def change_password(uid, current, new, confirm):
    user = get_user(uid)
    if not bcrypt.checkpw(current.encode(), user["password_hash"].encode()):
        return "Current password is incorrect."
    problem = password_problem(new)
    if problem:
        return problem
    if new != confirm:
        return "New passwords do not match."
    with connect() as c:
        c.execute("UPDATE users SET password_hash=? WHERE user_id=?",
                  (bcrypt.hashpw(new.encode(), bcrypt.gensalt(11)).decode(), uid))
    return ""


# ---------- categories ----------
def categories(uid, ctype=None):
    sql, args = "SELECT * FROM categories WHERE user_id=?", [uid]
    if ctype:
        sql, args = sql + " AND category_type=?", args + [ctype]
    with connect() as c:
        return [dict(r) for r in c.execute(sql + " ORDER BY category_type, category_name", args)]


def add_category(uid, name, ctype):
    if not name.strip():
        return "Enter a category name."
    try:
        with connect() as c:
            c.execute("INSERT INTO categories (user_id, category_name, category_type) VALUES (?,?,?)",
                      (uid, name.strip(), ctype))
    except sqlite3.IntegrityError:
        return f'A {ctype.lower()} category named "{name.strip()}" already exists.'
    return ""


def rename_category(uid, cid, new_name):
    try:
        with connect() as c:
            c.execute("UPDATE categories SET category_name=? WHERE category_id=? AND user_id=?",
                      (new_name.strip(), cid, uid))
    except sqlite3.IntegrityError:
        return "A category with that name already exists for that type."
    return ""


def delete_category(uid, cid):
    with connect() as c:
        row = c.execute("SELECT is_default FROM categories WHERE category_id=? AND user_id=?", (cid, uid)).fetchone()
        used = c.execute("SELECT COUNT(*) FROM transactions WHERE category_id=? AND user_id=?", (cid, uid)).fetchone()[0]
        if not row:
            return "Category not found."
        if row["is_default"]:
            return "Default categories cannot be deleted."
        if used:
            return f"This category is used by {used} transaction(s) and cannot be deleted."
        c.execute("DELETE FROM categories WHERE category_id=? AND user_id=?", (cid, uid))
    return ""


# ---------- transactions ----------
def save_transaction(uid, ttype, category_id, amount_text, tdate, method, note, transaction_id=None):
    paisa = to_paisa(amount_text)
    if paisa is None:
        return "Enter a valid amount greater than zero."
    with connect() as c:
        # the category must belong to this user and match the type (same rule as the Windows app)
        ok = c.execute("SELECT 1 FROM categories WHERE category_id=? AND user_id=? AND category_type=?",
                       (category_id, uid, ttype)).fetchone()
        if not ok:
            return "The category does not match this transaction type."
        args = (category_id, ttype, paisa, tdate.isoformat(), method or "Cash", note.strip() or None)
        if transaction_id:
            c.execute("UPDATE transactions SET category_id=?, transaction_type=?, amount=?, transaction_date=?, "
                      "payment_method=?, note=? WHERE transaction_id=? AND user_id=?", args + (transaction_id, uid))
        else:
            c.execute("INSERT INTO transactions (category_id, transaction_type, amount, transaction_date, "
                      "payment_method, note, user_id) VALUES (?,?,?,?,?,?,?)", args + (uid,))
    return ""


def delete_transaction(uid, tid):
    with connect() as c:
        c.execute("DELETE FROM transactions WHERE transaction_id=? AND user_id=?", (tid, uid))


def search_transactions(uid, start, end_exclusive, ttype=None, category_id=None, text=None):
    sql = ("SELECT t.*, c.category_name FROM transactions t JOIN categories c ON c.category_id=t.category_id "
           "WHERE t.user_id=? AND t.transaction_date>=? AND t.transaction_date<?")
    args = [uid, start.isoformat(), end_exclusive.isoformat()]
    if ttype:
        sql, args = sql + " AND t.transaction_type=?", args + [ttype]
    if category_id:
        sql, args = sql + " AND t.category_id=?", args + [category_id]
    if text and text.strip():
        sql += " AND (c.category_name LIKE ? OR t.note LIKE ? OR t.payment_method LIKE ?)"
        args += [f"%{text.strip()}%"] * 3
    sql += " ORDER BY t.transaction_date DESC, t.transaction_id DESC"
    with connect() as c:
        return [dict(r) for r in c.execute(sql, args)]


def totals(uid, start=None, end_exclusive=None):
    """(income, expense) in paisa. Without dates it is the all-time total."""
    sql = ("SELECT COALESCE(SUM(CASE WHEN transaction_type='Income' THEN amount END),0),"
           "COALESCE(SUM(CASE WHEN transaction_type='Expense' THEN amount END),0) FROM transactions WHERE user_id=?")
    args = [uid]
    if start:
        sql, args = sql + " AND transaction_date>=? AND transaction_date<?", args + [start.isoformat(), end_exclusive.isoformat()]
    with connect() as c:
        r = c.execute(sql, args).fetchone()
    return r[0], r[1]


def expense_by_category(uid, start, end_exclusive):
    with connect() as c:
        rows = c.execute("SELECT c.category_name, SUM(t.amount) FROM transactions t JOIN categories c "
                         "ON c.category_id=t.category_id WHERE t.user_id=? AND t.transaction_type='Expense' "
                         "AND t.transaction_date>=? AND t.transaction_date<? GROUP BY c.category_id "
                         "ORDER BY SUM(t.amount) DESC", (uid, start.isoformat(), end_exclusive.isoformat()))
        return [(r[0], r[1]) for r in rows]


def monthly_expenses(uid, end_month, months=6):
    result, m = [], end_month
    for _ in range(months):
        result.append((m.strftime("%b %Y"), totals(uid, m, next_month(m))[1]))
        m = prev_month(m)
    return result[::-1]


def breakdown(uid, start, end_exclusive, ttype=None, category_id=None):
    sql = ("SELECT c.category_name, t.transaction_type, COUNT(*) n, SUM(t.amount) total FROM transactions t "
           "JOIN categories c ON c.category_id=t.category_id WHERE t.user_id=? AND t.transaction_date>=? "
           "AND t.transaction_date<?")
    args = [uid, start.isoformat(), end_exclusive.isoformat()]
    if ttype:
        sql, args = sql + " AND t.transaction_type=?", args + [ttype]
    if category_id:
        sql, args = sql + " AND t.category_id=?", args + [category_id]
    sql += " GROUP BY c.category_id, t.transaction_type ORDER BY t.transaction_type, total DESC"
    with connect() as c:
        return [dict(r) for r in c.execute(sql, args)]


# ---------- budget ----------
def get_budget(uid, month):
    with connect() as c:
        r = c.execute("SELECT budget_amount FROM monthly_budgets WHERE user_id=? AND budget_month=?",
                      (uid, month.isoformat())).fetchone()
    return r[0] if r else None


def save_budget(uid, month, amount_text):
    paisa = to_paisa(amount_text)
    if paisa is None:
        return "Enter a valid budget amount greater than zero."
    with connect() as c:
        c.execute("INSERT INTO monthly_budgets (user_id, budget_month, budget_amount) VALUES (?,?,?) "
                  "ON CONFLICT(user_id, budget_month) DO UPDATE SET budget_amount=excluded.budget_amount",
                  (uid, month.isoformat(), paisa))
    return ""


def delete_budget(uid, month):
    with connect() as c:
        c.execute("DELETE FROM monthly_budgets WHERE user_id=? AND budget_month=?", (uid, month.isoformat()))


# ---------- loans ----------
def add_loan(uid, person, ltype, amount_text, ldate, due, note):
    paisa = to_paisa(amount_text)
    if not person.strip():
        return "Please enter your friend's name."
    if paisa is None:
        return "Enter a valid amount greater than zero."
    if due and due < ldate:
        return "The return date cannot be before the loan date."
    with connect() as c:
        c.execute("INSERT INTO loans (user_id, person_name, loan_type, amount, loan_date, due_date, note) "
                  "VALUES (?,?,?,?,?,?,?)", (uid, person.strip(), ltype, paisa, ldate.isoformat(),
                                             due.isoformat() if due else None, note.strip() or None))
    return ""


def loans(uid):
    with connect() as c:
        rows = c.execute("SELECT l.*, COALESCE((SELECT SUM(p.amount) FROM loan_payments p WHERE p.loan_id=l.loan_id),0) AS paid "
                         "FROM loans l WHERE l.user_id=? ORDER BY l.loan_date DESC, l.loan_id DESC", (uid,)).fetchall()
    out = []
    for r in rows:
        d = dict(r)
        d["left"] = max(0, d["amount"] - d["paid"])
        d["status"] = ("Settled" if d["left"] == 0 else
                       "Overdue" if d["due_date"] and d["due_date"] < date.today().isoformat() else "Open")
        out.append(d)
    return out


def add_payment(uid, loan_id, amount_text, pdate, note):
    paisa = to_paisa(amount_text)
    if paisa is None:
        return "Enter a valid amount greater than zero."
    conn = connect()
    try:
        conn.execute("BEGIN IMMEDIATE")      # lock, then check what is left (like the SQL transaction in the Windows app)
        row = conn.execute("SELECT amount - COALESCE((SELECT SUM(amount) FROM loan_payments WHERE loan_id=?),0) "
                           "FROM loans WHERE loan_id=? AND user_id=?", (loan_id, loan_id, uid)).fetchone()
        if row is None:
            conn.rollback()
            return "Loan not found."
        if paisa > row[0]:
            conn.rollback()
            return f"That is more than the {money(row[0])} still left."
        conn.execute("INSERT INTO loan_payments (loan_id, user_id, amount, payment_date, note) VALUES (?,?,?,?,?)",
                     (loan_id, uid, paisa, pdate.isoformat(), note.strip() or None))
        conn.commit()
    finally:
        conn.close()
    return ""


def payments(uid, loan_id):
    with connect() as c:
        return [dict(r) for r in c.execute("SELECT * FROM loan_payments WHERE loan_id=? AND user_id=? "
                                           "ORDER BY payment_date DESC, payment_id DESC", (loan_id, uid))]


def delete_payment(uid, pid):
    with connect() as c:
        c.execute("DELETE FROM loan_payments WHERE payment_id=? AND user_id=?", (pid, uid))


def delete_loan(uid, loan_id):
    with connect() as c:
        c.execute("DELETE FROM loans WHERE loan_id=? AND user_id=?", (loan_id, uid))


def loan_totals(uid):
    owe = owed = overdue = 0
    for l in loans(uid):
        if l["status"] == "Settled":
            continue
        if l["loan_type"] == "Borrowed":
            owe += l["left"]
        else:
            owed += l["left"]
        overdue += l["status"] == "Overdue"
    return owe, owed, overdue


def cash_in_hand(uid):
    """All income - all expenses + money borrowed - money lent (same formula as the Windows app)."""
    income, expense = totals(uid)
    owe, owed, _ = loan_totals(uid)
    return income - expense + owe - owed


# ---------- insights (rule based, always available) ----------
def summary_text(uid, month):
    user = get_user(uid)
    label = user["currency_label"]
    income, expense = totals(uid, month, next_month(month))
    lines = [f"Month: {month:%B %Y}", f"Income: {money(income, label)}", f"Expenses: {money(expense, label)}",
             f"Savings: {money(income - expense, label)}"]
    budget = get_budget(uid, month)
    if budget:
        pct, _ = budget_level(budget, expense)
        lines.append(f"Budget: {money(budget, label)} ({pct:.0f}% used)")
    for name, total in expense_by_category(uid, month, next_month(month)):
        lines.append(f"Expense - {name}: {money(total, label)}")
    prev_exp = totals(uid, prev_month(month), month)[1]
    lines.append(f"Expenses last month: {money(prev_exp, label)}")
    return "\n".join(lines)


def basic_insights(uid, month):
    user = get_user(uid)
    label = user["currency_label"]
    income, expense = totals(uid, month, next_month(month))
    tips = []
    if income == 0 and expense == 0:
        return ["No transactions recorded for this month yet. Add income and expenses to see insights."]
    if income > 0:
        rate = (income - expense) / income * 100
        tips.append(f"You saved {rate:.0f}% of your income this month." if rate >= 0
                    else "You spent more than you earned this month.")
    top = expense_by_category(uid, month, next_month(month))
    if top and expense > 0:
        tips.append(f"Your biggest expense is {top[0][0]} ({money(top[0][1], label)}, {top[0][1] / expense * 100:.0f}% of spending).")
    prev_exp = totals(uid, prev_month(month), month)[1]
    if prev_exp > 0:
        change = (expense - prev_exp) / prev_exp * 100
        tips.append(f"Spending is {abs(change):.0f}% {'higher' if change > 0 else 'lower'} than last month.")
    budget = get_budget(uid, month)
    if budget:
        pct, level = budget_level(budget, expense)
        tips.append({"ok": f"You are on track: {pct:.0f}% of the budget is used.",
                     "warning": f"Warning: {pct:.0f}% of the budget is already used.",
                     "over": f"You are over budget: {pct:.0f}% of the budget has been spent."}[level])
    return tips


# ---------- optional AI insights (Google Gemini REST API) ----------
def ai_insights(summary, api_key, model="gemini-3.5-flash-lite", timeout=25):
    """Returns (text, error). Needs a Gemini API key; never raises."""
    prompt = ("You are a friendly personal finance coach for a student. Using only the numbers below, write 4 short "
              "bullet points: what went well, where spending is high, and 2 practical tips for next month. "
              "Do not invent numbers.\n\n" + summary)
    body = json.dumps({"contents": [{"parts": [{"text": prompt}]}]}).encode()
    req = urllib.request.Request(
        f"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent", data=body,
        headers={"Content-Type": "application/json", "x-goog-api-key": api_key})
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            data = json.load(resp)
        return data["candidates"][0]["content"]["parts"][0]["text"], ""
    except Exception as ex:  # network, quota, wrong model name, wrong key ...
        return "", f"AI service not available ({type(ex).__name__}). Showing the basic insights instead."


# ---------- demo data ----------
DEMO_EMAIL, DEMO_PASSWORD = "demo@example.com", "Demo@1234"


def seed_demo():
    """Creates the demo account with sample data once (for judges and demos)."""
    init_db()
    if register("Demo User", DEMO_EMAIL, DEMO_PASSWORD):
        return
    user = login(DEMO_EMAIL, DEMO_PASSWORD)
    uid, today = user["user_id"], date.today()
    cat = {(c["category_name"], c["category_type"]): c["category_id"] for c in categories(uid)}
    first = month_start(today)
    prev = prev_month(first)
    rows = [
        ("Income", "Salary", 85000, first, "Bank Transfer", "Monthly salary"),
        ("Income", "Freelance", 12000, first + timedelta(days=2), "Mobile Wallet", "Logo design"),
        ("Expense", "Bills", 9500, first + timedelta(days=1), "Bank Transfer", "Electricity and internet"),
        ("Expense", "Food", 14200, first + timedelta(days=3), "Cash", "Groceries and lunch"),
        ("Expense", "Transport", 5200, first + timedelta(days=4), "Cash", "Fuel"),
        ("Expense", "Education", 20000, first + timedelta(days=5), "Bank Transfer", "Course fee"),
        ("Expense", "Shopping", 7800, first + timedelta(days=6), "Debit Card", "Clothes"),
        ("Expense", "Entertainment", 2500, first + timedelta(days=7), "Cash", "Movie"),
        ("Income", "Salary", 85000, prev, "Bank Transfer", "Monthly salary"),
        ("Expense", "Food", 16800, prev + timedelta(days=4), "Cash", "Groceries"),
        ("Expense", "Bills", 9100, prev + timedelta(days=6), "Bank Transfer", "Bills"),
        ("Expense", "Transport", 6100, prev + timedelta(days=9), "Cash", "Fuel"),
    ]
    for ttype, name, amount, d, method, note in rows:
        save_transaction(uid, ttype, cat[(name, ttype)], str(amount), min(d, today), method, note)
    save_budget(uid, first, "60000")
    add_loan(uid, "Ali", "Borrowed", "5000", first, first + timedelta(days=20), "For fees")
    add_loan(uid, "Sara", "Lent", "3000", first, first + timedelta(days=25), "")
    ali = next(l for l in loans(uid) if l["person_name"] == "Ali")
    add_payment(uid, ali["loan_id"], "2000", min(first + timedelta(days=3), today), "First part")
