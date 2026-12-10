using eCommerce.Core.Entities;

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

    /// <summary>
    /// Returns the users data based on the given user ID
    /// </summary>
    /// <param name="userID">User ID to search</param>
    /// <returns>ApplicationUser object that matches with given UserID</returns>
    Task<ApplicationUser?> GetUserByUserID(Guid? userID);
}

