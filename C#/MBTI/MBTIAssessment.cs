using System;
using System.Linq;
using MBTI.Internal;

namespace MBTI
{
    /// <summary>
    /// MBTI 测验主入口，封装完整测验流程
    /// </summary>
    public sealed class MBTIAssessment
    {
        private readonly MBTIQuestion[] _questions;
        private readonly ScoreCalculator _calculator;
        private int _currentIndex;
        private MBTIResult _result;
        private bool _started;
        private bool _completed;

        /// <summary>
        /// 总题数
        /// </summary>
        public int TotalQuestions { get { return _questions != null ? _questions.Length : 0; } }

        /// <summary>
        /// 当前题目序号（1-based），未开始时为 0
        /// </summary>
        public int CurrentQuestionIndex { get { return _started ? _currentIndex + 1 : 0; } }

        /// <summary>
        /// 测验是否已完成
        /// </summary>
        public bool IsCompleted { get { return _completed; } }

        /// <summary>
        /// 测验是否处于进行中（已开始且未完成）
        /// </summary>
        public bool IsActive { get { return _started && !_completed; } }

        public MBTIAssessment()
        {
            _questions = QuestionBank.GetAllQuestions().ToArray();
            if (_questions == null || _questions.Length == 0)
                throw new MBTIInternalException("题目库初始化失败");
            _calculator = new ScoreCalculator();
            _currentIndex = 0;
        }

        /// <summary>
        /// 开始测验
        /// </summary>
        /// <exception cref="MBTIInternalException">内部状态异常</exception>
        public void Start()
        {
            if (_questions == null)
                throw new MBTIInternalException("题目库未初始化");
            _started = true;
            _completed = false;
            _currentIndex = 0;
            _result = null;
        }

        /// <summary>
        /// 获取当前题目；若无题目则返回 null
        /// </summary>
        /// <exception cref="MBTIAssessmentNotActiveException">测验未开始或已结束</exception>
        public MBTIQuestion GetCurrentQuestion()
        {
            EnsureActive();
            if (_currentIndex >= _questions.Length)
                return null;
            return _questions[_currentIndex];
        }

        /// <summary>
        /// 提交当前题目答案。A 表示选项 A，B 表示选项 B（不区分大小写）
        /// </summary>
        /// <param name="choice">'A' 或 'B'</param>
        /// <exception cref="MBTIAssessmentNotActiveException">测验未开始或已结束</exception>
        /// <exception cref="MBTIInvalidAnswerException">答案格式无效</exception>
        public void SubmitAnswer(char choice)
        {
            EnsureActive();
            bool choseA;
            switch (char.ToUpperInvariant(choice))
            {
                case 'A': choseA = true; break;
                case 'B': choseA = false; break;
                default:
                    throw new MBTIInvalidAnswerException(choice);
            }
            var q = GetCurrentQuestion();
            if (q == null)
                throw new MBTIAssessmentNotActiveException("当前无有效题目");
            _calculator.RecordAnswer(q.Dimension, choseA);
            _currentIndex++;
            if (_currentIndex >= _questions.Length)
            {
                _completed = true;
                _result = _calculator.CalculateResult();
            }
        }

        /// <summary>
        /// 提交当前题目答案（数值形式）。1 表示 A，2 表示 B
        /// </summary>
        /// <param name="choice">1 = A, 2 = B</param>
        /// <exception cref="MBTIAssessmentNotActiveException">测验未开始或已结束</exception>
        /// <exception cref="MBTIInvalidAnswerException">答案超出范围</exception>
        public void SubmitAnswer(int choice)
        {
            if (choice == 1)
                SubmitAnswer('A');
            else if (choice == 2)
                SubmitAnswer('B');
            else
                throw new MBTIInvalidAnswerException(string.Format("无效的答案 {0}，请使用 1(A) 或 2(B)", choice));
        }

        /// <summary>
        /// 是否还有下一题
        /// </summary>
        public bool HasNextQuestion()
        {
            if (!_started) return false;
            return _currentIndex < _questions.Length;
        }

        /// <summary>
        /// 获取测验结果。必须在测验完成后调用
        /// </summary>
        /// <exception cref="MBTIAssessmentIncompleteException">测验未完成</exception>
        public MBTIResult GetResult()
        {
            if (!_completed || _result == null)
                throw new MBTIAssessmentIncompleteException();
            return _result;
        }

        /// <summary>
        /// 重置测验状态，可重新开始
        /// </summary>
        public void Reset()
        {
            _started = false;
            _completed = false;
            _currentIndex = 0;
            _result = null;
        }

        private void EnsureActive()
        {
            if (!_started)
                throw new MBTIAssessmentNotActiveException("请先调用 Start() 开始测验");
            if (_completed)
                throw new MBTIAssessmentNotActiveException("测验已完成，无法继续答题");
        }
    }
}
