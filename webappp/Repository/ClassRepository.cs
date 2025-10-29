using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class ClassRepository : BaseRepository<Class>, IClassRepository
{
 public ClassRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
