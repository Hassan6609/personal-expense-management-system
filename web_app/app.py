"""Personal Expense Management System - Streamlit web version.

Student: Hassan Arshid | Roll No: [Student ID]
Run locally:  streamlit run app.py
"""
from datetime import date, timedelta

import altair as alt
import pandas as pd
import streamlit as st

import expense_core as core

st.set_page_config(page_title="Personal Expense Management System", page_icon="💰", layout="wide")
core.init_db()
core.seed_demo()          # demo account for judges: demo@example.com / Demo@1234

PAGES = ["Dashboard", "Income", "Expenses", "Transactions", "Loans", "Categories",
         "Monthly Budget", "Reports", "AI Insights", "Settings"]


def secret(name, default=""):
    try:
        return st.secrets.get(name, default)
    except Exception:          # no secrets file on a local run
        return default


def show_result(message, ok_text=""):
    """Shows an error message, or a success text when the message is empty."""
    if message:
        st.error(message)
    elif ok_text:
        st.success(ok_text)
    return not message


# ------------------------------------------------------------------ login
def login_page():
    st.title("💰 Personal Expense Management System")
    st.caption("Track income, expenses, monthly budgets and loans in one place.")
    tab_in, tab_up = st.tabs(["Sign in", "Create account"])
    with tab_in:
        with st.form("login_form"):
            email = st.text_input("Email address")
            password = st.text_input("Password", type="password")
            if st.form_submit_button("Sign in", type="primary"):
                user = core.login(email, password)
                if user:
                    st.session_state.uid = user["user_id"]
                    st.session_state.month = core.month_start(date.today())
                    st.rerun()
                st.error("Incorrect email or password.")
        st.info(f"Demo account for judges: **{core.DEMO_EMAIL}** / **{core.DEMO_PASSWORD}**")
    with tab_up:
        with st.form("register_form"):
            name = st.text_input("Full name")
            email = st.text_input("Email address", key="reg_email")
            pw = st.text_input("Password (8+ characters, A-Z, 0-9, symbol)", type="password", key="reg_pw")
            pw2 = st.text_input("Confirm password", type="password")
            if st.form_submit_button("Create account", type="primary"):
                if pw != pw2:
                    st.error("Passwords do not match.")
                else:
                    show_result(core.register(name, email, pw), "Account created. Please sign in.")


# ------------------------------------------------------------------ pages
def page_dashboard(uid, user, label, month):
    nxt = core.next_month(month)
    income, expense = core.totals(uid, month, nxt)
    all_income, all_expense = core.totals(uid)
    owe, owed, overdue = core.loan_totals(uid)
    top = core.expense_by_category(uid, month, nxt)
    budget = core.get_budget(uid, month)

    st.subheader(f"Good day, {user['full_name'].split()[0]}")
    c1, c2, c3 = st.columns(3)
    c1.metric("Current balance (cash in hand)", core.money(core.cash_in_hand(uid), label),
              help="All income - all expenses + money borrowed - money lent")
    c2.metric("Income (this month)", core.money(income, label), f"All time: {core.money(all_income, label)}", delta_color="off")
    c3.metric("Expenses (this month)", core.money(expense, label), f"All time: {core.money(all_expense, label)}", delta_color="off")
    c4, c5, c6 = st.columns(3)
    c4.metric("Monthly savings", core.money(income - expense, label))
    c5.metric("Top spending", top[0][0] if top else "-", core.money(top[0][1], label) if top else "no expenses yet", delta_color="off")
    c6.metric("You owe / friends owe you", f"{core.money(owe, label)} / {core.money(owed, label)}")

    if budget:
        pct, level = core.budget_level(budget, expense)
        st.write(f"**Monthly budget:** {pct:.0f}% of {core.money(budget, label)} used")
        st.progress(min(pct / 100, 1.0))
        if level == "warning":
            st.warning(f"Warning: {pct:.0f}% of this month's budget is already used.")
        elif level == "over":
            st.error(f"You are over budget: {pct:.0f}% of this month's budget has been spent.")
    else:
        st.caption("No budget set for this month. Open Monthly Budget to set one.")

    left, right = st.columns(2)
    with left:
        st.write("**Expenses by category**")
        if top:
            df = pd.DataFrame(top, columns=["Category", "Amount"])
            df["Amount"] = df["Amount"] / 100
            st.altair_chart(alt.Chart(df).mark_arc(innerRadius=60).encode(
                theta="Amount:Q", color="Category:N", tooltip=["Category", "Amount"]), use_container_width=True)
        else:
            st.caption("No expenses in this month.")
    with right:
        st.write("**Expenses - last 6 months**")
        df = pd.DataFrame(core.monthly_expenses(uid, month), columns=["Month", "Expenses"])
        df["Expenses"] = df["Expenses"] / 100
        st.altair_chart(alt.Chart(df).mark_bar().encode(
            x=alt.X("Month:N", sort=None), y="Expenses:Q", tooltip=["Month", "Expenses"]), use_container_width=True)

    st.write("**Recent transactions**")
    rows = core.search_transactions(uid, month, nxt)[:8]
    if rows:
        st.dataframe(transaction_table(rows, label), hide_index=True, use_container_width=True)
    else:
        st.caption("No transactions recorded for this month yet.")


