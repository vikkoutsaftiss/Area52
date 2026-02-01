using Core.Domain.Accommodations.Factory.AccommodationFactory;
using Core.Domain.Accommodations.Factory.ReservationFactory;
using Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Services;
using Core.Domain.Shared;
using Infrastructure.DataAccess.AccommodationRepository;
using Infrastructure.DataAccess.Factory;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<IConnectionFactory>(sp => new ConnectionFactory(connectionString));

builder.Services.AddScoped<IRepository<Accommodation>, AccommodationRepository>();
builder.Services.AddScoped<IRepository<AccommodationCustomer>, CustomerRepository>();
builder.Services.AddScoped<IAccommodationReservationFactory, ReservationFactory>();
builder.Services.AddScoped<IRepository<AccommodationReservation>, ReservationRepository>();
builder.Services.AddScoped<IRepository<Cost>, CostRepository>();
builder.Services.AddScoped<IAccommodationFactory, AccommodationFactory>();
builder.Services.AddScoped<IConnectionFactory, ConnectionFactory>();
builder.Services.AddScoped<IAccommodationService, AccommodationService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ICostService, CostService>();

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

var supportedCultures = new[] { "nl-NL" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
