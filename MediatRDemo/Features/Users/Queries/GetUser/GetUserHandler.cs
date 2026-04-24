using MediatR;
using MediatRDemo.Features.Users.Models;
using MediatRDemo.Features.Users.Repository;

namespace MediatRDemo.Features.Users.Queries.GetUser
{
    public class GetUserHandler : IRequestHandler<GetUserQuery, User>
    {
        private readonly UserRepository _repo;

        public GetUserHandler(UserRepository repo)
        {
            _repo = repo;
        }

        public Task<User> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var user = _repo.Get(request.Id);
            return Task.FromResult(user);
        }
    }
}
