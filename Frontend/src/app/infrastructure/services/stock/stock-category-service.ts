import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockCategoryRepository } from "@appCore/abstraction/repositories/stock/istock-category-repository";
import { StockCategoryResponseDto } from "@appCore/dtos/stock/categories/stockCategoryResponseDto";
import { StockCategoryAddDto } from "@appCore/dtos/stock/categories/stockCategoryAddDto";
import { StockCategoryUpdateDto } from "@appCore/dtos/stock/categories/stockCategoryUpdateDto";

@Service()
export class StockCategoryService implements IStockCategoryRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockCategoryResponseDto[]> {
        const url: string = `/${"api/Stock/Category/GetAsync"}`;
        return this.http.get<StockCategoryResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockCategoryResponseDto> {
        const url: string = `/${"api/Stock/Category/GetByIdAsync"}/${id}`;
        return this.http.get<StockCategoryResponseDto>(url);
    }

    public getByName(name: string): Observable<StockCategoryResponseDto[]> {
        const url: string = `/${"api/Stock/Category/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockCategoryResponseDto[]>(url);
    }

    public add(obj: StockCategoryAddDto): Observable<number> {
        const url: string = `/${"api/Stock/Category/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockCategoryUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Category/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Category/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }
}
