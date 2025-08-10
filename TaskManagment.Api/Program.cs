using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;
using TaskManagment.Application.Developers.Commands.CreateDeveloper;
using TaskManagment.Application.Developers.Commands.DeleteDeveloper;
using TaskManagment.Application.Developers.Commands.EditDeveloper;
using TaskManagment.Application.Developers.Commands.EditUserProfile;
using TaskManagment.Application.Developers.Commands.UserLogin;
using TaskManagment.Application.Developers.Queries.GetAllDevelopers;
using TaskManagment.Application.Developers.Queries.GetDeveloperById;
using TaskManagment.Application.Mapping;
using TaskManagment.Application.Projects.Commands.ProjectCommands.CreateProject;
using TaskManagment.Application.Projects.Commands.ProjectCommands.DeleteProject;
using TaskManagment.Application.Projects.Commands.ProjectCommands.EditProject;
using TaskManagment.Application.Projects.Commands.SprintCommands.CreateSprint;
using TaskManagment.Application.Projects.Commands.SprintCommands.DeleteSprint;
using TaskManagment.Application.Projects.Commands.SprintCommands.EditSprint;
using TaskManagment.Application.Projects.Commands.TaskCommands.CreateTask;
using TaskManagment.Application.Projects.Commands.TaskCommands.DeleteTask;
using TaskManagment.Application.Projects.Commands.TaskCommands.EditTask;
using TaskManagment.Application.Projects.Queries.ProjectQueries.GetAllProjects;
using TaskManagment.Application.Projects.Queries.ProjectQueries.GetProjectById;
using TaskManagment.Application.Projects.Queries.SprintQueries.GetAllSprints;
using TaskManagment.Application.Projects.Queries.SprintQueries.GetSprintById;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetAllTasks;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetDeveloperTasks;
using TaskManagment.Application.Projects.Queries.TaskQueries.GetTaskById;
using TaskManagment.Domain.Aggregates.DeveloperAggregate;
using TaskManagment.Domain.Aggregates.ProjectAggregate;
using TaskManagment.Infrastructure.DataAccess;
using TaskManagment.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<Program>());


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DBConnectionString")));

builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IDeveloperRepository, DeveloperRepository>();

//Project
builder.Services.AddTransient<IRequestHandler<DeleteProjectCommand, Unit>, DeleteProjectCommandHandler>();
builder.Services.AddTransient<IRequestHandler<CreateProjectCommand, Unit>, CreateProjectCommandHandler>();
builder.Services.AddTransient<IRequestHandler<EditProjectCommand, Unit>, EditProjectCommandHandler>();
builder.Services.AddTransient<IRequestHandler<GetAllProjectsQuery, List<GetAllProjectsDto>>, GetAllProjectsQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetProjectByIdQuery, Project>, GetProjectByIdQueryHandler>();


//Sprints
builder.Services.AddTransient<IRequestHandler<DeleteSprintCommand, Unit>, DeleteSprintCommandHandler>();
builder.Services.AddTransient<IRequestHandler<CreateSprintCommand, Unit>, CreateSprintCommandHandler>();
builder.Services.AddTransient<IRequestHandler<EditSprintCommand, Unit>, EditSprintCommandHandler>();
builder.Services.AddTransient<IRequestHandler<GetAllSprintsQuery, List<GetAllSprintsDto>>, GetAllSprintsQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetSprintByIdQuery, GetSprintByIdDto>, GetSprintByIdQueryHandler>();


//Tasks
builder.Services.AddTransient<IRequestHandler<CreateTaskCommand, Unit>, CreateTaskCommandHandler>();
builder.Services.AddTransient<IRequestHandler<EditTaskCommand, Unit>, EditTaskCommandHandler>();
builder.Services.AddTransient<IRequestHandler<DeleteTaskCommand, Unit>, DeleteTaskCommandHandler>();
builder.Services.AddTransient<IRequestHandler<GetAllTasksQuery, List<GetAllTasksDto>>, GetAllTasksQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetTaskByIdQuery, GetTaskByIdDto>, GetTaskByIdQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetDeveloperTasksQuery, List<GetDeveloperTasksDto>>, GetDeveloperTasksQueryHandler>();


//Developers
builder.Services.AddTransient<IRequestHandler<DeleteDeveloperCommand, Unit>, DeleteDeveloperCommandHandler>();
builder.Services.AddTransient<IRequestHandler<CreateDeveloperCommand, Unit>, CreateDeveloperCommandHandler>();
builder.Services.AddTransient<IRequestHandler<EditDeveloperCommand, Unit>, EditDeveloperCommandHandler>();
builder.Services.AddTransient<IRequestHandler<GetAllDevelopersQuery, List<GetAllDevelopersDto>>, GetAllDevelopersQueryHandler>();
builder.Services.AddTransient<IRequestHandler<GetDeveloperByIdQuery, GetDeveloperByIdDto>, GetDeveloperByIdQueryHandler>();
builder.Services.AddTransient<IRequestHandler<LoginCommand, string?>, LoginCommandHandler>();
builder.Services.AddTransient<IRequestHandler<EditUserProfileCommand, Unit>, EditUserprofileCommandHandler>();


builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
});

builder.Services.AddAutoMapper(typeof(ProjectProfile));
builder.Services.AddAutoMapper(typeof(SprintProfile));
builder.Services.AddAutoMapper(typeof(TaskProfile));


builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["AppSettings:Issuer"],
        ValidAudience = builder.Configuration["AppSettings:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["AppSettings:SecretKey"]))
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("admin", policy => { policy.RequireClaim("Role", "1"); });
    options.AddPolicy("user", policy => { policy.RequireClaim("Role", "2"); });
});

builder.Services.AddCors(corsOptions =>
{
    corsOptions.AddPolicy("policy",
    builder =>
    {
        builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
    option.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please enter a valid token",
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer"
        }
    );
    option.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                new string[] { }
            }
        }
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("policy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();