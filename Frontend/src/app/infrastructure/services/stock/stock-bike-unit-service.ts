import { inject, Service } from "@angular/core";
import { HttpClient, HttpResponse } from "@angular/common/http";
import { Observable } from "rxjs";
import { IStockBikeUnitRepository } from "@appCore/abstraction/repositories/stock/istock-bike-unit-repository";
import { StockBikeUnitResponseDto } from "@appCore/dtos/stock/bike-units/stockBikeUnitResponseDto";
import { StockBikeUnitAddDto } from "@appCore/dtos/stock/bike-units/stockBikeUnitAddDto";
import { StockBikeUnitUpdateDto } from "@appCore/dtos/stock/bike-units/stockBikeUnitUpdateDto";

@Service()
export class StockBikeUnitService implements IStockBikeUnitRepository {

    readonly http = inject(HttpClient);

    public get(): Observable<StockBikeUnitResponseDto[]> {
        const url: string = `/${"api/Stock/BikeUnit/GetAsync"}`;
        return this.http.get<StockBikeUnitResponseDto[]>(url);
    }

    public getById(id: number): Observable<StockBikeUnitResponseDto> {
        const url: string = `/${"api/Stock/BikeUnit/GetByIdAsync"}/${id}`;
        return this.http.get<StockBikeUnitResponseDto>(url);
    }

    public getByName(name: string): Observable<StockBikeUnitResponseDto[]> {
        const url: string = `/${"api/Stock/BikeUnit/GetByNameAsync"}/${encodeURIComponent(name)}`;
        return this.http.get<StockBikeUnitResponseDto[]>(url);
    }

    public add(obj: StockBikeUnitAddDto): Observable<number> {
        const url: string = `/${"api/Stock/BikeUnit/AddAsync"}`;
        return this.http.post<number>(url, obj);
    }

    public update(id: number, obj: StockBikeUnitUpdateDto): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/BikeUnit/UpdateAsync"}/${id}`;
        return this.http.put<boolean>(url, obj, { observe: "response" });
    }

    public delete(id: number): Observable<HttpResponse<boolean>> {
        const url: string = `/${"api/Stock/BikeUnit/DeleteAsync"}/${id}`;
        return this.http.delete<boolean>(url, { observe: "response" });
    }
}
