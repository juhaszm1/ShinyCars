
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using shinycars.Models;
using shinycars.Services;
using Scalar.AspNetCore;
using System.Threading.RateLimiting;

namespace shinycars
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ShinycarsContext>(options =>
                options.UseMySQL(builder.Configuration.GetConnectionString("Mysql")!)
            );

            builder.Services.AddScoped<PasswordHasher>();
            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy("auth", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        httpContext.Connection.RemoteIpAddress?.ToString() ?? "ismeretlen",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 10,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));
            });

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();

                // főoldal: a gyökér cím átirányít a Scalar dokumentációra
                app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();
            }

            app.UseHttpsRedirection();

            app.UseRateLimiter();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
