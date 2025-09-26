using LiteDB;
using BudgetTracker.WinForms.Models;
using System.IO;

namespace BudgetTracker.WinForms.Data;

public class ExpenseRepository : IDisposable
{
    private readonly LiteDatabase _db;
    private readonly ILiteCollection<Expense> _col;
    public ExpenseRepository(string? dbPath = null)
    {
        if (string.IsNullOrWhiteSpace(dbPath))
        {
            var dataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BudgetTracker");
            Directory.CreateDirectory(dataDir);
            dbPath = Path.Combine(dataDir, "budget.db");
        }

        _db = new LiteDatabase(dbPath);
        _col = _db.GetCollection<Expense>("expenses"); // create or use expense table and use the data in it as Expense objects
        _col.EnsureIndex(e => e.Date); //create an index on date
        _col.EnsureIndex(e => e.Category);

    }

    public IEnumerable<Expense> Query(DateTime? from = null, DateTime? to = null, Category? cat = null)
    {
        var q = _col.Query(); //select all from expenses
        if (from is not null) q = q.Where(x => x.Date >= from);
        if (to is not null) q = q.Where(x => x.Date <= to);
        if (cat is not null) q = q.Where(x => x.Category == cat);
        return q.ToList();
    }

    public Expense Add(Expense e)
    {
        _col.Insert(e);
        return e;
    }

    public void Update(Expense e) => _col.Update(e);
    public void Delete(int id) => _col.Delete(id);
    public void Dispose() => _db?.Dispose();
}