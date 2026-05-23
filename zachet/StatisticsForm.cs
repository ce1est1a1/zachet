using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace zachet
{
    internal class StatisticsForm : Form
    {
        private List<Expense> expenses;
        private DateTime month;
        private DataGridView statisticsGrid;

        public StatisticsForm(List<Expense> expenses, DateTime month)
        {
            this.expenses = expenses;
            this.month = month;

            Text = "Статистика за " + month.ToString("MM.yyyy");
            Width = 520;
            Height = 380;
            StartPosition = FormStartPosition.CenterParent;

            CreateControls();
            FillStatistics();
        }

        private void CreateControls()
        {
            statisticsGrid = new DataGridView();
            statisticsGrid.Dock = DockStyle.Fill;
            statisticsGrid.AllowUserToAddRows = false;
            statisticsGrid.AllowUserToDeleteRows = false;
            statisticsGrid.ReadOnly = true;
            statisticsGrid.RowHeadersVisible = false;
            statisticsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            statisticsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            statisticsGrid.Columns.Add("CategoryColumn", "Категория");
            statisticsGrid.Columns.Add("SumColumn", "Сумма");
            Controls.Add(statisticsGrid);
        }

        private void FillStatistics()
        {
            ExpenseCategory[] categories = ExpenseCategoryList.GetCategories();

            int i = 0;
            while (i < categories.Length)
            {
                decimal sum = GetCategorySum(categories[i]);
                int rowIndex = statisticsGrid.Rows.Add();
                DataGridViewRow row = statisticsGrid.Rows[rowIndex];
                row.Cells[0].Value = categories[i].ToString();
                row.Cells[1].Value = sum.ToString("0.00");
                i++;
            }
        }

        private decimal GetCategorySum(ExpenseCategory category)
        {
            decimal sum = 0;
            int i = 0;
            while (i < expenses.Count)
            {
                Expense expense = expenses[i];
                if (expense.Category == category && expense.Date.Month == month.Month && expense.Date.Year == month.Year)
                {
                    sum += expense.Amount;
                }
                i++;
            }
            return sum;
        }
    }
}
