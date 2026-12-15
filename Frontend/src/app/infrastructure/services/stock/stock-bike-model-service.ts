import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockBikeModelRepository } from "@appCore/abstraction/repositories/stock/istock-bike-model-repository";
import { StockBikeModelResponseDto } from "@appCore/dtos/stock/bike-models/stockBikeModelResponseDto";
import { StockBikeModelAddDto } from "@appCore/dtos/stock/bike-models/stockBikeModelAddDto";
import { StockBikeModelUpdateDto } from "@appCore/dtos/stock/bike-models/stockBikeModelUpdateDto";

@Service()
export class StockBikeModelService implements IStockBikeModelRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockBikeModelResponseDto[]> {
        const url: string = `/${"api/Stock/BikeModel/GetAsync"}`;
        return this.http.get<StockBikeModelResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockBikeModelResponseDto> {
        const url: string = `/${"api/Stock/BikeModel/GetByIdAsync"}/${id}`;
        return this.http.get<StockBikeModelResponseDto>(url);
    }

    public getByName(name: string): Observable<StockBikeModelResponseDto[]> {
        const url: string = `/${"api/Stock/BikeModel/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockBikeModelResponseDto[]>(url);
    }

    public add(obj: StockBikeModelAddDto): Observable<number> {
        const url: string = `/${"api/Stock/BikeModel/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockBikeModelUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/BikeModel/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/BikeModel/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }

    public enable(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/BikeModel/EnableAsync"}/${id}`;
        return this.http.patch<boolean>(url, null, { observe: "response" });
    }

    public disable(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/BikeModel/DisableAsync"}/${id}`;
        return this.http.patch<boolean>(url, null, { observe: "response" });
    }
}
