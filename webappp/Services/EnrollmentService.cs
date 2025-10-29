using System.Collections.Generic;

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
public class EnrollmentService : IEnrollmentService
{
private readonly IEnrollmentRepository _EnrollmentRepository;
private readonly IUnitofWork _unitOfWork;
public EnrollmentService(IEnrollmentRepository objEnrollmentRepository, IUnitofWork unitOfWork)
{
 _EnrollmentRepository = objEnrollmentRepository;
 _unitOfWork = unitOfWork;
}
#region IEnrollmentService Members
public IEnumerable<Enrollment> GetEnrollments()
{
 return _EnrollmentRepository.GetAll();
}
public IQueryable<Enrollment> GetEnrollments(Expression<Func<Enrollment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _EnrollmentRepository.GetMany(where);
}
public Enrollment GetEnrollmentById(int id)
{
 return _EnrollmentRepository.GetById(id);
}
public void InsertEnrollment(Enrollment objEnrollment)
{
_EnrollmentRepository.Add(objEnrollment);
_unitOfWork.Commit();
}
public void InsertBulkEnrollment(IEnumerable<Enrollment> objEnrollment)
{
foreach (var item in objEnrollment)
{
 _EnrollmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateEnrollment(Enrollment objEnrollment)
{
   _EnrollmentRepository.Update(objEnrollment);
   _unitOfWork.Commit();
 }
public void DeleteEnrollment(Enrollment objEnrollment)
{
    _EnrollmentRepository.Delete(objEnrollment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _EnrollmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _EnrollmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_EnrollmentRepository != null)
       {
           _EnrollmentRepository.Dispose();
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
 ~EnrollmentService()
 {
     Dispose();
 }
}
}
