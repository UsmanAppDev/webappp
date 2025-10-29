using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class EnrollmentRepository : BaseRepository<Enrollment>, IEnrollmentRepository
{
 public EnrollmentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
