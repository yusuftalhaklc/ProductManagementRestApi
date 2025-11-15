namespace WebApiSample.DTOs.Product
{
    public record ProductStockUpdateDTO
    {
        public int ProductId { get; set; }
        public int StockChange { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
