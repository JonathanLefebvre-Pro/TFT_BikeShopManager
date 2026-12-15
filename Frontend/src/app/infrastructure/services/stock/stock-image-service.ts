import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockImageRepository } from "@appCore/abstraction/repositories/stock/istock-image-repository";
import { StockImageResponseDto } from "@appCore/dtos/stock/images/stockImageResponseDto";
import { StockImageAddDto } from "@appCore/dtos/stock/images/stockImageAddDto";
import { StockImageUpdateDto } from "@appCore/dtos/stock/images/stockImageUpdateDto";

@Service()
export class StockImageService implements IStockImageRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockImageResponseDto[]> {
        const url: string = `/${"api/Stock/Image/GetAsync"}`;
        return this.http.get<StockImageResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockImageResponseDto> {
        const url: string = `/${"api/Stock/Image/GetByIdAsync"}/${id}`;
        return this.http.get<StockImageResponseDto>(url);
    }

    public getByName(name: string): Observable<StockImageResponseDto[]> {
        const url: string = `/${"api/Stock/Image/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockImageResponseDto[]>(url);
    }

    public add(obj: StockImageAddDto): Observable<number> {
        const url: string = `/${"api/Stock/Image/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockImageUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Image/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/Image/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }
}
