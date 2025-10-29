using webappp.Models;
using StudentRepo.Repository;
using webappRepository;
namespace StudentRepo.RepositoryContracts
{
public interface IStudentRepository : IRepository<Student>
{
}
 }