using System;
using System.Collections.Generic;

namespace MBTI
{
    /// <summary>
    /// MBTI 测验结果（只读）
    /// </summary>
    public sealed class MBTIResult
    {
        /// <summary>
        /// 确定的 MBTI 类型
        /// </summary>
        public MBTIType Type { get; internal set; }

        /// <summary>
        /// 类型中文名称
        /// </summary>
        public string TypeName { get; internal set; }

        /// <summary>
        /// 类型简短描述
        /// </summary>
        public string ShortDescription { get; internal set; }

        /// <summary>
        /// 类型详细描述
        /// </summary>
        public string FullDescription { get; internal set; }

        /// <summary>
        /// 各维度得分。正数偏向维度首字母，负数偏向次字母
        /// </summary>
        public IReadOnlyDictionary<MBTIDimension, int> DimensionScores { get; internal set; }

        /// <summary>
        /// 各维度倾向说明
        /// </summary>
        public IReadOnlyDictionary<MBTIDimension, string> DimensionTendency { get; internal set; }
    }
}
