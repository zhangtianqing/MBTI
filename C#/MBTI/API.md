# MBTI 库 API 说明

## 公开接口（对外仅暴露以下类型）

### 1. MBTIAssessment —— 测验主入口

```csharp
var assessment = new MBTIAssessment();
assessment.Start();

// 循环答题
while (assessment.HasNextQuestion())
{
    var q = assessment.GetCurrentQuestion();
    // 展示 q.Text, q.OptionA, q.OptionB
    assessment.SubmitAnswer('A');  // 或 'B'，或 SubmitAnswer(1)/SubmitAnswer(2)
}

var result = assessment.GetResult();
```

#### 方法

| 方法 | 说明 |
|------|------|
| `Start()` | 开始测验 |
| `GetCurrentQuestion()` | 获取当前题目 |
| `SubmitAnswer(char choice)` | 提交答案，'A' 或 'B' |
| `SubmitAnswer(int choice)` | 提交答案，1=A, 2=B |
| `HasNextQuestion()` | 是否还有下一题 |
| `GetResult()` | 获取结果（测验完成后） |
| `Reset()` | 重置，可重新开始 |

#### 属性

| 属性 | 说明 |
|------|------|
| `TotalQuestions` | 总题数（80） |
| `CurrentQuestionIndex` | 当前题号（1-based） |
| `IsCompleted` | 是否已完成 |
| `IsActive` | 是否进行中 |

### 2. MBTIQuestion —— 题目

- `Index`：题号
- `Text`：题干
- `OptionA` / `OptionB`：选项 A、B

### 3. MBTIResult —— 测验结果

- `Type`：MBTIType 枚举（16 种类型）
- `TypeName`：类型中文名（如「建筑师」）
- `ShortDescription`：简短描述
- `FullDescription`：详细描述
- `DimensionScores`：各维度得分
- `DimensionTendency`：各维度倾向说明

### 4. 枚举

- **MBTIType**：ISTJ, ISFJ, INFJ, INTJ, ISTP, ISFP, INFP, INTP, ESTP, ESFP, ENFP, ENTP, ESTJ, ESFJ, ENFJ, ENTJ
- **MBTIDimension**：EI, SN, TF, JP

### 5. 异常（建议捕获处理）

| 异常 | 触发场景 |
|------|----------|
| `MBTIAssessmentNotActiveException` | 未 Start 或已完成后调用答题/获取题目 |
| `MBTIAssessmentIncompleteException` | 未完成时调用 GetResult |
| `MBTIInvalidAnswerException` | SubmitAnswer 传入非 A/B 或 非 1/2 |
| `MBTIInternalException` | 库内部状态异常 |

内部实现（`MBTI.Internal` 命名空间）不对外暴露。
