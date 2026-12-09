import { IStockRepository } from "./base/istock-repository";
import { IStockActivableRepository } from "./base/istock-activable-repository";
import { StockBikeModelResponseDto } from "@appCore/dtos/stock/bike-models/stockBikeModelResponseDto";
import { StockBikeModelAddDto } from "@appCore/dtos/stock/bike-models/stockBikeModelAddDto";
import { StockBikeModelUpdateDto } from "@appCore/dtos/stock/bike-models/stockBikeModelUpdateDto";

export interface IStockBikeModelRepository
    extends IStockRepository<StockBikeModelResponseDto, StockBikeModelAddDto, StockBikeModelUpdateDto>, IStockActivableRepository {}
