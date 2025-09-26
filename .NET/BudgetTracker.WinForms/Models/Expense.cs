namespace BudgetTracker.WinForms.Models;

public enum Category
{
    Food, Transport, Bills, Entertainment, Health, Education, Shopping, Other
}

public class Expense
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public Category Category { get; set; } = Category.Other;

    public string? Description { get; set; }
    public decimal Amount { get; set; }
}