# MBTI 性格测评工具

> **状态**：🟢 已归档（C# 控制台版 + Web HTML 版）
> **提取日期**：2026-04-23（从根仓库提取为 Git 子模块）
> **子模块路径**：`apps/MBTI`

---

## 版本说明

本仓库包含两个独立版本的 MBTI 性格测评工具：

### C# 控制台版

- **位置**：`C#/MBTI_Console.sln`
- **框架**：.NET Framework 4.7.2
- **入口**：`C#/MBTI/Program.cs`
- **功能**：80 题完整 MBTI 测评，输出 16 种人格类型描述与维度评分
- **运行方式**：
  ```bash
  cd C#
  dotnet run --project MBTI_Console.sln
  ```

### Web HTML 版

- **位置**：`Web/MBTI_Test.html`
- **技术栈**：纯 HTML + CSS + JavaScript（零依赖）
- **设计**：深色主题，交互式问答界面
- **运行方式**：直接在浏览器中打开 `Web/MBTI_Test.html`

---

## 依赖关系

本子模块不依赖其他子模块，可独立开发。

---

## 后续建议

- 如需扩展 Web 版为完整前后端项目，可参考 `apps/LiftHacks` 的技术栈
- 如需 CLI 增强版，可引用 `apps/LocalServiceSystem` 的 .NET 基础设施
