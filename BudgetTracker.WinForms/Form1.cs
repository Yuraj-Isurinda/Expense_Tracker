using System.ComponentModel;
using BudgetTracker.WinForms.Data;
using BudgetTracker.WinForms.Models;

namespace BudgetTracker.WinForms;

public partial class Form1 : Form
{
    private readonly ExpenseRepository _repo = new();
    private BindingList<Expense> _binding = new();
    private Expense? _selected;

    public Form1()
    {
        InitializeComponent();
        InitUi();
        LoadData();
    }

    private void InitUi()
    {
        // Categories into combo boxes
        cbCategory.DataSource = Enum.GetValues(typeof(Category));
        cbFilterCategory.DataSource = Enum.GetValues(typeof(Category));

        // Grid columns (auto)
        gridExpenses.AutoGenerateColumns = true;
        gridExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridExpenses.MultiSelect = false;
        gridExpenses.ReadOnly = true;

        // Events
        gridExpenses.SelectionChanged += (_, __) => OnGridSelectionChanged();
        btnAdd.Click += (_, __) => OnAdd();
        btnUpdate.Click += (_, __) => OnUpdate();
        btnDelete.Click += (_, __) => OnDelete();
        btnFilter.Click += (_, __) => LoadData();
        btnClearFilters.Click += (_, __) => ClearFilters();

        // Defaults
        dtDate.Value = DateTime.Today;
        numAmount.Minimum = 0.01M;
        numAmount.Value = 1.00M;

        // Optional: nicer currency display
        gridExpenses.CellFormatting += (s, e) =>
        {
            if (gridExpenses.Columns[e.ColumnIndex].DataPropertyName == nameof(Expense.Amount)
                && e.Value is decimal d)
                e.Value = d.ToString("C");
            if (gridExpenses.Columns[e.ColumnIndex].DataPropertyName == nameof(Expense.Date)
                && e.Value is DateTime dt)
                e.Value = dt.ToString("yyyy-MM-dd");
        };
    }

    private void LoadData()
    {
        DateTime? from = chkFrom.Checked ? dtFrom.Value.Date : null;
        DateTime? to   = chkTo.Checked   ? dtTo.Value.Date   : null;
        Category? cat  = chkCat.Checked  ? (Category?)cbFilterCategory.SelectedItem : null;

        var data = _repo.Query(from, to, cat).ToList();
        _binding = new BindingList<Expense>(data);
        gridExpenses.DataSource = _binding;

        UpdateSummary(data);
    }

    private void UpdateSummary(IEnumerable<Expense> items)
    {
        var total = items.Sum(x => x.Amount);
        lblTotal.Text = $"Total: {total:C}";

        var byCat = items
            .GroupBy(x => x.Category)
            .Select(g => $"{g.Key}: {g.Sum(x => x.Amount):C}");

        lblByCategory.Text = "By Category: " + string.Join("  |  ", byCat);
    }

    private void ClearFilters()
    {
        chkFrom.Checked = chkTo.Checked = chkCat.Checked = false;
        LoadData();
    }

    private void OnGridSelectionChanged()
    {
        if (gridExpenses.CurrentRow?.DataBoundItem is Expense e)
        {
            _selected = e;
            dtDate.Value = e.Date;
            cbCategory.SelectedItem = e.Category;
            txtDescription.Text = e.Description;
            numAmount.Value = e.Amount <= numAmount.Maximum
                ? e.Amount
                : numAmount.Maximum;
        }
    }

    private void OnAdd()
    {
        if (numAmount.Value <= 0) { MessageBox.Show("Amount must be > 0"); return; }

        var e = new Expense
        {
            Date = dtDate.Value.Date,
            Category = (Category)cbCategory.SelectedItem,
            Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim(),
            Amount = numAmount.Value
        };

        _repo.Add(e);
        LoadData();
        ClearEditor();
    }

    private void OnUpdate()
    {
        if (_selected is null) { MessageBox.Show("Select an expense to update."); return; }

        _selected.Date = dtDate.Value.Date;
        _selected.Category = (Category)cbCategory.SelectedItem;
        _selected.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();
        _selected.Amount = numAmount.Value;

        _repo.Update(_selected);
        LoadData();
    }

    private void OnDelete()
    {
        if (_selected is null) return;
        if (MessageBox.Show("Delete this expense?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _repo.Delete(_selected.Id);
            LoadData();
            ClearEditor();
        }
    }

    private void ClearEditor()
    {
        dtDate.Value = DateTime.Today;
        cbCategory.SelectedIndex = 0;
        txtDescription.Clear();
        numAmount.Value = 1.00M;
        _selected = null;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        _repo.Dispose();
    }
}
