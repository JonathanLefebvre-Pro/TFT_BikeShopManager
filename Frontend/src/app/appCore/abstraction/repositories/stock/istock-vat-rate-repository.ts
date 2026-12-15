import { IStockRepository } from "./base/istock-repository";
import { StockVatRateResponseDto } from "@appCore/dtos/stock/vat-rates/stockVatRateResponseDto";
import { StockVatRateAddDto } from "@appCore/dtos/stock/vat-rates/stockVatRateAddDto";
import { StockVatRateUpdateDto } from "@appCore/dtos/stock/vat-rates/stockVatRateUpdateDto";

export interface IStockVatRateRepository
    extends IStockRepository<StockVatRateResponseDto, StockVatRateAddDto, StockVatRateUpdateDto> {}
