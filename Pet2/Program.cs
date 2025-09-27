using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Pet2.Extensions.Auth;
using Pet2.Handlers;
using Pet2.Infrastructure.Data.Postgresql;
using Pet2.Infrastructure.Data.Postgresql.Reps;
using Pet2.Infrastructure.Services.Auth;
using Pet2.UseCase.Abstractions.Behaviors;
using Pet2.UseCase.Abstractions.Messaging;
using Pet2.UseCase.Auth;
using Pet2.UseCase.Companies.Reps;
using Pet2.UseCase.Users.Reps;
using Pet2.UseCase.Users.Validators;
using Scrutor;
using Serilog;
using System.Threading.Tasks;

namespace Pet2
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            ///TODO: сделать бекенд сторону простого интернет-магаза перчаток боксерских с авторизацией(по почте),
            ///ролями(пользователь, админ), возможностью заказа, и задеплоить, системой нотификации по почте.


            ///Тема проекта - интернет-магазин боксерских перчаток.

            ///Функционал:
            //  -Как пользователь:
            //-Регистрация в магазине, для возможности покупки товаров;
            //-Просмотр списка товаров постранично, просмотр характеристик конкретного товара;
            //-Фильтрация и поиск товаров по названию, фирме, размеру и цене;
            //-Просмотр списка заказанных товаров;
            //-Возможность оформления заказа или отмены заказа(пока не прошел день с началы заказа) с системой уведомления состояния заказа;
            //-...;
            //  -Как админ:
            //-Возможность бана пользователей, чтобы банить подозрительных пользователей(ботов, или часто отменяющих заказ);
            //-Добавление новых товаров и компаний/фирм;
            //-Изменять характеристики товара(название, фирму, описание, цену т.д.), а также возможность убрать в товаре возможность заказа;
            //-...;

            ///UseCases scenarios(по ролям, модули отдельно):
            //  -Пользователь:
            //-Регистрация -> проверка уникальности почты и логина:include -> проверка почты по смс:include -> авторизация:include; -p.
            //-Авторизация -> проверка данных:include; -d.
            //-Изменение логина -> проверка уникальности логина:include; -d.
            //-Просмотр списка товаров; -d.
            //-Просмотр конкретного товара; -d.
            //-Поиск по названию; -d.
            //-Фильтры товаров по: -d.
            //  -цене; -d.
            //  -компании/фирме; -d.
            //  -размеру; -d.
            //-Просмотр списка заказов пользователя; -d.
            //-Просмотр конкретного заказа пользователя -> проверка на создателя заказа:include; -d.
            //-Заказ товаров -> проверка баланса пользователя:include; -d.
            //-Удаление заказа -> проверка закончился или нет:include; -p.
            //  -Админ:
            //-Бан пользователей(удаление аккаунтов и их заказов); -d.
            //-Добавление новых товаров -> проверка уникальности по имени и фирме:include; -d.
            //-Добавление новых компаний/фирм -> проверка уникальности названия:include; -d.
            //-Удаление компаний/фирм -> удаление фмрм:include; -> -d.
            //-Изменение товаров -> проверка уникальности по имени и фирме:exclude; -d.
            //-Удаление товаров -> удаление товаров с заказов:include; -> -d.


            ///Предметная область - серверная часть интернет-магазина бокс.перчаток.
            ///Сущности:
            //Пользователь(почта, логин, пароль, роль и права, заказы);
            //Товар(название, цена, компания, размер);
            //Фирма(имя);
            //Заказ(дата и время оформления, дата и время окончания, товары, статус выполнения);
            //Статус выполнения заказа(enum: оформлен, доставка, готов);

            ///Взаимодействия сущностей:
            //Пользователь(заказы);
            //Товар(заказы, фирма);
            //Фирма(товары);
            //Заказ(пользователь, товары);

            ///Бизнес-правила:
            //-Уникальный логин и почта пользователя;
            //-Проверка почты обязательна при регистрации;
            //-Название товаров уникально для каждой фирмы;
            //-Название фирмы уникально;
            //-Цена товаров от 50 рублей;
            //-Размер товаров(перчаток) от 4 до 16 унций(каждый 2 унция);
            //-Статус заказа меняется раз в xxx минут;
            //-Пользователь может удалять только незаконченные заказы;
            //-... .



            ///TODO: инструменты:
            //-Защита параллельных транзакций товаров(админ и пользователь например, админ решил цену поменять,
            //пока пользователь делал заказ в это время) - optimistic concurrency;
            //-Регистрация по почте - сторонний сервис;
            //-Возможность оплаты заказа - сторонний, платежный сервис;
            //-Аутентификация и авторизация, ограничение доступа на кондефициальную информацию
            //пользователя(заказы, пароль) - jwt, роли и права, токены;
            //-Система уведомлений о состоянии заказов на почту - сторонний сервис, фоновые сервисы;
            //-Постоянная работа на удаленном сервере - деплой, ... ;
            //-Логгирование работы юзкейсов в консоли и исключений в файл - serilog;
            //-Формат почты у пользователя верный;
            //-Query-запросы, sql, пагинация, фильтрация и пр. - Dapper;
            //-... - ...;




            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration));
            builder.Services.AddValidatorsFromAssemblyContaining<RegisterUserCommandValidator>();
            builder.Services.AddDbContext<AppWriteDbContext>();
            builder.Services.AddScoped<IDbConnectionFactory, NpgsqlDbConnectionFactory>();

            builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtOptions"));
            builder.Services.Configure<Infrastructure.Services.Auth.AuthorizationOptions>(builder.Configuration.GetSection("AuthorizationOptions"));
            builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
            builder.Services.AddScoped<IJwtProvider, JwtProvider>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IUserContext, UserContext>();
            builder.Services.AddScoped<PermissionService>();
            builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
            builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();
            builder.Services.AddApiAuthentication(builder.Configuration);

            builder.Services.Scan(scan => scan
                .FromAssembliesOf(typeof(UserRep))
                .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Rep")), publicOnly: false)
                    .UsingRegistrationStrategy(Scrutor.RegistrationStrategy.Throw)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());
            builder.Services.Scan(scan =>
                scan.FromAssembliesOf(typeof(IQueryHandler<,>))
                .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<,>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());
            builder.Services.Decorate(typeof(ICommandHandler<>), typeof(ValidationBehavior.CommandHandler<>));
            builder.Services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationBehavior.CommandHandler<,>));
            builder.Services.Decorate(typeof(IQueryHandler<,>), typeof(ValidationBehavior.QueryHandler<,>));
            builder.Services.Decorate(typeof(ICommandHandler<>), typeof(LoggingBehavior.CommandHandler<>));
            builder.Services.Decorate(typeof(ICommandHandler<,>), typeof(LoggingBehavior.CommandHandler<,>));
            builder.Services.Decorate(typeof(IQueryHandler<,>), typeof(LoggingBehavior.QueryHandler<,>));

            var app = builder.Build();
            app.MapControllers();
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseExceptionHandler(_ => { });
            app.UseCookiePolicy(new CookiePolicyOptions()
            {
                MinimumSameSitePolicy = SameSiteMode.Strict,
                HttpOnly = Microsoft.AspNetCore.CookiePolicy.HttpOnlyPolicy.Always,
                Secure = CookieSecurePolicy.Always
            });
            app.UseAuthentication();
            app.UseAuthorization();

            if (app.Environment.IsDevelopment())
            {
                using var scope = app.Services.CreateScope();
                using AppWriteDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppWriteDbContext>();
                dbContext.Database.Migrate();
            }

            app.Run();
        }
    }
}
