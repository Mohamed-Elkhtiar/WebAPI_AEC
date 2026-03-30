
using Microsoft.EntityFrameworkCore;
using WebAPI_AEC.Models;
using WebAPI_AEC.Repository;

namespace WebAPI_AEC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<Context>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });
                builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer(); 

            builder.Services.AddSwaggerGen ();
            builder.Services.AddControllers();

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
