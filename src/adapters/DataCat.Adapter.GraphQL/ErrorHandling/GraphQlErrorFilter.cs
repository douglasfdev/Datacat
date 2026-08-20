using HotChocolate;

namespace DataCat.Adapter.GraphQL.ErrorHandling;

public class GraphQlErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception is not null)
        {
            return error
                .WithMessage(error.Exception.Message)
                .WithCode(error.Exception.GetType().Name);
        }

        return error;
    }
}