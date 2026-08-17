using FinancialManager.Domain.Entities;

namespace FinancialManager.Desktop.Models;

public sealed class CategoryListItem
{
    public CategoryListItem(Category category)
    {
        Category = category;
    }

    public Category Category { get; }
    public string Name => Category.Name;
    public string TypeText => DisplayText.For(Category.Type);
    public string StateText => Category.IsActive ? "Ativa" : "Arquivada";
}
