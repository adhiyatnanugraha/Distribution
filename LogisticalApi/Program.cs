using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using LogisticalApi.Models.Settings;
using LogisticalApi.Services.Interface.INative;
using LogisticalApi.Services.Native;
using MongoDB.Bson.Serialization.Conventions;
using LogisticalApi.Repositories.Interface;
using LogisticalApi.Repositories.MongoDb;
using LogisticalApi.Helpers;
using LogisticalApi.Services.Interface;
using LogisticalApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ControlGlobalApi.Services.Interface;
using LogisticalApi.Services.Interface.IUniversal;
using LogisticalApi.Services.Universal;
using LogisticalApi.Models;
using ControlGlobalApi.Services;
using NLog;
using NLog.Web;
using Microsoft.OpenApi.Models;
using LogisticalApi.Services.Interface.IAnalytics;
using LogisticalApi.Services.Analytics;
using LogisticalApi.Services.Interface.IControlTower;
using LogisticalApi.Services.ControlTower;
using LogisticalApi.Aggregations.Analytics;
using LogisticalApi.Aggregations;
using LogisticalApi.Services.Interface.IGlobalFunction;
using LogisticalApi.Services.GlobalFunction;
using LogisticalApi.Aggregations.ControlTower;
using LogisticalApi.Aggregations.TradeLanes;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.Text.Json.Serialization;
using DinkToPdf.Contracts;
using DinkToPdf;
using LogisticalApi.Services.Staff;
using OfficeOpenXml;

