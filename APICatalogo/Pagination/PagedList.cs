namespace APICatalogo.Pagination
{
    public class  PagedList<T> : List<T> 
    {
        public int CurrentPage { get; set; } // Página atual.
        public int PageSize { get; set; }
        public int TotalPage { get; set; }
        public bool HasPrevious => CurrentPage > 1; // Página anterior.
        public bool HasNext => CurrentPage < TotalPage; // Página seguinte.

        public PagedList(List<T> items, int totalPage, int pageSize, int pageNumber)
        {
            CurrentPage = pageNumber;
            PageSize = pageSize;
            TotalPage = totalPage;

            AddRange(items);
        }
        public static PagedList<T> ToPagedList(IQueryable<T> source, int pageSize, int pageNumber)
        {
            var count = source.Count();
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

            var totalPage = (int) Math.Ceiling(count / (double) pageSize);
            return new PagedList<T>(items, totalPage, pageSize, pageNumber);
        }
    }
}
