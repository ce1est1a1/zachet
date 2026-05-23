using System;

namespace zachet
{
    internal class Expense
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public ExpenseCategory Category { get; set; }
        public DateTime Date { get; set; }
        public bool RequiredExpense { get; set; }

        public Expense()
        {
            Id = 0;
            Name = string.Empty;
            Amount = 0;
            Category = ExpenseCategory.Остальное;
            Date = DateTime.Today;
            RequiredExpense = false;
        }
    }
}
