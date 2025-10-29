using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class ExamRepository : BaseRepository<Exam>, IExamRepository
{
 public ExamRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
