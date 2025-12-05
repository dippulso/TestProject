
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.EntityFrameworkCore;
using TestProject.Interfaces;

namespace TestProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<InfoContext>(options => options.UseSqlite("Data Source=app.db"));
            builder.Services.AddScoped<IAppRepository, AppRepository>();
            builder.Services.AddScoped<FileService>();
            builder.Services.AddScoped<GroupingService>(); 
            builder.Services.AddHostedService<GroupProductsTaskManager>();
            
            builder.Services.AddTransient<ExcelFileParser>();
            builder.Services.AddSingleton<FileParserFactory>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
