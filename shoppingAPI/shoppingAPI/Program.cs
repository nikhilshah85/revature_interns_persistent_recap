var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//we have different types of clients/users, some will be allowed to execute all the get, put, post and delete
//some will be allowed only get part, some get and put, some post and delete
//we can create multiple policies for various users and applications
builder.Services.AddCors( options => {
options.AddDefaultPolicy(builder =>
 {
     builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
 });
    //add more policies for clientA, ClientB, ClientC
});
//options.AddPolicy("clientA", builder =>
//{
//};
//options.AddPolicy("ClientB", builder =>
//{
//};
//options.AddPolicy("ClientC", builder =>
//{
//}



builder.Services.AddSingleton(typeof(shoppingAPI.Models.Products));
//builder.Services.AddTransient(typeof(shoppingAPI.Models.Products));
//builder.Services.AddScoped(typeof(shoppingAPI.Models.Products));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(); //Cors is a middleware, every middleware needs some configuration, which we have done above for this
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
