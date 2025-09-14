using ChatApp.Services;
using ChatApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// 智能查找项目根目录中的 wwwroot
var currentDir = Directory.GetCurrentDirectory();
var wwwrootPath = FindWwwRootDirectory(currentDir);

Console.WriteLine($"当前工作目录: {currentDir}");
Console.WriteLine($"找到的 wwwroot 路径: {wwwrootPath}");
Console.WriteLine($"wwwroot 目录存在: {Directory.Exists(wwwrootPath)}");

// 使用 WebApplicationOptions 正确配置 WebRoot
var options = new WebApplicationOptions
{
    Args = args,
    WebRootPath = Directory.Exists(wwwrootPath) ? wwwrootPath : null
};

var builder = WebApplication.CreateBuilder(options);

if (Directory.Exists(wwwrootPath))
{
    Console.WriteLine($"已设置 wwwroot 为: {wwwrootPath}");
}
else
{
    Console.WriteLine($"警告: 未找到 wwwroot 目录，使用默认路径");
}

// 递归向上查找 wwwroot 目录
static string FindWwwRootDirectory(string startDir)
{
    var current = new DirectoryInfo(startDir);
    
    while (current != null)
    {
        var wwwrootPath = Path.Combine(current.FullName, "wwwroot");
        if (Directory.Exists(wwwrootPath))
        {
            return wwwrootPath;
        }
        current = current.Parent;
    }
    
    // 如果没找到，返回默认路径
    return Path.Combine(startDir, "wwwroot");
}

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 添加CORS服务
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 配置数据库
builder.Services.AddDbContext<ChatDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=chat.db"));

// 注册HttpClient
builder.Services.AddHttpClient("DeepSeek", client =>
{
    client.Timeout = TimeSpan.FromSeconds(60); // 设置60秒超时
});

// 注册服务
builder.Services.AddScoped<DatabaseChatHistoryService>();
builder.Services.AddScoped<IDeepSeekService, DeepSeekService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJwtService, JwtService>();

// 配置JWT认证
var jwtSecretKey = builder.Configuration["Jwt:SecretKey"] ?? "your-super-secret-key-that-is-at-least-32-characters-long";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ChatApp";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "ChatAppUsers";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecretKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// 配置监听地址
app.Urls.Add("http://localhost:5001");
app.Urls.Add("http://0.0.0.0:5001");

// 初始化数据库
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ChatDbContext>();
    try
    {
        // 确保数据库和表被创建
        var created = context.Database.EnsureCreated();
        Console.WriteLine($"数据库创建状态: {(created ? "新创建" : "已存在")}");
        
        // 验证表是否存在
        var canConnect = context.Database.CanConnect();
        Console.WriteLine($"数据库连接状态: {(canConnect ? "成功" : "失败")}");
        
        // 测试Users表访问
        var userCount = context.Users.Count();
        Console.WriteLine($"Users表记录数: {userCount}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"数据库初始化错误: {ex.Message}");
        Console.WriteLine($"错误详情: {ex}");
        
        // 如果出现错误，尝试删除并重新创建数据库
        try
        {
            Console.WriteLine("尝试重新创建数据库...");
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            Console.WriteLine("数据库重新创建成功！");
        }
        catch (Exception recreateEx)
        {
            Console.WriteLine($"重新创建数据库失败: {recreateEx.Message}");
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

// 配置静态文件服务
app.UseStaticFiles();
Console.WriteLine($"静态文件根目录: {app.Environment.WebRootPath}");

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 配置特定页面路由
app.MapFallbackToFile("/login", "login.html");
app.MapFallbackToFile("/admin", "admin.html");

// 配置根路径直接映射到index.html
app.MapGet("/", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.SendFileAsync(Path.Combine(app.Environment.WebRootPath!, "index.html"));
});

// 配置默认fallback路由（必须在最后）
app.MapFallbackToFile("index.html");

app.Run();
