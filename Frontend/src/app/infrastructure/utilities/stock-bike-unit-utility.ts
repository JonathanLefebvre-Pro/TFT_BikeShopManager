import { StockBikeModel } from '@domain/Stock/stock-bike-model';
import { StockBrand } from '@domain/Stock/stock-brand';

// Display labels of the C# enum EBikeUnitStatus (SQL : CK_BikeUnits_Status IN ('InStock', 'Reserved', 'Sold')).
const STATUS_LABELS: Readonly<Record<string, string>> = {
  InStock: 'In stock',
  Reserved: 'Reserved',
  Sold: 'Sold',
};

//Convert string from enum like 'InStock' to something more display friendly like 'In Stock'
//based on the table STATUS_LABELS
export function getStockBikeUnitStatusLabel(status: string): string {
  return STATUS_LABELS[status] ?? status;
}

//Join : brand + name + model, to identify a bike model in a list. (Ex : "Trek Domane SL 5 Gen 4")
export function getStockBikeModelLabel(bikeModel: StockBikeModel, brands: readonly StockBrand[]): string {
  //Get brand name from bikeModel brandId with a list of brands
  const brand = brands.find((b) => b.id === bikeModel.brandId)?.name;
  //Set brand, bikeModel name and model in an array
  //Filter : Remove all empty, undefined or null parts
  //Join all parts with a space
  //Return result as string
  return [brand, bikeModel.name, bikeModel.model].filter((part) => !!part).join(' ');
}
