using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class ResultRepository : BaseRepository<Result>, IResultRepository
{
 public ResultRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
