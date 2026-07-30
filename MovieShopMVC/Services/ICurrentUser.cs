namespace MovieShopMVC.Services
{
    public interface ICurrentUser
    {
        int? UserId { get; }
        bool isAdmin { get;}
        bool isAuthenticated { get;}
        string Email { get;}

        string FullName { get;}
        IEnumerable<string> Roles { get;}
    }
}
