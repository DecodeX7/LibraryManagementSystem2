using LibraryManagementSystem2.Data;
using LibraryManagementSystem2.Services;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<BookService>();
builder.Services.AddSession();
builder.Services.AddScoped<RequestService>();
builder.Services.AddScoped<IssueService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<LibrarianService>();
builder.Services.AddScoped<StudentService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=RoleSelection}/{id?}");

app.Run();
