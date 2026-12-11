# Snap.Hutao.Server – Agent Handbook

欢迎来到 Snap.Hutao.Server 仓库。本指南面向未来的 AI Agent，帮助快速了解项目背景、目录结构、开发流程以及常见注意事项。

## 仓库概览
- **项目类型**：ASP.NET Core Web API（单项目结构），配合 Quartz 任务、EF Core、Redis、Sentry 等组件。
- **主要目标**：为胡桃客户端及相关服务提供后端接口，同时暴露部分静态页面（例如 `wwwroot/redeem.html`）。
- **项目边界**：面向客户端的公共 API（补丁分发、静态资源、壁纸、Enka 代理等）已拆分到独立仓库 `Snap.Hutao.API`，本仓库不再包含该 Web 应用及其类库。
- **代码风格**：启用 StyleCop Analyzers，自带 `stylecop.json`；所有 C# 源文件都包含版权头部注释。

## 目录速览
```
/ (仓库根目录)
├── src/                 解决方案与部署脚本
│   └── Snap.Hutao.Server/
│       ├── Snap.Hutao.Server.sln  主解决方案
│       ├── docker-compose.yml, run.sh 等部署资产
│       └── Snap.Hutao.Server/     主 Web API 项目（Controller/Service/Job/Model/Core/Extension/Migrations 等文件夹）
├── README.md
└── LICENSE
```
进入子目录前，请先检查是否存在额外的 `AGENTS.md`，遵循就近原则：越靠近文件的说明优先级越高。

## 配置
- 所有设置通过 `.env` 传递，模板为 `src/Snap.Hutao.Server/.env.example`，本地文件为同目录的 `.env`（已忽略，禁止提交）。
- 键名使用 ASP.NET Core 环境变量格式：`ConnectionStrings__PrimaryMysql8`、`App__JwtRaw`、`App__Smtp__Password`，嵌套配置用双下划线。
- `Core/DotEnvConfiguration` 会在启动时自动向当前目录和程序目录逐级查找 `.env`；真实环境变量优先于 `.env`。

## 控制器接口文档规范
- 所有公开的控制器动作（HTTP 接口函数）必须使用 `[SwaggerOperation]` 特性提供 `Summary` 与 `Description`，描述应指导对接方完成调用。
- 当使用 `[SwaggerOperation]` 提供文档时，避免额外编写会与之重复的 XML 注释；仅在无法通过特性表达时再补充其他注释。
- `Description` 推荐使用多行原始字符串并包含：
  - 请求体或查询参数中需要关注的字段列表。
  - 调用方的注意事项，但不得泄露内部实现细节（例如加密方式、数据库结构等）。
- 说明文字应保持简洁、面向调用方，避免暴露内部实现。

## 编码与提交守则
- 先阅读并遵守子目录的 `AGENTS.md`。
- 不得移除或修改现有版权头部注释。
- PR/提交信息需清晰描述改动目的；若引入 Breaking Change，需在说明中明确指出并更新相关文档。

如需在仓库任意位置新增说明，请补充或更新对应 `AGENTS.md`，确保后续 Agent 能快速接手。祝开发顺利！
