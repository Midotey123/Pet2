using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Pet2.Infrastructure.Services.Auth;
using System.Text;

namespace Pet2.Extensions.Auth
{
    public static class ApiExtensions
    {
        public static void AddApiAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                    {
                        ValidateIssuer = false,
                        ValidateActor = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ///TODO: узнать, почему lifetime exprire не работает.
                        //LifetimeValidator = 

                        ///TODO: щас обдумать как можно сделать авторизацию, подходящую под мои задачи
                        ///и бизнес-правила. 
                        ///
                        ///TODO: идея#1: сделать также с ролями и разрешениями(Policy-based authorize), просто добавить
                        ///в конфигурации и enum новые разрешения(специфичные crud), помимо базовых crud, но
                        ///выглядит не очень, потому что требует изменение конфигурации, enum и миграции в бд,
                        ///но возможно я плохо просмотрел и понял, подумать еще об этом,
                        ///и помни policies даст возможность потом добавлять кастомные сложные проверки,
                        ///в целом Policy-based authorize - это ABAC, есть куда потом рости.
                        ///
                        ///TODO: идея#2: использовать готовую библиотеку для аутентификации и авторизации - asp.net 
                        ///core identity. Узнать че пишут по этому поводу люди. Также можно ли будет юзать oidc/oAuth
                        ///вместе с ним, и пр., не ограничит ли он меня в изучении аутентификации и авторизации?
                        ///
                        ///TODO: идея#3: перебробывать два варика, в этом например identity(и узнать можно или нет
                        ///юзать oAuth2.0/ocid с ним или нет, если нет, то пока identity), а в след. проекте Policy-
                        ///based authorize.
                        ///
                        ///TODO: помни, что не стоит сильно сложно сразу сделать, и копаться туда сильно, сделай
                        ///как нужно тебе щас, и как понадобиться в ближайшем будущем при новых возможностях.

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration.GetSection("JwtOptions").Get<JwtOptions>().SecretKey))
                    };
                    options.Events = new JwtBearerEvents()
                    {
                        OnMessageReceived = (context) =>
                        {
                            context.Token = context.Request.Cookies["tasty-cookies"];
                            return Task.CompletedTask;
                        }
                    };
                });
            services.AddAuthorization();
        }
    }
}
