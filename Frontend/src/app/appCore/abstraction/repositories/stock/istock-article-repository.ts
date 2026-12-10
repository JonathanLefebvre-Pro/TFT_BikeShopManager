import { IStockRepository } from "./base/istock-repository";
import { IStockActivableRepository } from "./base/istock-activable-repository";
import { StockArticleResponseDto } from "@appCore/dtos/stock/articles/stockArticleResponseDto";
import { StockArticleAddDto } from "@appCore/dtos/stock/articles/stockArticleAddDto";
import { StockArticleUpdateDto } from "@appCore/dtos/stock/articles/stockArticleUpdateDto";

export interface IStockArticleRepository
    extends IStockRepository<StockArticleResponseDto, StockArticleAddDto, StockArticleUpdateDto>, IStockActivableRepository {}
