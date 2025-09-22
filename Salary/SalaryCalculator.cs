using System;

namespace SalaryWeb.Salary;

/// <summary>
/// 薪資計算器
/// 使用策略模式支援不同的薪資計算公式
/// </summary>
public class SalaryCalculator
{
    private readonly ISalaryFormula _salaryFormula;

    /// <summary>
    /// 預設建構子，使用標準薪資計算公式
    /// </summary>
    public SalaryCalculator()
        : this(new StandardSalaryFormula()) { }

    /// <summary>
    /// 建構子，注入薪資計算公式
    /// </summary>
    /// <param name="salaryFormula">薪資計算公式</param>
    public SalaryCalculator(ISalaryFormula salaryFormula)
    {
        _salaryFormula = salaryFormula ?? throw new ArgumentNullException(nameof(salaryFormula));
    }

    /// <summary>
    /// 計算薪資
    /// </summary>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    public float Calculate(float workHours, int hourlyWage, int privateDayOffHours)
    {
        return _salaryFormula.Calculate(workHours, hourlyWage, privateDayOffHours);
    }

    /// <summary>
    /// 取得目前使用的計算公式名稱
    /// </summary>
    public string CurrentFormulaName => _salaryFormula.FormulaName;

    /// <summary>
    /// 靜態方法，使用標準公式計算薪資（向後相容）
    /// </summary>
    /// <param name="workHours">工作時數</param>
    /// <param name="hourlyWage">時薪</param>
    /// <param name="privateDayOffHours">事假時數</param>
    /// <returns>計算後的薪資</returns>
    public static float CalculateWithStandardFormula(
        float workHours,
        int hourlyWage,
        int privateDayOffHours
    )
    {
        var calculator = new SalaryCalculator(new StandardSalaryFormula());
        return calculator.Calculate(workHours, hourlyWage, privateDayOffHours);
    }
}
