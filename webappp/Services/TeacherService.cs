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
public class TeacherService : ITeacherService
{
private readonly ITeacherRepository _TeacherRepository;
private readonly IUnitofWork _unitOfWork;
public TeacherService(ITeacherRepository objTeacherRepository, IUnitofWork unitOfWork)
{
 _TeacherRepository = objTeacherRepository;
 _unitOfWork = unitOfWork;
}
#region ITeacherService Members
public IEnumerable<Teacher> GetTeachers()
{
 return _TeacherRepository.GetAll();
}
public IQueryable<Teacher> GetTeachers(Expression<Func<Teacher, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _TeacherRepository.GetMany(where);
}
public Teacher GetTeacherById(int id)
{
 return _TeacherRepository.GetById(id);
}
public void InsertTeacher(Teacher objTeacher)
{
_TeacherRepository.Add(objTeacher);
_unitOfWork.Commit();
}
public void InsertBulkTeacher(IEnumerable<Teacher> objTeacher)
{
foreach (var item in objTeacher)
{
 _TeacherRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateTeacher(Teacher objTeacher)
{
   _TeacherRepository.Update(objTeacher);
   _unitOfWork.Commit();
 }
public void DeleteTeacher(Teacher objTeacher)
{
    _TeacherRepository.Delete(objTeacher);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _TeacherRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _TeacherRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_TeacherRepository != null)
       {
           _TeacherRepository.Dispose();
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
 ~TeacherService()
 {
     Dispose();
 }
}
}
