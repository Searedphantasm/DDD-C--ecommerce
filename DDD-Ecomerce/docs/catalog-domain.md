# Catalog Domain Model

### Specifications

The Catalog Domain manages all information related to products that customers can browse, search, filter, and purchase. It is responsible for product definitions, categorization, attributes, pricing metadata, and availability indicators.

The Domain must support: 
- Fast filtering and Search Support
  -  Capabilities:
      - Full‑text search
      - Filter by brand, category, price, shade, skin type
      - Sort by popularity, price, rating

- SEO‑friendly product structures
- High‑quality product discovery
- ProductRecommendationService
  Capabilities
    - “Similar shades”
    - “Frequently bought together”
    - “Recommended for your skin type”

### Entities
- Products
- Brand
- Category


```typescript
type Product = {
    productId: ProductId,
    name: string,
    slug: string;
    brandId: BrandId,
    poster: string;
    categoryId: CategoryId,
    description: string;
    howToUse: string;
    attributes: {
        shade: string;
        skinType: 'Oily' | 'Dry' | 'Combination';
    },
    variants: ProductVariant[]
}

type ProductVariant = {
    productVariantId: ProductVariantId;
    isAvailable: boolean,
    size: string;
    color?: string;
    colorCode?: string; //? Hexacode
    currentPrice: number;
    prevPrice: number;
}

type Brand = {
    brandId: BrandId;            // UUID
    name: string;               // Display name
    slug: string;               // SEO-friendly URL key
    logoUrl?: string;           // Optional logo image
    description?: string;       // Optional rich text
    countryOfOrigin?: string;   // e.g., "France", "South Korea"
};
```