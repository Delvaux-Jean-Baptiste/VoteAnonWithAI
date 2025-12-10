using System.Data.Common;
using Microsoft.Data.SqlClient;
using VoteAnonWithAI.Domain.Repositories;
using VoteAnonWithAI.Domain.Services;

namespace VoteAnonWithAI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddTransient<DbConnection>(sp => new SqlConnection(builder.Configuration.GetConnectionString("localDb")));
            builder.Services.AddScoped<IUserRepository, UserService>();
            builder.Services.AddScoped<IPollRepository, PollService>();
            builder.Services.AddScoped<IPollOptionRepository, PollOptionService>();
            builder.Services.AddScoped<IUserPollPermissionRepository, UserPollPermissionService>();
            builder.Services.AddScoped<IVoteRepository, VoteService>();
            builder.Services.AddScoped<IPollResultsRepository, PollResultsService>();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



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
