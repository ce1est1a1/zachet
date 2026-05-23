namespace zachet
{
    internal static class ExpenseCategoryList
    {
        public static ExpenseCategory[] GetCategories()
        {
            ExpenseCategory[] categories = new ExpenseCategory[5];
            categories[0] = ExpenseCategory.Еда;
            categories[1] = ExpenseCategory.Транспорт;
            categories[2] = ExpenseCategory.Развлечения;
            categories[3] = ExpenseCategory.Здоровье;
            categories[4] = ExpenseCategory.Остальное;
            return categories;
        }
    }
}
