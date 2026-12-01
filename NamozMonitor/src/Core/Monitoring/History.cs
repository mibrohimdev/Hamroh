using System;

namespace NamozMonitor.Core.Monitoring
{
    /// <summary>Data for the last 60 seconds.</summary>
    public sealed class History
    {
        public const int Length = 60;
        public readonly double[] Values = new double[Length];

        public void Push(double value)
        {
            Array.Copy(Values, 1, Values, 0, Length - 1);
            Values[Length - 1] = value;
        }

        public double Max
        {
            get
            {
                double m = 0;
                foreach (double v in Values) m = Math.Max(m, v);
                return m;
            }
        }
    }
}
