using System;
using System.Linq;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using MoneyBackend.Middleware;
using MoneyBackend.Options;
using MoneyBackend.Persistence.Context;
using MoneyBackend.Services;
using MoneyBackend.Services.Options;
using Newtonsoft.Json;

namespace MoneyBackend
{
    public class Startup
    {
        public static readonly ILoggerFactory MyLoggerFactory
            = LoggerFactory.Create(builder => { builder.AddConsole(); });

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<JwtSettings>(Configuration.GetSection(nameof(JwtSettings)));

            services.AddAutoMapper(typeof(Startup).Assembly);

            services.AddIdentity<Persistence.Entities.User, IdentityRole<Guid>>(options =>
            {
                options.Password.RequiredLength = 8;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 10;

                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;
            })
            .AddEntityFrameworkStores<MoneyDbContext>()
            .AddDefaultTokenProviders();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration.GetSection("JwtSettings:SecretKey").Value)),
                        ValidIssuer = Configuration.GetSection("JwtSettings:Issuer").Value,
                        ValidateIssuer = true,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                    o.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = async context =>
                        {
                            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                            {
                                context.Response.Headers.Add("Token-Expired", "true");
                            }
                        }
                    };
                });

            services.AddSwaggerGen(options =>
            {
                options.EnableAnnotations();
            });

            services.AddControllers().AddJsonOptions(o =>
            {
                o.JsonSerializerOptions.IgnoreNullValues = true;
                o.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
            });


            Console.WriteLine(JsonConvert.SerializeObject(Configuration.GetSection("Hosting").Get<HostingOptions>()));
            services.AddDbContext<MoneyDbContext>(options =>
            {
                options.UseLoggerFactory(MyLoggerFactory);
                options.UseNpgsql(Configuration.GetConnectionString("MoneySql"), options =>
                {
                    var hostingOptions = Configuration.GetSection("Hosting").Get<HostingOptions>();
                    if (hostingOptions.PostgresOptions != null
                        && hostingOptions.PostgresOptions.MajorVersion.HasValue
                        && hostingOptions.PostgresOptions.MinorVersion.HasValue)
                    {
                        options.SetPostgresVersion(new Version(hostingOptions.PostgresOptions.MajorVersion.Value, hostingOptions.PostgresOptions.MinorVersion.Value));
                    }
                });
            });

            services.AddServices();

            services.AddAuthorization(o =>
            {
                o.AddPolicy("default", b =>
                {
                    b.RequireAuthenticatedUser();
                    b.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
                });
            });

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            });


            Console.WriteLine("CORS: " + Configuration.GetSection("Hosting").Get<HostingOptions>().Cors.Aggregate((l, r) => $"{l},{r}"));
            services.AddCors(options =>
            {
                options.AddPolicy("default", policy =>
                {
                    policy.WithOrigins(Configuration.GetSection("Hosting").Get<HostingOptions>().Cors)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                app.UseSwagger();

                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
                });
            }
            else
            {
                using (var context = app.ApplicationServices.GetService<MoneyDbContext>())
                {
                    context.Database.Migrate();
                }
            }

            app.UseForwardedHeaders();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors("default");

            app.UseAuthorization();

            app.UseAuthentication();

            app.UseUserContext();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers().RequireAuthorization("default");
            });
        }
    }
}
