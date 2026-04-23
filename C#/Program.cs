using System;
using MBTI;

namespace MBTI_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var assessment = new MBTIAssessment();
            assessment.Start();

            Console.WriteLine(string.Format("MBTI 测验开始，共 {0} 题。\n", assessment.TotalQuestions));

            while (assessment.HasNextQuestion())
            {
                var q = assessment.GetCurrentQuestion();
                Console.WriteLine(string.Format("[{0}] {1}", q.Index, q.Text));
                Console.WriteLine(string.Format("  A. {0}", q.OptionA));
                Console.WriteLine(string.Format("  B. {0}", q.OptionB));
                Console.Write("请选择 (A/B): ");

                char choice;
                var input = Console.ReadLine();
                while (input == null || !char.TryParse(input.Trim().ToUpper(), out choice) || (choice != 'A' && choice != 'B'))
                {
                    Console.Write("无效输入，请选择 A 或 B: ");
                    input = Console.ReadLine();
                }

                assessment.SubmitAnswer(choice);
                Console.WriteLine();
            }

            var result = assessment.GetResult();
            Console.WriteLine(string.Format("你的 MBTI 类型: {0} - {1}", result.Type, result.TypeName));
            Console.WriteLine(string.Format("简短描述: {0}", result.ShortDescription));
            Console.WriteLine(string.Format("\n详细描述:\n{0}", result.FullDescription));
            Console.WriteLine("\n各维度倾向:");
            foreach (var kv in result.DimensionTendency)
                Console.WriteLine(string.Format("  {0}: {1}", kv.Key, kv.Value));

            Console.ReadKey();
        }
    }
}
