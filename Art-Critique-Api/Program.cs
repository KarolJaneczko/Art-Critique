using Art_Critique_Api.Entities;
using Art_Critique_Api.Models.Base;
using Art_Critique_Api.Services;
using Art_Critique_Api.Services.Interfaces;
using Art_Critique_Api.Utils;
using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;

var builder = WebApplication.CreateBuilder(args);
Encryptor.Initialize(builder.Configuration["Encryption:Key"]);
builder.Services.AddEntityFrameworkMySQL().AddDbContext<ArtCritiqueDbContext>(options => {
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrEmpty(connectionString)) {
        throw new ApiException("Cant get a connection string from appsettings");
    }
    options.UseMySQL(connectionString);
});

await AddServices();

var app = builder.Build();
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

async Task AddServices() {
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IProfileService, ProfileService>();
    builder.Services.AddScoped<IArtworkService, ArtworkService>();
    builder.Services.AddScoped<IReviewService, ReviewService>();
    builder.Services.AddScoped<ISearchService, SearchService>();
    builder.Services.AddScoped<IMailService, MailService>();
    builder.Services.AddScoped<IFeedService, FeedService>();
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    await Task.CompletedTask;
    //Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" MySql.EntityFrameworkCore -OutputDir Entities -f
}