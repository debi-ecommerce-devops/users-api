using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services;

public class UserService(IUserRepository userRepository, IMapper mapper) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IMapper _mapper = mapper;


    /// <inheritdoc/>
    public async Task<UserDTO?> GetUserByIdAsync(Guid userID)
    {
        var user = await _userRepository.GetByIDAsync(userID);

        if (user == null)
        {
            return null;
        }
        return _mapper.Map<UserDTO>(user);
    }

    /// <inheritdoc/>
    public async Task<AuthenticationResponse?> LoginAsync(LoginRequest loginRequest)
    {
        ApplicationUser? user = await _userRepository.GetByEmailAndPasswordAsync(loginRequest?.Email ?? "", loginRequest?.Password ?? "");

        if (user == null)
        {
            return null;
        }

        return _mapper.Map<AuthenticationResponse>(user) with
        {
            Success = true,
            Token = "token"
        };
    }

    /// <inheritdoc/>
    public async Task<AuthenticationResponse?> RegisterAsync(RegisterRequest registerRequest)
    {

        var appuser = await _userRepository.AddUserAsync(_mapper.Map<ApplicationUser>(registerRequest));

        if (appuser == null)
        {
            return null;
        }

        return _mapper.Map<AuthenticationResponse>(appuser) with
        {
            Success = true,
            Token = "token"
        };
    }

    /// <inheritdoc/>
    public async Task<List<UserDTO>> GetAllUsersByIdsAsync(List<Guid> userIds)
    {
        if (userIds == null || userIds.Count == 0)
            return [];

        var users = await _userRepository.GetAllByIDsAsync(userIds);

        return _mapper.Map<List<UserDTO>>(users);
    }
}
