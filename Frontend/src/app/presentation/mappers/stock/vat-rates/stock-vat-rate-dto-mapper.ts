import { StockVatRateResponseDto } from '@/app/appCore/dtos/stock/vat-rates/stockVatRateResponseDto';
import { StockVatRate } from '@/app/domain/Stock/stock-vat-rate';
import { Service } from '@angular/core';

@Service()
export class StockVatRateDtoMapper {

    public ToStockVatRateEntity(dto: StockVatRateResponseDto) : StockVatRate {
        const stockVatRate: StockVatRate = {
            id: dto.id,
            label: dto.label,
            rate: dto.rate,
        };
        return stockVatRate;
    }

    public ToStockVatRateEntities(dtos: StockVatRateResponseDto[]) : StockVatRate[] {
        return dtos.map((dto) => this.ToStockVatRateEntity(dto));
    }
}
