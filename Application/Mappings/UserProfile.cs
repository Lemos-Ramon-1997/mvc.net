using AutoMapper;
using Domain.DTOs;
using Domain.Entities;


public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<UserCreateDto, User>();
    }
}
