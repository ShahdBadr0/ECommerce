using ECommerce.API.Extensions;

namespace ECommerce
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Configure Services

            // Add services to the container.

            //Presentation services
            builder.Services.AddPresentationServices();

            //Core Services
            builder.Services.AddCoreServices(builder.Configuration);

            //Infrastructure Services
            builder.Services.AddInfastructureServices(builder.Configuration);

            //Resolve for some dependcies ==> create scope
            var app = builder.Build();

            app.UseCustomExceptionMiddleware();

            await app.SeedDbAsync();
            #endregion
          
            #region Configure Kestral Midlleware / pipelines

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //MIDDEL WARES
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseStaticFiles();

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();
            #endregion

            app.Run();


            

        }
    }
}
