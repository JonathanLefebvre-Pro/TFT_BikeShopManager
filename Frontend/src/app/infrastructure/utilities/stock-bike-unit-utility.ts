import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBrand } from '@domain/Stock/stock-brand';

// Display labels of the C# enum EBikeUnitStatus (SQL : CK_BikeUnits_Status IN ('InStock', 'Reserved', 'Sold')).
const STATUS_LABELS: Readonly<Record<string, string>> = {
  InStock: 'In stock',
  Reserved: 'Reserved',
  Sold: 'Sold',
};

export function getStockBikeUnitStatusLabel(status: string): string {
  return STATUS_LABELS[status] ?? status;
}

// "Trek Domane SL 5 Gen 4" : brand + name + model, to identify a bike model in a list.
export function getStockBikeModelLabel(bikeModel: StockBikeModel, brands: readonly StockBrand[]): string {
  const brand = brands.find((b) => b.id === bikeModel.brandId)?.name;
  return [brand, bikeModel.name, bikeModel.model].filter((part) => !!part).join(' ');
}
