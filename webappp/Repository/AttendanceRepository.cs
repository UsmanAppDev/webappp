using webappp.Models;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using webapp.Repository;
namespace StudentRepo.Repository
{
public class AttendanceRepository : BaseRepository<Attendance>, IAttendanceRepository
{
 public AttendanceRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
