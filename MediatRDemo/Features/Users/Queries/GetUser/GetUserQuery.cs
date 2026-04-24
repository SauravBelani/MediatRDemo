using MediatR;
using MediatRDemo.Features.Users.Models;

namespace MediatRDemo.Features.Users.Queries.GetUser
{
    public class GetUserQuery : IRequest<User>
    {
        public int Id { get; set; }
    }
}
