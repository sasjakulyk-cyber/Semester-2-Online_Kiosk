using OnlineKiosk_Logic.Interfaces;

namespace OnlineKiosk_Logic.Data
{
    public class Product
    {
        public int ProductId { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string ImageURL { get; private set; }
        public List<string> Allergens { get; private set; }
        // ToDo: make variant a part of product without list(on some places I need to access a single variant)
        public List<ProductVariant> Variants { get; private set; }
        public IDiscountCalc? DiscountCalculator { get; private set; } // Optional discount calculator for the product

        public Product(int productId)
        {
            ProductId = productId;
            Name = "";
            Description = "";
            ImageURL = "";
            Allergens = new List<string>();
            Variants = new List<ProductVariant>();
            DiscountCalculator = null; // No discount calculator by default
        }

        public Product(int productId, string name, string description, string imageURL)
        {
            ProductId = productId;
            Name = name;
            Description = description;
            ImageURL = imageURL;
            Allergens = new List<string>();
            Variants = new List<ProductVariant>();
            DiscountCalculator = null; // No discount calculator by default
        }
        public void AddVariant(int variantId, string description, decimal price)
        {
            var variant = new ProductVariant(variantId, description, price, this);
            Variants.Add(variant);
        }

        public void SetDiscountCalculator(IDiscountCalc discountCalculator)
        {
            DiscountCalculator = discountCalculator;
        }

        public ProductVariant? GetDefaultVariant()
        {
            return Variants.OrderBy(v => v.Price).FirstOrDefault();
        }

        public string DefaultPrice()
        {
            return GetDefaultVariant()?.Price.ToString("0.00") ?? "0.00";
        }

        public string DefaultVariantDescription()
        {
            return GetDefaultVariant()?.Description ?? string.Empty;
        }

        //ToDo: Add functions to access a sigle variant ( product.Variants[0] to become product.Variant() with verification of a single variant item)

    }
}
