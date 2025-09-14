
# 对话记账 - AI聊天助手

一个仿照ChatGPT界面的聊天应用，使用C# Web API作为后端，集成DeepSeek AI API实现多轮对话。

## 功能特性

- 🎨 仿照ChatGPT的现代化聊天界面
- 🤖 集成DeepSeek AI API进行智能对话
- 💬 支持多轮对话和历史记录
- 📱 响应式设计，支持移动端
- 🔄 实时打字效果和加载动画
- 📝 会话管理和清空功能

## 技术栈

### 后端
- .NET 8.0
- ASP.NET Core Web API
- HttpClient (调用DeepSeek API)
- CORS支持

### 前端
- HTML5 + CSS3
- 原生JavaScript (ES6+)
- Font Awesome 图标
- 响应式设计

## 项目结构

```
对话记账/
├── Controllers/
│   └── ChatController.cs          # 聊天API控制器
├── Models/
│   └── ChatMessage.cs             # 数据模型
├── Services/
│   ├── IDeepSeekService.cs        # DeepSeek服务接口
│   ├── DeepSeekService.cs         # DeepSeek API调用服务
│   └── ChatHistoryService.cs      # 聊天历史管理服务
├── index.html                     # 前端页面
├── style.css                      # 样式文件
├── script.js                      # 前端JavaScript
├── Program.cs                     # 应用程序入口
├── appsettings.json              # 配置文件
└── ChatApp.csproj                # 项目文件
```

## 快速开始

### 1. 环境要求

- .NET 8.0 SDK
- Visual Studio 2022 或 VS Code
- 现代浏览器

### 2. 运行项目

1. 打开命令行，进入项目目录
2. 恢复NuGet包：
   ```bash
   dotnet restore
   ```

3. 运行项目：
   ```bash
   dotnet run
   ```

4. 打开浏览器访问：`https://localhost:5001` 或 `http://localhost:5000`

### 3. 配置API密钥

API密钥已预配置在 `appsettings.json` 中：
```json
{
  "DeepSeek": {
    "ApiKey": "sk-5c2a6915c85d4d3a83146e8d9721c799"
  }
}
```

如需更换API密钥，请修改 `appsettings.json` 文件。

## API接口

### 发送消息
- **POST** `/api/chat/send`
- **请求体**：
  ```json
  {
    "message": "你好",
    "sessionId": "可选的会话ID"
  }
  ```

### 获取聊天历史
- **GET** `/api/chat/history/{sessionId}`

### 清空聊天历史
- **DELETE** `/api/chat/history/{sessionId}`

### 获取所有会话
- **GET** `/api/chat/sessions`

## 使用说明

1. **开始对话**：在输入框中输入消息，按回车或点击发送按钮
2. **新对话**：点击左侧"新对话"按钮开始新的聊天会话
3. **查看历史**：左侧面板显示所有聊天会话，点击可切换
4. **清空对话**：点击右上角清空按钮删除当前会话

## 特色功能

### 智能输入
- 自动调整输入框高度
- 字符计数显示
- 支持Shift+Enter换行

### 视觉效果
- 打字动画效果
- 加载状态指示
- 平滑滚动和过渡动画

### 响应式设计
- 桌面端和移动端适配
- 侧边栏在移动端自动隐藏

## 注意事项

- 请确保网络连接正常，以便调用DeepSeek API
- API调用可能需要几秒钟时间，请耐心等待
- 聊天历史存储在内存中，重启应用会丢失历史记录

## 开发说明

如需修改或扩展功能：

1. **添加新的API接口**：在 `ChatController.cs` 中添加新的Action
2. **修改AI模型**：在 `DeepSeekService.cs` 中调整请求参数
3. **自定义界面**：修改 `style.css` 和 `index.html`
4. **添加新功能**：在 `script.js` 中扩展前端逻辑

## 许可证

MIT License

