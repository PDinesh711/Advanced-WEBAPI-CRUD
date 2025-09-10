using AutoMapper;
using WebApplication8.Database;
using WebApplication8.DTO;
using WebApplication8.Model;

namespace WebApplication8.Service
{
    public class EmployeeService
    {
        private readonly DatabaseDbContext _dbcontext;
        private readonly IMapper _mapper;

        public EmployeeService(DatabaseDbContext dbcontext, IMapper mapper)
        {
            _dbcontext = dbcontext;
            _mapper = mapper;
        }

        public EmployeeResponsesDTO Create(EmployeeRequestDTO dto) 
        {
            var employee = _mapper.Map<Employee>(dto);

            _dbcontext.Employees.Add(employee);
            _dbcontext.SaveChanges();

            return _mapper.Map<EmployeeResponsesDTO>(employee);
        }

        public EmployeeResponsesDTO GetById(int id)
        {
            var empl = _dbcontext.Employees.Find(id);
            return _mapper.Map<EmployeeResponsesDTO>(empl);
        }

        public List<EmployeeResponsesDTO> GetAll()
        {
            var empl = _dbcontext.Employees.ToList();
            return _mapper.Map<List<EmployeeResponsesDTO>>(empl);
        }

        public EmployeeResponsesDTO Update(int id , EmployeeRequestDTO Empl)
        {
            var oldEmp = _dbcontext.Employees.Find(id);
            
            _mapper.Map(Empl, oldEmp);
            _dbcontext.SaveChanges();

            return _mapper.Map<EmployeeResponsesDTO>(oldEmp);
        }

        public void DeleteById(int id)
        {
            var delemp = _dbcontext.Employees.Find(id);
            _dbcontext.Employees.Remove(delemp);
            _dbcontext.SaveChanges();
        }
    }
}
