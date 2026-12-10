import { IStockRepository } from "./base/istock-repository";
import { StockLocationResponseDto } from "@appCore/dtos/stock/locations/stockLocationResponseDto";
import { StockLocationAddDto } from "@appCore/dtos/stock/locations/stockLocationAddDto";
import { StockLocationUpdateDto } from "@appCore/dtos/stock/locations/stockLocationUpdateDto";

export interface IStockLocationRepository
    extends IStockRepository<StockLocationResponseDto, StockLocationAddDto, StockLocationUpdateDto> {}
