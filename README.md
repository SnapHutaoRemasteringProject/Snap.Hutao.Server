# Snap.Hutao.Server

胡桃重制版的主服务端，提供账户、祈愿记录、深渊/剧演统计、兑换码、公告、Webhook 与后台任务等接口。

面向客户端的公共 API（补丁分发、静态资源跳转、壁纸、Enka 代理、客户端特征文件）已拆分为独立仓库 `Snap.Hutao.API`，不在本仓库中维护。

## 目录结构

```
src/Snap.Hutao.Server/
├── Snap.Hutao.Server.sln
├── docker-compose.yml
├── run.sh
├── .env                 # 本地配置，已忽略
├── .env.example         # 配置模板
└── Snap.Hutao.Server/
    ├── Controller/     HTTP 接口
    ├── Service/        业务服务
    ├── Job/            Quartz 后台任务
    ├── Model/          EF Core 实体、DbContext、DTO 与响应模型
    ├── Migrations/     EF Core 迁移
    ├── Core/           通用异步原语与辅助类型
    ├── Extension/      扩展方法
    ├── Option/         配置模型
    └── wwwroot/        静态页面
```

## 配置（.env）

复制 `src/Snap.Hutao.Server/.env.example` 为同目录的 `.env`，填入真实配置。应用启动时会自动查找并加载 `.env`（从当前目录和程序目录逐级向上），无需修改代码。

配置项使用 ASP.NET Core 的标准环境变量格式：

- `ConnectionStrings__PrimaryMysql8`、`ConnectionStrings__MetadataMysql8`
- `App__JwtRaw`、`App__Smtp__Password`、`App__Github__Token` 等
- 嵌套配置使用双下划线，例如 `App__Afdian__UserId`

真实环境变量的优先级高于 `.env`，因此 Docker/Kubernetes 注入的环境变量会覆盖文件中的值。`.env` 已被 `.gitignore` 忽略，请勿提交。

## 构建与运行

```bash
dotnet build src/Snap.Hutao.Server/Snap.Hutao.Server.sln
dotnet run --project src/Snap.Hutao.Server/Snap.Hutao.Server/Snap.Hutao.Server.csproj
```

默认监听 `http://localhost:5076`，Swagger UI 位于 `/doc`。

## 数据库迁移

迁移文件位于 `Snap.Hutao.Server/Migrations`，应用启动时自动执行 `Migrate()`。设计时工厂会先加载 `.env`，因此迁移命令也使用 `.env` 中的连接串。

```bash
cd src/Snap.Hutao.Server/Snap.Hutao.Server
dotnet ef migrations add <Name> --context AppDbContext
dotnet ef migrations add <Name> --context MetadataDbContext
```

## Docker

```bash
cd src/Snap.Hutao.Server
docker compose up -d
```
