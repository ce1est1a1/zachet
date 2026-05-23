using System.Collections.Generic;

namespace zachet
{
    internal class BudgetData
    {
        public List<Expense> Expenses { get; set; }
        public decimal MonthlyLimit { get; set; }

        public BudgetData()
        {
            Expenses = new List<Expense>();
            MonthlyLimit = 0;
        }
    }
}
