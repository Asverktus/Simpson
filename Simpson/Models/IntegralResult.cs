using System.Collections.Generic;

namespace Simpson
{
  public class IntegralResult
  {
    public double Value { get; set; }

    public int Subintervals { get; set; }

    public double EstimatedError { get; set; }

    public List<CalculationStep> History { get; set; }
        = new List<CalculationStep>();
  }

  public class CalculationStep
  {
    public int Iteration { get; set; }

    public int Subintervals { get; set; }

    public double Value { get; set; }

    public double? EstimatedError { get; set; }
  }
}