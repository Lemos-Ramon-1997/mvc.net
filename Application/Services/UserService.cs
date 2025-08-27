using Domain.Entities;
using Domain.Interfaces;

public class UserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task CriarUsuarioAsync(User user)
    {
        await _userRepository.Add(user);
        await _unitOfWork.SaveChanges();
    }

    public async Task<IEnumerable<User>> ListarUsuariosAsync()
    {
        return await _userRepository.ListAll();
    }
}