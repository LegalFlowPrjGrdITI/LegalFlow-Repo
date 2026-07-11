namespace LegalFlow.Core.Mapping.Products;

public static partial class QueryAuth
{
    public static User MapToUser(this AddUserCommand addUser)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Email = addUser.Email,
            Name = addUser.DisplayName,
            PhoneNumber = addUser.PhoneNumber,
            UserName = addUser.Email
        };
    }
    public static User MapToChangeUser(this EditUserCommand editUser, User oldUser)
    {

        //oldUser.Id = editUser.Id;
        
        oldUser.Email = editUser.Email;
        oldUser.Name = editUser.DisplayName;
        oldUser.PhoneNumber = editUser.PhoneNumber;

        return oldUser;
    }
}