def transaction_table(rows, label):
    return pd.DataFrame([{
        "Date": r["transaction_date"], "Category": r["category_name"], "Type": r["transaction_type"],
        "Payment": r["payment_method"], "Note": r["note"] or "",
        "Amount": ("+ " if r["transaction_type"] == "Income" else "- ") + core.money(r["amount"], label)} for r in rows])


def page_transactions(uid, user, label, month, fixed_type=None):
    nxt = core.next_month(month)
    st.subheader(f"{fixed_type or 'All'} transactions - {month:%B %Y}")
    f1, f2 = st.columns([2, 1])
    text = f1.text_input("Search category, note or payment", key=f"search_{fixed_type}")
    cats = core.categories(uid, fixed_type)
    names = {"All categories": None} | {f"{c['category_name']} ({c['category_type']})": c["category_id"] for c in cats}
    cat_filter = names[f2.selectbox("Category", list(names), key=f"cat_{fixed_type}")]
    rows = core.search_transactions(uid, month, nxt, fixed_type, cat_filter, text)
    inc = sum(r["amount"] for r in rows if r["transaction_type"] == "Income")
    exp = sum(r["amount"] for r in rows if r["transaction_type"] == "Expense")
    a, b, c = st.columns(3)
    a.metric("Income", core.money(inc, label))
    b.metric("Expenses", core.money(exp, label))
    c.metric("Net balance", core.money(inc - exp, label))

    page_size = 50
    pages = max(1, -(-len(rows) // page_size))
    page = st.number_input("Page", 1, pages, 1, key=f"page_{fixed_type}") if pages > 1 else 1
    shown = rows[(page - 1) * page_size: page * page_size]
    st.caption(f"Page {page} of {pages} | {len(rows)} record(s)")
    if shown:
        st.dataframe(transaction_table(shown, label), hide_index=True, use_container_width=True)
    else:
        st.caption("No transactions found for this month.")

    with st.expander("Add a transaction", expanded=not rows):
        transaction_form(uid, fixed_type or "Expense", None, f"add_{fixed_type}", month, fixed_type is not None)
    if shown:
        with st.expander("Edit or delete a transaction"):
            labels = {f"{r['transaction_date']} | {r['category_name']} | {core.money(r['amount'], label)} | {r['note'] or ''}": r
                      for r in shown}
            chosen = labels[st.selectbox("Choose a transaction", list(labels), key=f"pick_{fixed_type}")]
            transaction_form(uid, chosen["transaction_type"], chosen, f"edit_{fixed_type}_{chosen['transaction_id']}", month, True)
            if st.button("Delete this transaction", key=f"del_{fixed_type}_{chosen['transaction_id']}"):
                core.delete_transaction(uid, chosen["transaction_id"])
                st.rerun()


def transaction_form(uid, default_type, existing, key, month, lock_type):
    with st.form(key):
        types = ["Expense", "Income"]
        ttype = st.radio("Type", types, index=types.index(default_type), horizontal=True, disabled=lock_type)
        cats = core.categories(uid, ttype)
        cat_ids = [c["category_id"] for c in cats]
        cat_names = {c["category_id"]: c["category_name"] for c in cats}
        index = cat_ids.index(existing["category_id"]) if existing and existing["category_id"] in cat_ids else 0
        category = st.selectbox("Category", cat_ids, index=index, format_func=cat_names.get)
        amount = st.text_input("Amount", value=f"{existing['amount'] / 100:.2f}" if existing else "")
        default_date = date.today() if core.month_start(date.today()) == month else month
        when = st.date_input("Date", value=date.fromisoformat(existing["transaction_date"]) if existing else default_date)
        method = st.selectbox("Payment method", core.PAYMENT_METHODS,
                              index=core.PAYMENT_METHODS.index(existing["payment_method"]) if existing and existing["payment_method"] in core.PAYMENT_METHODS else 0)
        note = st.text_input("Note (optional)", value=(existing["note"] or "") if existing else "", max_chars=255)
        if st.form_submit_button("Save changes" if existing else "Save", type="primary"):
            msg = core.save_transaction(uid, ttype, category, amount, when, method, note,
                                        existing["transaction_id"] if existing else None)
            if show_result(msg, "Saved."):
                st.rerun()


def page_loans(uid, user, label, month):
    st.subheader("Loans")
    st.caption("Loans are not income or expenses. Borrowed money adds to the cash you hold; paying it back reduces it. Lending does the opposite.")
    owe, owed, overdue = core.loan_totals(uid)
    a, b, c, d = st.columns(4)
    a.metric("You owe", core.money(owe, label))
    b.metric("Owed to you", core.money(owed, label))
    c.metric("Net position", core.money(owed - owe, label))
    d.metric("Overdue loans", overdue)
    all_loans = core.loans(uid)
    view = st.selectbox("Show", ["Open loans", "All loans", "I borrowed", "I lent", "Settled"])
    shown = [l for l in all_loans if (view == "All loans" or (view == "Open loans" and l["status"] != "Settled") or
             (view == "I borrowed" and l["loan_type"] == "Borrowed") or (view == "I lent" and l["loan_type"] == "Lent") or
             (view == "Settled" and l["status"] == "Settled"))]
    if shown:
        st.dataframe(pd.DataFrame([{"Friend": l["person_name"], "Type": "I borrowed" if l["loan_type"] == "Borrowed" else "I lent",
                                    "Date": l["loan_date"], "Return by": l["due_date"] or "-",
                                    "Amount": core.money(l["amount"], label), "Paid": core.money(l["paid"], label),
                                    "Left": core.money(l["left"], label), "Status": l["status"]} for l in shown]),
                     hide_index=True, use_container_width=True)
    else:
        st.caption("No loans match this filter.")
    with st.expander("Add a loan"):
        with st.form("loan_form"):
            ltype = st.radio("Type", ["Borrowed", "Lent"], horizontal=True,
                             format_func=lambda x: "I borrowed from a friend" if x == "Borrowed" else "I lent to a friend")
            person = st.text_input("Friend's name", max_chars=60)
            amount = st.text_input("Amount")
            ldate = st.date_input("Date", value=date.today())
            use_due = st.checkbox("Set a return date")
            due = st.date_input("Return date", value=date.today() + timedelta(days=30))
            note = st.text_input("Note (optional)", max_chars=200)
            if st.form_submit_button("Save loan", type="primary"):
                if show_result(core.add_loan(uid, person, ltype, amount, ldate, due if use_due else None, note), "Loan saved."):
                    st.rerun()
    if all_loans:
        with st.expander("Payments and delete"):
            options = {f"{l['person_name']} | {l['loan_type']} | {core.money(l['amount'], label)} | {l['status']}": l for l in all_loans}
            loan = options[st.selectbox("Choose a loan", list(options))]
            st.write(f"Paid {core.money(loan['paid'], label)} of {core.money(loan['amount'], label)} - left {core.money(loan['left'], label)}")
            pay_rows = core.payments(uid, loan["loan_id"])
            if pay_rows:
                st.dataframe(pd.DataFrame([{"Date": p["payment_date"], "Amount": core.money(p["amount"], label), "Note": p["note"] or ""}
                                           for p in pay_rows]), hide_index=True, use_container_width=True)
            if loan["left"] > 0:
                with st.form(f"pay_{loan['loan_id']}"):
                    amount = st.text_input("Payment amount", value=f"{loan['left'] / 100:.2f}")
                    pdate = st.date_input("Payment date", value=date.today())
                    note = st.text_input("Note (optional)", max_chars=200, key=f"pnote_{loan['loan_id']}")
                    if st.form_submit_button("Record payment", type="primary"):
                        if show_result(core.add_payment(uid, loan["loan_id"], amount, pdate, note), "Payment recorded."):
                            st.rerun()
            else:
                st.success("This loan is fully settled.")
            if pay_rows:
                pay_labels = {f"{p['payment_date']} | {core.money(p['amount'], label)}": p["payment_id"] for p in pay_rows}
                chosen = st.selectbox("Delete a payment", list(pay_labels))
                if st.button("Delete selected payment"):
                    core.delete_payment(uid, pay_labels[chosen])
                    st.rerun()
            if st.button("Delete this loan and all its payments"):
                core.delete_loan(uid, loan["loan_id"])
                st.rerun()


def page_categories(uid, user, label, month):
    st.subheader("Categories")
    cats = core.categories(uid)
    st.dataframe(pd.DataFrame([{"Category": c["category_name"], "Type": c["category_type"],
                                "Origin": "Default" if c["is_default"] else "Custom"} for c in cats]),
                 hide_index=True, use_container_width=True)
    with st.form("cat_add"):
        name = st.text_input("New category name", max_chars=60)
        ctype = st.radio("Type", ["Expense", "Income"], horizontal=True)
        if st.form_submit_button("Add category", type="primary"):
            if show_result(core.add_category(uid, name, ctype), "Category added."):
                st.rerun()
    labels = {f"{c['category_name']} ({c['category_type']})": c for c in cats}
    chosen = labels[st.selectbox("Choose a category to rename or delete", list(labels))]
    new_name = st.text_input("New name", value=chosen["category_name"], key=f"rn_{chosen['category_id']}")
    r1, r2 = st.columns(2)
    if r1.button("Rename") and new_name.strip() and new_name != chosen["category_name"]:
        if show_result(core.rename_category(uid, chosen["category_id"], new_name), "Category renamed."):
            st.rerun()
    if r2.button("Delete"):
        if show_result(core.delete_category(uid, chosen["category_id"]), "Category deleted."):
            st.rerun()


def page_budget(uid, user, label, month):
    st.subheader(f"Budget for {month:%B %Y}")
    budget = core.get_budget(uid, month)
    expense = core.totals(uid, month, core.next_month(month))[1]
    with st.form("budget_form"):
        amount = st.text_input("Budget amount", value=f"{budget / 100:.2f}" if budget else "")
        if st.form_submit_button("Save budget", type="primary"):
            if show_result(core.save_budget(uid, month, amount), "Budget saved."):
                st.rerun()
    if budget:
        pct, level = core.budget_level(budget, expense)
        a, b, c = st.columns(3)
        a.metric("Spent so far", core.money(expense, label))
        b.metric("Budget", core.money(budget, label))
        c.metric("Remaining", core.money(budget - expense, label))
        st.progress(min(pct / 100, 1.0))
        st.write(f"{pct:.1f}% of the budget used")
        if level == "warning":
            st.warning("You are close to your limit (90% or more).")
        if level == "over":
            st.error("You are over budget.")
        if st.button("Remove budget"):
            core.delete_budget(uid, month)
            st.rerun()
    else:
        st.info("No budget set for this month.")


def page_reports(uid, user, label, month):
    st.subheader("Reports")
    c1, c2, c3, c4 = st.columns(4)
    start = c1.date_input("From", value=month)
    end = c2.date_input("To", value=core.next_month(month) - timedelta(days=1))
    ttype = c3.selectbox("Type", ["All types", "Income", "Expense"])
    cats = core.categories(uid, None if ttype == "All types" else ttype)
    names = {"All categories": None} | {f"{c['category_name']} ({c['category_type']})": c["category_id"] for c in cats}
    cat_id = names[c4.selectbox("Category", list(names))]
    if end < start:
        st.error("The 'To' date must be on or after the 'From' date.")
        return
    to_excl = end + timedelta(days=1)
    t = None if ttype == "All types" else ttype
    rows = core.breakdown(uid, start, to_excl, t, cat_id)
    income = sum(r["total"] for r in rows if r["transaction_type"] == "Income")
    expense = sum(r["total"] for r in rows if r["transaction_type"] == "Expense")
    a, b, c = st.columns(3)
    a.metric("Total income", core.money(income, label))
    b.metric("Total expenses", core.money(expense, label))
    c.metric("Savings for period", core.money(income - expense, label))
    if rows:
        st.dataframe(pd.DataFrame([{
            "Category": r["category_name"], "Type": r["transaction_type"], "Entries": r["n"],
            "Total": core.money(r["total"], label),
            "Share": f"{r['total'] / (income if r['transaction_type'] == 'Income' else expense) * 100:.1f}%"} for r in rows]),
            hide_index=True, use_container_width=True)
    else:
        st.caption("No data for this filter.")
    records = core.search_transactions(uid, start, to_excl, t, cat_id)
    if records:
        csv = pd.DataFrame([{"Date": r["transaction_date"], "Category": r["category_name"], "Description": r["note"] or "",
                             "Type": r["transaction_type"], "Amount": f"{r['amount'] / 100:.2f}"} for r in records]).to_csv(index=False)
        st.download_button("Download CSV (opens in Excel)", csv, file_name=f"Expense_Report_{start:%Y%m%d}_{end:%Y%m%d}.csv",
                           mime="text/csv")


def page_ai(uid, user, label, month):
    st.subheader(f"Spending insights - {month:%B %Y}")
    st.write("**Basic insights** (calculated from your data)")
    for tip in core.basic_insights(uid, month):
        st.write("- " + tip)
    st.divider()
    st.write("**AI coach** (Google Gemini)")
    key = secret("GEMINI_API_KEY")
    if not key:
        st.info("The AI coach is switched off because no GEMINI_API_KEY is set in the app secrets. The basic insights above still work.")
        return
    if st.button("Ask the AI coach", type="primary"):
        with st.spinner("Thinking..."):
            text, error = core.ai_insights(core.summary_text(uid, month), key, secret("GEMINI_MODEL", "gemini-3.5-flash-lite"))
        if error:
            st.warning(error)
        else:
            st.markdown(text)
        st.caption("Only the monthly totals shown in the basic summary are sent to the AI service, never your email or password.")


def page_settings(uid, user, label, month):
    st.subheader("Settings")
    with st.form("profile_form"):
        name = st.text_input("Display name", value=user["full_name"], max_chars=100)
        st.text_input("Email (cannot be changed)", value=user["email"], disabled=True)
        cur = st.text_input("Currency label (e.g. Rs, $, EUR)", value=user["currency_label"], max_chars=10)
        if st.form_submit_button("Save profile", type="primary"):
            if show_result(core.update_profile(uid, name, cur), "Profile saved."):
                st.rerun()
    with st.form("password_form"):
        cp = st.text_input("Current password", type="password")
        np_ = st.text_input("New password", type="password")
        cf = st.text_input("Confirm new password", type="password")
        if st.form_submit_button("Update password", type="primary"):
            show_result(core.change_password(uid, cp, np_, cf), "Password updated.")


# ------------------------------------------------------------------ main
def main():
    if "uid" not in st.session_state:
        login_page()
        return
    uid = st.session_state.uid
    user = core.get_user(uid)
    label = user["currency_label"]
    with st.sidebar:
        st.markdown("### 💰 Personal Expenses")
        st.caption(f"{user['full_name']}  \n{user['email']}")
        page = st.radio("Menu", PAGES, label_visibility="collapsed")
        p, m, n = st.columns([1, 3, 1])
        if p.button("◀", help="Previous month"):
            st.session_state.month = core.prev_month(st.session_state.month)
        if n.button("▶", help="Next month"):
            st.session_state.month = core.next_month(st.session_state.month)
        m.markdown(f"**{st.session_state.month:%B %Y}**")
        if st.button("Log out"):
            del st.session_state["uid"]
            st.rerun()
    month = st.session_state.month
    st.title(page)
    {"Dashboard": page_dashboard,
     "Income": lambda *a: page_transactions(*a, fixed_type="Income"),
     "Expenses": lambda *a: page_transactions(*a, fixed_type="Expense"),
     "Transactions": lambda *a: page_transactions(*a),
     "Loans": page_loans, "Categories": page_categories, "Monthly Budget": page_budget,
     "Reports": page_reports, "AI Insights": page_ai, "Settings": page_settings}[page](uid, user, label, month)


main()
