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
public class ResultService : IResultService
{
private readonly IResultRepository _ResultRepository;
private readonly IUnitofWork _unitOfWork;
public ResultService(IResultRepository objResultRepository, IUnitofWork unitOfWork)
{
 _ResultRepository = objResultRepository;
 _unitOfWork = unitOfWork;
}
#region IResultService Members
public IEnumerable<Result> GetResults()
{
 return _ResultRepository.GetAll();
}
public IQueryable<Result> GetResults(Expression<Func<Result, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ResultRepository.GetMany(where);
}
public Result GetResultById(int id)
{
 return _ResultRepository.GetById(id);
}
public void InsertResult(Result objResult)
{
_ResultRepository.Add(objResult);
_unitOfWork.Commit();
}
public void InsertBulkResult(IEnumerable<Result> objResult)
{
foreach (var item in objResult)
{
 _ResultRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateResult(Result objResult)
{
   _ResultRepository.Update(objResult);
   _unitOfWork.Commit();
 }
public void DeleteResult(Result objResult)
{
    _ResultRepository.Delete(objResult);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ResultRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ResultRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ResultRepository != null)
       {
           _ResultRepository.Dispose();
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
 ~ResultService()
 {
     Dispose();
 }
}
}
