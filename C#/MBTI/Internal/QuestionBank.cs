using System;
using System.Collections.Generic;
using System.Linq;

namespace MBTI.Internal
{
    /// <summary>
    /// 内部题目库
    /// </summary>
    internal static class QuestionBank
    {
        private static readonly QuestionDefinition[] Definitions;

        static QuestionBank()
        {
            Definitions = CreateDefinitions();
        }

        public static IReadOnlyList<MBTIQuestion> GetAllQuestions()
        {
            var list = new List<MBTIQuestion>(Definitions.Length);
            for (int i = 0; i < Definitions.Length; i++)
            {
                var d = Definitions[i];
                list.Add(new MBTIQuestion
                {
                    Index = i + 1,
                    Text = d.Text,
                    OptionA = d.OptionA,
                    OptionB = d.OptionB,
                    Dimension = d.Dimension
                });
            }
            return list;
        }

        public static int TotalCount { get { return Definitions.Length; } }

        private static QuestionDefinition[] CreateDefinitions()
        {
            return new[]
            {
                #region E-I 维度 (1-20)
                Q(MBTIDimension.EI, "在聚会中，你通常", "主动与很多人交谈", "只与少数熟人交谈"),
                Q(MBTIDimension.EI, "你更倾向于", "通过与人交流获得能量", "通过独处恢复能量"),
                Q(MBTIDimension.EI, "周末你更喜欢", "外出参加社交活动", "在家休息或独处"),
                Q(MBTIDimension.EI, "在新环境中你通常", "很快适应并主动交流", "需要时间观察和适应"),
                Q(MBTIDimension.EI, "你的朋友数量", "很多，来自不同圈子", "不多但关系亲密"),
                Q(MBTIDimension.EI, "做决定时你更依赖", "与他人的讨论", "自己的思考"),
                Q(MBTIDimension.EI, "工作时你更喜欢", "团队合作", "独立完成"),
                Q(MBTIDimension.EI, "电话响时你通常", "立刻接听", "有时想等等再接"),
                Q(MBTIDimension.EI, "你觉得自己更像", "随和开朗的人", "含蓄内敛的人"),
                Q(MBTIDimension.EI, "长时间独处会让你", "感到无聊或不安", "感到放松和自在"),
                Q(MBTIDimension.EI, "学习新东西时你偏好", "与人讨论和实践", "独自阅读和思考"),
                Q(MBTIDimension.EI, "你的社交活动安排", "经常有很多", "较少但精挑细选"),
                Q(MBTIDimension.EI, "陌生人面前你通常", "容易打开话匣子", "比较沉默寡言"),
                Q(MBTIDimension.EI, "你更享受", "即兴的聚会", "有计划的约会"),
                Q(MBTIDimension.EI, "思考问题时你倾向于", "说出来讨论", "先在脑中理清"),
                Q(MBTIDimension.EI, "多人场合你的角色", "常常是焦点或组织者", "多为倾听者或旁观者"),
                Q(MBTIDimension.EI, "能量不足时你会", "找人聊天恢复", "独自休息恢复"),
                Q(MBTIDimension.EI, "你对''认识很多人''的态度", "很有价值", "质量比数量重要"),
                Q(MBTIDimension.EI, "假期你更喜欢", "热闹的旅行", "安静的度假"),
                Q(MBTIDimension.EI, "表达想法时你", "边说边想", "想清楚再说"),
                #endregion

                #region S-N 维度 (21-40)
                Q(MBTIDimension.SN, "你更关注", "具体的事实和细节", "整体的模式和可能性"),
                Q(MBTIDimension.SN, "做计划时你倾向于", "按部就班执行", "保留灵活调整空间"),
                Q(MBTIDimension.SN, "你更喜欢", "实际可验证的信息", "创新和理论构想"),
                Q(MBTIDimension.SN, "学习时你更擅长", "记忆具体内容", "理解抽象概念"),
                Q(MBTIDimension.SN, "与人交流时你注重", "对方说的具体内容", "言外之意和氛围"),
                Q(MBTIDimension.SN, "你更信任", "经验和实践", "直觉和灵感"),
                Q(MBTIDimension.SN, "描述事物时你倾向于", "精确具体", "比喻和联想"),
                Q(MBTIDimension.SN, "解决问题时你首先", "分析已知信息", "设想多种可能"),
                Q(MBTIDimension.SN, "你更喜欢", "已知的、稳定的", "新鲜的、变化的"),
                Q(MBTIDimension.SN, "面对未来你更", "基于过去推断", "想象各种场景"),
                Q(MBTIDimension.SN, "你认为更重要", "当下的事实", "未来的可能"),
                Q(MBTIDimension.SN, "读书时你偏好", "现实题材、纪实", "科幻、哲学、抽象"),
                Q(MBTIDimension.SN, "工作方式你倾向于", "一步一步来", "先看大图再细化"),
                Q(MBTIDimension.SN, "别人说你", "脚踏实地", "富有想象"),
                Q(MBTIDimension.SN, "你更容易", "记住细节", "抓住要点"),
                Q(MBTIDimension.SN, "你喜欢", "明确清晰的指示", "开放性的探索"),
                Q(MBTIDimension.SN, "做决定时你更看重", "实际可行性", "长远意义"),
                Q(MBTIDimension.SN, "你更欣赏", "传统和经典", "创新和独特"),
                Q(MBTIDimension.SN, "沟通中你倾向", "直说重点", "委婉暗示"),
                Q(MBTIDimension.SN, "你对''可能性''的态度", "需要证据支持", "乐于探索假设"),
                #endregion

                #region T-F 维度 (41-60)
                Q(MBTIDimension.TF, "做决定时你更注重", "逻辑和公平", "对人的影响和感受"),
                Q(MBTIDimension.TF, "批评别人时你倾向于", "直接指出问题", "考虑对方感受"),
                Q(MBTIDimension.TF, "冲突中你更看重", "谁对谁错", "关系能否修复"),
                Q(MBTIDimension.TF, "你容易被", "逻辑说服", "情感打动"),
                Q(MBTIDimension.TF, "你更认同", "对事不对人", "人事难以完全分离"),
                Q(MBTIDimension.TF, "评价他人时你注重", "能力和结果", "动机和努力"),
                Q(MBTIDimension.TF, "别人向你诉苦时你更可能", "分析问题给建议", "表达理解和支持"),
                Q(MBTIDimension.TF, "工作中你优先", "完成任务", "照顾团队情绪"),
                Q(MBTIDimension.TF, "你认为更好的品质是", "公正客观", "体贴关怀"),
                Q(MBTIDimension.TF, "你更难接受", "不合逻辑的事", "不近人情的事"),
                Q(MBTIDimension.TF, "说服别人时你常用", "数据和论证", "愿景和共鸣"),
                Q(MBTIDimension.TF, "你更欣赏", "聪明理性", "善良温暖"),
                Q(MBTIDimension.TF, "决策受阻时你更在意", "逻辑是否站得住", "大家是否满意"),
                Q(MBTIDimension.TF, "你倾向于", "先想后说", "边说边感受"),
                Q(MBTIDimension.TF, "规则与人情冲突时", "规则优先", "视情况灵活"),
                Q(MBTIDimension.TF, "你更擅长", "分析利弊", "体察情绪"),
                Q(MBTIDimension.TF, "你更喜欢", "辩论和挑战", "和谐与共识"),
                Q(MBTIDimension.TF, "别人说你", "理性冷静", "感性细腻"),
                Q(MBTIDimension.TF, "你更在意", "真理和正确", "和谐与认可"),
                Q(MBTIDimension.TF, "面对不公你更可能", "据理力争", "安慰受委屈的人"),
                #endregion

                #region J-P 维度 (61-80)
                Q(MBTIDimension.JP, "你的生活节奏", "有计划、有条理", "灵活、随性"),
                Q(MBTIDimension.JP, "旅行时你更喜欢", "提前做好行程", "到了再说"),
                Q(MBTIDimension.JP, " deadline 前你通常", "提前完成", "压线完成"),
                Q(MBTIDimension.JP, "你更享受", "完成任务的成就感", "探索过程的乐趣"),
                Q(MBTIDimension.JP, "做决定时你倾向于", "尽快拍板", "收集更多信息"),
                Q(MBTIDimension.JP, "你的桌面/房间", "整洁有序", "随意但有自己逻辑"),
                Q(MBTIDimension.JP, "你更擅长", "制定计划", "随机应变"),
                Q(MBTIDimension.JP, "面对多个任务你", "列清单按顺序做", "看心情和紧迫度"),
                Q(MBTIDimension.JP, "你更容易", "说到做到", "想法多变"),
                Q(MBTIDimension.JP, "你认为更好的生活方式", "有规律可预期", "自由不拘束"),
                Q(MBTIDimension.JP, "开会/约会你通常", "准时或早到", "有时会迟到"),
                Q(MBTIDimension.JP, "你更讨厌", "计划被打乱", "被计划束缚"),
                Q(MBTIDimension.JP, "工作方式你偏好", "先规划再行动", "边做边调整"),
                Q(MBTIDimension.JP, "你更认同", "凡事预则立", "船到桥头自然直"),
                Q(MBTIDimension.JP, "做选择时你", "果断", "容易纠结"),
                Q(MBTIDimension.JP, "你的待办事项", "写下来追踪", "记在脑子里"),
                Q(MBTIDimension.JP, "你更喜欢", "有明确结论", "保持开放选项"),
                Q(MBTIDimension.JP, "别人说你", "有条理", "很随和"),
                Q(MBTIDimension.JP, "压力下你更可能", "按计划推进", "暂时放下放松"),
                Q(MBTIDimension.JP, "你更享受", "收尾和总结", "开始和探索"),
                #endregion
            };
        }

        private static QuestionDefinition Q(MBTIDimension dim, string text, string a, string b)
        {
            return new QuestionDefinition { Dimension = dim, Text = text, OptionA = a, OptionB = b };
        }

        private struct QuestionDefinition
        {
            public MBTIDimension Dimension;
            public string Text;
            public string OptionA;
            public string OptionB;
        }
    }
}
