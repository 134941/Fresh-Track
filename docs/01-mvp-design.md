# FreshTrack — 生活物品与临期管家（V1.0 定稿设计文档）

## 1. 项目定位
打造一个**手机与电脑自适应**的轻量化 Web 全栈应用，解决宿舍/家庭中食品、药品、护肤品等物品过期浪费的痛点；同时作为一份**规范、可落地、经得起面试追问的 C# 全栈简历项目**。

---

## 2. 技术栈选型
| 层级 | 技术选型 | 选型理由 |
| :--- | :--- | :--- |
| **后端** | **C# + ASP.NET Core Web API** | 复用已掌握的 C# 基础，强类型、高性能、工业界主流。 |
| **数据访问** | **Entity Framework Core (EF Core)** | C# 官方 ORM，直接用 C# 类和 LINQ 操作数据库。 |
| **数据库** | **SQLite** | 开发阶段零配置、单文件，通过 EF Core 降低未来切换其他数据库的成本。 |
| **安全鉴权** | **JWT + ASP.NET Core `PasswordHasher`** | 无状态令牌认证 + 官方内置密码哈希，安全且省心。 |
| **前端** | **Vue 3 + Vite + Tailwind CSS** | 结构清晰、学习曲线平缓，一套代码同时适配 PC 与手机浏览器。 |

---

## 3. 版本迭代规划（先核心闭环，再抠细节）

### V1.0（MVP 核心闭环 — 当前目标）
1. **用户系统**：注册、登录、退出（基于 JWT，实现多用户数据隔离）。
2. **物品管理（CRUD）**：录入、编辑、删除（软删除）物品，支持快捷标记“已用完 / 已丢弃”。
3. **临期状态与筛选**：
   * 动态计算状态：**已过期 / 即将过期 / 正常**（统一按北京时间计算“今天”）。
   * 规则：`剩余天数 = ExpireDate - 今天`；`< 0` 为已过期，`0 ~ NotifyDaysBefore` 为即将过期，`> NotifyDaysBefore` 为正常。
   * 支持按分类、状态、关键词筛选，默认按**过期日期升序**排列。
4. **顶部概览看板**：实时展示当前用户在用物品的“总数 / 即将过期 / 已过期”。

### V1.5（工程优化与面试加分项）
1. **联合索引与性能验证**：针对高频查询建联合索引，用 `EXPLAIN QUERY PLAN` 记录优化前后对比数据写入 README。
2. **自动化测试**：补充核心业务（日期边界、跨用户越权隔离）的单元测试与集成测试。

### V2.0（特色功能与上线）
1. **AI 拍照录入**：上传包装照片，调用多模态大模型 / OCR API 自动提取物品名称与过期日期。
2. **分级提醒系统**：用户可为物品设置不同提醒等级（如温和/常规/紧急），后端定时扫描并按等级触发不同提醒方式。
3. **数据可视化**：图表展示各分类占比与近 30 天临期趋势。
4. **容器化与线上部署**：Docker 打包并部署上线。

---

## 4. 数据库表设计（V1.0 定稿）

### 4.1 `Users`（用户表）
| 字段名 | 类型 | 约束 | 说明 |
| :--- | :--- | :--- | :--- |
| `Id` | `int` | PK, 自增 | 用户主键 |
| `Username` | `string(50)` | Unique, Not Null | 登录用户名（自动去除首尾空格） |
| `PasswordHash` | `string(255)` | Not Null | 加密后的密码哈希（绝不返回给前端） |
| `CreatedAt` | `DateTime` | Not Null | 注册时间（UTC） |

### 4.2 `Items`（物品表）
| 字段名 | 类型 | 约束 | 说明 |
| :--- | :--- | :--- | :--- |
| `Id` | `int` | PK, 自增 | 物品主键 |
| `UserId` | `int` | FK -> `Users.Id`, Not Null | 所属用户 ID（配合全局过滤器实现强制数据隔离） |
| `Name` | `string(100)` | Not Null | 物品名称 |
| `Category` | `int (Enum)` | Not Null | 枚举：`1=食品, 2=药品, 3=护肤品, 4=日用品, 5=其他` |
| `Location` | `string(50)` | Nullable | 存放位置（如：冰箱冷藏、药箱） |
| `Quantity` | `int` | Not Null, Default 1 | 数量（校验 `> 0`） |
| `Unit` | `string(20)` | Not Null, Default "个" | 单位（瓶 / 盒 / 袋 / 个） |
| `ExpireDate` | `DateOnly` | Not Null | 过期日期（最后有效日） |
| `NotifyDaysBefore` | `int` | Not Null, Default 7 | 提前几天预警（`0 ~ 365`） |
| `UsageStatus` | `int (Enum)` | Not Null, Default 0 | `0=使用中, 1=已用完, 2=已丢弃` |
| `Notes` | `string(500)` | Nullable | 备注信息 |
| `DeletedAt` | `DateTime?` | Nullable | 软删除时间（为 `null` 表示未删除） |
| `CreatedAt` | `DateTime` | Not Null | 创建时间（UTC） |
| `UpdatedAt` | `DateTime` | Not Null | 最后更新时间（UTC） |

---

## 5. RESTful API 接口清单（V1.0 定稿）

> 约定：所有请求/响应统一使用 **DTO**，禁止直接暴露数据库实体；参数校验失败返回标准 `ProblemDetails`（HTTP 400）。

| 方法 | 路径 | 是否需登录 | 功能说明 |
| :--- | :--- | :---: | :--- |
| `POST` | `/api/auth/register` | 否 | 用户注册 |
| `POST` | `/api/auth/login` | 否 | 用户登录，返回 JWT Token |
| `GET` | `/api/auth/me` | 是 | 获取当前登录用户信息 |
| `GET` | `/api/items` | 是 | 查询当前用户物品列表（支持筛选、分页、排序） |
| `GET` | `/api/items/{id}` | 是 | 获取单个物品详情 |
| `POST` | `/api/items` | 是 | 新增物品 |
| `PUT` | `/api/items/{id}` | 是 | 修改物品信息 |
| `PATCH` | `/api/items/{id}/usage-status` | 是 | 快捷更新使用状态（已用完 / 已丢弃） |
| `DELETE` | `/api/items/{id}` | 是 | 软删除物品 |
| `GET` | `/api/items/summary` | 是 | 获取首页统计概览（在用总数、临期数、已过期数） |
