public record ExpenseDto(int Id, decimal Amount, DateOnly Date, string Description, int CategoryId, string Category);
public record CategoryDto(int Id, string Name);
public record ExpenseInput(decimal Amount, DateOnly Date, string Description, int CategoryId);
public record CategoryInput(string Name);
public record CategoryTotal(string Category, decimal Total);
public record SummaryDto(DateOnly Start, DateOnly End, decimal Total, List<CategoryTotal> ByCategory);

public record ValidationProblem(Dictionary<string, string[]> Errors);