using DinoBank.Domain.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DinoBank.Persistence.Database
{
    public interface IDatabaseService
    {
        List<UserEntity> GetAll();
        bool Create(UserEntity user);
        bool Update(UserEntity user);
        bool Delete(int id);
    }
}
