using System.Collections.Generic;
//using StudentRepo.BLL;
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
public class StudentService : IStudentService
{
private readonly IStudentRepository _StudentRepository;
private readonly IUnitofWork _unitOfWork;
public StudentService(IStudentRepository objStudentRepository, IUnitofWork unitOfWork)
{
 _StudentRepository = objStudentRepository;
 _unitOfWork = unitOfWork;
}
#region IStudentService Members
public IEnumerable<Student> GetStudents()
{
 return _StudentRepository.GetAll();
}
public IQueryable<Student> GetStudents(Expression<Func<Student, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _StudentRepository.GetMany(where);
}
public Student GetStudentById(int id)
{
 return _StudentRepository.GetById(id);
}
public void InsertStudent(Student objStudent)
{
_StudentRepository.Add(objStudent);
_unitOfWork.Commit();
}
public void InsertBulkStudent(IEnumerable<Student> objStudent)
{
foreach (var item in objStudent)
{
 _StudentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateStudent(Student objStudent)
{
   _StudentRepository.Update(objStudent);
   _unitOfWork.Commit();
 }
public void DeleteStudent(Student objStudent)
{
    _StudentRepository.Delete(objStudent);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _StudentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _StudentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_StudentRepository != null)
       {
           _StudentRepository.Dispose();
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
 ~StudentService()
 {
     Dispose();
 }
}
}
