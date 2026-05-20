namespace APICatalogo.Pagination
{
    public abstract class QueryStringPagination
    {
        const int maxSize = 50;
        private int _pageSize = maxSize;
        public int PageNumber { get; set; } = 1;
        public int PageSize
        {
            get
            {
                return _pageSize;
            }
            set
            {
                _pageSize = (value > maxSize) ? maxSize : value;
            }
        }
    }
}
