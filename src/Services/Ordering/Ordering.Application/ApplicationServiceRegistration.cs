using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Application.Behaviours;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            //inject all extensionmethods/middleware in here for Ordering.Application

            services.AddAutoMapper(Assembly.GetExecutingAssembly());        //inject automapper
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());    //inject FluentValidation
            services.AddMediatR(Assembly.GetExecutingAssembly());      //inject  MediatR

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(UnhandledExceptionBehaviour<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
            
            return services;
        }
    }
}
