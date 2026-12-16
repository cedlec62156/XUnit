using Bogus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace User.Api.Tests.Unit.Services.Fakers
{
    internal class UserFake : Faker<Users.Api.Models.User>
    {
        public UserFake()
        {
            RuleFor(x => x.Id, f => Guid.NewGuid());
            RuleFor(x => x.FullName, f => f.Name.FullName());
        }
    }
}
