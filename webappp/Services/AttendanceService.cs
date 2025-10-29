using System.Collections.Generic;
//using webappp.BLL;
using webappp.DAL;
using StudentRepo.RepositoryContracts;
using System.Data.SqlClient;
using System.Collections;
using StudentService.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
using webappp.Models;

namespace StudentService.Services
{
public class AttendanceService : IAttendanceService
{
private readonly IAttendanceRepository _AttendanceRepository;
private readonly IUnitofWork _unitOfWork;
public AttendanceService(IAttendanceRepository objAttendanceRepository, IUnitofWork unitOfWork)
{
 _AttendanceRepository = objAttendanceRepository;
 _unitOfWork = unitOfWork;
}
#region IAttendanceService Members
public IEnumerable<Attendance> GetAttendances()
{
 return _AttendanceRepository.GetAll();
}
public IQueryable<Attendance> GetAttendances(Expression<Func<Attendance, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AttendanceRepository.GetMany(where);
}
public Attendance GetAttendanceById(int id)
{
 return _AttendanceRepository.GetById(id);
}
public void InsertAttendance(Attendance objAttendance)
{
_AttendanceRepository.Add(objAttendance);
_unitOfWork.Commit();
}
public void InsertBulkAttendance(IEnumerable<Attendance> objAttendance)
{
foreach (var item in objAttendance)
{
 _AttendanceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAttendance(Attendance objAttendance)
{
   _AttendanceRepository.Update(objAttendance);
   _unitOfWork.Commit();
 }
public void DeleteAttendance(Attendance objAttendance)
{
    _AttendanceRepository.Delete(objAttendance);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AttendanceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AttendanceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AttendanceRepository != null)
       {
           _AttendanceRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~AttendanceService()
 {
     Dispose();
 }
}
}
