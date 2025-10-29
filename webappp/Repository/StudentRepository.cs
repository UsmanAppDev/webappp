using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class StudentRepository : BaseRepository<Student>, IStudentRepository
{
 public StudentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
