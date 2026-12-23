using System;
using System.ComponentModel.DataAnnotations;

public class CreateBudgetEntryDto
{
    [Range(0, int.MaxValue)]
    public int income { get; set; }
    [Range(0, int.MaxValue)]
    public int expenses { get; set; }
    [Range(0, int.MaxValue)]
    public int savings { get; set; }
    [Range(0, int.MaxValue)]
    public int? foodExpenses { get; set; } // Добавляем поле для расходов на еду
    [Range(0, int.MaxValue)]
    public int? transportExpenses { get; set; } // Добавляем поле для расходов на транспорт

}