internal class Program
{
    private static void Main(string[] args)
    {
        var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();
        var builder = WebApplication.CreateBuilder(args);
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        ConfigurationManager configuration = builder.Configuration;

        //* BEFORE CONTINUING, REMIND THAT WE ARE IN WHAT ENVIRONMENT
        var appSettingsSection = builder.Configuration.GetSection("AppSettings");
        var appSettings = appSettingsSection.Get<AppSettings>();

        string cwEnv = appSettings?.CWServer?.ToUpper() ?? "UNKNOWN";

        (string envName, ConsoleColor fgColor, bool requiresConfirmation) = cwEnv switch
        {
            "TST" => ("Development", ConsoleColor.Green, false),
            "TRN" => ("Staging", ConsoleColor.Yellow, false),
            "PRD" => ("Production", ConsoleColor.Red, true), // Set to true to enable beep
            _ => ("Unknown", ConsoleColor.Gray, false)
        };

        // Set text color
        Console.ForegroundColor = fgColor;

        // Print environment banner
        Console.WriteLine("===========================================");
        Console.WriteLine($" CWServer Environment: [{envName}] (CWServer = {cwEnv}) ");
        Console.WriteLine("===========================================");

        // Reset to default colors right after banner
        Console.ResetColor();

        // Beep if in Production
        if (requiresConfirmation)
        {
            Console.Beep(); // <-- Ding!
        }


        Console.WriteLine($"Running in {envName}...");
        //* ===================================

        BsonSerializer.RegisterSerializer(new GuidSerializer(MongoDB.Bson.BsonType.String));
        BsonSerializer.RegisterSerializer(new DateTimeOffsetSerializer(MongoDB.Bson.BsonType.String));

        var conventionPack = new ConventionPack { new IgnoreExtraElementsConvention(true) };
        ConventionRegistry.Register("IgnoreExtraElements", conventionPack, type => true);

        // Set the maximum file size limit for Kestrel (self-hosted) or IIS (if hosted on IIS)
        builder.Services.Configure<KestrelServerOptions>(options =>
        {
            options.Limits.MaxRequestBodySize = 1L * 1024 * 1024 * 1024; // 1GB
        });

        // Set the same max size for request handling (form data, etc.)
        builder.Services.Configure<FormOptions>(options =>
        {
            options.ValueLengthLimit = 1 * 1024 * 1024 * 1024; // 1GB
            options.MultipartBodyLengthLimit = 1L * 1024 * 1024 * 1024; // 1GB for multipart uploads (file uploads)
        });

        builder.Services.AddSingleton<IMongoClient>(servicesProvider =>
        {
            var settings = configuration.GetSection(nameof(MongoDbSettings)).Get<MongoDbSettings>();

            // Configure MongoClientSettings
            var config = MongoClientSettings.FromConnectionString(settings.ConnectionString);

            if (settings.UseSSL)
            {
                // Load the .pem certificate
                var clientCertificate = new X509Certificate2(settings.PemFilePath);
                config.SslSettings = new SslSettings
                {
                    ClientCertificates = new[] { clientCertificate },
                    ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
                };
                config.AllowInsecureTls = true;
            }

            return new MongoClient(config);
        });

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSingleton<IUriService>(o =>
        {
            var accessor = o.GetRequiredService<IHttpContextAccessor>();
            var request = accessor.HttpContext.Request;
            var uri = string.Concat(request.Scheme, "://", request.Host.ToUriComponent());
            return new UriService(uri);
        });

        builder.Services.AddCors();

        builder.Services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
        builder.Services.Configure<AwsSettings>(configuration.GetSection("AwsSettings"));
        builder.Services.Configure<SftpInboundSettings>(configuration.GetSection("SftpInboundSettings"));
        builder.Services.Configure<MinioSettings>(configuration.GetSection("MiniOSettings"));
        builder.Services.Configure<EmailDetail>(configuration.GetSection("EmailDetail"));
        builder.Services.Configure<EnvSettings>(configuration.GetSection("EnvSettings"));

        builder.Services.AddScoped<INativeStaffService, NativeStaffService>();
        builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
        builder.Services.AddScoped<IConsolService, ConsolService>();
        builder.Services.AddScoped<INativeCountryService, NativeCountryService>();
        builder.Services.AddScoped<IGoodsPackService, GoodsPackService>();
        builder.Services.AddScoped<ILastMilestoneService, LastMilestoneService>();
        builder.Services.AddScoped<INativeOrganizationService, NativeOrganizationService>();
        builder.Services.AddScoped<INativeCompanyService, NativeCompanyService>();
        builder.Services.AddScoped<INativeUnlocoService, NativeUnlocoService>();
        builder.Services.AddScoped<INativeVesselService, NativeVesselService>();
        builder.Services.AddScoped<INativeRequestService, NativeRequestService>();
        builder.Services.AddScoped<IMainService, MainService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IMailgunService, MailgunService>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<IStatusService, StatusService>();
        builder.Services.AddScoped<ITransportDetailService, TransportDetailService>();
        builder.Services.AddScoped<IBookingShipmentService, BookingShipmentService>();
        builder.Services.AddScoped<IVendorBookingService, VendorBookingService>();
        builder.Services.AddScoped<IShipInstructionService, ShipInstructionService>();
        builder.Services.AddScoped<IAuthenticationMailService, AuthenticationMailService>();
        builder.Services.AddScoped<IUniversalDocumentRequestService, UniversalDocumentRequestService>();
        builder.Services.AddScoped<IUniversalShipmentDetailsService, UniversalShipmentDetailsService>();
        builder.Services.AddScoped<IUniversalShipmentRequestService, UniversalShipmentRequestService>();
        builder.Services.AddScoped<IUniversalShipmentService, UniversalShipmentService>();
        builder.Services.AddScoped<IDocumentService, DocumentService>();
        builder.Services.AddScoped<IContactService, ContactService>();
        builder.Services.AddScoped<IMinioService, MinioService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<IUserActivityService, UserActivityService>();
        builder.Services.AddScoped<IWebScrapingService, WebScrapingService>();
        builder.Services.AddScoped<IVolumeService, VolumeService>();
        builder.Services.AddScoped<IPerformanceService, PerformanceService>();
        builder.Services.AddScoped<IOverviewService, OverviewService>();
        builder.Services.AddScoped<ITradeLanesService, TradeLanesService>();
        builder.Services.AddScoped<ISalesService, SalesService>();
        builder.Services.AddScoped<IMetadataService, MetadataService>();
        builder.Services.AddScoped<IControlTowerCustomerService, ControlTowerCustomerService>();
        builder.Services.AddScoped<IControlTowerFinanceService, ControlTowerFinanceService>();
        builder.Services.AddScoped<IContainerService, ContainerService>();
        builder.Services.AddScoped<IUniversalTransactionService, UniversalTransactionService>();
        //builder.Services.AddScoped<IInquiryService, InquiryService>();

        builder.Services.AddSingleton<IMDbUniversalTransactionsRepository, MDbUniversalTransactionsRepository>();
        builder.Services.AddSingleton<IMDbConsolRepository, MDbConsolRepository>();
        builder.Services.AddSingleton<IMDbNativeStaffRepository, MDbNativeStaffRepository>();
        builder.Services.AddSingleton<IMDbContainerDetailRepository, MDbContainerDetailRepository>();
        builder.Services.AddSingleton<IMDbNativeCountryRepository, MDbNativeCountryRepository>();
        builder.Services.AddSingleton<IMDbNativeCountryStateRepository, MDbNativeCountryStateRepository>();
        builder.Services.AddSingleton<IMDbProductLinesRepository, MDbProductLinesRepository>();
        builder.Services.AddSingleton<IMDbLastMilestoneDetailRepository, MDbLastMilestoneDetailRepository>();
        builder.Services.AddSingleton<IMDbNativeOrganizationRepository, MDbNativeOrganizationRepository>();
        builder.Services.AddSingleton<IMDbNativeCompanyRepository, MDbNativeCompanyRepository>();
        builder.Services.AddSingleton<IMDbNativeUnlocoRepository, MDbNativeUnlocoRepository>();
        builder.Services.AddSingleton<IMDbNativeVesselRepository, MDbNativeVesselRepository>();
        builder.Services.AddSingleton<IMDbOrderDetailsRepository, MDbOrderDetailsRepository>();
        builder.Services.AddSingleton<IMDbStatusRepository, MDbStatusRepository>();
        builder.Services.AddSingleton<IMDbTransportDetailRepository, MDbTransportDetailRepository>();
        builder.Services.AddSingleton<IMDbBookingShipmentsRepository, MDbBookingShipmentsRepository>();
        builder.Services.AddSingleton<IMDbVendorBookingRepository, MDbVendorBookingRepository>();
        builder.Services.AddSingleton<IMDbShipInstructionRepository, MDbShipInstructionRepository>();
        builder.Services.AddSingleton<IMDbBookingFormOptionsRepository, MDbBookingFormOptionsRepository>();
        builder.Services.AddSingleton<IMDbReferenceNumberRepository, MDbReferenceNumberRepository>();
        builder.Services.AddSingleton<IMDbUniversalDocumentRequestRepository, MDbUniversalDocumentRequestRepository>();
        builder.Services.AddSingleton<IMDbSimpleUniversalDocumentRequestRepository, MDbSimpleUniversalDocumentRequestRepository>();
        builder.Services.AddSingleton<IMDbUniversalShipmentsRepository, MDbUniversalShipmentsRepository>();
        builder.Services.AddSingleton<IMDbFileUploadRepository, MDbFileUploadRepository>();
        builder.Services.AddSingleton<IMDbNotificationRepository, MDbNotificationRepository>();
        builder.Services.AddSingleton<IMDbUserActivityRepository, MDbUserActivityRepository>();
        builder.Services.AddSingleton<IMDbSSERepository, MDbSSERepository>();
        builder.Services.AddSingleton<IMDbIFBNewsRepository, MDbIFBNewsRepository>();
        builder.Services.AddSingleton<IMDbContainerShipmentRepository, MDbContainerShipmentRepository>();

        builder.Services.AddSingleton<CurrentStaffHelper>();
        builder.Services.AddSingleton<SubShipmentChecker>();
        builder.Services.AddSingleton<VolumeAggregations>();
        builder.Services.AddSingleton<BookingAggregation>();
        builder.Services.AddSingleton<GlobalFilter>();
        builder.Services.AddSingleton<PerformanceAggregation>();
        builder.Services.AddSingleton<ShipmentAggregation>();
        builder.Services.AddSingleton<CostAggregations>();
        builder.Services.AddSingleton<TradeLaneAggregation>();
        builder.Services.AddSingleton<SalesAggregation>();
        builder.Services.AddSingleton<TableAggregations>();
        builder.Services.AddSingleton<RoleMapping>();
        builder.Services.AddSingleton<BookingShipmentChecker>();
        builder.Services.AddSingleton<MilestoneChecker>();
        builder.Services.AddSingleton<SftpHelper>();
        builder.Services.AddSingleton<ControlTowerFinanceRepository>();

        // Register DinkToPdf converter
        var converter = new SynchronizedConverter(new PdfTools());
        builder.Services.AddSingleton<IConverter>(converter);

        // Register your PDFService (transient or singleton, either is okay now)
        builder.Services.AddSingleton<PDFService>();

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddControllers().AddXmlSerializerFormatters();
        builder.Services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(option =>
        {
            option.SwaggerDoc("v1", new OpenApiInfo { Title = "Demo API", Version = "v1" });
            option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter a valid token",
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = "Bearer"
            });
            option.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type=ReferenceType.SecurityScheme,
                            Id="Bearer"
                        }
                    },
                    new string[]{}
                }
            });
        });
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"];
        var issuer = builder.Configuration["Jwt:Issuer"];
        var audience = builder.Configuration["Jwt:Audience"];

        if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(audience))
        {
            throw new InvalidOperationException("JWT configuration is incomplete. Check Jwt:Key, Jwt:Issuer, and Jwt:Audience.");
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
        builder.Services.AddMvc();
        builder.Services.AddRazorPages();

        //builder.Services.AddAuthentication(options =>
        //{
        //    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        //}).AddCookie();

        builder.Logging.ClearProviders();
        builder.Host.UseNLog();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors(x => x
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
        app.UseAuthentication();
        app.UseMiddleware<JwtMiddleware>();

        app.UseAuthorization();

        app.MapRazorPages();

        app.MapControllers();

        app.Run();
    }
}