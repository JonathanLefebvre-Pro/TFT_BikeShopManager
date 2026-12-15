import { IStockRepository } from "./base/istock-repository";
import { StockImageResponseDto } from "@appCore/dtos/stock/images/stockImageResponseDto";
import { StockImageAddDto } from "@appCore/dtos/stock/images/stockImageAddDto";
import { StockImageUpdateDto } from "@appCore/dtos/stock/images/stockImageUpdateDto";

export interface IStockImageRepository
    extends IStockRepository<StockImageResponseDto, StockImageAddDto, StockImageUpdateDto> {}
