using MediatRDemo.Features.Users.Models;

namespace MediatRDemo.Features.Users.Repository
{
    public class UserRepository
    {
        private readonly List<User> _users = new();

        public int Add(string name)
        {
            var user = new User { Id = _users.Count + 1, Name = name };
            _users.Add(user);
            return user.Id;
        }

        public User Get(int id)
        {
            return _users.FirstOrDefault(x => x.Id == id);
        }
    }
}