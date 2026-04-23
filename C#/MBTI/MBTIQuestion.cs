namespace MBTI
{
    /// <summary>
    /// MBTI 测验题目
    /// </summary>
    public sealed class MBTIQuestion
    {
        /// <summary>
        /// 题目编号（从 1 开始）
        /// </summary>
        public int Index { get; internal set; }

        /// <summary>
        /// 题目文本
        /// </summary>
        public string Text { get; internal set; }

        /// <summary>
        /// 选项 A 文本（对应维度正分）
        /// </summary>
        public string OptionA { get; internal set; }

        /// <summary>
        /// 选项 B 文本（对应维度负分）
        /// </summary>
        public string OptionB { get; internal set; }

        internal MBTIDimension Dimension { get; set; }
    }
}
