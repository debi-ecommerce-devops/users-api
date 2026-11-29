using AutoFixture;
using AutoFixture.AutoMoq;
using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace eCommerce.Tests.ServicesTests;

public class UserServiceTest
{
    private readonly IFixture _fixture;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly IUserRepository _userRepository;
    private readonly Mock<IMapper> _mapperMock;
    private readonly IMapper _mapper;
    private readonly UserService _userService;

    public UserServiceTest()
    {
        // AutoMoqCustomization tells AutoFixture: "whenever you need to create
        // an interface (like IUserRepository or IMapper), auto-generate a Moq mock for it"
        _fixture = new Fixture().Customize(new AutoMoqCustomization());

        // Freeze<Mock<T>>() means: "create this mock once, and give me back
        // the SAME instance every time it's requested again in this fixture."
        // That's what lets us both configure the mock (_userRepositoryMock)
        // and pass its .Object into the service under test (_userRepository).
        _userRepositoryMock = _fixture.Freeze<Mock<IUserRepository>>();
        _userRepository = _userRepositoryMock.Object;

        _mapperMock = _fixture.Freeze<Mock<IMapper>>();
        _mapper = _mapperMock.Object;

        _userService = new UserService(_userRepository, _mapper);
    }

    #region GetUserByIdAsync

    [Fact]
    public async Task GetUserByIdAsync_UserNotFound_ToBeNull()
    {
        // Arrange
        Guid userId = _fixture.Create<Guid>();

        _userRepositoryMock
            .Setup(temp => temp.GetByIDAsync(It.IsAny<Guid>()))
            .ReturnsAsync(null as ApplicationUser);

        // Act
        UserDTO? result = await _userService.GetUserByIdAsync(userId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetUserByIdAsync_UserFound_ToBeSuccessful()
    {
        // Arrange
        ApplicationUser user = _fixture.Create<ApplicationUser>();
        UserDTO userDto = _fixture.Create<UserDTO>();

        _userRepositoryMock
            .Setup(temp => temp.GetByIDAsync(user.UserID))
            .ReturnsAsync(user);

        _mapperMock
            .Setup(temp => temp.Map<UserDTO>(user))
            .Returns(userDto);

        // Act
        UserDTO? result = await _userService.GetUserByIdAsync(user.UserID);

        // Assert
        result.Should().Be(userDto);
    }

    #endregion

    #region LoginAsync

    [Fact]
    public async Task LoginAsync_UserNotFound_ToBeNull()
    {
        // Arrange
        LoginRequest loginRequest = _fixture.Create<LoginRequest>();

        _userRepositoryMock
            .Setup(temp => temp.GetByEmailAndPasswordAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(null as ApplicationUser);

        // Act
        AuthenticationResponse? result = await _userService.LoginAsync(loginRequest);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ToBeSuccessful()
    {
        // Arrange
        LoginRequest loginRequest = _fixture.Create<LoginRequest>();
        ApplicationUser user = _fixture.Create<ApplicationUser>();

        // The mapper hands back a "bare" response with Success = false.
        // The real assertion here is that UserService itself overrides
        // Success/Token via the "with" expression - so we deliberately
        // seed the mapper's output with the OPPOSITE values.
        AuthenticationResponse mappedResponse = _fixture.Build<AuthenticationResponse>()
            .With(temp => temp.Success, false)
            .Create();

        _userRepositoryMock
            .Setup(temp => temp.GetByEmailAndPasswordAsync(loginRequest.Email!, loginRequest.Password!))
            .ReturnsAsync(user);

        _mapperMock
            .Setup(temp => temp.Map<AuthenticationResponse>(user))
            .Returns(mappedResponse);

        // Act
        AuthenticationResponse? result = await _userService.LoginAsync(loginRequest);

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Token.Should().Be("token");
    }

    #endregion

    #region RegisterAsync

    [Fact]
    public async Task RegisterAsync_RepositoryReturnsNull_ToBeNull()
    {
        // Arrange
        RegisterRequest registerRequest = _fixture.Create<RegisterRequest>();
        ApplicationUser mappedUser = _fixture.Create<ApplicationUser>();

        _mapperMock
            .Setup(temp => temp.Map<ApplicationUser>(registerRequest))
            .Returns(mappedUser);

        _userRepositoryMock
            .Setup(temp => temp.AddUserAsync(mappedUser))
            .ReturnsAsync(null as ApplicationUser);

        // Act
        AuthenticationResponse? result = await _userService.RegisterAsync(registerRequest);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_ToBeSuccessful()
    {
        // Arrange
        RegisterRequest registerRequest = _fixture.Create<RegisterRequest>();
        ApplicationUser mappedUser = _fixture.Create<ApplicationUser>();
        ApplicationUser addedUser = _fixture.Create<ApplicationUser>();

        AuthenticationResponse mappedResponse = _fixture.Build<AuthenticationResponse>()
            .With(temp => temp.Success, false)
            .Create();

        _mapperMock
            .Setup(temp => temp.Map<ApplicationUser>(registerRequest))
            .Returns(mappedUser);

        _userRepositoryMock
            .Setup(temp => temp.AddUserAsync(mappedUser))
            .ReturnsAsync(addedUser);

        _mapperMock
            .Setup(temp => temp.Map<AuthenticationResponse>(addedUser))
            .Returns(mappedResponse);

        // Act
        AuthenticationResponse? result = await _userService.RegisterAsync(registerRequest);

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result.Token.Should().Be("token");
    }

    #endregion

    #region GetAllUsersByIdsAsync

    [Fact]
    public async Task GetAllUsersByIdsAsync_NullList_ToBeEmpty()
    {
        // Act
        List<UserDTO> result = await _userService.GetAllUsersByIdsAsync(null!);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllUsersByIdsAsync_EmptyList_ToBeEmpty()
    {
        // Act
        List<UserDTO> result = await _userService.GetAllUsersByIdsAsync(new List<Guid>());

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllUsersByIdsAsync_ValidIds_ToBeSuccessful()
    {
        // Arrange
        List<Guid> userIds = _fixture.CreateMany<Guid>(3).ToList();
        List<ApplicationUser> users = _fixture.CreateMany<ApplicationUser>(3).ToList();
        List<UserDTO> userDtos = _fixture.CreateMany<UserDTO>(3).ToList();

        _userRepositoryMock
            .Setup(temp => temp.GetAllByIDsAsync(userIds))
            .ReturnsAsync(users);

        _mapperMock
            .Setup(temp => temp.Map<List<UserDTO>>(users))
            .Returns(userDtos);

        // Act
        List<UserDTO> result = await _userService.GetAllUsersByIdsAsync(userIds);

        // Assert
        result.Should().BeEquivalentTo(userDtos);
    }

    #endregion
}