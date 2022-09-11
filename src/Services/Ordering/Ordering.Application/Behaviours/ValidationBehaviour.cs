using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ValidationException = Ordering.Application.Exceptions.ValidationException;

namespace Ordering.Application.Behaviours
{
    public class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _iev;

        public ValidationBehaviour(IEnumerable<IValidator<TRequest>> iev)
        {
            _iev = iev;         //all validations
        }           

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, 
                                        RequestHandlerDelegate<TResponse> next)
        {

            if (_iev.Any()) //if any validations exists in mediatr CQRS pipeline
            {
                var context = new ValidationContext<TRequest>(request);

                //validate each request (CheckoutOrderCommandValidator , then UpdateOrderCommandValidator) one by one
                var validations = await Task.WhenAll(_iev.Select(x=>x.ValidateAsync(context,cancellationToken)));   

                //check if any error during validations
                var failure = validations.SelectMany(x=>x.Errors).Where(x=>x != null).ToList();

                if(failure.Count > 0)
                {   
                    throw new ValidationException(failure); //custome validations
                }

            }
            return await next();    //call next validation request in pipeline

        }
    }
}
