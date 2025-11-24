
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc.ApiExplorer;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.FileProviders;
//using Microsoft.Identity.Client;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Serialization;
//using Serilog;
//using System;
//using System.Text;

//namespace Api
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var options = new WebApplicationOptions
//            {
//                Args = args,
//                WebRootPath = "uploadedfiles" // Specify the web root path here
//            };

//            var builder = WebApplication.CreateBuilder(options);

//            // Add services to the container.

//            // Serilog add to the container
//            var Logger = new LoggerConfiguration()
//                .WriteTo.Console()
//                .WriteTo.File("Logs/SOFTTASK_log.txt", rollingInterval: RollingInterval.Day)
//                .MinimumLevel.Warning()
//                .CreateLogger();

//            builder.Logging.ClearProviders();
//            builder.Logging.AddSerilog(Logger);
//            // Serilog End

//            //builder.Services.AddControllers();
//            builder.Services.AddControllers()
//           .AddNewtonsoftJson(options =>
//           {
//               options.SerializerSettings.DateFormatHandling = DateFormatHandling.IsoDateFormat;
//               options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
//               //options.SerializerSettings.Converters.Add(new CustomDateTimeConverter());
//               options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
//               //options.SerializerSettings.ContractResolver = new DefaultContractResolver
//               //{
//               //    NamingStrategy = new CamelCaseNamingStrategy()
//               //};
//           });

//            // Enable CORS
//            builder.Services.AddCors(options =>
//            {
//                options.AddPolicy("AllowAllOrigins",
//                    builder =>
//                    {
//                        builder.AllowAnyOrigin()
//                               .AllowAnyMethod()
//                               .AllowAnyHeader();
//                    });
//            });

//            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//            builder.Services.AddApiVersioning(options =>
//            {
//                options.AssumeDefaultVersionWhenUnspecified = true;
//                options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
//                options.ReportApiVersions = true;
//            });

//            builder.Services.AddVersionedApiExplorer(options =>
//            {
//                options.GroupNameFormat = "'v'VVV";
//                options.SubstituteApiVersionInUrl = true;
//            });

//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen(options =>
//            {

//                options.EnableAnnotations();
//                options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
//                {
//                    Name = "Authorization",
//                    In = ParameterLocation.Header,
//                    Type = SecuritySchemeType.ApiKey,
//                    Scheme = JwtBearerDefaults.AuthenticationScheme
//                });

//                options.AddSecurityRequirement(new OpenApiSecurityRequirement
//                {
//                    {
//                        new OpenApiSecurityScheme
//                        {
//                            Reference = new OpenApiReference
//                            {
//                                Type = ReferenceType.SecurityScheme,
//                                Id = JwtBearerDefaults.AuthenticationScheme
//                            },
//                            Scheme = "Oauth2",
//                            Name = JwtBearerDefaults.AuthenticationScheme,
//                            In = ParameterLocation.Header
//                        },
//                        new List<string>()
//                    }
//                });
//            });

//            builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();

//            // DbContext add to Container
//            builder.Services.AddDbContext<AppDbContext>(options =>
//            {
//                options.UseSqlServer(builder.Configuration.GetConnectionString("ApiConnectionString"),
//                    sqlOptions =>
//                    {
//                        // Retry up to 3 times with 5 seconds delay
//                        // sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
//                        sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);

//                    });
//            });

//            builder.Services.AddScoped<IDataInitializer, DataInitializer>();


//            // Add inject Repositories to the Container 

//            //builder.Services.AddScoped<ICompanyProfileRepository, CompanyProfileRepository>();
//            //builder.Services.AddScoped<ITokenRepository, TokenRepository>();
//            //builder.Services.AddScoped<IImageUploadRepository, ImageUploadRepository>();
//            //builder.Services.AddScoped<IAccountRepository, AccountRepository>();
//            //builder.Services.AddScoped<IBranchRepository, BranchRepository>();
//            //builder.Services.AddScoped<IStudentRegistrationRepository, StudentRegistrationRepository>();
//            //builder.Services.AddScoped<IBatchRepository, BatchRepository>();
//            //builder.Services.AddScoped<ICourseRepository, CourseRepository>();
//            //builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
//            //builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
//            //builder.Services.AddScoped<IStudentRepository, StudentRepository>();




//            //// Mapping Add to the service Container
//            //builder.Services.AddAutoMapper(typeof(AutoMapperProfiles));

//            //// Add Identity 
//            //builder.Services.AddIdentityCore<ApplicationUser>()
//            //    .AddRoles<IdentityRole>()
//            //    .AddTokenProvider<DataProtectorTokenProvider<ApplicationUser>>("Api")
//            //    .AddEntityFrameworkStores<AppDbContext>()
//            //    .AddDefaultTokenProviders();

//            //builder.Services.AddScoped<UserManager<ApplicationUser>>();




//            builder.Services.Configure<IdentityOptions>(options =>
//            {
//                options.Password.RequireDigit = false;
//                options.Password.RequireLowercase = false;
//                options.Password.RequireNonAlphanumeric = false;
//                options.Password.RequireUppercase = false;
//                options.Password.RequiredLength = 6;
//                options.Password.RequiredUniqueChars = 1;
//            });
//            // End Identity


//            // JTW Auth Add to the service cntainer
//            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//            .AddJwtBearer(options =>
//            options.TokenValidationParameters = new TokenValidationParameters
//            {
//                ValidateIssuer = true,
//                ValidateAudience = true,
//                ValidateLifetime = true,
//                ValidateIssuerSigningKey = true,
//                ValidIssuer = builder.Configuration["Jwt:Issuer"],
//                ValidAudience = builder.Configuration["Jwt:Audience"],
//                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? ""))
//            });

//            var app = builder.Build();

//            Task.Run(async () => await ApplyMigrations(app)).GetAwaiter().GetResult();


//            var versionDiscriptionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

//            // Configure the HTTP request pipeline.
//            //if (app.Environment.IsDevelopment())
//            //{


//            app.UseSwagger();
//            app.UseSwaggerUI(options =>
//            {
//                foreach (var description in versionDiscriptionProvider.ApiVersionDescriptions)
//                {
//                    options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
//                }
//            });
//            // }

//            app.UseMiddleware<GlobalExceptionHandler>();




//            app.UseHttpsRedirection();

//            app.UseStaticFiles(new StaticFileOptions
//            {
//                FileProvider = new PhysicalFileProvider(
//                  Path.Combine(Directory.GetCurrentDirectory(), "uploadedfiles")),
//                // No RequestPath specified
//            });





//            app.UseAuthentication();
//            app.UseAuthorization();



//            app.UseCors("AllowAllOrigins");
//            app.MapControllers();

//            app.Run();
//        }
//        //Apply migrations asynchronously


//        private static async Task ApplyMigrations(IHost app)
//        {
//            using (var scope = app.Services.CreateScope())
//            {
//                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//                var dataInitializer = scope.ServiceProvider.GetRequiredService<IDataInitializer>();

//                await dbContext.Database.MigrateAsync();
//                await dataInitializer.InitializeAsync();
//            }
//        }
//    }


//}