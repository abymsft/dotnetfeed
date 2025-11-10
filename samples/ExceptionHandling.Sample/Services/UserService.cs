using ExceptionHandling.Exceptions;

namespace ExceptionHandling.Sample;

public interface IUserService
{
    Task<User> GetUserAsync(string id);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User> CreateUserAsync(CreateUserRequest request);
    Task<User> UpdateUserAsync(string id, UpdateUserRequest request);
    Task DeleteUserAsync(string id);
}

public class UserService : IUserService
{
    private static readonly List<User> _users = new()
    {
        new User { Id = "1", Name = "John Doe", Email = "john@example.com", CreatedAt = DateTime.UtcNow.AddDays(-30) },
        new User { Id = "2", Name = "Jane Smith", Email = "jane@example.com", CreatedAt = DateTime.UtcNow.AddDays(-20) },
        new User { Id = "3", Name = "Bob Johnson", Email = "bob@example.com", CreatedAt = DateTime.UtcNow.AddDays(-10) }
    };

    public Task<User> GetUserAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ValidationException("Id", "User ID cannot be empty");
        }

        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new NotFoundException("User", id);
        }

        return Task.FromResult(user);
    }

    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return Task.FromResult<IEnumerable<User>>(_users);
    }

    public Task<User> CreateUserAsync(CreateUserRequest request)
    {
        // Validate input
        var validationEx = new ValidationException();

        if (string.IsNullOrWhiteSpace(request.Name))
            validationEx.AddError(nameof(request.Name), "Name is required");

        if (string.IsNullOrWhiteSpace(request.Email))
            validationEx.AddError(nameof(request.Email), "Email is required");
        else if (!IsValidEmail(request.Email))
            validationEx.AddError(nameof(request.Email), "Email format is invalid");

        if (string.IsNullOrWhiteSpace(request.Password))
            validationEx.AddError(nameof(request.Password), "Password is required");
        else if (request.Password.Length < 8)
            validationEx.AddError(nameof(request.Password), "Password must be at least 8 characters");

        if (validationEx.Errors.Any())
            throw validationEx;

        // Check for duplicate email
        if (_users.Any(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ConflictException("User", request.Email)
                .WithExtension("Field", "Email");
        }

        // Simulate business rule validation
        if (request.Email.EndsWith("@blocked.com", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException(
                "BlockedDomain", 
                "Users from blocked domains cannot be registered");
        }

        var user = new User
        {
            Id = (_users.Count + 1).ToString(),
            Name = request.Name,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        _users.Add(user);
        return Task.FromResult(user);
    }

    public Task<User> UpdateUserAsync(string id, UpdateUserRequest request)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new NotFoundException("User", id);
        }

        // Validate input
        var validationEx = new ValidationException();

        if (string.IsNullOrWhiteSpace(request.Name))
            validationEx.AddError(nameof(request.Name), "Name is required");

        if (string.IsNullOrWhiteSpace(request.Email))
            validationEx.AddError(nameof(request.Email), "Email is required");
        else if (!IsValidEmail(request.Email))
            validationEx.AddError(nameof(request.Email), "Email format is invalid");

        if (validationEx.Errors.Any())
            throw validationEx;

        // Check for duplicate email (excluding current user)
        if (_users.Any(u => u.Id != id && u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ConflictException("User", request.Email)
                .WithExtension("Field", "Email");
        }

        user.Name = request.Name;
        user.Email = request.Email;

        return Task.FromResult(user);
    }

    public Task DeleteUserAsync(string id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new NotFoundException("User", id);
        }

        // Simulate business rule - can't delete admin users
        if (user.Email.StartsWith("admin@", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessRuleException(
                "ProtectedUser",
                "Administrator users cannot be deleted");
        }

        _users.Remove(user);
        return Task.CompletedTask;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
