namespace AppForSEII.API.DTOS.PurchaseDTOS
{
    public class PurchaseItemDTO //shows items like this in the details of a purchase. Many details indeed
    {
        public string Name { get; set; }
        public int? RecommendedAge { get; set; }
        public Gender? Gender { get; set; }
        public decimal Price { get; set; }
        public string Size { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
        public string SportName { get; set; }
        public PurchaseItemDTO(string name, int? recommendedAge, Gender? gender, decimal price, string size, int quantity, string sportName)
        {
            Name = name;
            RecommendedAge = recommendedAge ?? 0;
            Gender = gender ?? Models.Gender.Other;
            Price = price;
            Size = size ?? "";
            Quantity = quantity;
            SportName = sportName;
        }

        public bool Equals(PurchaseItemDTO other)
        {
            if (other == null) return false;
            if (Name != other.Name) return false;
            if (RecommendedAge != other.RecommendedAge) return false;
            if (Gender != other.Gender) return false;
            if (Price != other.Price) return false;
            if (Size != other.Size) return false;
            if (SportName != other.SportName) return false;
            if (Quantity != other.Quantity) return false; //added for the test
            return true;
        }
        public override int GetHashCode() =>
            HashCode.Combine(Name, RecommendedAge, Gender, Price, Size, Quantity, SportName);
    }
}