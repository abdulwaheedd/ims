using Microsoft.EntityFrameworkCore;

namespace IMS.Models
{
    //public class PaginationList<T>:List<T>
    //{
    //    public int PageIndex { get; set; }
    //    public int TotalPages { get; set; }
    //    public PaginationList(List<T> items,int count,int pageIndex,int pageSize)
    //    {
    //        PageIndex = pageIndex;
    //        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
    //        this.AddRange(items);
    //    }
    //    public bool HasPreviousPage => PageIndex > 1;
    //    public bool HasNextPage => PageIndex < TotalPages;
    //    public static async Task<PaginationList<T>> CreateAsync(
    //        IQueryable<T> source, int pageIndex,int pageSize)
    //    {
    //        var count = await source.CountAsync();
    //        var items = await source.Skip(
    //            (pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
    //        return new PaginationList<T>(items, count, pageIndex, pageSize);
    //    }
    //}
    public class PaginatedList<T> : List<T>
    {

        public int TotalRecords { get; private set; }

        public PaginatedList(List<T> source, int pageIndex, int pageSize)
        {
            TotalRecords = source.Count;
            var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            AddRange(items);
        }

    }

}
