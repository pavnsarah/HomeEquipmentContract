using HomeEquipmentContract.Services.Excel;
using HomeEquipmentContract.Services.Interfaces;
using HomeEquipmentContract.Services.Pdf;
using Microsoft.Extensions.FileProviders;
using HomeEquipmentContract.Models;
using HomeEquipmentContract.Services.Email;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register app services (DI)
builder.Services.AddScoped<IWfhInventoryExcelReaderService, WfhInventoryExcelReaderService>();
builder.Services.AddScoped<IAgreementPdfService, ITextAgreementPdfService>();

builder.Services.Configure<DirectSendSettings>(
   builder.Configuration.GetSection("DirectSendSettings"));

builder.Services.AddScoped<IEmailService, DirectSendEmailService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "Images")),
    RequestPath = "/images"
});

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();