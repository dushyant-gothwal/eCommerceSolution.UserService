

using eCommerce.Core.Entites;

namespace eCommerce.Core.RepositoryContract;

    public interface IUsersRepository
    { 
    /// <summary>
    /// method to add user to the data store and return added user
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
       Task<ApplicationUser> AddUser(ApplicationUser user);

       Task<ApplicationUser> GetUserByEmailAndPassword(string? email, string? password); 
     
    }

