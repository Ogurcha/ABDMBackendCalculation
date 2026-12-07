namespace Abdm.Calculation.SteelConcrete.Models
{
    public class IssoSteelConcreteParameters
    {
        public int WorkSign { get; set; }

        public double Ea { get; set; }

        public double Es { get; set; }

        public double Eb { get; set; }

        public double M1 { get; set; }

        public double M2g { get; set; }

        public double Mp { get; set; }

        /// <summary>
        /// Расчетное сопротивление бетона на сжатие, МПа
        /// </summary>
        public double Rb { get; set; }

        /// <summary>
        /// Расчетное сопротивление арматуры, МПа
        /// </summary>
        public double Rr { get; set; }

        public double Sd { get; set; }

        public double L { get; set; }

        /// <summary>
        /// Расчетное сопротивление стали нижнего пояса, МПа
        /// </summary>
        public double Rs1 { get; set; }

        /// <summary>
        /// Расчетное сопротивление стали верхнего пояса, МПа
        /// </summary>
        public double Rs2 { get; set; }

        /// <summary>
        /// Предельная деформация бетона на сжатие
        /// </summary>
        public double EpsilonBetaLim { get; set; }

        /// <summary>
        /// Коэффициент пластических деформаций стальных поясов
        /// </summary>
        public double X1Coefficient { get; set; }

        public bool IsNegative { get; set; }

        public PlateTypeEnum PlateType { get; set; }

        /// <summary>
        /// Предельная характеристика ползучести бетона
        /// </summary>
        public double? TetaKrParam { get; set; }

        /// <summary>
        /// Напряжения в бетоне от усадки σ(b,shr), МПа
        /// </summary>
        public double? SigmaBetaShrParam { get; set; }

        /// <summary>
        /// апряжения в арматуре от усадки σ(a,shr), МПа
        /// </summary>
        public double? SigmaAlfaShrParam { get; set; }

        /// <summary>
        /// Напряжения в бетоне от разницы температур σ(b,t), МПа
        /// </summary>
        public double? SigmaBetaTParam { get; set; }

        /// <summary>
        /// Напряжения в арматуре от разницы температур σ(a,t), МПа
        /// </summary>
        public double? SigmaAlfaTParam { get; set; }

        /// <summary>
        /// Максимальная разность температур, С˚
        /// </summary>
        public double TMax { get; set; }

        public double SigmaBetaKrParam { get; set; }

        public double SigmaAlfaKrParam { get; set; }

    }
}
