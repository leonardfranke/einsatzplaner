using Api.DataMigrations;
using Api.Mailjet;
using Api.Manager;
using Api.Manager.Calendar;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using Microsoft.AspNetCore.HttpOverrides;
using Mailjet.Client;
using Supabase;

var builder = WebApplication.CreateBuilder(args);
var configFile = $"appsettings.{builder.Environment.EnvironmentName}.json";
var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile(configFile).Build();
builder.Configuration.AddConfiguration(config);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.FullName);
});

var firestoreDbBuilder =
    builder.Environment.IsProduction() ?
    new FirestoreDbBuilder() { ProjectId = "einsatzplaner" } :
    new FirestoreDbBuilder() { EmulatorDetection = Google.Api.Gax.EmulatorDetection.EmulatorOnly, ProjectId = "emulator" };
builder.Services.AddSingleton(sp => firestoreDbBuilder.Build());

if (builder.Environment.IsProduction())
{
    var firebaseCredentials = Environment.GetEnvironmentVariable("FIREBASE_CREDENTIALS");
    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromJson(firebaseCredentials),
        ProjectId = "einsatzplaner",
    });
}
else
{    
    FirebaseApp.Create(new AppOptions { Credential = GoogleCredential.FromAccessToken("mock-tocken"), ProjectId = "emulator"});
}

var firebaseAuthApiBasePath =
    builder.Environment.IsProduction() ?
    "https://identitytoolkit.googleapis.com/v1/" :
    "http://127.0.0.1:9099/identitytoolkit.googleapis.com/v1/";
builder.Services.AddHttpClient("FIREBASE_AUTH", client => client.BaseAddress = new Uri(firebaseAuthApiBasePath));

var mailJetApiKey = Environment.GetEnvironmentVariable("MAILJET_API_KEY");
var mailJetSecretKey = Environment.GetEnvironmentVariable("MAILJET_SECRET_KEY");
builder.Services.AddHttpClient("MAILJET", client =>
{
    client.SetDefaultSettings();
    client.UseBasicAuthentication(mailJetApiKey, mailJetSecretKey);
});

builder.Services.AddSingleton<IMailjetClient, MyMailjetClient>(serviceProvicer =>
{
    var clientFactory = serviceProvicer.GetService<IHttpClientFactory>();
    return new MyMailjetClient(clientFactory.CreateClient("MAILJET"), builder.Environment.IsDevelopment());
});

var supabaseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL");
var supabaseKey = Environment.GetEnvironmentVariable("SUPABASE_KEY");
var supebaseOptions = new SupabaseOptions
{
    Schema = "api"
};
var client = new Client(supabaseUrl, supabaseKey, supebaseOptions);
await client.InitializeAsync();
builder.Services.AddSingleton(serviceProvider => client);

builder.Services.AddSingleton<IUserManager, UserManager>();
builder.Services.AddSingleton<IRequirementGroupManager, RequirementGroupManager>();
builder.Services.AddSingleton<IEventCategoryManager, EventCategoryManager>();
builder.Services.AddSingleton<IDepartmentManager, DepartmentManager>();
builder.Services.AddSingleton<IGroupManager, GroupManager>();
builder.Services.AddSingleton<IRoleManager, RoleManager>();
builder.Services.AddSingleton<IQualificationManager, QualificationManager>();
builder.Services.AddSingleton<IMemberManager, MemberManager>();
builder.Services.AddSingleton<IEventManager, EventManager>();
builder.Services.AddSingleton<IOptimizationManager, OptimizationManager>();
builder.Services.AddSingleton<ILocationManager, LocationManager>();
builder.Services.AddSingleton<ICalendarManager, CalendarManager>();
builder.Services.AddSingleton<Migration, Migration>();
builder.Services.AddHttpClient();

// Cloud Run terminiert TLS vor dem Container; ohne X-Forwarded-Proto wäre Request.Scheme immer "http".
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();
app.UseForwardedHeaders();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
