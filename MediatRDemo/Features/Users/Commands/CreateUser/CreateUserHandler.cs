using MediatR;
using MediatRDemo.Features.Users.Repository;

namespace MediatRDemo.Features.Users.Commands.CreateUser
{
    public class CreateUserHandler : IRequestHandler<CreateUserCommand, int>
    {
        private readonly UserRepository _repo;

        public CreateUserHandler(UserRepository repo)
        {
            _repo = repo;
        }

        public Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var id = _repo.Add(request.Name);
            return Task.FromResult(id);
        }
    }
}
