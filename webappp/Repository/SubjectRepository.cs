using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class SubjectRepository : BaseRepository<Subject>, ISubjectRepository
{
 public SubjectRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
