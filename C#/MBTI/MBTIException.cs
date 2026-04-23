using System;

namespace MBTI
{
    /// <summary>
    /// MBTI 库基础异常
    /// </summary>
    public class MBTIException : Exception
    {
        public MBTIException() { }

        public MBTIException(string message) : base(message) { }

        public MBTIException(string message, Exception innerException)
            : base(message, innerException) { }
    }

    /// <summary>
    /// 测验未开始或已结束
    /// </summary>
    public sealed class MBTIAssessmentNotActiveException : MBTIException
    {
        public MBTIAssessmentNotActiveException(string message = "测验未开始或已结束")
            : base(message) { }
    }

    /// <summary>
    /// 测验未完成
    /// </summary>
    public sealed class MBTIAssessmentIncompleteException : MBTIException
    {
        public MBTIAssessmentIncompleteException(string message = "测验尚未完成，无法获取结果")
            : base(message) { }
    }

    /// <summary>
    /// 无效的答案选项
    /// </summary>
    public sealed class MBTIInvalidAnswerException : MBTIException
    {
        public MBTIInvalidAnswerException(string message = "无效的答案选项，请选择 A 或 B")
            : base(message) { }

        public MBTIInvalidAnswerException(char invalidChoice)
            : base(string.Format("无效的答案选项 '{0}'，请选择 A 或 B", invalidChoice)) { }
    }

    /// <summary>
    /// 无效的参数
    /// </summary>
    public sealed class MBTIArgumentException : MBTIException
    {
        private readonly string _paramName;

        public string ParamName { get { return _paramName; } }

        public MBTIArgumentException(string paramName, string message)
            : base(message)
        {
            _paramName = paramName;
        }
    }

    /// <summary>
    /// 库内部状态错误
    /// </summary>
    public sealed class MBTIInternalException : MBTIException
    {
        public MBTIInternalException(string message = "MBTI 库内部状态异常")
            : base(message) { }

        public MBTIInternalException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
