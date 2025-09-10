using AutoMapper;
using WebApplication8.Model;

namespace WebApplication8.DTO
{
    public class EmployeeProfile :Profile 
    { 
       public EmployeeProfile()
        {
            CreateMap<EmployeeRequestDTO , Employee>();
            CreateMap<Employee, EmployeeResponsesDTO>();
        }
    }
}
