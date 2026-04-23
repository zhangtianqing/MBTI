using System.Collections.Generic;

namespace MBTI.Internal
{
    /// <summary>
    /// 内部类型描述数据
    /// </summary>
    internal static class TypeDescriptions
    {
        private static readonly Dictionary<MBTIType, string> Names;
        private static readonly Dictionary<MBTIType, string> ShortDesc;
        private static readonly Dictionary<MBTIType, string> FullDesc;

        static TypeDescriptions()
        {
            Names = new Dictionary<MBTIType, string>
            {
                { MBTIType.ISTJ, "物流师" },
                { MBTIType.ISFJ, "守卫者" },
                { MBTIType.INFJ, "提倡者" },
                { MBTIType.INTJ, "建筑师" },
                { MBTIType.ISTP, "鉴赏家" },
                { MBTIType.ISFP, "探险家" },
                { MBTIType.INFP, "调停者" },
                { MBTIType.INTP, "逻辑学家" },
                { MBTIType.ESTP, "企业家" },
                { MBTIType.ESFP, "表演者" },
                { MBTIType.ENFP, "竞选者" },
                { MBTIType.ENTP, "辩论家" },
                { MBTIType.ESTJ, "总经理" },
                { MBTIType.ESFJ, "执政官" },
                { MBTIType.ENFJ, "主人公" },
                { MBTIType.ENTJ, "指挥官" }
            };

            ShortDesc = new Dictionary<MBTIType, string>
            {
                { MBTIType.ISTJ, "务实、负责、有条理" },
                { MBTIType.ISFJ, "温暖、忠诚、乐于助人" },
                { MBTIType.INFJ, "富有洞察力、理想主义、坚定" },
                { MBTIType.INTJ, "战略思维、独立、追求完美" },
                { MBTIType.ISTP, "冷静、务实、善于分析" },
                { MBTIType.ISFP, "灵活、审美、安静友善" },
                { MBTIType.INFP, "理想主义、富有同情心、忠于价值观" },
                { MBTIType.INTP, "逻辑、创新、追求理解" },
                { MBTIType.ESTP, "精力充沛、行动派、务实" },
                { MBTIType.ESFP, "热情、外向、活在当下" },
                { MBTIType.ENFP, "热情、创意、善于激励" },
                { MBTIType.ENTP, "聪明、好奇、善于辩论" },
                { MBTIType.ESTJ, "果断、高效、组织能力强" },
                { MBTIType.ESFJ, "关怀、尽责、善于团结" },
                { MBTIType.ENFJ, "富有魅力、善于引导、利他" },
                { MBTIType.ENTJ, "自信、果断、战略家" }
            };

            FullDesc = new Dictionary<MBTIType, string>
            {
                { MBTIType.ISTJ, "ISTJ 型的人认真负责，重视传统和秩序。他们务实、可靠，善于将计划付诸实施，注重细节和事实。在工作和生活中追求稳定与可预期性。" },
                { MBTIType.ISFJ, "ISFJ 型的人温暖体贴，忠诚可靠。他们乐于助人，关注他人的需求，善于营造和谐氛围。注重细节，在工作中勤奋且尽职尽责。" },
                { MBTIType.INFJ, "INFJ 型的人富有洞察力和理想主义。他们关注深层意义和人的潜力，追求有意义的变革。坚定而富有同情心，往往有着独特的远见。" },
                { MBTIType.INTJ, "INTJ 型的人独立思考，追求卓越。他们擅长战略规划，注重逻辑与效率。自信而有主见，常常致力于实现长远目标和系统性改进。" },
                { MBTIType.ISTP, "ISTP 型的人冷静务实，擅长分析和解决实际问题。他们动手能力强，喜欢探索事物运作原理。灵活适应，在压力下保持镇定。" },
                { MBTIType.ISFP, "ISFP 型的人安静友善，具有强烈的审美意识。他们活在当下，重视个人价值观和体验。灵活开放，不喜欢冲突，追求内心的和谐。" },
                { MBTIType.INFP, "INFP 型的人理想主义，富有同情心。他们忠于自己的价值观，追求有意义的生活。善于理解他人，富有创造力，渴望为世界带来积极影响。" },
                { MBTIType.INTP, "INTP 型的人逻辑清晰，追求知识和理解。他们善于分析复杂问题，喜欢探索理论和可能性。独立创新，对智力挑战充满热情。" },
                { MBTIType.ESTP, "ESTP 型的人精力充沛，行动力强。他们务实、直接，善于把握机会。喜欢刺激和挑战，在动态环境中表现出色，善于即兴发挥。" },
                { MBTIType.ESFP, "ESFP 型的人热情外向，活在当下。他们善于营造欢乐氛围，享受与人互动。灵活随和，注重实际体验，常常是聚会的灵魂人物。" },
                { MBTIType.ENFP, "ENFP 型的人热情富有感染力，富有创造力。他们善于发现可能性和激励他人。乐观开放，追求有意义的联系和新的体验。" },
                { MBTIType.ENTP, "ENTP 型的人聪明好奇，善于辩论和探索。他们喜欢智力挑战，善于提出新思路。灵活应变，富有创业精神，享受思想碰撞。" },
                { MBTIType.ESTJ, "ESTJ 型的人果断高效，组织能力强。他们重视秩序和传统，善于管理和执行。直接务实，追求结果，在领导岗位上表现出色。" },
                { MBTIType.ESFJ, "ESFJ 型的人关怀尽责，善于团结他人。他们重视和谐与协作，乐于支持身边的人。实际且富有同情心，是团队中可靠的支柱。" },
                { MBTIType.ENFJ, "ENFJ 型的人富有魅力，善于引导和激励他人。他们关注他人的成长，追求共同的目标。热情而有原则， 常常成为团队的精神领袖。" },
                { MBTIType.ENTJ, "ENTJ 型的人自信果断，天生的领导者。他们擅长战略规划和资源调配。目标明确，追求效率与成功，善于将愿景转化为现实。" }
            };
        }

        public static string GetTypeName(MBTIType type)
        {
            string n;
            return Names.TryGetValue(type, out n) ? n : type.ToString();
        }
        public static string GetShortDescription(MBTIType type)
        {
            string s;
            return ShortDesc.TryGetValue(type, out s) ? s : "";
        }
        public static string GetFullDescription(MBTIType type)
        {
            string f;
            return FullDesc.TryGetValue(type, out f) ? f : "";
        }
    }
}
