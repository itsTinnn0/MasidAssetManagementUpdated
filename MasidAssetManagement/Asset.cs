namespace MasidAssetManagement
{
    public class Asset
    {
        public int AssetId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public string Status { get; set; } = "Pending";
        public string Holder { get; set; } = "-";
    }
}
