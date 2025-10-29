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
public class SchoolDbContextService : ISchoolDbContextService
{
private readonly ISchoolDbContextRepository _SchoolDbContextRepository;
private readonly IUnitofWork _unitOfWork;
public SchoolDbContextService(ISchoolDbContextRepository objSchoolDbContextRepository, IUnitofWork unitOfWork)
{
 _SchoolDbContextRepository = objSchoolDbContextRepository;
 _unitOfWork = unitOfWork;
}
#region ISchoolDbContextService Members
public IEnumerable<SchoolDbContext> GetSchoolDbContexts()
{
 return _SchoolDbContextRepository.GetAll();
}
public IQueryable<SchoolDbContext> GetSchoolDbContexts(Expression<Func<SchoolDbContext, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _SchoolDbContextRepository.GetMany(where);
}
public SchoolDbContext GetSchoolDbContextById(int id)
{
 return _SchoolDbContextRepository.GetById(id);
}
public void InsertSchoolDbContext(SchoolDbContext objSchoolDbContext)
{
_SchoolDbContextRepository.Add(objSchoolDbContext);
_unitOfWork.Commit();
}
public void InsertBulkSchoolDbContext(IEnumerable<SchoolDbContext> objSchoolDbContext)
{
foreach (var item in objSchoolDbContext)
{
 _SchoolDbContextRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateSchoolDbContext(SchoolDbContext objSchoolDbContext)
{
   _SchoolDbContextRepository.Update(objSchoolDbContext);
   _unitOfWork.Commit();
 }
public void DeleteSchoolDbContext(SchoolDbContext objSchoolDbContext)
{
    _SchoolDbContextRepository.Delete(objSchoolDbContext);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _SchoolDbContextRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _SchoolDbContextRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_SchoolDbContextRepository != null)
       {
           _SchoolDbContextRepository.Dispose();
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
 ~SchoolDbContextService()
 {
     Dispose();
 }
}
}
