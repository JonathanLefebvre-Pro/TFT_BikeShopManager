import { IStockRepository } from "./base/istock-repository";
import { StockBikeUnitResponseDto } from "@appCore/dtos/stock/bike-units/stockBikeUnitResponseDto";
import { StockBikeUnitAddDto } from "@appCore/dtos/stock/bike-units/stockBikeUnitAddDto";
import { StockBikeUnitUpdateDto } from "@appCore/dtos/stock/bike-units/stockBikeUnitUpdateDto";

export interface IStockBikeUnitRepository
    extends IStockRepository<StockBikeUnitResponseDto, StockBikeUnitAddDto, StockBikeUnitUpdateDto> {}
