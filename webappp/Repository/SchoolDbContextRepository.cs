using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class SchoolDbContextRepository : BaseRepository<SchoolDbContext>, ISchoolDbContextRepository
{
 public SchoolDbContextRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
