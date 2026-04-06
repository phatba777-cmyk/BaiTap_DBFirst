using BlazorApp1.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- PHẦN ĐĂNG KÝ DỊCH VỤ (PHẢI NẰM TRƯỚC BUILD) ---
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Đăng ký kết nối Database
builder.Services.AddDbContextFactory<BlazorApp1.Models.QuanLyBanHangContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// --- PHẦN CẤU HÌNH HỆ THỐNG (SAU KHI BUILD) ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode(); // Chỗ này phải có chữ RenderMode Phát nhé

app.Run();