using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace BSTU.Results.Collection
{
    public class ResultService : IResultService
    {
        private readonly string _filePath;

        public ResultService(string filePath) => _filePath = filePath;

        public List<ResultItem> GetAll()
        {
            return LockJsonService.ReadAll(_filePath);
        }

        public ResultItem? GetById(int id)
        {
            var items = LockJsonService.ReadAll(_filePath);
            return items.FirstOrDefault(item => item.Id == id);
        }

        public ResultItem Add(string value)
        {
            var list = LockJsonService.ReadAll(_filePath);
            var nextId = list.Count != 0 ? list.Max(item => item.Id) + 1 : 1;

            var item = new ResultItem(nextId, value);
            list.Add(item);

            LockJsonService.WriteAll(_filePath, list);
            return item;
        }

        public bool Update(int id, string value)
        {
            var list = LockJsonService.ReadAll(_filePath);
            var index = list.FindIndex(item => item.Id == id);
            if (index == -1) return false;

            list[index] = new ResultItem(id, value);
            LockJsonService.WriteAll(_filePath, list);
            return true;
        }

        public bool Delete(int id)
        {
            var list = LockJsonService .ReadAll(_filePath);
            var removed = list .RemoveAll(item => item.Id == id) > 0;
            if (removed)
            {
                LockJsonService.WriteAll(_filePath, list);
                return true;
            }
            return false;
        }
    }
}
