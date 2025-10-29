using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class TeacherRepository : BaseRepository<Teacher>, ITeacherRepository
{
 public TeacherRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
