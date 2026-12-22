using System.Runtime.InteropServices;

public class BudgetEntry
{
    public int income { get; set; }
    public int expenses { get; set; }
    public int savings { get; set; }
    public int id { get; set; } // Различать записи по id
    public int? foodExpenses { get; set; } // Добавляем поле для расходов на еду
    public int? transportExpenses { get; set; } // Добавляем поле для расходов на транспорт
    public DateTime CreatedAt { get; set; } // Дата создания записи
    public int Remaining => income - expenses - savings;
}