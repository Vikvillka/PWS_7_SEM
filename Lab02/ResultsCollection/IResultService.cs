namespace BSTU.Results.Collection;

public interface  IResultService
{
    List<ResultItem> GetAll();
    ResultItem? GetById(int id);
    ResultItem Add(string value);
    bool Update(int id, string value);
    bool Delete(int id);
}

