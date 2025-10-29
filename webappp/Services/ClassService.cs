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
public class ClassService : IClassService
{
private readonly IClassRepository _ClassRepository;
private readonly IUnitofWork _unitOfWork;
public ClassService(IClassRepository objClassRepository, IUnitofWork unitOfWork)
{
 _ClassRepository = objClassRepository;
 _unitOfWork = unitOfWork;
}
#region IClassService Members
public IEnumerable<Class> GetClasss()
{
 return _ClassRepository.GetAll();
}
public IQueryable<Class> GetClasss(Expression<Func<Class, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ClassRepository.GetMany(where);
}
public Class GetClassById(int id)
{
 return _ClassRepository.GetById(id);
}
public void InsertClass(Class objClass)
{
_ClassRepository.Add(objClass);
_unitOfWork.Commit();
}
public void InsertBulkClass(IEnumerable<Class> objClass)
{
foreach (var item in objClass)
{
 _ClassRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateClass(Class objClass)
{
   _ClassRepository.Update(objClass);
   _unitOfWork.Commit();
 }
public void DeleteClass(Class objClass)
{
    _ClassRepository.Delete(objClass);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ClassRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ClassRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ClassRepository != null)
       {
           _ClassRepository.Dispose();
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
 ~ClassService()
 {
     Dispose();
 }
}
}
