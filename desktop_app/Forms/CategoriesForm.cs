// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Add, rename and delete categories.</summary>
public class CategoriesForm : Form
{
    private readonly ModernTextBox txtName = new() { IconName = "categories", PlaceholderText = "New category name", MaxLength = 60 };
    private readonly ModernSelect cmbType = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };
    private readonly Label lblMessage = new() { AutoSize = false };

    public CategoriesForm()
    {
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        Padding = new Padding(20, 12, 14, 12);
        BuildUi();
        Load += (s, e) => RefreshData();
    }

    private void BuildUi()
    {
        var topWrap = new Panel { Dock = DockStyle.Top, Height = 150 };
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };

        var title = Theme.MakeLabel("Add a category", 12.5f, true);
        title.Location = new Point(20, 14);

        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2,
            Padding = new Padding(14, 48, 8, 0),
            BackColor = Color.Transparent
        };
        bar.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        txtName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtName.Margin = new Padding(0, 0, 12, 0);
        cmbType.Items.AddRange(new object[] { "Expense", "Income" });
        cmbType.SelectedIndex = 0;
        cmbType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbType.Margin = new Padding(0, 0, 12, 0);

        var btnAdd = Theme.MakeButton("Add", Theme.Primary, "add", 112, 44);
        btnAdd.Anchor = AnchorStyles.None;
        btnAdd.Click += (s, e) => AddCategory();

        var btnRename = Theme.MakeOutlineButton("Rename", "edit", 120, 44);
        var btnDelete = Theme.MakeButton("Delete", Theme.Danger, "delete", 112, 44);
        btnRename.Margin = new Padding(0, 0, 8, 0);
        btnDelete.Margin = new Padding(0);
        btnRename.Click += (s, e) => RenameSelected();
        btnDelete.Click += (s, e) => DeleteSelected();
        var actions = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Anchor = AnchorStyles.None,
            BackColor = Color.Transparent,
            Margin = new Padding(22, 0, 0, 0)
        };
        actions.Controls.AddRange(new Control[] { btnRename, btnDelete });

        lblMessage.Dock = DockStyle.Fill;
        lblMessage.Font = Theme.Regular(9.5f);
        lblMessage.TextAlign = ContentAlignment.MiddleLeft;
        lblMessage.BackColor = Color.Transparent;

        bar.Controls.Add(txtName, 0, 0);
        bar.Controls.Add(cmbType, 1, 0);
        bar.Controls.Add(btnAdd, 2, 0);
        bar.Controls.Add(actions, 3, 0);
        bar.Controls.Add(lblMessage, 0, 1);
        bar.SetColumnSpan(lblMessage, 4);

        card.Controls.Add(bar);
        card.Controls.Add(title);
        topWrap.Controls.Add(card);

        var gridWrap = new Panel { Dock = DockStyle.Fill };
        var gridCard = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(8) };
        Theme.StyleGrid(grid);
        Theme.AddIconColumn(grid, "icon");
        Theme.AddColumn(grid, "name", "Category", 160);
        Theme.AddColumn(grid, "type", "Type", 80);
        Theme.AddColumn(grid, "origin", "Origin", 80);
        gridCard.Controls.Add(grid);
        gridWrap.Controls.Add(gridCard);

        Controls.Add(gridWrap);
        Controls.Add(topWrap);
    }

    private void Say(string text, bool error)
    {
        lblMessage.ForeColor = error ? Theme.Danger : Theme.Success;
        lblMessage.Text = text;
    }

    private Category Selected() => grid.CurrentRow?.Tag as Category;

    private void RefreshData()
    {
        try
        {
            grid.Rows.Clear();
            foreach (var c in CategoryRepository.GetAll(SessionManager.UserId))
            {
                int i = grid.Rows.Add(CategoryIcons.Get(c.Name, c.Type), c.Name, c.Type, c.IsDefault ? "Default" : "Custom");
                grid.Rows[i].Tag = c;
                grid.Rows[i].Cells[2].Style.ForeColor = c.Type == "Income" ? Theme.Success : Theme.Danger;
            }
            grid.ClearSelection();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void AddCategory()
    {
        string name = txtName.Text.Trim();
        if (name.Length == 0) { Say("Enter a category name.", true); return; }
        try
        {
            if (!CategoryRepository.Add(SessionManager.UserId, name, cmbType.Text))
            { Say($"A {cmbType.Text.ToLower()} category named \"{name}\" already exists.", true); return; }
            txtName.Clear();
            Say("Category added.", false);
            RefreshData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void RenameSelected()
    {
        var c = Selected();
        if (c == null) { Say("Select a category first.", true); return; }
        string name = InputDialog.Show(this, "Rename category", "New name", c.Name);
        if (string.IsNullOrWhiteSpace(name) || name == c.Name) return;
        try
        {
            if (!CategoryRepository.Rename(c.CategoryId, SessionManager.UserId, name))
            { Say($"A category named \"{name}\" already exists for that type.", true); return; }
            Say("Category renamed.", false);
            RefreshData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void DeleteSelected()
    {
        var c = Selected();
        if (c == null) { Say("Select a category first.", true); return; }
        if (c.IsDefault) { Say("Default categories cannot be deleted.", true); return; }
        try
        {
            int used = CategoryRepository.CountTransactions(c.CategoryId, SessionManager.UserId);
            if (used > 0) { Say($"\"{c.Name}\" is used by {used} transaction(s) and cannot be deleted.", true); return; }
            if (!MessageHelper.Confirm($"Delete the category \"{c.Name}\"?")) return;
            CategoryRepository.Delete(c.CategoryId, SessionManager.UserId);
            Say("Category deleted.", false);
            RefreshData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
