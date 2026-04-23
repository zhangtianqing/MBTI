using System;
using System.Collections.Generic;

namespace MBTI.Internal
{
    /// <summary>
    /// 内部计分器
    /// </summary>
    internal sealed class ScoreCalculator
    {
        private readonly int[] _dimensionScores = new int[4];

        /// <summary>
        /// 记录答案：A 为正分，B 为负分
        /// </summary>
        public void RecordAnswer(MBTIDimension dimension, bool choseA)
        {
            int idx = (int)dimension;
            _dimensionScores[idx] += choseA ? 1 : -1;
        }

        /// <summary>
        /// 根据各维度得分计算 MBTI 类型
        /// </summary>
        public MBTIResult CalculateResult()
        {
            var type = DetermineType();
            var scores = new Dictionary<MBTIDimension, int>();
            var tendencies = new Dictionary<MBTIDimension, string>();

            foreach (MBTIDimension dim in Enum.GetValues(typeof(MBTIDimension)))
            {
                int score = _dimensionScores[(int)dim];
                scores[dim] = score;
                tendencies[dim] = GetTendencyText(dim, score);
            }

            return new MBTIResult
            {
                Type = type,
                TypeName = TypeDescriptions.GetTypeName(type),
                ShortDescription = TypeDescriptions.GetShortDescription(type),
                FullDescription = TypeDescriptions.GetFullDescription(type),
                DimensionScores = scores,
                DimensionTendency = tendencies
            };
        }

        private MBTIType DetermineType()
        {
            bool e = _dimensionScores[(int)MBTIDimension.EI] >= 0;
            bool s = _dimensionScores[(int)MBTIDimension.SN] >= 0;
            bool t = _dimensionScores[(int)MBTIDimension.TF] >= 0;
            bool j = _dimensionScores[(int)MBTIDimension.JP] >= 0;

            // 组合成 16 种类型
            string code = (e ? "E" : "I") + (s ? "S" : "N") + (t ? "T" : "F") + (j ? "J" : "P");
            return (MBTIType)Enum.Parse(typeof(MBTIType), code);
        }

        private static string GetTendencyText(MBTIDimension dim, int score)
        {
            if (score > 0) return GetPositiveTendency(dim);
            if (score < 0) return GetNegativeTendency(dim);
            return "倾向不明显";
        }

        private static string GetPositiveTendency(MBTIDimension dim)
        {
            switch (dim)
            {
                case MBTIDimension.EI: return "外向 (E)";
                case MBTIDimension.SN: return "感觉 (S)";
                case MBTIDimension.TF: return "思考 (T)";
                case MBTIDimension.JP: return "判断 (J)";
                default: return "";
            }
        }

        private static string GetNegativeTendency(MBTIDimension dim)
        {
            switch (dim)
            {
                case MBTIDimension.EI: return "内向 (I)";
                case MBTIDimension.SN: return "直觉 (N)";
                case MBTIDimension.TF: return "情感 (F)";
                case MBTIDimension.JP: return "感知 (P)";
                default: return "";
            }
        }
    }
}
