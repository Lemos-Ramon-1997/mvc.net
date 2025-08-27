using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Domain.DTOs;

namespace WebUI.Controllers
{
    public class UserController : Controller
    {
        private readonly UserService _userService;
        private readonly IMapper _mapper;

        public UserController(UserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.ListarUsuariosAsync();
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateDto dto)
        {
            if (ModelState.IsValid)
            {
                var user = _mapper.Map<User>(dto);
                await _userService.CriarUsuarioAsync(user);
                return RedirectToAction(nameof(Index));
            }
            return View(dto);
        }
    }
}