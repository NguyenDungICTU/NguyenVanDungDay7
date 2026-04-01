namespace NguyenVanDungDay7.Models
{
    public class ProductPageViewModel
    {
        public List<Product>? Products { get; set; }
        public string? SearchString { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }

        public string? SortOrder { get; set; }

    }

}
